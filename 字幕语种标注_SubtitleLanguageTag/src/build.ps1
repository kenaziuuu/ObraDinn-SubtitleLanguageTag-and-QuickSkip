$ErrorActionPreference = "Stop"
$csc = "C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe"
$gameDir = "D:\Steam\steamapps\common\ObraDinn"
$managed = Join-Path $gameDir "ObraDinn_Data\Managed"
$bepCore = Join-Path $gameDir "BepInEx\core"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$src = Join-Path $scriptDir "ObraDinnSubtitleLanguageTag.cs"
$outDll = Join-Path (Split-Path -Parent $scriptDir) "ObraDinnSubtitleLanguageTag.dll"

& $csc `
  /nologo `
  /noconfig `
  /nostdlib `
  /codepage:65001 `
  /target:library `
  /platform:x86 `
  /optimize+ `
  "/out:$outDll" `
  "/r:$managed\mscorlib.dll" `
  "/r:$managed\System.dll" `
  "/r:$managed\UnityEngine.dll" `
  "/r:$managed\UnityEngine.CoreModule.dll" `
  "/r:$managed\Assembly-CSharp.dll" `
  "/r:$bepCore\BepInEx.dll" `
  "/r:$bepCore\0Harmony.dll" `
  $src

if ($LASTEXITCODE -ne 0) { throw "Compilation failed!" }
Write-Host "Build succeeded: $outDll"
