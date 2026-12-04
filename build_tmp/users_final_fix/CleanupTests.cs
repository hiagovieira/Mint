using System;using System.IO;using System.Collections.Generic;using Project_Mint;class CleanupTests{
const string Empty="{\"result\":{\"UserQtd\":0,\"Users\":[]}}";
const string One="{\"result\":{\"UserQtd\":1,\"Users\":[[\"Hiago\",\"6000000001\"]]}}";
const string Done="{\"result\":{\"ClearUsers\":\"Done\"}}";
static void Check(bool b){if(!b)throw new Exception("Assertion failed");}
static void Fail(Action run){bool failed=false;try{run();}catch{failed=true;}Check(failed);}
static List<string> Run(params string[] replies){var q=new Queue<string>(replies);var calls=new List<string>();var result=NewModuleClearUsers.Execute((cmd,t)=>{calls.Add(cmd);return q.Dequeue();},()=>{},null);Check(result==Done&&q.Count==0);return calls;}
static void Main(){int n=0;var c=Run(Done,Empty,Empty);Check(c.Count==3&&c[0]=="ClearUsers"&&c[1]=="users.api");n++;
c=Run(Done,One,Empty,Empty);Check(c.FindAll(x=>x=="ClearUsers").Count==1);n++;
c=Run(Done,Empty,One,Empty,Empty);Check(c.Count==5);n++;
c=Run(Done,"{\"result\":{\"UserQtd\":0,\"Users\":[[\"old\",\"6000000001\"]]}}",Empty,Empty);Check(c.Count==4);n++;
int calls=0;Fail(()=>NewModuleClearUsers.Execute((cmd,t)=>{calls++;return "{\"result\":{\"ClearUsers\":\"Fail\"}}";},()=>{},null));Check(calls==1);n++;
calls=0;Fail(()=>NewModuleClearUsers.Execute((cmd,t)=>{calls++;throw new TimeoutException();},()=>{},null));Check(calls==1);n++;
int writes=0;Fail(()=>NewModuleClearUsers.Execute((cmd,t)=>{if(cmd=="ClearUsers"){writes++;return Done;}return One;},()=>{},null));Check(writes==1);n++;
var q=new Queue<string>(new[]{Done,"{\"result\":{\"Users\":[]}}"});Fail(()=>NewModuleClearUsers.Execute((cmd,t)=>q.Dequeue(),()=>{},null));Check(q.Count==0);n++;
q=new Queue<string>(new[]{Done,"{\"result\":{\"UserQtd\":0,\"Users\":[,]}}"});Fail(()=>NewModuleClearUsers.Execute((cmd,t)=>q.Dequeue(),()=>{},null));Check(q.Count==0);n++;
q=new Queue<string>(new[]{Done,"{\"result\":{\"UserQtd\":-1,\"Users\":[]}}"});Fail(()=>NewModuleClearUsers.Execute((cmd,t)=>q.Dequeue(),()=>{},null));n++;
Console.WriteLine(n+" cleanup tests passed");}}
