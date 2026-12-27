# PowerShell 7.4+, Pixel 6 en portrait, HUD 0.7.6 ou 0.8.0 à 100 %. Lancer depuis la racine.
# Le seul paquet ciblé est la copie de test. Les captures restent dans Artifacts.
#Requires -Version 7.4
param(
    [Parameter(Mandatory)][ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Serial,
    [Parameter(Mandatory)][ValidateSet('Demarrage','Manuel','Delegue','Fluidite','Stabilite')][string]$Essai,
    [switch]$E01
)
$ErrorActionPreference='Stop'
$adb=Join-Path $env:LOCALAPPDATA 'Android/Sdk/platform-tools/adb.exe'
$pkg='com.koffi.valleelanternes.testp06'
$base="/sdcard/Android/data/$pkg/files"
$activity="$pkg/com.unity3d.player.UnityPlayerActivity"
$lot=if($E01){'E01'}else{'E00'}
$run="$lot-$Essai-$(Get-Date -Format yyyyMMdd-HHmmss)"
$fixture=if($Essai -in 'Fluidite','Stabilite'){'L2'}else{'neuf'}
$local="specs/preuves/E00/profils/$fixture.json"
$null=New-Item -ItemType Directory -Force Artifacts

function ReadDeviceE00([string]$command) {
    $lines=& $adb -s $Serial shell $command
    if($LASTEXITCODE){throw "Erreur ADB $LASTEXITCODE"}
    return $lines
}
function AssertGameE00 {
    if(!("$((ReadDeviceE00 'dumpsys window | grep mCurrentFocus'))".Contains("$pkg/"))){
        throw 'Copie de test hors premier plan'
    }
}
function SaveFrameE00([string]$name) {
    Start-Sleep -Milliseconds 750
    AssertGameE00
    & $adb -s $Serial exec-out screencap -p > "Artifacts/$run-$name.png"
    if($LASTEXITCODE){throw 'Capture interrompue'}
}
function SendTapE00([int]$x,[int]$y) {
    AssertGameE00
    ReadDeviceE00 "input tap $x $y" | Out-Null
    Start-Sleep -Milliseconds 360
}
function ReadProfileE00 {
    (ReadDeviceE00 "cat $base/rive/profil.json") | ConvertFrom-Json
}
function TestJourneyE00 {
    SaveFrameE00 'depart'
    SendTapE00 300 2090
    SendTapE00 300 2090
    SendTapE00 510 2160
    SendTapE00 300 2090
    if($E01){SaveFrameE00 'genese'}
    SendTapE00 240 2250
    $p=ReadProfileE00
    if(!$p.examined -or $p.dock -or ($p.stock -join '/') -ne '6/3/0'){throw 'Annulation inattendue'}
    SendTapE00 300 2090
    SendTapE00 720 2250
    SendTapE00 300 2090
    if($Essai -eq 'Delegue'){
        SendTapE00 540 2010
    }else{
        SendTapE00 540 2170
        Start-Sleep -Milliseconds 1950
        SendTapE00 540 1200
        Start-Sleep -Milliseconds 3400
        SendTapE00 540 1200
    }
    SaveFrameE00 'souvenir'
    if(!(ReadProfileE00).memory){throw 'Prises non confirmées'}
    SendTapE00 540 2320
    SendTapE00 300 2090
    SendTapE00 540 2170
    SendTapE00 540 2320
    SendTapE00 300 2090
    SendTapE00 540 2170
    SaveFrameE00 'lumiere'
    $p=ReadProfileE00
    $best=if($Essai -eq 'Manuel'){2}else{0}
    if(!$p.lit -or !$p.dock -or !$p.memory -or $p.answer -ne 2 -or $p.best -ne $best -or
        ($p.stock -join '/') -ne '2/1/0' -or $p.x -ne 6 -or $p.y -ne 8){throw 'État final inattendu'}
    $p | Select-Object lit,dock,memory,answer,best,stock,x,y,village | ConvertTo-Json |
        Tee-Object -FilePath "Artifacts/$run.json"
}
if(!(Test-Path $local)){throw 'Profil de référence absent'}
$version=if($E01){'0.8.0'}else{'0.7.6'}
if((ReadDeviceE00 "dumpsys package $pkg | grep versionName").Trim() -ne "versionName=$version"){throw "Version attendue $version"}
if((ReadDeviceE00 'wm size' | Select-Object -Last 1) -notmatch '1080x2400'){throw 'Format inattendu'}
if((ReadDeviceE00 'dumpsys window policy | grep -i showing | head -1') -match 'showing=true'){throw 'Écran verrouillé'}
$initial=ReadDeviceE00 'settings get global airplane_mode_on'
if($initial -notin '0','1'){throw 'État réseau inconnu'}
ReadDeviceE00 "am force-stop $pkg"
$before=ReadDeviceE00 "sha256sum $base/rive/profil.json"
ReadDeviceE00 "cd $base && test ! -e avantE00 && test ! -e avantV00 && mv rive avantE00"
try {
    ReadDeviceE00 "cd $base && mkdir rive"
    $fresh=$E01 -and $Essai -in 'Manuel','Delegue'
    if(!$fresh){
        & $adb -s $Serial push $local "$base/rive/profil.json"
        if($LASTEXITCODE){throw 'Copie impossible'}
    }
    if($initial -eq '0'){ReadDeviceE00 'cmd connectivity airplane-mode enable'; Start-Sleep -Seconds 3}
    if((ReadDeviceE00 'settings get global airplane_mode_on') -ne '1'){throw 'Mode avion non confirmé'}
    ReadDeviceE00 "am start -W -n $activity" | Out-Null
    Start-Sleep -Seconds 7
    AssertGameE00
    if($fresh){
        SaveFrameE00 'intro'
        if($Essai -eq 'Manuel'){
            SendTapE00 720 2260
            SaveFrameE00 'coffre'
            SendTapE00 720 2260
            SaveFrameE00 'sceau'
            SendTapE00 720 2260
        }else{SendTapE00 240 2260}
        Start-Sleep -Seconds 1
        $p=ReadProfileE00
        if($p.examined -or $p.schemaVersion -ne 4 -or ($p.stock -join '/') -ne '6/3/0'){throw 'Départ inattendu'}
        ReadDeviceE00 "am force-stop $pkg"
        ReadDeviceE00 "am start -W -n $activity" | Out-Null
        Start-Sleep -Seconds 7
        AssertGameE00
    }
    switch($Essai){
        Demarrage { & "$PSScriptRoot/startup_c05.ps1" -Serial $Serial -Marker -EarlyPause -RoundedHud }
        Fluidite { & "$PSScriptRoot/profile_c05.ps1" -Serial $Serial -Name $lot -Walk -PollMs 300 -Seconds 600 }
        Stabilite { & "$PSScriptRoot/stability_c05.ps1" -Serial $Serial }
        default { TestJourneyE00 }
    }
}finally{
    try{
        ReadDeviceE00 "am force-stop $pkg"
        ReadDeviceE00 "cd $base && test -f avantE00/profil.json && test ! -e $run && if test -d rive; then mv rive $run; fi && mv avantE00 rive"
        if((ReadDeviceE00 "sha256sum $base/rive/profil.json") -ne $before){throw 'Empreinte du profil différente'}
        Write-Host 'Profil testp06 restauré avec empreinte identique'
    }finally{
        if($initial -eq '0'){ReadDeviceE00 'cmd connectivity airplane-mode disable'}
        if((ReadDeviceE00 'settings get global airplane_mode_on') -ne $initial){throw 'Réseau à vérifier'}
        Write-Host 'Mode avion revenu à son état initial'
    }
}
