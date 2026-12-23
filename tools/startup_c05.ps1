# Mesure externe conservatrice sur Pixel 6 en mode Incarner, écran 1080 × 2400.
# Les temps comprennent ADB et le transfert des captures du jeu.
param([Parameter(Mandatory)][string]$Serial)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$adb=Join-Path $env:LOCALAPPDATA 'Android\Sdk\platform-tools\adb.exe'
$pkg='com.koffi.valleelanternes.testp06'
$dir=Join-Path $PSScriptRoot '../Artifacts'
$log=Join-Path $dir "ColdC05-$(Get-Date -Format yyyyMMdd-HHmmss).csv"
function ReadPhone([string]$command) {
    $rows=& $adb -s $Serial shell $command
    if($LASTEXITCODE){throw 'Erreur ADB'}
    return $rows
}
function InGame {
    $focus=ReadPhone 'dumpsys window | grep mCurrentFocus'
    return "$focus".Contains("$pkg/")
}
function MatchPixel($bitmap,$x,$y,$r,$g,$b) {
    $c=$bitmap.GetPixel($x,$y)
    return [math]::Abs($c.R-$r)+[math]::Abs($c.G-$g)+[math]::Abs($c.B-$b) -lt 22
}
function Visible([bool]$pause) {
    if(!(InGame)){return $false}
    $shot=Join-Path $dir 'ColdC05-check.png'
    & $adb -s $Serial exec-out screencap -p > $shot
    if($LASTEXITCODE){throw 'Capture interrompue'}
    $img=[Drawing.Bitmap]::new($shot)
    try {
        if($img.Width -ne 1080 -or $img.Height -ne 2400){throw 'Format non pris en charge'}
        if($pause){
            return (MatchPixel $img 40 1540 24 48 53) -and (MatchPixel $img 75 1840 63 109 104)
        }
        return (MatchPixel $img 845 183 47 80 82) -and (MatchPixel $img 333 2256 255 198 107)
    } finally { $img.Dispose() }
}
if(!(Visible $false)){throw 'Ouvrir le monde de test en mode Incarner'}
for($i=1;$i -le 5;$i++){
    if(!(InGame)){throw 'Premier plan perdu'}
    ReadPhone "am force-stop $pkg" | Out-Null
    Start-Sleep -Milliseconds 800
    $timer=[Diagnostics.Stopwatch]::StartNew()
    ReadPhone "am start -W -n $pkg/com.unity3d.player.UnityPlayerActivity" | Out-Null
    while(!(Visible $false)){
        if($timer.Elapsed.TotalSeconds -gt 15){throw 'HUD non détecté'}
        Start-Sleep -Milliseconds 80
    }
    $hud=$timer.ElapsedMilliseconds
    if(!(InGame)){throw 'Premier plan perdu'}
    ReadPhone 'input tap 940 225' | Out-Null
    while(!(Visible $true)){
        if($timer.Elapsed.TotalSeconds -gt 20){throw 'Ouverture de pause non confirmée'}
    }
    $row=[pscustomobject]@{essai=$i;hud_ms=$hud;pause_confirmee_ms=$timer.ElapsedMilliseconds}
    $row | Export-Csv -Path $log -NoTypeInformation -Append
    $row
    if(!(InGame)){throw 'Premier plan perdu'}
    ReadPhone 'input tap 300 1835' | Out-Null
    Start-Sleep -Seconds 1
}
Write-Host $log
