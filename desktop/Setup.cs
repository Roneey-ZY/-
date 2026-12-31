using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
class Installer{
 [STAThread] static void Main(){
 try{
 string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","JingYinLi","4.5.0");
 if(MessageBox.Show("安装竞引力 4.5 并创建桌面快捷方式？\n"+dir+"\n已有数据保留在独立目录。升级前请关闭旧版。","竞引力",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
 foreach(var p in Process.GetProcessesByName("JingYinLi"))if(p.SessionId==Process.GetCurrentProcess().SessionId){MessageBox.Show("请先退出当前运行的竞引力，再执行安装。");return;}
 Directory.CreateDirectory(dir);
 var asm=Assembly.GetExecutingAssembly();
 foreach(string file in asm.GetManifestResourceNames()){
    string dest=Path.Combine(dir,file);
    using(var src=asm.GetManifestResourceStream(file))
    using(var output=File.Create(dest+".new"))src.CopyTo(output);
    if(File.Exists(dest))File.Replace(dest+".new",dest,null);else File.Move(dest+".new",dest);
 }
 string exe=Path.Combine(dir,"JingYinLi.exe");
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic link=shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"竞引力 4.5.lnk"));
 link.TargetPath=exe;link.WorkingDirectory=dir;link.Save();
 Process.Start(exe);
 }catch(Exception e){MessageBox.Show(e.Message+"\n请先关闭竞引力再重试。");}
 }}
