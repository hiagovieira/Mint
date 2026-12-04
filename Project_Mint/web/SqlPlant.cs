using System.Text.Json.Nodes;

sealed partial class SqlReadStore
{
    public async Task<(string Company,JsonArray Blocks)> PlantMetadata(bool includeBlocks)
    {
        await using var connection=Connection();await connection.OpenAsync();
        await using var companyCmd=Command(connection,"SELECT TOP (1) [Company] FROM [dbo].[CONFIG]");
        var company=Convert.ToString(await companyCmd.ExecuteScalarAsync());
        var blocks=new JsonArray();
        if(includeBlocks)
        {
            await using var cmd=Command(connection,"SELECT TOP (50001) [BlockID],[IdNipple],[IdParentNipple] FROM [dbo].[BLOCK] ORDER BY [BlockID]");
            await using var reader=await cmd.ExecuteReaderAsync();
            while(await reader.ReadAsync())
            {
                if(blocks.Count==50000)throw new ApiError(413,"Árvore excede 50.000 vínculos de blocos.");
                blocks.Add(new JsonObject{["id"]=Convert.ToString(reader[0]),["child"]=Convert.ToString(reader[1]),["parent"]=Convert.ToString(reader[2])});
            }
        }
        return (string.IsNullOrWhiteSpace(company)?"Planta":company,blocks);
    }
}
