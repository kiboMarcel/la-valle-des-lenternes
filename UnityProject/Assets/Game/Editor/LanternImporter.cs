using UnityEditor;
using UnityEngine;

// Le décor et les lanternes partagent le même maillage uGUI.
public sealed class LanternImporter : AssetPostprocessor
{
    const string Source="Assets/Game/Resources/LAN01.png";
    void OnPreprocessTexture()
    {
        if(assetPath!=Source) return;
        var importer=(TextureImporter)assetImporter;
        importer.textureType=TextureImporterType.Default;
        importer.npotScale=TextureImporterNPOTScale.None;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency=true;
        importer.mipmapEnabled=false;
        importer.wrapMode=TextureWrapMode.Clamp;
        importer.maxTextureSize=512;
    }
    void OnPostprocessTexture(Texture2D texture)
    {
        if(assetPath!=Source) return;
        // Réserver le coin hors des deux cadres pour les aplats de couleur.
        for(int x=0;x<4;x++)
            for(int y=0;y<4;y++) texture.SetPixel(x,y,Color.white);
        texture.Apply(false);
    }
}
