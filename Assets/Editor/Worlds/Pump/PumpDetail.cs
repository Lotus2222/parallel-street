using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void SignalRoom(float y){
            const float front=10.716f;
            Thin(0,y-.169f,8.32f,10.877f,.322f,5.158f,steelBlue);
            for(int j=-2;j<=2;j++){
                float x=2.293f*j;
                Edge(At(x,y-3.9f,3.55f),At(x,y-.33f,10.59f),.253f,steelBlue);
                Edge(At(x,y-.368f,5),At(x,y-.368f,10.83f),.296f,wireBlack);
                Thin(x,y+1.21f,9.431f,.117f,2.4f,.172f,wireBlack);
            }
            Thin(0,y+2.848f,9.941f,10.69f,.156f,1.987f,0x4a544c);
            for(int j=-13;j<=13;j++)Thin(j*.393f,y+2.944f,9.958f,.052f,.073f,2.035f,steelBlue);
            for(int s=-1;s<=1;s+=2){
                Edge(At(4.636f*s,y+2.894f,10.963f),At(4.636f*s,y+4.155f,9.182f),.087f,wireBlack);
                BraceRail(At(5.276f*s,y,front),At(5.276f*s,y,5.14f),1.137f,1.4f,ochre);
                Riser(At(4.875f*s,y-.211f,9.262f),At(4.875f*s,y+6.642f,9.262f),.172f,rustBrown,1.805f);
                Wire(At(4.801f*s,y+6.353f,9.208f),At(.122f,y+6.157f,9.234f),.578f,.044f,wireBlack);
                Thin(4.876f*s,y+1.424f,9.484f,.191f,2.926f,.184f,steelBlue);
                GuardLamp(At(4.375f*s,y+2.413f,10.532f),.478f,hotLamp);
            }
            BraceRail(At(-5.276f,y,front),At(5.276f,y,front),1.137f,1.372f,ochre);
            Thin(3.921f,y+1.291f,9.551f,1.42f,2.53f,.227f,0x466460,coat);
            Thin(3.921f,y+1.669f,9.673f,.931f,.976f,.054f,0xffbc70,litPane);
            for(int j=-1;j<=1;j++)Thin(3.921f+.315f*j,y+1.667f,9.72f,.053f,1.028f,.066f,steelBlue);
            Thin(-3.264f,y+.628f,10.086f,1.523f,1.257f,.751f,0x705a40,tin);
            for(int j=0;j<6;j++)Thin(-3.264f,y+.283f+.144f*j,10.482f,1.197f,.086f,.067f,wireBlack);
            Plaque(11,.171f,y+1.074f,front+.112f,2.46f,1.171f);
        }
        static void Vapour(string tag){
            Material original=mat;
            mat=Surface("ShaftMist");
            // Each quad starts at its own outlet. The shader expands it in camera space.
            Begin(tag+" pressure relief");
            for(int s=-1;s<=1;s+=2){
                V vent=At(8.2f+s*4.48f,7.946f,77.685f);
                for(int j=0;j<27;j++){
                    int k=pts.Count;
                    void Corner(float x,float y){
                        Pt(vent,At(j/27f,s,0),0xffffff,0);
                        ids[pts.Count-1]=new Vector2(x,y);
                    }
                    Corner(-1,-1);Corner(1,-1);Corner(1,1);Corner(-1,1);
                    Tri(k,k+1,k+2);Tri(k,k+2,k+3);
                }
            }
            Finish(false);
            var mesh=group.GetComponent<MeshFilter>().sharedMesh;
            mesh.bounds=new Bounds(At(8.2f,11,77.685f),At(24,12,13));
            UnityEditor.EditorUtility.SetDirty(mesh);
            mat=original;
        }
    }
}
