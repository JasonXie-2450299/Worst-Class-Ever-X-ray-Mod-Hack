using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

public static class FriendPackage {
    public const string GameExe="Worst Class Ever.exe";
    const string Folder="friendroom.consentview";
    static readonly string[] Files={"mod.json","FriendRoomView.dll"};
    public static bool IsGame(string dir){
        return !String.IsNullOrWhiteSpace(dir) && File.Exists(Path.Combine(dir,GameExe)) &&
            File.Exists(Path.Combine(dir,@"Worst Class Ever_Data\Managed\WorstClassEver.ModAPI.dll"));
    }
    public static string Detect(){
        var roots=new List<string>();
        var saved=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
        if(!String.IsNullOrEmpty(saved))roots.Add(saved);
        roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"));
        var libs=new List<string>(roots);
        foreach(string root in roots){
            string vdf=Path.Combine(root,@"steamapps\libraryfolders.vdf");
            try{if(File.Exists(vdf))foreach(Match m in Regex.Matches(File.ReadAllText(vdf),"\u0022path\u0022\\s+\u0022([^\u0022]+)\u0022"))
                libs.Add(m.Groups[1].Value.Replace(@"\\",@"\"));}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        return libs.Distinct(StringComparer.OrdinalIgnoreCase).Select(p=>Path.GetFullPath(Path.Combine(p,@"steamapps\common\Worst Class Ever"))).FirstOrDefault(IsGame);
    }
    static string ModDir(string root){return Path.Combine(root,"Mods",Folder);}
    static byte[] Payload(string name){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using(var mem=new MemoryStream()){s.CopyTo(mem);return mem.ToArray();}}
    static void Plain(string path) {
        if((File.Exists(path)||Directory.Exists(path)) && (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
            throw new IOException("所选模组路径使用了重定向。请在游戏的实际 Mods 目录操作。");
    }
    static bool SameFile(string path,string name) {
        Plain(path);var expected=Payload(name);return File.Exists(path) && new FileInfo(path).Length==expected.Length &&
            File.ReadAllBytes(path).SequenceEqual(expected);
    }
    public static bool Installed(string root){
        if(!IsGame(root))return false;
        string dir=ModDir(root);Plain(Path.GetDirectoryName(dir));Plain(dir);
        return Files.All(n=>SameFile(Path.Combine(dir,n),n));
    }
    static void CheckRoot(string root){
        if(!IsGame(root))throw new IOException("请选择包含 Worst Class Ever.exe 的正版游戏安装目录。");
        Plain(Path.Combine(root,"Mods"));Plain(ModDir(root));
    }
    public static void Install(string root){
        CheckRoot(root);var dest=ModDir(root);
        if(Installed(root))return;
        if(Directory.Exists(dest)||File.Exists(dest))throw new IOException("同名目录已存在且内容不同。请先检查 Mods 下的 friendroom.consentview。");
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        string stage=Path.Combine(root,".friendroom-install-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try{
            foreach(var name in Files)File.WriteAllBytes(Path.Combine(stage,name),Payload(name));
            Directory.Move(stage,dest);
        }finally{
            if(Directory.Exists(stage)){foreach(var name in Files)File.Delete(Path.Combine(stage,name));Directory.Delete(stage,false);}
        }
    }
    public static void Uninstall(string root){
        CheckRoot(root);var dir=ModDir(root);
        if(!Directory.Exists(dir))return;
        if(!Installed(root))throw new IOException("模组文件已改变。为保留你的修改，请手动处理该目录。");
        if(Directory.GetFileSystemEntries(dir).Length!=Files.Length)throw new IOException("模组目录含其他文件，请先移出需要保留的文件。");
        string retired=Path.Combine(root,".friendroom-remove-"+Guid.NewGuid().ToString("N"));
        Directory.Move(dir,retired);
        foreach(var n in Files)File.Delete(Path.Combine(retired,n));
        Directory.Delete(retired,false);
    }
}

public class SetupForm:Form {
    string path;
    readonly Label folder=new Label(),state=new Label();
    readonly Button install=new Button(),remove=new Button(),play=new Button();
    static readonly Color Ink=Color.FromArgb(30,45,42),Green=Color.FromArgb(33,100,74);
    public SetupForm(){
        Font=new Font("Microsoft YaHei UI",9F);BackColor=Color.FromArgb(246,249,247);ForeColor=Ink;
        AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);Text="好友房观战 · Worst Class Ever";
        StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(690,376);
        MinimumSize=SizeFromClientSize(new Size(650,376));
        var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(20,14,20,12),RowCount=9,ColumnCount=1};
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{43,30,34,39,29,35,40,45,0})
            root.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        Controls.Add(root);
        root.Controls.Add(Caption("好友房观战",19,FontStyle.Bold),0,0);
        root.Controls.Add(Caption("玩家端  ·  Worst Class Ever  ·  房主与客户端通用",10,FontStyle.Regular),0,1);
        var picker=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=1,ColumnCount=2,Margin=Padding.Empty};
        picker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));picker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,122));
        folder.AutoEllipsis=true;folder.Dock=DockStyle.Fill;folder.TextAlign=ContentAlignment.MiddleLeft;picker.Controls.Add(folder,0,0);
        var choose=new Button();Build(choose,"选择游戏目录…",115,Choose);picker.Controls.Add(choose,1,0);root.Controls.Add(picker,0,2);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,Margin=Padding.Empty};
        Build(install,"安装观战模组",132,()=>{FriendPackage.Install(path);RefreshState("已安装。请在游戏的模组管理中启用「好友房观战」，按游戏提示重启。");});
        install.BackColor=Green;install.ForeColor=Color.White;
        Build(play,"用 Steam 启动游戏",142,()=>Process.Start(new ProcessStartInfo("steam://rungameid/5175310"){UseShellExecute=true}));
        Build(remove,"移除模组",96,()=>{FriendPackage.Uninstall(path);RefreshState("已移除。正在运行的游戏将在下次启动时生效。");});
        actions.Controls.AddRange(new Control[]{install,play,remove});root.Controls.Add(actions,0,3);
        state.Dock=DockStyle.Fill;state.AutoEllipsis=true;root.Controls.Add(state,0,4);
        root.Controls.Add(Caption("进房后怎么用",12,FontStyle.Bold),0,5);
        root.Controls.Add(Caption("每位想使用的玩家都在自己的电脑上安装。进入房间后按 F8，画面会实时标记房内其他玩家的位置、坐标和镜头距离。",9,FontStyle.Regular),0,6);
        root.Controls.Add(Caption("房主和客户端都可以使用；再次按 F8 结束并清除标记。标记只在本机屏幕绘制，不改变游戏状态或网络同步。",9,FontStyle.Regular),0,7);
        root.Controls.Add(Caption("观战只读取本机已同步的角色坐标；请仅在房间成员知情的场合使用。",9,FontStyle.Regular),0,8);
        path=FriendPackage.Detect();RefreshState(null);
    }
    static Label Caption(string s,float size,FontStyle style){return new Label{Text=s,Dock=DockStyle.Fill,Margin=Padding.Empty,TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Microsoft YaHei UI",size,style)};}
    void Build(Button b,string text,int width,Action action){b.Size=new Size(width,29);b.Text=text;b.Margin=new Padding(0,2,8,0);
        b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=Color.FromArgb(142,162,150);b.BackColor=Color.White;
        b.Click+=(s,e)=>{try{action();}catch(Exception ex){MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);RefreshState(null);}};}
    void Choose(){using(var f=new OpenFileDialog{Title="选择游戏程序",Filter="Worst Class Ever (Worst Class Ever.exe)|Worst Class Ever.exe"}){
        if(!String.IsNullOrEmpty(path))f.InitialDirectory=path;if(f.ShowDialog(this)!=DialogResult.OK)return;
        var selected=Path.GetDirectoryName(f.FileName);if(!FriendPackage.IsGame(selected))throw new IOException("此目录未找到游戏的模组接口。");path=selected;RefreshState(null);}}
    void RefreshState(string message){bool game=FriendPackage.IsGame(path),valid=false;
        try{valid=game && FriendPackage.Installed(path);}catch(IOException ex){message=ex.Message;}catch(UnauthorizedAccessException ex){message=ex.Message;}
        folder.Text=game?path:"请选择《Worst Class Ever》安装目录。";install.Enabled=game&&!valid;remove.Enabled=valid;play.Enabled=game;
        state.Text=message ?? (valid?"已安装。请在游戏的模组管理中启用「好友房观战」。":game?"已找到游戏。每位想使用的玩家各自安装。":"等待选择游戏目录。");}
}
static class Program{
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread]static void Main(){SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new SetupForm());}
}
