using System;using System.Collections.Generic;using Project_Mint;class Tests{
const string Empty="{\"result\":{\"UserQtd\":0,\"Users\":[]}}";
const string First="{\"result\":{\"UserQtd\":1,\"Users\":[[\"Hiago Henrique\",\"6000000001\"]]}}";
const string Second="{\"result\":{\"UserQtd\":1,\"Users\":[[\"Lucas\",\"6000000002\"]]}}";
const string Both="{\"result\":{\"UserQtd\":2,\"Users\":[[\"Hiago Henrique\",\"6000000001\"],[\"Lucas\",\"6000000002\"]]}}";
const string Done="{\"result\":{\"User\":\"Done\"}}";
static List<KeyValuePair<string,string>> Users=new List<KeyValuePair<string,string>>{new KeyValuePair<string,string>("6000000001","Hiago Henrique"),new KeyValuePair<string,string>("6000000002","Lucas")};
static void Assert(bool b){if(!b)throw new Exception("Assertion failed");}
static void Fail(Action a,string text){try{a();throw new Exception("Expected failure");}catch(InvalidOperationException e){Assert(e.Message.Contains(text));}}
static int Main(){int n=0;var replies=new Queue<string>(new[]{Empty,Done,Empty,First,Done,First,Both,Both});var calls=new List<string>();var progress=new List<string>();NewModuleUserTransfer.Send(Users,(cmd,t)=>{calls.Add(cmd);return replies.Dequeue();},()=>{},()=>{},msg=>progress.Add(msg));Assert(calls.Count==8&&calls[1].Contains("Hiago%20Henrique")&&calls[2]=="users.api"&&calls[3]=="users.api"&&calls[4].Contains("6000000002")&&replies.Count==0);Assert(progress.Contains("Lubrificadores confirmados: 1/2"));n++;
int writes=0;Fail(()=>NewModuleUserTransfer.Send(Users,(cmd,t)=>{if(cmd.StartsWith("user.api")){writes++;Assert(cmd.Contains("6000000001"));return Done;}return Empty;},()=>{},()=>{}),"próximo usuário não foi enviado");Assert(writes==1);n++;
replies=new Queue<string>(new[]{Empty,Done,First,Done});writes=0;Fail(()=>NewModuleUserTransfer.Send(Users,(cmd,t)=>{if(cmd.StartsWith("user.api"))writes++;return replies.Count>0?replies.Dequeue():Second;},()=>{},()=>{}),"já confirmado 6000000001");Assert(writes==2);n++;
replies=new Queue<string>(new[]{First,Done,Both,Both});calls.Clear();NewModuleUserTransfer.Send(Users,(cmd,t)=>{calls.Add(cmd);return replies.Dequeue();},()=>{},()=>{});Assert(calls.FindAll(x=>x.StartsWith("user.api")).Count==1&&calls[1].Contains("6000000002"));n++;
replies=new Queue<string>(new[]{Both,Both});calls.Clear();NewModuleUserTransfer.Send(Users,(cmd,t)=>{calls.Add(cmd);return replies.Dequeue();},()=>{},()=>{});Assert(calls.Count==2&&calls.TrueForAll(x=>x=="users.api"));n++;
int reads=0;Fail(()=>NewModuleUserTransfer.Send(new List<KeyValuePair<string,string>>{Users[0],Users[0]},(cmd,t)=>{reads++;return Empty;},()=>{},()=>{}),"duplicado");Assert(reads==0);n++;
replies=new Queue<string>(new[]{Empty,"{\"result\":{\"User\":\"Fail\"}}"});Fail(()=>NewModuleUserTransfer.Send(Users,(cmd,t)=>replies.Dequeue(),()=>{},()=>{}),"Confirmados 0 de 2");Assert(replies.Count==0);n++;
replies=new Queue<string>(new[]{Empty,Done,First,Done,Both,Second});Fail(()=>NewModuleUserTransfer.Send(Users,(cmd,t)=>replies.Dequeue(),()=>{},()=>{}),"desapareceu");n++;
reads=0;NewModuleUserTransfer.Send(new List<KeyValuePair<string,string>>(),(cmd,t)=>{reads++;return Empty;},()=>{},()=>{});Assert(reads==2);n++;
replies=new Queue<string>(new[]{Empty,"{ \"result\" : { \"User\" : \"Done\" } }",First,First});NewModuleUserTransfer.Send(new List<KeyValuePair<string,string>>{Users[0]},(cmd,t)=>replies.Dequeue(),()=>{},()=>{});Assert(replies.Count==0);n++;
var duplicates="{\"result\":{\"UserQtd\":2,\"Users\":[[\"Hiago\",\"6000000001\"],[\"Hiago\",\"6000000001\"]]}}";
reads=0;try{NewModuleUserTransfer.Send(Users,(cmd,t)=>{reads++;Assert(cmd=="users.api");return duplicates;},()=>{},()=>{});throw new Exception("Expected duplicate rejection");}catch(System.IO.InvalidDataException e){Assert(e.Message.Contains("duplicados"));}Assert(reads==1);n++;
replies=new Queue<string>(new[]{Empty,"{\"result\":{\"User\":\"Fail\",\"Code\":-5}}"});Fail(()=>NewModuleUserTransfer.Send(Users,(cmd,t)=>replies.Dequeue(),()=>{},()=>{}),"-5");Assert(replies.Count==0);n++;
Console.WriteLine(n+" user transfer tests passed");return 0;}}
