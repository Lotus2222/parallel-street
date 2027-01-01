using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    partial class ArlesFirmament {
        // A second loaded brush for artificial light. The red channel holds
        // broken light and shade, green separates warm and cool paint, blue
        // and alpha are the relief and thickness recorded by Varnish.
        Texture2D Aureole(){
            float centre=W*.5f;
            for(int i=0;i<pixels.Length;i++)pixels[i]=Tint(0x333800);
            for(int pass=0;pass<3;pass++){
                // Offset the two coils, then break their edges with shorter
                // brushfuls. Keep the bristle tips tangent to the spiral.
                float breadth=pass==0?31:pass==1?14:5.6f;
                int count=pass==0?15:pass==1?32:68;
                for(int j=count;j>=0;j--){
                    float offset=Rnd(-.4f,.4f);
                    for(float a=offset;a<2*PI+offset;a+=Rnd(.085f,.22f)){
                        float t=a-offset;
                        float r=(j+t/(2*PI))*490/count;
                        float bow=11*Sin(2*a+.011f*r)+6*Sin(5*a-.018f*r);
                        float d=Max(4,r+bow+Rnd(-.48f,.48f)*breadth);
                        float u=Cos(a)*d,v=Sin(a)*d;
                        float pulse=.5f+.31f*Cos(a*2-r*.049f)+.16f*Sin(r*.129f+a)+.13f*Sin(5*a+r*.028f);
                        float paint=Clamp01(pulse+Rnd(-.28f,.28f));
                        int c=(RoundToInt(22+229*paint)<<16)|(RoundToInt(Clamp01(.43f+.23f*Sin(r*.057f-a*3)+Rnd(-.33f,.33f))*255)<<8);
                        float width=breadth*Rnd(.59f,1.43f);
                        float len=Min(Rnd(3.2f,6.4f)*width,d*Rnd(.14f,.33f)+6);
                        float arc=Min(1.35f,len*len/(2*width*Max(d,12)));
                        Load(centre+u,centre+v,a+PI*.5f+Rnd(-.143f,.08f),len,width,c,
                            pass==0?.96f:Rnd(.52f,.95f),-arc,1.42f);
                    }
                }
            }
            return Varnish("ArlesLight",false,true);
        }
    }
    static partial class Arles {
        // A positive radius follows the swinging street lanterns. Pendants
        // and lamps across the water have fixed centres and a negative radius.
        static readonly List<(V p,float radius)> lightSeeds=new List<(V,float)>();
        static void HaloPoint(V p,float radius)=>lightSeeds.Add((p,radius));
        static void BakeHalos(){
            mat=studyOnly?new Material(Shader.Find("Lane/ArlesHalo")):Surface("ArlesHalo");
            Begin("AR Painted haloes");
            foreach(var light in lightSeeds){
                int a=pts.Count;
                // Corners carry only a very small proxy at the actual lamp.
                // Expand in view space. Art is ignored by the collision surveys.
                for(int i=0;i<4;i++){
                    int x=i&1,y=i>>1;
                    Pt(light.p+(X*(x-.5f)+Y*(y-.5f))*.004f,Z,(x*255<<16)|(y*255<<8),Art,light.radius);
                }
                Tri(a,a+1,a+2);Tri(a+2,a+1,a+3);
            }
            Finish(false);
            var mesh=group.GetComponent<MeshFilter>().sharedMesh;
            var bounds=mesh.bounds;bounds.Expand(2.6f);mesh.bounds=bounds;
        }
    }
}