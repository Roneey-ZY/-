param([switch]$Test)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
[Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
function Get-Dependency($file,$url,$hash){
 if(!(Test-Path $file)){Invoke-WebRequest -UseBasicParsing $url -OutFile $file}
 if((Get-FileHash $file).Hash -ne $hash){throw "Hash mismatch $file"}
}
Get-Dependency wv.zip 'https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.2903.40/microsoft.web.webview2.1.0.2903.40.nupkg' EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74
Get-Dependency xlsx.js 'https://cdn.jsdelivr.net/npm/xlsx@0.18.5/dist/xlsx.full.min.js' C9506197CAF809A075B6DEE1DA0D36FB19DA7158FFE8A88E7B0C96C5D8623C99
if(!(Test-Path wv)){Expand-Archive wv.zip wv}
$out=if($Test){'test-run'}else{'bin'}
New-Item -ItemType Directory -Force $out | Out-Null
$lib="wv/lib/net462/Microsoft.Web.WebView2"
Copy-Item "$lib.Core.dll","$lib.WinForms.dll","wv/runtimes/win-x64/native/WebView2Loader.dll","wv/LICENSE.txt","wv/NOTICE.txt" $out
$html=[IO.File]::ReadAllText("$PSScriptRoot/index.html").Replace('/*XLSX*/',[IO.File]::ReadAllText("$PSScriptRoot/xlsx.js").Replace('</script','<\/script'))
$flags=@()
if($Test){$html=$html.Replace('/*TEST*/',[IO.File]::ReadAllText("$PSScriptRoot/test.js"));$flags+= '/define:TEST'}
[IO.File]::WriteAllText("$PSScriptRoot/page.htm",$html)
Add-Type -AssemblyName System.Drawing
$bmp=New-Object Drawing.Bitmap 128,128
$g=[Drawing.Graphics]::FromImage($bmp);$g.SmoothingMode='AntiAlias'
$blue=New-Object Drawing.Drawing2D.LinearGradientBrush ([Drawing.Point]::new(0,0)),([Drawing.Point]::new(80,128)),([Drawing.Color]::FromArgb(43,155,255)),([Drawing.Color]::FromArgb(24,76,239))
foreach($x in 0,64){foreach($y in 0,64){$g.FillEllipse($blue,$x,$y,64,64)}}
$g.FillRectangle($blue,0,32,128,64);$g.FillRectangle($blue,32,0,64,128)
foreach($poly in @('15,94 57,30 79,30 37,94','50,94 84,45 113,94 90,94 82,81 73,94')){
 [Drawing.Point[]]$pts=$poly.Split(' ') | ForEach-Object {$xy=$_.Split(',');[Drawing.Point]::new([int]$xy[0],[int]$xy[1])}
 $g.FillPolygon([Drawing.Brushes]::White,$pts)
}
$icon=[Drawing.Icon]::FromHandle($bmp.GetHicon());$stream=[IO.File]::Create("$PSScriptRoot/app.ico");$icon.Save($stream);$stream.Close()
$csc="$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319/csc.exe"
& $csc /nologo /target:winexe /platform:x64 /optimize+ /win32icon:app.ico /resource:page.htm,page "/out:$out/JingYinLi.exe" "/r:$lib.Core.dll" "/r:$lib.WinForms.dll" @flags App.cs
if($LASTEXITCODE){throw 'Build failed'}
if(!$Test){
 $files=@("JingYinLi.exe","Microsoft.Web.WebView2.WinForms.dll","Microsoft.Web.WebView2.Core.dll","WebView2Loader.dll","LICENSE.txt","NOTICE.txt") | ForEach-Object {"/resource:bin/$_,$_" }
 & $csc /nologo /target:winexe /platform:x64 /win32icon:app.ico /out:Setup.exe @files Setup.cs
 if($LASTEXITCODE){throw 'Setup build failed'}
}


