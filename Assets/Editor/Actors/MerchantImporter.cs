using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

// Rig.py binds the hands. CoreStory/Actors/pistons.py binds the six leg
// joints and also emits a zero-joint mesh for the aftermath at the railing.
// Store a ready-to-draw, two-weight skin in the build.
[ScriptedImporter(2,"stall")]
public sealed class MerchantImporter : ScriptedImporter {
    public override void OnImportAsset(AssetImportContext ctx){
        using var input=new BinaryReader(File.OpenRead(ctx.assetPath));
        int n=input.ReadInt32(),m=input.ReadInt32(),joints=input.ReadInt32();
        if(n<1||m<3||m%3!=0||(joints!=15&&joints!=0)||input.BaseStream.Length!=12+12L*joints+(joints==0?40L:43L)*n+4L*m)
            throw new InvalidDataException(ctx.assetPath);
        float F()=>input.ReadSingle();
        Vector3 Point()=>new Vector3(F(),F(),F());
        var pose=new Matrix4x4[joints];
        var pos=new Vector3[n];var normal=new Vector3[n];
        var uv=new Vector2[n];var iris=new Vector2[n];
        var skin=new BoneWeight[joints==0?0:n];var triangles=new int[m];
        for(int i=0;i<joints;i++)pose[i]=Matrix4x4.Translate(-Point());
        for(int i=0;i<n;i++)pos[i]=Point();
        for(int i=0;i<n;i++)normal[i]=Point();
        for(int i=0;i<n;i++)uv[i]=new Vector2(F(),1-F());
        for(int i=0;i<n;i++)iris[i]=new Vector2(F(),F());
        for(int i=0;i<skin.Length;i++){
            int a=input.ReadByte(),b=input.ReadByte();float t=input.ReadByte()/255f;
            skin[i]=new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-t,weight1=t};
        }
        for(int i=0;i<m;i++)triangles[i]=input.ReadInt32();
        var mesh=new Mesh{name=Path.GetFileNameWithoutExtension(ctx.assetPath),indexFormat=IndexFormat.UInt32};
        mesh.vertices=pos;mesh.normals=normal;mesh.uv=uv;mesh.uv2=iris;mesh.triangles=triangles;
        if(joints>0){mesh.bindposes=pose;mesh.boneWeights=skin;}
        mesh.RecalculateTangents();mesh.RecalculateBounds();
        ctx.AddObjectToAsset("merchant",mesh);ctx.SetMainObject(mesh);
    }
}

class MerchantTextures:AssetPostprocessor {
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Resources/Clockwork/"))return;
        var t=(TextureImporter)assetImporter;
        t.npotScale=TextureImporterNPOTScale.None;
        t.maxTextureSize=2048;t.wrapMode=TextureWrapMode.Clamp;
        t.mipmapEnabled=true;t.filterMode=FilterMode.Trilinear;
        t.alphaIsTransparency=assetPath.EndsWith("Ink.png");
        t.textureCompression=TextureImporterCompression.CompressedHQ;
        if(assetPath.EndsWith("_Normal.png"))t.textureType=TextureImporterType.NormalMap;
        else t.sRGBTexture=!assetPath.Contains("MetallicSmoothness");
    }
}
