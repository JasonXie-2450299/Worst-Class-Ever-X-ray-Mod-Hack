// Isolated API doubles for the mod acceptance tests. Never packaged in the installer.
using System;
using System.Collections.Generic;
namespace UnityEngine {
    public class Object {public static void DontDestroyOnLoad(object x){}}
    public class MonoBehaviour:Object {}
    public class GameObject:Object {public GameObject(string n){}public T AddComponent<T>() where T:new(){return new T();}}
    public struct Vector2 {public float x,y;public Vector2(float x,float y){this.x=x;this.y=y;}}
    public struct Vector3 {public float x,y,z;public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}public static float Distance(Vector3 a,Vector3 b){return(float)Math.Sqrt((a.x-b.x)*(a.x-b.x)+(a.y-b.y)*(a.y-b.y)+(a.z-b.z)*(a.z-b.z));}}
    public class Transform {public Vector3 position;}
    public class Camera {public static Camera main=new Camera();public Transform transform=new Transform();public float nearClipPlane=.1f;public Rect pixelRect=new Rect(0,0,1000,640);public Vector3 WorldToScreenPoint(Vector3 p){return new Vector3(500+10*p.x,320+10*p.y,p.z);}}
    public struct Rect {public float x,y,w,h;public Rect(float x,float y,float w,float h){this.x=x;this.y=y;this.w=w;this.h=h;}public bool Contains(Vector2 p){return x<=p.x && p.x<x+w && y<=p.y && p.y<y+h;}}
    public enum KeyCode { F8,F9 }
    public static class Input {public static KeyCode? key;public static bool GetKeyDown(KeyCode code){if(key!=code)return false;key=null;return true;}}
    public static class Time {public static float unscaledTime=10;}
    public struct Color {public float r,g,b,a;public Color(float r,float g,float b,float a){this.r=r;this.g=g;this.b=b;this.a=a;}public static Color black=new Color(0,0,0,1),white=new Color(1,1,1,1);}
    public class Texture2D {public static Texture2D whiteTexture=new Texture2D();}
    public class Font {public static Font CreateDynamicFontFromOSFont(string[] s,int size){return new Font();}}
    public class GUIStyleState {public Color textColor;}
    public class GUIStyle {public int fontSize;public bool richText;public Font font;public TextClipping clipping;public TextAnchor alignment;public FontStyle fontStyle;public GUIStyleState normal=new GUIStyleState();public GUIStyle(GUIStyle other){} public Vector2 CalcSize(GUIContent x){return new Vector2(180,20);}}
    public enum TextClipping {Clip} public enum TextAnchor {MiddleLeft} public enum FontStyle {Bold}
    public class GUIContent {public GUIContent(string s){}}
    public struct Matrix4x4 {public static Matrix4x4 Scale(Vector3 a){return new Matrix4x4();}}
    public static class GUIUtility {public static string systemCopyBuffer;}
    public class Skin {public GUIStyle label=new GUIStyle(null);}
    public class DrawnRect {public Rect Rect;public Color Color;}
    public static class GUI {public static Skin skin=new Skin();public static Matrix4x4 matrix;public static int depth;public static Color color;public static List<string> drawn=new List<string>();public static List<DrawnRect> rects=new List<DrawnRect>();public static void Label(Rect r,string t,GUIStyle s){drawn.Add(t);}public static void DrawTexture(Rect r,Texture2D t){rects.Add(new DrawnRect{Rect=r,Color=color});}}
    public static class Screen {public static int width=1000,height=640;}
    public static class Mathf{public static float Min(float a,float b){return Math.Min(a,b);} public static float Clamp(float a,float b,float c){return Math.Max(b,Math.Min(c,a));}}
    public enum EventType{Repaint}public class Event{public static Event current=new Event();public EventType type=EventType.Repaint;}
}
namespace WorstClassEver.ModAPI {public interface IMod{void OnLoad(ModContext c);}public class ModContext{public Action<string> Log;}}
public class Unit {
    public ulong UID;
    public bool isPlayer=true;
    public bool isLocalPlayer;
    public bool isActived=true;
    public bool IsStudent=true;
    public bool IsTeacher;
    public UnityEngine.Vector3 pt;
    public int Reads;
    public string Name="";
    public UnityEngine.Vector3 Position{get{Reads++;return pt;}}
    public string GetPlayerUnitName(){return Name;}
}
public class UnitManager {
    public static UnitManager Instance=new UnitManager();
    public static bool IsSingletonActive(){return Instance!=null;}
    public Unit localPlayer;
    readonly System.Collections.Generic.List<Unit> playerList=new System.Collections.Generic.List<Unit>();
    public void SetPlayers(params Unit[] units){playerList.Clear();if(units!=null)playerList.AddRange(units);}
}
