#requires -Version 5.1
$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$src = Join-Path $root 'src'
$assets = Join-Path $root 'assets'
$out = Join-Path $root 'PulseMonitor-1.01.exe'
$ico = Join-Path $assets 'PulseMonitor.ico'
$manifest = Join-Path $src 'app.manifest'

if (-not (Test-Path -LiteralPath $ico)) {
    & (Join-Path $root 'tools\make-icon.ps1') | Out-Null
}

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpf = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\WPF'
if (-not (Test-Path -LiteralPath $csc)) { throw "找不到 .NET Framework 4.x 编译器：$csc" }

$sources = @(Get-ChildItem -LiteralPath $src -Filter '*.cs' | Sort-Object Name | ForEach-Object { $_.FullName })

$cscArgs = @(
    '/nologo',
    '/target:winexe',
    '/platform:x64',
    '/optimize+',
    '/debug-',
    '/warn:4',
    '/codepage:65001',
    "/lib:$wpf",
    "/win32icon:$ico",
    "/win32manifest:$manifest",
    "/out:$out",
    '/r:System.dll',
    '/r:System.Core.dll',
    '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll',
    '/r:System.Xaml.dll',
    '/r:WindowsBase.dll',
    '/r:PresentationCore.dll',
    '/r:PresentationFramework.dll'
) + $sources

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "编译失败（csc 退出码 $LASTEXITCODE）" }

$file = Get-Item -LiteralPath $out
Write-Output ("已生成 {0}  ({1:N0} 字节, {2:0.0} KB)" -f $file.FullName, $file.Length, ($file.Length / 1KB))