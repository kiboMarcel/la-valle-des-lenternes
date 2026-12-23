using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuild
{
    [MenuItem("Vallée/Créer APK de test P06")]
    public static void Build() => BuildApk(false);

    public static void BuildTestCopy() => BuildApk(true);

    static void BuildApk(bool isolated)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new BuildFailedException("Sélectionnez Android avant de lancer le build.");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.bundleVersion = "0.6.4";
        PlayerSettings.Android.bundleVersionCode = 11;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.koffi.valleelanternes");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = false;
        Directory.CreateDirectory("Build");
        const string gameId="com.koffi.valleelanternes";
        try
        {
            if(isolated)
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,gameId+".testp06");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Game/Scenes/Boot.unity", "Assets/Game/Scenes/World.unity" },
                target = BuildTarget.Android,
                locationPathName = isolated?"Build/Vallee-TestP06.apk":"Build/Vallee-P06.apk"
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Échec de la création de l’APK P06.");
        }
        finally { PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,gameId); }
    }
}
