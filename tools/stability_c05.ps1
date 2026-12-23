# Pixel 6, copie de test au premier plan. Ne touche pas au profil personnel.
param([Parameter(Mandatory)][string]$Serial)
$ErrorActionPreference='Stop'
$adb=Join-Path $env:LOCALAPPDATA 'Android\Sdk\platform-tools\adb.exe'
$package='com.koffi.valleelanternes.testp06'
function ReadDevice([string]$command) {
    $rows=& $adb -s $Serial shell $command
    if($LASTEXITCODE){throw "Commande Android interrompue ($LASTEXITCODE)"}
    return $rows
}
function IsActive {
    $focus=ReadDevice 'dumpsys window | grep mCurrentFocus'
    return "$focus".Contains("$package/")
}
function ReadProfile {
    $profile=ReadDevice "cat /sdcard/Android/data/$package/files/rive/profil.json" | ConvertFrom-Json
    if(!$profile.l2 -or $profile.village){throw 'L2 et mode Incarner nécessaires'}
    return $profile
}
function ProgressKey($p) {
    return @(($p.stock -join ','),($p.life.plots -join ','),$p.life.levels,$p.l2,$p.ending,$p.pavilion) -join '/'
}
if(!(IsActive)){throw 'Ouvrir la copie de test'}
$initial=ReadProfile
$processId=ReadDevice "pidof $package"
$dir=Join-Path $PSScriptRoot '../Artifacts'
New-Item -ItemType Directory -Force $dir | Out-Null
$name='C05Long-'+(Get-Date -Format yyyyMMdd-HHmmss)
$file=Join-Path $dir "$name.csv"
$clock=[Diagnostics.Stopwatch]::StartNew()
function CheckGame([string]$stage) {
    if(!(IsActive)){throw 'Jeu hors premier plan'}
    if((ReadDevice "pidof $package") -ne $processId){throw 'Changement de processus'}
    $p=ReadProfile
    if((ProgressKey $p) -ne (ProgressKey $initial)){throw 'Progression ou stock modifié'}
    $memory=ReadDevice "dumpsys meminfo $package | grep 'TOTAL PSS:'"
    if("$memory" -notmatch 'TOTAL PSS:\s+(\d+)'){throw 'PSS indisponible'}
    [pscustomobject]@{etape=$stage;secondes=[int]$clock.Elapsed.TotalSeconds;processus=$processId;pss_Kio=[int]$Matches[1];x=$p.x;y=$p.y;revision=$p.revision;stock=($p.stock -join '/')} |
        Export-Csv -NoTypeInformation -Path $file -Append
}
CheckGame 'initial'
& "$PSScriptRoot/profile_c05.ps1" -Serial $Serial -Name $name -Seconds 600 -Walk
CheckGame 'fluidite'
for($i=1;$i -le 20;$i++){
    while($clock.Elapsed.TotalSeconds -lt 600+($i-1)*60){
        CheckGame "controle-$i"
        ReadDevice 'input swipe 540 1200 755 1307 650' | Out-Null
        Start-Sleep -Seconds 9
        if(!(IsActive)){throw 'Essai interrompu'}
        ReadDevice 'input swipe 540 1200 325 1093 650' | Out-Null
        Start-Sleep -Seconds 9
    }
    CheckGame "avant-$i"
    ReadDevice 'input keyevent KEYCODE_HOME' | Out-Null
    Start-Sleep -Seconds 3
    if(IsActive){throw 'Suspension non observée'}
    ReadDevice "am start -W -n $package/com.unity3d.player.UnityPlayerActivity" | Out-Null
    Start-Sleep -Seconds 5
    CheckGame "retour-$i"
    Write-Host "Reprise $i à $([int]$clock.Elapsed.TotalSeconds) s"
}
while($clock.Elapsed.TotalSeconds -lt 1800){Start-Sleep -Seconds 5}
CheckGame 'fin'
Write-Host "Journal terminé $file"
