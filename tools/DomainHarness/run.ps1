param(
    [string]$StageDir = ""
)
# Builds the shared Domain/Application C# sources with the in-box .NET Framework C# compiler (no Unity or .NET SDK needed)
# and runs the rule checks + stage validation + solver replay. Exit code 0 = all checks passed.
$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc (requires .NET Framework 4.x)" }

$unityScripts = Join-Path $repo "unity\IceSlideChallenge\Assets\Scripts"
$outDir = Join-Path $PSScriptRoot "out"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "IceSlide.DomainHarness.exe"

$src = @()
$src += (Get-ChildItem (Join-Path $unityScripts "Domain") -Filter *.cs | ForEach-Object { $_.FullName })
$src += (Get-ChildItem (Join-Path $unityScripts "Application") -Filter *.cs | ForEach-Object { $_.FullName })
$src += (Join-Path $PSScriptRoot "Program.cs")

& $csc /nologo /optimize+ /langversion:5 /out:$exe /r:System.dll /r:System.Core.dll $src
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }

if ([string]::IsNullOrEmpty($StageDir)) { $StageDir = Join-Path $repo "unity\IceSlideChallenge\Assets\Data\Stages" }
& $exe $StageDir
exit $LASTEXITCODE
