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

    public static void BuildDiscovery() => BuildApk(true,true);

    public static void BuildRive() => BuildApk(true,rive:true);

    static void BuildApk(bool isolated,bool discovery=false,bool rive=false)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new BuildFailedException("Sélectionnez Android avant de lancer le build.");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.bundleVersion = "0.7.0";
        PlayerSettings.Android.bundleVersionCode = rive?19:18;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.koffi.valleelanternes");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = false;
        Directory.CreateDirectory("Build");
        const string gameId="com.koffi.valleelanternes";
        string product=PlayerSettings.productName;
        try
        {
            if(rive)
            {
                PlayerSettings.productName="Rive 3D";
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,gameId+".rive3d");
            }
            else if(discovery)
            {
                PlayerSettings.productName="Vallée Découverte";
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,gameId+".decouverte");
            }
            else if(isolated)
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,gameId+".testp06");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Game/Scenes/Boot.unity", "Assets/Game/Scenes/World.unity" },
                target = BuildTarget.Android,
                locationPathName = rive?"Build/Vallee-Rive.apk":discovery?"Build/Vallee-Decouverte.apk":
                    isolated?"Build/Vallee-TestP06.apk":"Build/Vallee-P06.apk"
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Échec de la création de l’APK P06.");
        }
        finally
        {
            PlayerSettings.productName=product;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,gameId);
        }
    }
}
