[CmdletBinding()]
param(
    [string]$Player = (Join-Path $PSScriptRoot '..\Atelier\ParallelStreet-26\ParallelStreet.exe'),
    [ValidateSet('Crossings','Spore','Pomegranate','Soldier','Inventory','Mask','Stance','GunKeys','Punch','Story','Merchants')]
    [string[]]$Suite,
    [ValidateRange(30,1800)][int]$TimeoutSeconds = 180
)

$ErrorActionPreference = 'Stop'
$exe = (Get-Item -LiteralPath $Player).FullName
$out = Join-Path (Split-Path $PSScriptRoot -Parent) ('Review\Tests-' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
$checks = [ordered]@{
    Crossings   = 'CROSSINGS CHECK True'
    Spore       = 'SPORE CHECK True'
    Pomegranate = 'POMEGRANATE CHECK True'
    Soldier     = 'SOLDIER CHECK errors=0'
    Inventory   = 'INVENTORY CHECK errors=0'
    Mask        = 'MASK CHECK errors=0'
    Stance      = 'STANCE CHECK errors=0'
    GunKeys     = 'HANDLING CHECK errors=0'
    Punch       = 'PUNCH CHECK errors=0'
    Story       = 'STORY CHECK errors=0'
    Merchants   = 'TRADERS CHECK errors=0'
}
if (!$Suite) { $Suite = @($checks.Keys) }
Write-Output "Logs and screenshots: $out"
$failed = @()
foreach ($name in $checks.Keys) {
    if ($Suite -notcontains $name) { continue }
    $dest = Join-Path $out $name
    New-Item -ItemType Directory -Path $dest | Out-Null
    $log = Join-Path $dest 'Player.log'
    $arguments = '-batchmode -force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720' +
        ' -logFile "' + $log + '" -streetProof "' + $dest + '" -street' + $name
    $app = Start-Process -FilePath $exe -ArgumentList $arguments -WindowStyle Hidden -PassThru
    try {
        if (!$app.WaitForExit($TimeoutSeconds * 1000)) {
            $app.Kill()
            $app.WaitForExit()
            throw "$name timed out. See $log"
        }
        $lines = Get-Content -LiteralPath $log
        $expected = '^' + [regex]::Escape($checks[$name]) + '(\s|$)'
        if ($app.ExitCode -ne 0 -or !($lines -match $expected) -or
            ($lines -match 'Exception:|Shader error|\bFAIL\b| CHECK False\b')) {
            $failed += $name
            Write-Warning "$name failed. See $log"
        } else {
            Write-Output "PASS $name"
        }
    } finally {
        $app.Dispose()
    }
}
if ($failed.Count) { throw "Failed tests: $($failed -join ', ')" }
