using System;
using System.Reflection;
using UnityEngine;
using FriendRoomView;
class SharingCheck{
    static readonly View v=new View();
    static void Call(string method){typeof(View).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(v,null);}
    static void Key(KeyCode k){Input.key=k;Call("Update");}
    static string Paint(){GUI.drawn.Clear();GUI.rects.Clear();Call("LateUpdate");Call("OnGUI");return string.Join("\n",GUI.drawn);}
    static bool IsEdge(DrawnRect b){
        return (Math.Abs(b.Rect.w-26f)<.01f && Math.Abs(b.Rect.h-2f)<.01f)||
               (Math.Abs(b.Rect.w-2f)<.01f && Math.Abs(b.Rect.h-26f)<.01f);
    }
    static int Edges(float r,float g){
        int n=0;
        foreach(var b in GUI.rects)if(IsEdge(b) && Math.Abs(b.Color.r-r)<.02f && Math.Abs(b.Color.g-g)<.02f)n++;
        return n;
    }
    static int Frames(float r,float g){return Edges(r,g)/4;}
    static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
    static void Main(){
        var units=UnitManager.Instance;
        var local=new Unit{UID=1,Name="LocalOne",isLocalPlayer=true,pt=new Vector3(0,0,0)};
        var alice=new Unit{UID=101,Name="Alice",pt=new Vector3(3,0,4)};
        var bob=new Unit{UID=102,Name="Bob",pt=new Vector3(12,0,8)};
        var teacher=new Unit{UID=103,Name="Teacher",IsStudent=false,IsTeacher=true,pt=new Vector3(1,0,2)};
        Key(KeyCode.F8);Paint();
        Check(Frames(.48f,1f)==0 && Frames(1f,.30f)==0 && alice.Reads==0,"client outside a room cannot enable overlay");
        units.localPlayer=local;units.SetPlayers(local,alice,bob,teacher);
        Key(KeyCode.F8);Time.unscaledTime=20;string text=Paint();
        Check(Frames(.48f,1f)==2,"other players get green frames");
        Check(Frames(1f,.30f)==1,"teacher gets a red frame");
        Check(text=="","no names, coordinates, distance, or side panel are drawn");
        Check(alice.Reads==1 && bob.Reads==1 && teacher.Reads==1 && local.Reads==0,"other players read exactly once per frame");
        alice.pt=new Vector3(0,0,-10);Paint();
        Check(Frames(.48f,1f)==1 && Frames(1f,.30f)==1,"off-screen player is not boxed");
        units.SetPlayers(local,bob,teacher);Paint();
        Check(Frames(.48f,1f)==1 && Frames(1f,.30f)==1,"removed player disappears from highlight");
        alice.pt=new Vector3(3,0,4);units.SetPlayers(local,alice,bob,teacher);Paint();
        Check(Frames(.48f,1f)==2,"player reappears when back in the roster");
        units.localPlayer=null;Call("Update");Paint();
        Check(Frames(.48f,1f)==0 && Frames(1f,.30f)==0,"leaving the room stops overlay");
        units.localPlayer=local;Key(KeyCode.F8);Paint();
        Check(Frames(.48f,1f)==2,"rejoining room can enable overlay again");
        int before=bob.Reads;Key(KeyCode.F8);Paint();
        Check(Frames(.48f,1f)==0 && Frames(1f,.30f)==0 && bob.Reads==before,"F8 ends overlay and stops all position reads");
    }
}
