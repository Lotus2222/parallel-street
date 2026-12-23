using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class Orbital
    {
        static void Guideway(Transform root){
            Begin("OR precast beam");
            for(int j=-136;j<136;j++){
                V a=Skyrail.Point(j),b=Skyrail.Point(j+1);
                V across=V.Cross(b-a,V.up).normalized;
                void Beam(float offset,float height,float width,int color,int kind){
                    Box((a+b)*.5f+V.up*offset,(b-a)*.509f,V.up*(height*.5f),across*(width*.5f),color,kind);
                }
                Beam(-.411f,.82f,.748f,pearl,gel);
                Beam(-.157f,.223f,.97f,sea,gel);
                Beam(-.914f,.232f,.57f,ink,gel);
            }
            for(int j=-10;j<=10;j++){
                V p=Skyrail.Point(j*13.784f+3.919f);
                Tube(new V(p.x,-15.41f,p.z),p-V.up*3.015f,.541f,pearl,gel,16,.358f,true);
                Pod(p-V.up*3.268f,.57f,.504f,.5f,pearl);
                for(int s=-1;s<=1;s+=2){
                    V b=Skyrail.Point(p.x+s*2.265f)-V.up*1.121f;
                    Tube(p-V.up*3.436f,b,.37f,pearl,gel,14,.197f,true);
                    Tray(b.x,b.y,b.z,.956f,.259f,1.084f,.125f,sea);
                }
                Tube(p-V.up*4.072f,p-V.up*3.823f,.467f,mango,gel,14);
                Tube(new V(p.x,-13.744f,p.z),new V(p.x,-12.12f,p.z),1.264f,sea,gel,18,.577f,true);
            }
            Finish();
            var rail=root.gameObject.AddComponent<Skyrail>();
            for(int i=0;i<3;i++){
                Begin("OR express "+i);
                int s=1-i;
                float dx=i==1?0:-.411f*s,span=i==1?9.204f:8.34f;
                // Superelliptic car body with a long, sloping observation nose.
                V Point(float t,int v,float expand=1){
                    float a=v*Mathf.PI/20,sy=Mathf.Cos(a),sz=Mathf.Sin(a);
                    float bow=s>0?Mathf.Max(0,t-.471f):s<0?Mathf.Max(0,-t-.471f):0;
                    float end=Mathf.Clamp01(bow/.529f);
                    float taper=Mathf.Sqrt(Mathf.Max(.001f,1-end*end));
                    return new V(dx+t*span*.5f+s*.934f*end,1.476f+1.281f*Mathf.Sign(sy)*Mathf.Pow(Mathf.Abs(sy),.693f)*taper*expand-.289f*end,1.384f*Mathf.Sign(sz)*Mathf.Pow(Mathf.Abs(sz),.679f)*taper*expand);
                }
                for(int j=0;j<42;j++){
                    float a=-1+j/21f,b=-1+(j+1)/21f;
                    for(int k=0;k<40;k++){
                        float y=Mathf.Cos((k+.5f)*Mathf.PI/20);
                        bool nose=s*(a+b)*.5f>.49f;
                        int c=y<-.76f?0x294650:y<-.59f?ivory:y<-.094f?cherry:y<.507f?ink:ivory;
                        bool window=y>=-.094f&&y<.507f&&(!nose||s*(a+b)<1.88f);
                        if(window)c=(j%7==0&&!nose)?0x275458:0x1c3f49;
                        Quad(Point(a,k),Point(b,k),Point(b,k+1),Point(a,k+1),c,window?tint:gel);
                    }
                }
                for(int sign=-1;sign<=1;sign+=2){
                    if(sign*s<=0){
                        float x=dx+sign*span*.5f;
                        Mould(new V(x,1.446f,0),V.forward,V.up,2.507f,2.191f,.286f,.672f,.109f,ink,gel);
                        B(x+.17f*sign,1.427f,0,.239f,1.897f,2.318f,0x283a39);
                    }
                    for(int j=-3;j<=3;j++){
                        float x=j*1.219f;
                        if(s*x>1.677f)continue;
                        B(x,1.832f,sign*1.302f,.061f,.984f,.172f,ivory,gel);
                        if(j%2==0)B(x+.552f,1.449f,sign*1.381f,.741f,.075f,.025f,cream,opal);
                    }
                    Tray(3.31f*sign,.174f,0,1.376f,.346f,1.326f,.231f,gasket);
                    if(s!=0){
                        Pod(new V(4.326f*s,.913f,sign*.589f),.146f,.079f,.173f,s>0?cream:cherry,opal);
                        Pod(new V(4.579f*s,1.178f,0),.127f,.148f,.178f,cherry);
                    }
                }
                Tray(-s*1.224f,2.764f,0,3.174f,.198f,1.028f,.429f,ivory);
                for(int j=-3;j<=3;j++)Tray(-s*1.224f+j*.261f,2.865f,0,.131f,.041f,.727f,.058f,silver,chrome);
                rail.cars[i]=group;
                Finish();
            }
        }
    }
}
