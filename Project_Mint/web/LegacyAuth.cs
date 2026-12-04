using System.Collections.Concurrent;
using System.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;

sealed record LegacyUser(string Login,string Password,int Group,string GroupName,HashSet<string> Rights,int IdleSeconds=0);

sealed partial class SqlReadStore
{
    // Mesmo filtro de login do TableAdapter legado; parâmetros nunca viram SQL.
    public async Task<LegacyUser?> FindUser(string login)
    {
        await using var connection=Connection(); await connection.OpenAsync();
        await using var cmd=Command(connection,"SELECT TOP (2) [Login],[Password],[GroupesID],[Status] FROM [dbo].[USERS] WHERE [Login]=@login");
        cmd.Parameters.Add("@login",SqlDbType.NVarChar,200).Value=login;
        string name,password,status;int group;
        await using(var reader=await cmd.ExecuteReaderAsync())
        {
            if(!await reader.ReadAsync())return null;
            name=Convert.ToString(reader[0])??"";password=Convert.ToString(reader[1])??"";
            if(reader.IsDBNull(2))return null;
            group=Convert.ToInt32(reader[2]);status=Convert.ToString(reader[3])??"";
            if(await reader.ReadAsync() || status.Trim()!="ACTIVATED")return null;
        }
        await using var rightsCmd=Command(connection,"SELECT * FROM [dbo].[USER_RIGHT] WHERE [GroupesID]=@group");
        rightsCmd.Parameters.Add("@group",SqlDbType.Int).Value=group;
        var rights=new HashSet<string>(StringComparer.Ordinal);
        await using(var reader=await rightsCmd.ExecuteReaderAsync())
        {
            if(await reader.ReadAsync())
            {
                for(int i=0;i<reader.FieldCount;i++)
                    if(reader.GetFieldType(i)==typeof(bool) && !reader.IsDBNull(i) && reader.GetBoolean(i)) rights.Add(reader.GetName(i));
                // Grupos com configuração ambígua não recebem direitos.
                if(await reader.ReadAsync())rights.Clear();
            }
        }
        await using var groupCmd=Command(connection,"SELECT TOP (2) [GroupeName] FROM [dbo].[GROUPES] WHERE [GroupeID]=@group");
        groupCmd.Parameters.Add("@group",SqlDbType.Int).Value=group;
        var groupName=Convert.ToString(await groupCmd.ExecuteScalarAsync())??group.ToString();
        await using var timeoutCmd=Command(connection,"SELECT TOP(1) TimeOutLogOut FROM dbo.CONFIG");
        var timeout=await timeoutCmd.ExecuteScalarAsync();
        return new(name,password,group,groupName,rights,timeout is null or DBNull?0:Math.Clamp(Convert.ToInt32(timeout),0,7200));
    }
}

sealed class LegacyAuth(SqlReadStore store,SessionWarningSettings? sessionWarning=null)
{
    // Segredo e impressão da senha ficam somente na memória do servidor, nunca no cookie.
    sealed record Session(string Login,byte[] Fingerprint,DateTimeOffset Expires,DateTimeOffset LastActivity);
    readonly ConcurrentDictionary<string,Session> sessions=new();
    readonly byte[] key=RandomNumberGenerator.GetBytes(32);
    byte[] Fingerprint(string password)=>HMACSHA256.HashData(key,Encoding.UTF8.GetBytes(password));
    ClaimsPrincipal Principal(LegacyUser user,string token)=>new(new ClaimsIdentity(
        new[]{new Claim(ClaimTypes.Name,user.Login),new Claim("legacy-session",token),new Claim("group",user.GroupName),new Claim("group-id",user.Group.ToString())}
        .Concat(user.Rights.Select(right=>new Claim("right",right))),CookieAuthenticationDefaults.AuthenticationScheme));
    public async Task<ClaimsPrincipal?> Login(string login,string password)
    {
        foreach(var entry in sessions.Where(x=>x.Value.Expires<=DateTimeOffset.UtcNow))sessions.TryRemove(entry.Key,out _);
        var user=await store.FindUser(login);
        var supplied=Fingerprint(password);var stored=Fingerprint(user?.Password??"invalid-user");
        if(!CryptographicOperations.FixedTimeEquals(supplied,stored) || user is null)return null;
        var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        sessions[token]=new(user.Login,stored,DateTimeOffset.UtcNow.AddHours(4),DateTimeOffset.UtcNow);
        return Principal(user,token);
    }
    public async Task<bool> Refresh(HttpContext context)
    {
        var token=context.User.FindFirst("legacy-session")?.Value;
        if(token is null || !sessions.TryGetValue(token,out var session))return false;
        if(session.Expires<=DateTimeOffset.UtcNow){sessions.TryRemove(token,out _);return false;}
        var user=await store.FindUser(session.Login);
        if(user is not null&&user.IdleSeconds>0&&(DateTimeOffset.UtcNow-session.LastActivity).TotalSeconds>=user.IdleSeconds+(sessionWarning?.Seconds??10)+1)
        {sessions.TryRemove(token,out _);return false;}
        if(user is null || !CryptographicOperations.FixedTimeEquals(session.Fingerprint,Fingerprint(user.Password)))
        {sessions.TryRemove(token,out _);return false;}
        context.User=Principal(user,token);
        if(context.Request.Path!="/api/runtime"&&context.Request.Path!="/api/session"&&context.Request.Path!="/api/module/connection-status"&&!context.Request.Path.StartsWithSegments("/api/tracking"))sessions.TryUpdate(token,session with{LastActivity=DateTimeOffset.UtcNow},session);
        return true;
    }
    public void Logout(ClaimsPrincipal user)
    {var token=user.FindFirst("legacy-session")?.Value;if(token is not null)sessions.TryRemove(token,out _);}
}

