# 竞引力 4.0

个人竞赛管理工具，适用于 Windows 10/11 x64。使用 C#、WinForms、WebView2 和 Windows 自带的 SQLite。无账号、云同步或遥测代码。使用网页链接会打开系统默认浏览器。

## 安装与迁移

1. 在 V3.1 网页的「备份与恢复」中下载完整 JSON。请保留旧网页和该文件。
2. 关闭旧桌面版，运行 Setup.exe 安装到当前用户目录。也可解压整个 bin 文件夹，直接打开 JingYinLi.exe。两种方式使用同一份本机数据，不要同时启动。
3. 首次启动选择「导入 V3.1 完整备份」，核对总数和分数再确认。以后从「备份与恢复」导入 JSON。恢复会替换整个数据集，Excel 导入则追加行。
4. 升级前在备份中心再导出一份 JSON 到其他磁盘，关闭应用后安装新版本。不要用初始备份覆盖新记录。

## 数据保护

- 数据库位于 %LOCALAPPDATA%\JingYinLi\competitions.sqlite3，程序目录为 %LOCALAPPDATA%\Programs\JingYinLi\4.0.0。删除程序目录和桌面快捷方式即可卸载，数据继续保留。
- 每次保存会将完整状态及最近 10 次回退状态放入 SQLite 事务，并在 Backups 中写入当前记录、设置和视图的 JSON。自动文件保留最近 60 份，恢复前快照和升级前数据库副本另存。没有修改时不会周期性生成空备份。
- JSON 含校验值，未加密。请只导入可信文件，勿上传私人数据。磁盘损坏会同时影响同盘副本，定期离线备份到其他磁盘。
- 若数据库损坏，先退出并复制整个数据目录到安全位置，重命名原目录保留副本，重启后从副本的 Backups 中选择可用 JSON 恢复。恢复后重新核对数据。
- 后续发行须递增 AssemblyVersion 和安装目录版本号，保留数据路径、JSON 读取兼容性及升级前快照。现版本拒绝打开更新的数据库或未知架构，不自动迁移未知格式。

## 从源码构建

Windows x64 需安装 .NET Framework 4.8、Microsoft Edge WebView2 Evergreen Runtime。使用 Windows PowerShell 5.1，在本目录执行：

    powershell.exe -NoProfile -File .\build.ps1

首次构建下载固定版本的 Microsoft.Web.WebView2 及 SheetJS 并验证 SHA-256。输出 Setup.exe 和 bin 文件夹。安装包未做代码签名。界面内嵌 Lucide 图标，相关许可声明保留在 index.html 中。微软许可随程序分发。

隔离测试使用合成记录，不连接正式数据库。执行以下命令，连续运行两次可检查重启读取。请核对 report.log 中的 PASS new、PASS reopen 或 error.log。

    powershell.exe -NoProfile -File .\build.ps1 -Test
    Set-Location test-run
    Start-Process .\JingYinLi.exe -Wait
    Get-Content report.log

源码仅包含程序和测试用的虚构记录。
