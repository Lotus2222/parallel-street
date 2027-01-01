using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

// Data layout written by Tools/StreetBody/bake.cjs. Retain the GLB coordinates
// for rigging, reflect X once at the soldier root. The loose mask uses the
// existing centimetre-based glove socket and centres on the cheek magnets.
[ScriptedImporter(1,"streetbody")]
public sealed class StreetBodyImporter:ScriptedImporter {
    public override void OnImportAsset(AssetImportContext ctx){
        string id=Path.GetFileNameWithoutExtension(ctx.assetPath);
        bool mask=id=="Respirator";
        using var r=new BinaryReader(File.OpenRead(ctx.assetPath));
        int n=r.ReadInt32(),nt=r.ReadInt32();
        if(n<1||nt<3||nt%3!=0||8L+32L*n+4L*nt!=r.BaseStream.Length)
            throw new InvalidDataException(ctx.assetPath);
        var p=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];var triangles=new int[nt];
        Vector3 ReadV()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        for(int i=0;i<n;i++){
            var v=ReadV();
            p[i]=mask?new Vector3(-v.x,v.y-.05823556f,v.z)*100:v;
        }
        for(int i=0;i<n;i++){
            normals[i]=ReadV();
            if(mask)normals[i].x*=-1;
        }
        for(int i=0;i<n;i++)uv[i]=new Vector2(r.ReadSingle(),1-r.ReadSingle());
        for(int i=0;i<nt;i+=3){
            triangles[i]=r.ReadInt32();
            triangles[i+(mask?2:1)]=r.ReadInt32();
            triangles[i+(mask?1:2)]=r.ReadInt32();
        }
        var mesh=new Mesh{name="EARTH-1 "+id,indexFormat=n>65535?IndexFormat.UInt32:IndexFormat.UInt16};
        mesh.vertices=p;mesh.normals=normals;mesh.uv=uv;mesh.triangles=triangles;
        mesh.RecalculateTangents();mesh.RecalculateBounds();
        ctx.AddObjectToAsset("mesh",mesh);ctx.SetMainObject(mesh);
    }
}

class EarthOneTextures:AssetPostprocessor {
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Resources/Earth1/"))return;
        var t=(TextureImporter)assetImporter;
        bool art=assetPath.Contains("-Art.");
        t.npotScale=TextureImporterNPOTScale.None;
        t.wrapMode=TextureWrapMode.Clamp;
        bool closeUp=assetPath.Contains("_Albedo.")||assetPath.Contains("_Normal.");
        t.maxTextureSize=art||closeUp||assetPath.Contains("Respirator")?2048:1024;
        if(closeUp)t.anisoLevel=6;
        t.mipmapEnabled=true;
        t.alphaIsTransparency=art;
        t.textureCompression=art?TextureImporterCompression.Uncompressed:TextureImporterCompression.CompressedHQ;
        if(assetPath.Contains("_Normal."))t.textureType=TextureImporterType.NormalMap;
        else t.sRGBTexture=!assetPath.Contains("MetallicSmoothness");
    }
}
