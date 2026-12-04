using System;using System.IO;using System.Net;using System.Net.Sockets;using System.Text;using System.Reflection;using System.Threading;using System.Collections.Generic;using System.Web.Script.Serialization;
class TransportTests{
static Assembly App=Assembly.LoadFrom(@"C:\Users\Theo\Desktop\Mint\build_tmp\users_final_fix\bin\Licorne.exe");
static Type Conn=App.GetType("Project_Mint.NewModuleConnection");
static MethodInfo Send=Conn.GetMethod("SendUserCleanupCommand",BindingFlags.Static|BindingFlags.NonPublic);
static void Assert(bool b){if(!b)throw new Exception("Assertion failed");}
static void Fail(Action a){bool failed=false;try{a();}catch{failed=true;}Assert(failed);}
static string ServerTest(string status,string body,bool valid){
 var server=new TcpListener(IPAddress.Loopback,0);server.Start();int port=((IPEndPoint)server.LocalEndpoint).Port;string wire=null;Exception serverError=null;
 var worker=new Thread(()=>{try{using(var client=server.AcceptTcpClient())using(var stream=client.GetStream()){
 stream.ReadTimeout=3000;var head=new StringBuilder();while(!head.ToString().EndsWith("\r\n\r\n")){int b=stream.ReadByte();if(b<0)throw new Exception("EOF in request");head.Append((char)b);}
 int length=0;foreach(var line in head.ToString().Split(new[]{"\r\n"},StringSplitOptions.None))if(line.StartsWith("Content-Length:"))length=Int32.Parse(line.Substring(15).Trim());
 var data=new byte[length];int count=0;while(count<length){int read=stream.Read(data,count,length-count);if(read==0)throw new Exception("EOF in body");count+=read;}wire=head+Encoding.UTF8.GetString(data);
 var bytes=Encoding.UTF8.GetBytes("HTTP/1.1 "+status+"\r\nContent-Type: application/json\r\nContent-Length: "+Encoding.UTF8.GetByteCount(body)+"\r\nConnection: close\r\n\r\n"+body);
 // Fragment the response to exercise stream reads independently of packet boundaries.
 for(int i=0;i<bytes.Length;i+=7){stream.Write(bytes,i,Math.Min(7,bytes.Length-i));stream.Flush();Thread.Sleep(1);}
 }}catch(Exception e){serverError=e;}finally{server.Stop();}});worker.IsBackground=true;worker.Start();
 string result=null;Exception failure=null;try{result=(string)Send.Invoke(null,new object[]{new Uri("http://127.0.0.1:"+port+"/rpc.api"),3000});}catch(TargetInvocationException e){failure=e.InnerException;}
 Assert(worker.Join(5000));if(serverError!=null)throw serverError;Assert(valid?failure==null:failure!=null);
 Assert(wire.StartsWith("POST /rpc.api HTTP/1.0\r\n"));Assert(wire.Contains("Connection: close\r\n"));
 var json=wire.Substring(wire.IndexOf("\r\n\r\n")+4);var payload=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(json);
 Assert((string)payload["method"]=="command");Assert(json.Contains("\"ClearUsers\"")&&!json.Contains("ClearPlant")&&!json.Contains("insert"));return result;
}
static void Main(){int n=0;string body="{\"jsonrpc\":\"2.0\",\"result\":{\"ClearUsers\":\"Done\"},\"id\":9000}";Assert(ServerTest("200 OK",body,true)==body);n++;ServerTest("500 Internal Server Error",body,false);n++;ServerTest("200 OK","{\"result\":",false);n++;
Conn.GetProperty("UseUsb").SetValue(null,true,null);Fail(()=>Conn.GetMethod("CreateUserCleanupRequest").Invoke(null,null));n++;
Conn.GetProperty("UseUsb").SetValue(null,false,null);var request=(Func<string,int,string>)Conn.GetMethod("CreateUserCleanupRequest").Invoke(null,null);Fail(()=>request("deleteuser.api?uuid=6000000001",10));n++;Fail(()=>request("ClearPlant",10));n++;
Console.WriteLine(n+" transport tests passed");}
}