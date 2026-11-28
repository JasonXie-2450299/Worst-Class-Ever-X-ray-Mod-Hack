using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using WorstClassEver.ModAPI;

namespace FriendRoomView {
    public sealed class Entry : IMod {
        static View instance;
        public void OnLoad(ModContext context) {
            if(instance!=null)return;
            var root=new GameObject("FriendRoomView");
            UnityEngine.Object.DontDestroyOnLoad(root);
            instance=root.AddComponent<View>();
            if(context.Log!=null)context.Log("房内观战已加载。F8 开始或结束，实时标记房内其他玩家。");
        }
    }
    public sealed class View : MonoBehaviour {
        // Client builds never populate RoomManager.CurrentRoom; UnitManager.playerList is the shared roster on host and client.
        static readonly FieldInfo PlayerListField=typeof(UnitManager).GetField("playerList",
            BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);
        readonly List<Mark> marks=new List<Mark>(16);
        bool active;
        string notice="";
        float until;
        GUIStyle label;
        sealed class Mark {
            public Vector3 Pixel;
            public bool Visible;
            public bool Teacher;
        }
        static bool Context(out UnitManager units) {
            units=null;
            if(!UnitManager.IsSingletonActive())return false;
            var manager=UnitManager.Instance;
            if(manager==null || manager.localPlayer==null)return false;
            units=manager;
            return true;
        }
        static List<Unit> Players(UnitManager units) {
            if(PlayerListField==null)return null;
            try{return PlayerListField.GetValue(units) as List<Unit>;}catch(Exception){return null;}
        }
        void StartSession() {
            UnitManager units;
            if(!Context(out units)){Tell("请先进入好友房间并进入教室。");return;}
            active=true;
            Tell("观战已开启。正在实时标记房内其他玩家。");
        }
        void Stop() {
            active=false;marks.Clear();
        }
        void OnDisable(){Stop();}
        void Tell(string value){notice=value;until=Time.unscaledTime+6;}
        void Update() {
            try{
                if(Input.GetKeyDown(KeyCode.F8)){
                    if(active){Stop();Tell("观战已结束，画面标记已清除。");}
                    else StartSession();
                }
                if(!active)return;
                UnitManager units;
                if(!Context(out units)){Stop();Tell("已离开房间，标记已清除。");return;}
            }catch(Exception){Stop();Tell("当前房间或输入接口尚未就绪。");}
        }
        void LateUpdate(){
            marks.Clear();if(!active)return;
            try{
                UnitManager units;
                if(!Context(out units)){Stop();return;}
                var cam=Camera.main;
                if(cam==null)return;
                var players=Players(units);
                if(players==null)return;
                foreach(var player in players) {
                    if(player==null || !player.isPlayer || !player.isActived || player.isLocalPlayer)continue;
                    Vector3 pos=player.Position;
                    Vector3 screen=cam.WorldToScreenPoint(pos);
                    marks.Add(new Mark{Pixel=screen,Teacher=player.IsTeacher,
                        Visible=screen.z>=cam.nearClipPlane && cam.pixelRect.Contains(new Vector2(screen.x,screen.y))});
                }
            }catch(Exception){Stop();Tell("观战数据已中断，标记已清除。");}
        }
        static void Fill(Rect r,Color c){var prev=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;}
        static void Box(float x,float y,float half,float thickness,Color c){
            Fill(new Rect(x-half,y-half,half*2,thickness),c);
            Fill(new Rect(x-half,y+half-thickness,half*2,thickness),c);
            Fill(new Rect(x-half,y-half,thickness,half*2),c);
            Fill(new Rect(x+half-thickness,y-half,thickness,half*2),c);
        }
        static readonly Color Panel=new Color(.055f,.10f,.105f,.92f), Mint=new Color(.48f,1f,.70f,1f), Alert=new Color(1f,.30f,.30f,1f);
        void Styles(){
            if(label!=null)return;
            label=new GUIStyle(GUI.skin.label){fontSize=14,richText=false,clipping=TextClipping.Clip,alignment=TextAnchor.MiddleLeft};
            var face=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei UI","Microsoft YaHei","SimHei","Arial"},16);
            if(face!=null)label.font=face;
            label.normal.textColor=Color.white;
        }
        void OnGUI(){
            if(Event.current.type!=EventType.Repaint || (!active && Time.unscaledTime>=until))return;
            Styles();var matrix=GUI.matrix;int depth=GUI.depth;
            float scale=Mathf.Clamp(Mathf.Min(Screen.width/1000f,Screen.height/640f),.65f,2f);
            float w=Screen.width/scale,h=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));GUI.depth=-900;
            try{
                if(active){
                    for(int i=marks.Count-1;i>=0;i--){
                        var m=marks[i];if(!m.Visible)continue;
                        float x=m.Pixel.x/scale,y=h-m.Pixel.y/scale;
                        Box(x,y,14f,3f,Color.black);
                        Box(x,y,13f,2f,m.Teacher?Alert:Mint);
                    }
                }
                if(Time.unscaledTime<until){
                    float ww=Mathf.Min(w-20,label.CalcSize(new GUIContent(notice)).x+24);
                    Fill(new Rect((w-ww)/2,h-52,ww,31),Panel);
                    GUI.Label(new Rect((w-ww)/2+10,h-52,ww-18,31),notice,label);
                }
            }finally{GUI.matrix=matrix;GUI.depth=depth;}
        }
    }
}
