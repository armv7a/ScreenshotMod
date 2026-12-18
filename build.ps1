param([string] $GameDir)

$ErrorActionPreference = 'Stop'
if (!$GameDir) {
    dotnet build (Join-Path $PSScriptRoot 'ResultScreenshot.csproj') -c Release
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
    return
}

$managed = Join-Path $GameDir 'Sinmai_Data\Managed'
$loader = Join-Path $GameDir 'MelonLoader\net35'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$out = Join-Path $PSScriptRoot 'bin\ResultScreenshot.dll'
New-Item -ItemType Directory -Force -Path (Split-Path $out) | Out-Null

$refs = @("$loader\MelonLoader.dll", "$loader\0Harmony.dll")
foreach ($name in 'mscorlib', 'System', 'System.Core', 'System.Drawing', 'Assembly-CSharp',
         'UnityEngine', 'UnityEngine.CoreModule', 'UnityEngine.UI', 'UnityEngine.UIModule',
         'Unity.TextMeshPro', 'UnityEngine.TextRenderingModule') {
    $refs += "$managed\$name.dll"
}
$references = $refs | ForEach-Object { '/reference:' + (Resolve-Path -LiteralPath $_).Path }
$sources = (Get-ChildItem "$PSScriptRoot\src\*.cs").FullName
& $csc /noconfig /nostdlib+ /nologo /target:library /optimize+ /codepage:65001 `
    "/out:$out" $references $sources
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
Write-Host "Built $out"
