using UnityEngine;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    // Bake layout from Tools/CoreStory/Anchor/bake.cjs is one pair of
    // bone IDs and the smaller influence as an unsigned 16-bit fraction.
    Mesh EarthOneSkin(Mesh source,TextAsset bindings){
        var painted=Object.Instantiate(source);
        painted.name="EARTH-1 Bellows";
        var points=painted.vertices;
        var table=bindings.bytes;
        var influence=new BoneWeight[points.Length];
        var palette=new Color32[points.Length];
        for(int i=0;i<points.Length;i++){
            int k=i*4,a=table[k],b=table[k+1];
            float share=(table[k+2]+(table[k+3]<<8))/65535f;
            if(a>=Bones||b>=Bones)throw new System.IO.InvalidDataException("Bellows bone index");
            influence[i]=Bind(a,b,share);
            // Preserve a readable vertex palette for the rig archive.
            // Zero alpha marks the textured mesh. The traveller's old
            // untextured cuffs use this same material and nonzero alpha.
            var tint=Paint(a==skull||a==jaw?ivory:a==pelvis||a==flap[0]||a==flap[1]?boot:hide);
            tint.a=0;palette[i]=tint;
            // The skirt has long hanging threads. Give the existing slope
            // solver actual low samples of both tails, in their local frame.
            int side=a==flap[0]?0:a==flap[1]?1:-1;
            if(side<0)continue;
            var local=points[i]-rest[a];
            int slot=Clamp((int)((Atan2(local.x,local.z)/tau+.5f)*hemCount),0,hemCount-1);
            if(local.y<hem[side,slot].y)hem[side,slot]=local;
        }
        painted.boneWeights=influence;painted.colors32=palette;
        // Bind-space coordinates remain fixed through the release wave.
        painted.SetUVs(1,points);
        skin.SetTexture("_MainTex",Resources.Load<Texture2D>("Earth1/Bellows_Albedo"));
        skin.SetTexture("_BumpMap",Resources.Load<Texture2D>("Earth1/Bellows_Normal"));
        skin.SetTexture("_MetallicGlossMap",Resources.Load<Texture2D>("Earth1/Bellows_MetallicSmoothness"));
        Debug.Log($"EARTH-1 Bellows bound {points.Length} vertices to {Bones} bones");
        return painted;
    }
}
