param([string]$OutputDirectory = (Join-Path $PSScriptRoot '../MNX_Builds/ext.format.disk.floppy/win-x64'))
$ErrorActionPreference = 'Stop'
$publishDirectory = Join-Path $PSScriptRoot 'bin/publish/win-x64'
dotnet publish (Join-Path $PSScriptRoot 'ext.format.disk.floppy.csproj') -c Release -r win-x64 -o $publishDirectory -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw 'NativeAOT publish failed.' }
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
Copy-Item (Join-Path $publishDirectory 'ext.format.disk.floppy.mnxp') $OutputDirectory -Force
