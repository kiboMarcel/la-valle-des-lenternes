using UnityEditor;
using UnityEngine;

public sealed class ValleySoundImporter : AssetPostprocessor
{
    void OnPreprocessAudio()
    {
        if(!assetPath.StartsWith("Assets/Game/Resources/Audio/")) return;
        var audio=(AudioImporter)assetImporter;
        var settings=audio.defaultSampleSettings;
        settings.loadType=AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat=AudioCompressionFormat.PCM;
        settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        audio.defaultSampleSettings=settings;
    }
}
