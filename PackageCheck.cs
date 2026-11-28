using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;
using System.Web.Script.Serialization;
class PackageCheck {
    const BindingFlags Any=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
    static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS "+text);}
    [STAThread]static void Main(){
        string game=FriendPackage.Detect();Check(FriendPackage.IsGame(game),"detect real Steam installation");
        string libs=Path.Combine(game,@"Worst Class Ever_Data\Managed");
        AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>{string f=Path.Combine(libs,new AssemblyName(e.Name).Name+".dll");return File.Exists(f)?Assembly.LoadFrom(f):null;};
        string stage=Path.GetFullPath(Path.Combine("fixtures",Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(Path.Combine(stage,@"Worst Class Ever_Data\Managed"));
        File.WriteAllBytes(Path.Combine(stage,FriendPackage.GameExe),new byte[0]);
        File.WriteAllBytes(Path.Combine(stage,@"Worst Class Ever_Data\Managed\WorstClassEver.ModAPI.dll"),new byte[0]);
        Directory.CreateDirectory(Path.Combine(stage,@"Mods\existing-other-mod"));
        File.WriteAllText(Path.Combine(stage,@"Mods\existing-other-mod\readme.txt"),"preserve");
        FriendPackage.Install(stage);FriendPackage.Install(stage);
        Check(FriendPackage.Installed(stage),"installer writes exact payload and repeat installation is safe");
        var dir=Path.Combine(stage,@"Mods\friendroom.consentview");
        var manifest=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(Path.Combine(dir,"mod.json")));
        var gameAsm=Assembly.LoadFrom(Path.Combine(libs,"Assembly-CSharp.dll"));var modapi=Assembly.LoadFrom(Path.Combine(libs,"WorstClassEver.ModAPI.dll"));
        var mt=gameAsm.GetType("WorstClassEver.Modding.ModManifest",true);var obj=Activator.CreateInstance(mt);
        foreach(var pair in manifest)mt.GetField(pair.Key).SetValue(obj,pair.Value);
        var it=gameAsm.GetType("WorstClassEver.Modding.ModInfo",true);var info=Activator.CreateInstance(it);
        it.GetField("DirectoryPath").SetValue(info,dir);it.GetField("Manifest").SetValue(info,obj);
        var cat=gameAsm.GetType("WorstClassEver.Modding.ModCatalog",true);
        Check((bool)cat.GetMethod("IsValidId",Any).Invoke(null,new object[]{manifest["id"]}),"actual game loader accepts mod id");
        var paths=((IEnumerable)cat.GetMethod("GetAssemblyPaths",Any).Invoke(null,new[]{info})).Cast<string>().ToArray();
        Check(paths.Length==1 && Path.GetFileName(paths[0])=="FriendRoomView.dll","actual game resolves entry DLL from installed package");
        var lib=Assembly.Load(File.ReadAllBytes(paths[0]));var entry=lib.GetType((string)manifest["entryType"],true);
        Check(modapi.GetType("WorstClassEver.ModAPI.IMod",true).IsAssignableFrom(entry) && Activator.CreateInstance(entry)!=null,"shipped DLL implements installed game's IMod");
        var runtime=gameAsm.GetType("WorstClassEver.Modding.ModRuntime",true);
        var helper=runtime.GetNestedTypes(Any).Single(t=>t.GetMethods(Any).Any(m=>m.Name.StartsWith("<GetActiveNetworkMods>b__")));
        var filter=helper.GetMethods(Any).Single(m=>m.Name.StartsWith("<GetActiveNetworkMods>b__"));
        var holder=filter.IsStatic?null:Activator.CreateInstance(helper,true);
        Check(!(bool)filter.Invoke(holder,new[]{info}),"real game excludes host mod from required peer network mods");
        FriendPackage.Uninstall(stage);
        Check(!Directory.Exists(dir) && File.Exists(Path.Combine(stage,@"Mods\existing-other-mod\readme.txt")),"uninstaller preserves unrelated mod");
        Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"custom"),"keep");bool refused=false;
        try{FriendPackage.Install(stage);}catch(IOException){refused=true;}
        Check(refused && File.ReadAllText(Path.Combine(dir,"custom"))=="keep","existing same-name package protected");
        Application.EnableVisualStyles();
        using(var form=new SetupForm()){
            form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-20000,-20000);form.ShowInTaskbar=false;form.Opacity=0;form.Show();Application.DoEvents();
            using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,form.Size));image.Save("installer-preview.png");}
            form.Close();
        }
        Console.WriteLine("PASS Windows installer opens and renders");
    }
}
