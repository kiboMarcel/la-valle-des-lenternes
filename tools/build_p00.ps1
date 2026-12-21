# Exécuter après fermeture de l'éditeur Unity.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe'
if (!(Test-Path -LiteralPath $editor)) { throw "Éditeur absent de $editor" }
if (Get-PSDrive -Name V -ErrorAction SilentlyContinue) { throw 'Lecteur V déjà utilisé.' }
New-Item -ItemType Directory -Force -Path "$root\Artifacts" | Out-Null
subst V: $root
if ($LASTEXITCODE -ne 0) { throw 'Impossible de créer le lecteur temporaire.' }
try {
    & $editor -batchmode -nographics -quit -projectPath 'V:\UnityProject' -buildTarget Android -executeMethod AndroidBuild.Build -logFile 'V:\Artifacts\Android.log' | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "Compilation interrompue. Consulter $root\Artifacts\Android.log" }
    Get-FileHash -LiteralPath "$root\UnityProject\Build\Vallee-P00.apk" -Algorithm SHA256
} finally {
    subst V: /D
}
