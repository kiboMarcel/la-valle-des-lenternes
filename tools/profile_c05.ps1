# Mesure des intervalles de présentation de la surface Unity isolée sur Pixel 6.
param([Parameter(Mandatory)][string]$Serial,
      [ValidateRange(5,3600)][int]$Seconds=600,
      [ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Name='C05',
      [switch]$Walk,
      [ValidateRange(200,900)][int]$PollMs=700)
$ErrorActionPreference='Stop'
$adb=Join-Path $env:LOCALAPPDATA 'Android\Sdk\platform-tools\adb.exe'
$package='com.koffi.valleelanternes.testp06'
function ReadDevice([string]$command) {
    $rows=& $adb -s $Serial shell $command
    if($LASTEXITCODE){throw 'Connexion ADB interrompue'}
    return $rows
}
function ReadPss {
    $line=ReadDevice "dumpsys meminfo $package" | Select-String 'TOTAL PSS:' | Select-Object -First 1
    if("$line" -notmatch 'TOTAL PSS:\s+(\d+)'){throw 'Mémoire PSS indisponible'}
    return [int]$Matches[1]
}
$focusRetries=0
function AssertForeground {
    $focus=ReadDevice 'dumpsys window | grep mCurrentFocus'
    if(!("$focus".Contains("$package/"))){
        $script:focusRetries++
        Write-Warning 'Premier plan non confirmé, gestes suspendus.'
        for($i=0;$i -lt 6;$i++){
            Start-Sleep -Milliseconds 500
            $focus=ReadDevice 'dumpsys window | grep mCurrentFocus'
            if("$focus".Contains("$package/")){break}
        }
    }
    if(!("$focus".Contains("$package/"))){throw 'Copie isolée hors premier plan'}
}
AssertForeground
$nameLine=ReadDevice 'dumpsys SurfaceFlinger --list' | Select-String -SimpleMatch "SurfaceView[$package/" | Where-Object {$_ -match '\(BLAST\)#' -and $_ -notmatch 'Background for'} | Select-Object -First 1
if("$nameLine" -notmatch '([0-9a-f]+ SurfaceView\[com\.koffi\.valleelanternes\.testp06/com\.unity3d\.player\.UnityPlayerActivity\]\(BLAST\)#\d+)'){throw 'Surface Unity absente'}
$layer=$Matches[1]
$pss=ReadPss
$version=ReadDevice "dumpsys package $package | grep versionName"
$dir=Join-Path $PSScriptRoot '../Artifacts'
New-Item -ItemType Directory -Force $dir | Out-Null
$path=Join-Path $dir "$Name-$(Get-Date -Format yyyyMMdd-HHmmss)"
$clock=[Diagnostics.Stopwatch]::StartNew()
$stamps=[Collections.Generic.List[long]]::new()
$missed=0
$last=0L
$warmup=$true
$nextWalk=2
$gestures=0
$nextCheck=0
$peak=$pss
$processId=ReadDevice "pidof $package"
if($Walk -and !(ReadDevice 'wm size' | Select-Object -Last 1).Contains('1080x2400')){throw 'Format inattendu'}
do {
    if($clock.Elapsed.TotalSeconds -ge $nextCheck){
        AssertForeground
        if((ReadDevice "pidof $package") -ne $processId){throw 'Processus remplacé'}
        $peak=[math]::Max($peak,(ReadPss))
        $nextCheck+=30
    }
    if($Walk -and $clock.Elapsed.TotalSeconds -ge $nextWalk){
        AssertForeground
        $target=if($gestures%2 -eq 0){'780 1320'}else{'300 1080'}
        ReadDevice "input swipe 540 1200 $target 650" | Out-Null
        $gestures++
        $nextWalk+=5
    }
    $rows=ReadDevice "dumpsys SurfaceFlinger --latency '$layer'"
    $batch=@(foreach($line in $rows){
        if($line -match '^\s*\d+\s+(\d+)\s+\d+'){
            $stamp=[long]$Matches[1]
            if($stamp -gt 0 -and $stamp -lt [long]::MaxValue){$stamp}
        }
    })
    if(!$batch.Count){throw 'Horodatages indisponibles'}
    if($last -and $batch[0] -gt $last){$missed++}
    foreach($stamp in $batch){
        if($stamp -gt $last){
            if(!$warmup){$stamps.Add($stamp)}
            $last=$stamp
        }
    }
    $warmup=$false
    if($clock.Elapsed.TotalSeconds -gt $Seconds+20){throw 'Durée insuffisante de la trace'}
    Start-Sleep -Milliseconds $PollMs
} while($stamps.Count -lt 2 -or ($last-$stamps[0])/1e9 -lt $Seconds)
AssertForeground
if($stamps.Count -lt 2){throw 'Mesure insuffisante'}
$stamps | Set-Content "$path.txt"
$intervals=@(for($i=1;$i -lt $stamps.Count;$i++){($stamps[$i]-$stamps[$i-1])/1e6}) | Sort-Object
$report=[ordered]@{
    version="$version".Trim()
    modele=ReadDevice 'getprop ro.product.model'
    android=ReadDevice 'getprop ro.build.version.release'
    avion=ReadDevice 'settings get global airplane_mode_on'
    duree_s=[math]::Round(($last-$stamps[0])/1e9,3)
    intervalles=$intervals.Count
    ruptures=$missed
    reconfirmations_premier_plan=$focusRetries
    attente_ms=$PollMs
    gestes=$gestures
    maximum_echantillonne_pss_Kio=$peak
    p95_ms=$intervals[[math]::Ceiling(.95*$intervals.Count)-1]
    pourcentage_34ms=[math]::Round(100*@($intervals | Where-Object {$_ -le 34}).Count/$intervals.Count,2)
    debut_pss_Kio=$pss
    fin_pss_Kio=ReadPss
}
$report | ConvertTo-Json | Tee-Object -FilePath "$path.json"
