using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

[ScriptedImporter(2,"valleyart")]
public sealed class VillageAtlasImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext ctx)
    {
        var atlas=new Texture2D(2048,2048,TextureFormat.RGBA32,false);
        atlas.name="Village";
        atlas.wrapMode=TextureWrapMode.Clamp;
        atlas.SetPixels32(new Color32[2048*2048]);
        foreach(string line in File.ReadAllLines(ctx.assetPath))
        {
            if(string.IsNullOrWhiteSpace(line)) continue;
            var fields=line.Split(' ');
            string path="Assets/Game/"+fields[0]+".png";
            ctx.DependsOnArtifact(path);
            var src=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            atlas.SetPixels32(int.Parse(fields[1]),int.Parse(fields[2]),src.width,src.height,src.GetPixels32());
        }
        ValleyGround.Paint(atlas);
        atlas.Apply(false,true);
        ctx.AddObjectToAsset("Village",atlas);
        ctx.SetMainObject(atlas);
    }
}
