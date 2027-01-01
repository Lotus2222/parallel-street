using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // Integrate a spray jet along hand-drawn paths, once per bake. The red
            // channel is paint coverage, so the pigment can follow the wall and mortar.
            static void Chai(V p,float r){
                const int size=512;
                float[] deposit=new float[size*size];
                var seed=Random.state;
                Random.InitState(67809);
                void Burst(float x,float y,float radius,float pressure){
                    float v=radius*radius;
                    int ix=RoundToInt(x),iy=RoundToInt(y),reach=CeilToInt(radius*2.74f);
                    for(int t=Max(0,iy-reach);t<=Min(size-1,iy+reach);t++){
                        for(int s=Max(0,ix-reach);s<=Min(size-1,ix+reach);s++){
                            float d=((s-x)*(s-x)+(t-y)*(t-y))/v;
                            float mist=Exp(-d*1.34f)+.113f*Exp(-d*.37f);
                            deposit[(size-1-t)*size+s]+=pressure*mist*(.47f+R());
                        }
                    }
                }
                void Stroke(float width,float flow,params int[] path){
                    float time=R(0,10);
                    for(int i=2;i<path.Length;i+=2){
                        float x=path[i-2],y=path[i-1],dx=path[i]-x,dy=path[i+1]-y;
                        int count=CeilToInt(Sqrt(dx*dx+dy*dy));
                        for(int j=0;j<count;j++){
                            float t=j/(float)count;
                            float w=width*(.85f+.37f*PerlinNoise(time*.046f,1.4f));
                            float speed=.48f+.86f*PerlinNoise(8.54f,time*.063f);
                            float a=x+t*dx+2.58f*(PerlinNoise(time*.071f,8.2f)-.5f);
                            float b=y+t*dy+3.62f*(PerlinNoise(6.7f,time*.045f)-.5f);
                            Burst(a,b,w,flow*speed*.185f);
                            if(j==0&&i==2)Burst(a,b,w*1.11f,.53f*flow);
                            time+=1;
                        }
                    }
                }
                // 换气时提腕，收圈偏到起笔外面。
                Stroke(6.7f,.93f, 360,96,333,80,281,69,240,67,199,73,148,93,114,119,81,161,64,211,52,269,60,308);
                Stroke(5.9f,.78f,67,332,87,357,117,390,168,419,219,432,257,432,305,426,344,407,389,368,413,329,430,280,433,219);
                Stroke(6.4f,1.07f,431,238,425,189,404,148,374,111,347,87,324,76,304,73);
                Stroke(4.1f,.49f,106,376,153,417,209,436,240,437);
                // 扌
                Stroke(8.2f,1.24f,115,206,149,199,197,188,212,184);
                Stroke(9.7f,1.29f,163,132,169,180,171,223,173,286,172,338,166,354,142,335);
                Stroke(7.1f,1.16f,120,289,139,278,178,252,211,231);
                // 斥
                Stroke(8.4f,1.18f,329,128,311,138,269,152,237,160);
                Stroke(8.5f,1.11f,241,161,242,199,241,236,235,279,222,321,204,349);
                Stroke(7.6f,.87f,247,227,293,216,335,210,370,206);
                Stroke(9.1f,1.27f,306,219,308,241,311,288,313,332,326,361);
                Stroke(7.7f,.95f,274,257,298,271,338,295,365,318);
                foreach(var point in new[]{new Vector2(169,350),new Vector2(326,361),new Vector2(237,164),new Vector2(64,303),new Vector2(349,85)}){
                    float len=R(11,33);
                    for(int j=0;j<len;j++)Burst(point.x+Sin(.14f*j),point.y+j,1.96f-j/len,.49f);
                }
                var pixels=new byte[deposit.Length];
                for(int i=0;i<pixels.Length;i++){
                    float m=deposit[i];
                    float paint=1-Exp(-m);
                    if(m<.51f&&R()<m*.69f)paint+=R(.08f,.59f);
                    pixels[i]=(byte)(255*Clamp01(paint*R(.82f,1.12f)));
                }
                Random.state=seed;
                var mask=new Texture2D(size,size,TextureFormat.R8,true,true){name="Gorge spray",wrapMode=TextureWrapMode.Clamp,anisoLevel=6};
                mask.SetPixelData(pixels,0);mask.Apply();
                if(!studyOnly){
                    const string dest="Assets/Street/GorgeSpray.asset";
                    var oldMask=UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(dest);
                    if(oldMask){
                        UnityEditor.EditorUtility.CopySerialized(mask,oldMask);
                        Object.DestroyImmediate(mask);mask=oldMask;
                    }else UnityEditor.AssetDatabase.CreateAsset(mask,dest);
                }
                V pos=local.MultiplyPoint3x4(p);
                mat.SetVector("_GorgeMark",new Vector4(pos.x,pos.y,pos.z,1/(2.61f*r)));
                mat.SetTexture("_GorgeSpray",mask);
            }
        }
    }
}
