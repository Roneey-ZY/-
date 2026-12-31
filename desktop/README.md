# 竞引力 4.5 · Windows 桌面版

个人竞赛管理，适用于 Windows 10/11 x64。使用 C#、WinForms、WebView2 和 Windows 自带 SQLite。无需账号或联网，点击赛事网址会打开系统默认浏览器。

## 4.5 更新

- 在「证书管理」、荣誉墙或任意竞赛详情中添加多份 PDF、JPEG 或 PNG，单份最多 15 MB。保存记录后生效。可查看、另存和解除关联。程序按内容去重，同时在本机保留两份，解除关联不会删除历史文件。
- 「提醒中心」支持当天及提前 1、3、7、14、30 天。默认每天 09:00 汇总当天和提前 1、3、7 天的日程。只包含待参加、报名中、已参加和等待结果中有具体日期的节点，含备注推定年份。可选择时间、停用或测试 Windows 通知。相同日程每天只通知一次。
- 提醒需要程序运行。可在提醒中心最小化到系统托盘，双击图标恢复。关闭窗口会完全退出。未注册开机启动或后台服务。Windows 专注模式或通知权限可能阻止横幅。
- 首次打开已有数据或首次保存时创建当日快照，跨日继续运行也会生成。仅保留最近 30 个运行日和 60 次保存的自动快照。恢复前和升级前的文件另外保存。

## 安装与迁移

1. 关闭旧版前先下载完整 JSON 备份。从旧桌面版升级直接安装，无需重复导入。程序按当前 Windows 用户自动找到原数据库。
2. 运行 Setup.exe 安装到当前用户目录，或完整解压 bin 目录打开 JingYinLi.exe。两种方式共用同一数据库，不要同时启动。运行环境需 .NET Framework 4.8 和 Microsoft Edge WebView2 Evergreen。
3. 从 V3.1 网页迁移，先在原网页下载完整 JSON。在桌面版首次启动或「备份与恢复」中导入。支持 V3.1、V4.0 和 V4.5 备份。恢复会替换数据集，Excel 导入为追加，不包含附件。
4. 数据库位于 %LOCALAPPDATA%\JingYinLi\competitions.sqlite3。安装目录为 %LOCALAPPDATA%\Programs\JingYinLi\4.5.0，卸载可关闭应用后删除该程序目录和快捷方式，保留数据目录。

## 备份和恢复

- 手动下载的完整 JSON 包含证书原件、日程、设置及视图，含校验值但未加密。仅导入可信文件，勿将备份上传到公共仓库。
- 数据目录下 Certificates 和 Backups\Certificates 存放证书及其副本。自动 JSON 引用本机证书。跨电脑请使用下载的完整 JSON，或复制整个数据目录。建议定期另存至其他磁盘。
- SQLite 事务保留最近 10 次更改前的状态。旧版升级前会在 Backups 保留独立的 SQLite 副本。4.5 使用数据库架构 2，4.0 不能打开新版数据库。降级需恢复升级前的副本。
- 若数据库损坏，退出程序，复制整个数据目录到安全位置后再进行恢复。重命名原目录保留副本，重启并导入完整 JSON。若使用自动快照，先一并还原 Backups\Certificates。

## 源码构建与测试

使用 Windows PowerShell 5.1，在 desktop 目录执行：

    powershell.exe -NoProfile -File .\build.ps1

首次构建下载固定版本的 Microsoft.Web.WebView2 和 SheetJS 并验证 SHA-256。输出 Setup.exe 和 bin 文件夹。安装包未签名。Lucide 和 SheetJS 许可保留在 index.html，微软许可随程序分发。

以下测试使用独立数据库和合成记录，不触及正式存档。连续运行两次，核对 report.log 显示 PASS new 和 PASS reopen。

    powershell.exe -NoProfile -File .\build.ps1 -Test
    Set-Location test-run
    Start-Process .\JingYinLi.exe -Wait
    Get-Content report.log

发布新版本需递增 AssemblyVersion 及安装目录版本号，保留数据路径、旧 JSON 兼容性与升级快照。
