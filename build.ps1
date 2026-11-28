$ErrorActionPreference='Stop'
$gameLibs='C:\Program Files (x86)\Steam\steamapps\common\Worst Class Ever\Worst Class Ever_Data\Managed'
$compiler='C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
Push-Location -LiteralPath $PSScriptRoot
try {
    $outDir=Join-Path $PSScriptRoot 'outputs'
    New-Item -ItemType Directory -Force -Path $outDir | Out-Null
    $names=@('mscorlib','System','System.Core','netstandard','UnityEngine.CoreModule','UnityEngine.IMGUIModule','UnityEngine.TextRenderingModule','UnityEngine.InputLegacyModule','UnityEngine.UIModule','UnityEngine','WorstClassEver.ModAPI','Assembly-CSharp','Mirror','com.rlabrecque.steamworks.net')
    $references=$names|ForEach-Object {'/reference:'+(Join-Path $gameLibs ($_+'.dll'))}
    & $compiler /nologo /noconfig /nostdlib+ /target:library /optimize+ /codepage:65001 /utf8output /out:FriendRoomView.dll $references FriendView.cs
    if($LASTEXITCODE -ne 0){throw 'Mod build failed'}
    & $compiler /nologo /target:winexe /optimize+ /codepage:65001 /utf8output ('/out:'+(Join-Path $outDir 'FriendRoomSpectator.exe')) /resource:FriendRoomView.dll,FriendRoomView.dll /resource:mod.json,mod.json /r:System.Windows.Forms.dll /r:System.Drawing.dll HostInstaller.cs
    if($LASTEXITCODE -ne 0){throw 'Desktop build failed'}
}finally{Pop-Location}
