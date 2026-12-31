using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly:AssemblyVersion("4.5.0.0")]
[assembly:AssemblyProduct("竞引力")]
[ComVisible(true),ClassInterface(ClassInterfaceType.AutoDual)]
public sealed class Vault {
    const string Lib="winsqlite3.dll";
    [DllImport(Lib,CharSet=CharSet.Unicode,ExactSpelling=true)] static extern int sqlite3_open16(string path,out IntPtr db);
    [DllImport(Lib,CharSet=CharSet.Unicode,ExactSpelling=true)] static extern int sqlite3_prepare16_v2(IntPtr db,string sql,int bytes,out IntPtr stmt,IntPtr tail);
    [DllImport(Lib)] static extern int sqlite3_step(IntPtr stmt);
    [DllImport(Lib)] static extern int sqlite3_finalize(IntPtr stmt);
    [DllImport(Lib)] static extern int sqlite3_close(IntPtr db);
    [DllImport(Lib)] static extern IntPtr sqlite3_column_text16(IntPtr stmt,int column);
    [DllImport(Lib)] static extern IntPtr sqlite3_errmsg16(IntPtr db);
    IntPtr db;
    string dir,backup,path;
    readonly UTF8Encoding utf=new UTF8Encoding(false);
    string Query(string sql) {
        IntPtr st;
        if(sqlite3_prepare16_v2(db,sql,-1,out st,IntPtr.Zero)!=0)throw new IOException(Marshal.PtrToStringUni(sqlite3_errmsg16(db)));
        try {
            int rc=sqlite3_step(st);
            if(rc==100)return Marshal.PtrToStringUni(sqlite3_column_text16(st,0));
            if(rc!=101)throw new IOException(Marshal.PtrToStringUni(sqlite3_errmsg16(db)));
            return "";
        } finally {sqlite3_finalize(st);}
    }
    internal Vault(string home){
        dir=home;backup=Path.Combine(dir,"Backups");Directory.CreateDirectory(backup);
        path=Path.Combine(dir,"competitions.sqlite3");
        bool exists=File.Exists(path);
        if(exists && new FileInfo(path).Length==0)throw new IOException("数据库为空，已停止写入。请检查备份。");
        if(sqlite3_open16(path,out db)!=0)throw new IOException("无法打开数据库");
        if(Query("PRAGMA quick_check")!="ok")throw new IOException("数据库校验失败，请保留原文件并检查备份。");
        string ver=Query("PRAGMA user_version");
        if(ver!="2" && ver!="1" && !(ver=="0" && Query("select count(*) from sqlite_master")=="0"))throw new IOException("数据库版本不兼容，已阻止旧程序写入。");
        Query("PRAGMA synchronous=FULL");
        if(ver=="0"){
            Query("BEGIN IMMEDIATE");
            Query("CREATE TABLE state(id INTEGER PRIMARY KEY CHECK(id=1),content TEXT NOT NULL,version TEXT NOT NULL)");
            Query("PRAGMA user_version=2");Query("COMMIT");
        }
        string old=Query("SELECT version FROM state");
        if(old!=""){
            Version v=new Version(old);
            if(v>Assembly.GetExecutingAssembly().GetName().Version)throw new IOException("请使用较新版本打开数据。");
            if(old!=VersionName){
                File.Copy(path,Path.Combine(backup,"upgrade-"+old+"-"+Tag()+".sqlite3"));
                Query("UPDATE state SET version="+Quote(VersionName));
            }
        }
        Query("CREATE TABLE IF NOT EXISTS notices(id TEXT PRIMARY KEY)");
        if(ver=="1")Query("PRAGMA user_version=2");
    }
    internal Action<string> Alert;
    internal Action Minimize;
    public void Tray(){Minimize();}
    public void Notify(string message){Alert(message);}
    public bool Once(string today,string summary){
        string key=Hash(today+"|"+summary);
        if(Query("SELECT id FROM notices WHERE id="+Quote(key))!="")return false;
        Query("INSERT INTO notices VALUES("+Quote(key)+")");
        return true;
    }
    public string Daily(string value){
        try{
            string name="daily-"+DateTime.Now.ToString("yyyyMMdd")+"-";
            if(Directory.GetFiles(backup,name+"*.json").Length==0){
                Snapshot(value,name);
                var files=new DirectoryInfo(backup).GetFiles("daily-*.json");
                Array.Sort(files,(a,b)=>String.CompareOrdinal(b.Name,a.Name));
                for(int i=30;i<files.Length;i++)if(System.Text.RegularExpressions.Regex.IsMatch(files[i].Name,@"^daily-\d{8}-\d{8}-\d{6}-\d{7}\.json$"))files[i].Delete();
            }
            return "";
        }catch(Exception e){return e.Message;}
    }
    static string FileId(byte[] bytes){
        string ext;
        if(bytes.Length<8||bytes.Length>15728640)throw new IOException("证书大小须在 15 MB 以内");
        if(Encoding.ASCII.GetString(bytes,0,5)=="%PDF-")ext=".pdf";
        else if(BitConverter.ToString(bytes,0,8)=="89-50-4E-47-0D-0A-1A-0A")ext=".png";
        else if(bytes[0]==255&&bytes[1]==216&&bytes[2]==255)ext=".jpg";
        else throw new IOException("仅接受 PDF、PNG、JPEG 文件");
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant()+ext;
    }
    string AssetPath(string id,bool mirror){
        if(id==null||!System.Text.RegularExpressions.Regex.IsMatch(id,@"\A[a-f0-9]{64}\.(pdf|png|jpg)\z"))throw new IOException("证书标识不正确");
        var folder=Path.Combine(mirror?backup:dir,"Certificates");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder,id);
    }
    void WriteAsset(string id,byte[] bytes,bool mirror){
        string path=AssetPath(id,mirror);
        if(File.Exists(path)&&HashFile(path)==id)return;
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes,0,bytes.Length);f.Flush(true);}
        if(HashFile(tmp)!=id)throw new IOException("证书写入校验失败");
        if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
    }
    string HashFile(string path){try{return FileId(File.ReadAllBytes(path));}catch{return "";}}
    public string Put(string content,string expected){
        byte[] data=Convert.FromBase64String(content);
        string id=FileId(data);
        if(expected!=""&&id!=expected)throw new IOException("证书校验失败");
        WriteAsset(id,data,true);WriteAsset(id,data,false);
        return id;
    }
    public string ReadCertificate(string id){
        string path=AssetPath(id,false),copy=AssetPath(id,true);
        if(HashFile(path)!=id){
            if(HashFile(copy)!=id)throw new IOException("未找到有效证书，请导入含附件的完整备份");
            WriteAsset(id,File.ReadAllBytes(copy),false);
        }
        var bytes=File.ReadAllBytes(path);
        if(HashFile(copy)!=id)WriteAsset(id,bytes,true);
        return Convert.ToBase64String(bytes);
    }
    public void ViewCertificate(string id){
        ReadCertificate(id);
        Process.Start(new ProcessStartInfo(AssetPath(id,false)){UseShellExecute=true});
    }

    static string VersionName {get{return Assembly.GetExecutingAssembly().GetName().Version.ToString();}}
    static string Tag(){return DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff");}
    internal void Close(){sqlite3_close(db);}
    public string Load(){return Query("SELECT content FROM state");}
    public string Hash(string text){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(utf.GetBytes(text))).Replace("-","").ToLowerInvariant();}
    static string Quote(string s){return "'"+s.Replace("'","''")+"'";}
    void Snapshot(string text,string prefix){
        string file=Path.Combine(backup,prefix+Tag()+".json");
        byte[] bytes=utf.GetBytes(text);
        using(var stream=new FileStream(file+".tmp",FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            stream.Write(bytes,0,bytes.Length);stream.Flush(true);
        }
        if(File.ReadAllText(file+".tmp",utf)!=text)throw new IOException("磁盘备份校验失败");
        File.Move(file+".tmp",file);
    }
    public string Save(string previous,string content,string snapshot,string preRestore){
        try{
            Query("BEGIN IMMEDIATE");
            if(Load()!=previous)throw new IOException("数据库已变更，请重新打开应用");
            if(preRestore.Length>0)Snapshot(preRestore,"before-restore-");
            Query("INSERT OR REPLACE INTO state VALUES(1,"+Quote(content)+","+Quote(VersionName)+")");
            Snapshot(snapshot,"auto-");
            Query("COMMIT");
        }catch(Exception e){try{Query("ROLLBACK");}catch{}return e.Message;}
        try{
            var files=new DirectoryInfo(backup).GetFiles("auto-*.json");
            Array.Sort(files,(a,b)=>String.CompareOrdinal(b.Name,a.Name));
            for(int i=60;i<files.Length;i++)if(System.Text.RegularExpressions.Regex.IsMatch(files[i].Name,@"^auto-\d{8}-\d{6}-\d{7}\.json$"))files[i].Delete();
        }catch{}
        return "";
    }
    public void Folder(){Process.Start("explorer.exe","\""+backup+"\"");}
}
class App:Form {
    WebView2 web=new WebView2();
    Vault store;
    string home;
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    static string DataDir(){
#if TEST
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-data");
#else
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"JingYinLi");
#endif
    }
    [STAThread] static void Main(){
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        bool first;
        using(var mutex=new Mutex(true,"Local\\JingYinLi-"+DataDir().GetHashCode(),out first)){
            if(!first){MessageBox.Show("竞引力已运行，请双击系统托盘中的竞引力图标。");return;}
            try{Application.Run(new App());}catch(Exception e){Fail(e);}
        }
    }
    static void Fail(Exception e){
#if TEST
        File.WriteAllText("error.log",e.ToString());
#else
        MessageBox.Show(e.Message+"\n数据目录："+DataDir()+"\n请勿删除该目录。","竞引力 · 启动失败");
#endif
    }
    NotifyIcon tray=new NotifyIcon();
    System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
    void ShowMain(){
        Show();WindowState=FormWindowState.Maximized;Activate();
    }
    void PrepareTray(){
        tray.Icon=Icon;tray.Text="竞引力 4.5 · 双击打开";
        var menu=new ContextMenuStrip();
        menu.Items.Add("打开竞引力",null,(s,e)=>ShowMain());
        menu.Items.Add("退出",null,(s,e)=>Close());
        tray.ContextMenuStrip=menu;
        tray.DoubleClick+=(s,e)=>ShowMain();
        tray.BalloonTipClicked+=(s,e)=>ShowMain();
#if !TEST
        tray.Visible=true;
#endif
        store.Alert=message=>{
#if !TEST
            BeginInvoke((Action)(()=>tray.ShowBalloonTip(9000,"竞引力 · 日程提醒",message,ToolTipIcon.Info)));
#endif
        };
        store.Minimize=()=>BeginInvoke((Action)(()=>Hide()));
        timer.Interval=60000;
        timer.Tick+=async (s,e)=>{
            if(web.CoreWebView2==null)return;
            try{await web.CoreWebView2.ExecuteScriptAsync("window.checkToday && checkToday()");}
            catch(Exception ex){Debug.WriteLine(ex.Message);}
        };
        timer.Start();
        FormClosed+=(s,e)=>{timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();};
    }

    App(){
        home=DataDir();store=new Vault(home);
        Text="竞引力    ·    4.5";Width=1380;Height=920;MinimumSize=new System.Drawing.Size(980,680);
        Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
#if !TEST
        WindowState=FormWindowState.Maximized;
#endif
        web.Dock=DockStyle.Fill;Controls.Add(web);
        FormClosed+=(s,e)=>{web.Dispose();store.Close();};
        PrepareTray();Shown+=Start;
    }
    async void Start(object sender,EventArgs e){
        try{
            var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(home,"WebView"));
            await web.EnsureCoreWebView2Async(env);
            var core=web.CoreWebView2;
            core.Settings.AreDevToolsEnabled=false;core.Settings.IsStatusBarEnabled=false;
            core.AddHostObjectToScript("vault",store);
            core.NewWindowRequested+=(s,a)=>{a.Handled=true;Uri u;if(Uri.TryCreate(a.Uri,UriKind.Absolute,out u)&&(u.Scheme=="https"||u.Scheme=="http"))Process.Start(u.AbsoluteUri);};
            bool boot=true;
            core.NavigationStarting+=(s,a)=>{if(boot && (a.Uri.StartsWith("data:text/html")||a.Uri=="about:blank")){boot=false;return;}a.Cancel=true;};
            core.FrameNavigationStarting+=(s,a)=>a.Cancel=true;
            core.DownloadStarting+=(s,a)=>{using(var d=new SaveFileDialog()){d.FileName=Path.GetFileName(a.ResultFilePath);if(d.ShowDialog(this)==DialogResult.OK){a.ResultFilePath=d.FileName;a.Handled=true;}else a.Cancel=true;}};
#if TEST
            core.NavigationStarting+=(s,a)=>File.AppendAllText("nav.log",a.Uri.Substring(0,Math.Min(60,a.Uri.Length))+" cancel="+a.Cancel);
            core.NavigationCompleted+=async (s,a)=>{File.AppendAllText("nav.log"," done="+a.IsSuccess);File.AppendAllText("nav.log",await core.ExecuteScriptAsync("document.body.innerText.slice(0,100)"));};
            core.WebMessageReceived+=(s,a)=>{File.WriteAllText("report.log",a.TryGetWebMessageAsString());Close();};
#endif
            using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("page"))){
                web.NavigateToString(reader.ReadToEnd());
            }
        }catch(Exception ex){Fail(ex);Close();}
    }
}



