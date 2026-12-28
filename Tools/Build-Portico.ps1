[CmdletBinding()]
param(
    [string]$Editor = 'C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe',
    [switch]$Study, [switch]$AtelierStudy, [switch]$AtelierBake, [switch]$Package
)
$ErrorActionPreference='Stop'
$project=(Get-Item -LiteralPath (Split-Path -Path $PSScriptRoot -Parent)).FullName
$label=if($Study){'Study'}else{'Build'}
$name=$label+'-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -Type Directory -Path (Join-Path $project 'Review') -Force | Out-Null
$log=Join-Path $project ("Review\"+$name+'.log')
$env:PORTICO_STUDY=Join-Path $project ('Review\'+$name)
$env:LANE_PLAYER_DIRECTORY=Join-Path $project 'Atelier\ParallelStreet-26'
if(!$env:ALLUSERSPROFILE){$env:ALLUSERSPROFILE=$env:ProgramData}
if(!$env:HOME){$env:HOME=$env:USERPROFILE}
if(!$env:PUBLIC){$env:PUBLIC=[Environment]::GetEnvironmentVariable("PUBLIC","Machine")}
if(!$env:CommonProgramFiles){$env:CommonProgramFiles=[Environment]::GetFolderPath('CommonProgramFiles')}
if(!$env:COMPUTERNAME){$env:COMPUTERNAME=[Environment]::MachineName}
if(!$env:NUMBER_OF_PROCESSORS){$env:NUMBER_OF_PROCESSORS=[Environment]::ProcessorCount.ToString()}
if(!$env:PROCESSOR_ARCHITECTURE){$env:PROCESSOR_ARCHITECTURE='AMD64'}
$env:ATELIER_REVIEW=$env:PORTICO_STUDY
$method=if($AtelierStudy){'BuildLane.AtelierStudy'}elseif($AtelierBake){'BuildLane.AtelierBake'}elseif($Package){'BuildLane.Package'}elseif($Study){'BuildLane.PorticoStudy'}else{'BuildLane.Build'}
$arguments='-batchmode -quit -projectPath "'+$project+'" -buildTarget Win64 -force-d3d11 -job-worker-count 4 -logFile "'+$log+'" -executeMethod '+$method
$proc=Start-Process -FilePath $Editor -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
if($proc.ExitCode -ne 0){throw "Unity could not complete $method. Check $log"}
Write-Output $log
