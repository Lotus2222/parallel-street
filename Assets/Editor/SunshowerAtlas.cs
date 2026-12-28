using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector2;

public static partial class BuildLane {
    // Four cutouts grown from strokes, in local branch coordinates. The same
    // silhouettes are sampled in the camera, shadow and sun visibility passes.
    static Texture2D FoliageAtlas(){
        const int tile=512,size=tile*2;
        var data=new Color32[size*size];
        var state=Random.state;
        Random.InitState(198711);
        int offset=0;
        P Dir(float t)=>new P(Sin(t),Cos(t));
        void Stroke(P a,P b,float r,float tip,float value){
            P dir=b-a;
            float len=dir.magnitude;
            if(len<.05f)return;
            dir/=len;
            int x0=Max(2,FloorToInt(Min(a.x,b.x)-r-1)),x1=Min(tile-3,CeilToInt(Max(a.x,b.x)+r+1));
            int y0=Max(2,FloorToInt(Min(a.y,b.y)-r-1)),y1=Min(tile-3,CeilToInt(Max(a.y,b.y)+r+1));
            byte shade=(byte)Clamp(value*255,0,255);
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                float t=Clamp((x-a.x)*dir.x+(y-a.y)*dir.y,0,len);
                float u=x-a.x-dir.x*t,v=y-a.y-dir.y*t;
                float radius=r+(tip-r)*(t/len);
                float coverage=Clamp01(radius+.52f-Sqrt(u*u+v*v));
                if(coverage<=0)continue;
                int j=offset+y*size+x;
                data[j]=new Color32(shade,shade,shade,(byte)Max(data[j].a,255*coverage));
            }
        }
        void Spray(P p,float yaw,float len,int level){
            P d=Dir(yaw);
            Stroke(p,p+len*d,level*2.4f+.85f,.6f,level==2?.38f:.54f);
            int count=level==2?14:level==1?9:13;
            for(int i=0;i<count;i++)for(int s=-1;s<=1;s+=2){
                float f=(i+R(.16f,.77f))/count;
                P q=p+d*(f*len);
                float a=yaw+s*R(.38f,1.12f)*(1.14f-.42f*f);
                if(level>0)Spray(q,a,len*(1.08f-f)*R(.29f,.543f)+8,level-1);
                else Stroke(q,q+Dir(a)*R(5,17),R(.95f,1.77f),.19f,R(.44f,.98f));
            }
        }
        Spray(new P(256,5),0,461,2);
        offset=tile;
        for(int j=0;j<28;j++){
            float a=j*2.39996f,r=Sqrt((j+.5f)/28f);
            P p=new P(256,219)+Dir(a)*(185*r);
            float sizeLeaf=R(39,69),yaw=a+R(-.75f,.75f);
            float hue=R(.44f,.92f);
            Stroke(new P(256,90),p,1.37f,.62f,.36f);
            for(int k=-3;k<=3;k++){
                P v=Dir(yaw+k*.496f)*(sizeLeaf*(1-.12f*Abs(k)));
                P b=new P(v.y,-v.x);
                Stroke(p+v*.43f,p+v,sizeLeaf*.147f,.22f,hue);
                Stroke(p+v*.43f,p,sizeLeaf*.147f,3,hue*.82f);
                for(int u=1;u<6;u++){
                    float t=.1f+u*.105f;
                    P o=p+v*t;
                    for(int side=-1;side<=1;side+=2)
                        Stroke(o,o+v*.135f+b*(.181f*side*(1-t)),1.52f,.2f,hue*(side>0?1.12f:.88f));
                }
                Stroke(p,p+v*.89f,.92f,.22f,hue*1.24f);
            }
        }
        offset=tile*size;
        Stroke(new P(256,5),new P(256,502),5,.68f,.88f);
        for(int s=-1;s<=1;s+=2)for(int i=0;i<25;i++){
            float t=i/25f;
            P p=new P(256,45+t*435+s*4);
            P v=Dir(s*(1.23f-t*.58f))*(195*Pow(1-t,.56f)*R(.88f,1.07f));
            Stroke(p,p+v,4,1.05f,.82f);
            for(int j=0;j<17;j++)for(int k=-1;k<=1;k+=2){
                P q=p+v*(j/17f);
                Stroke(q,q+Dir(s*(1.13f-.47f*t)+k*.69f)*R(10,18),4.65f,.72f,R(.53f,1));
            }
        }
        offset+=tile;
        for(int k=0;k<97;k++){
            float t=k*2.39996f;
            P d=Dir(t),p=new P(256,243)+d*Sqrt((k+.45f)/97f)*193;
            P v=Dir(t+R(-.82f,.82f))*R(42,91);
            float r=R(7,15),c=R(.39f,.98f);
            P stem=new P(256,39);
            Stroke(stem,p,1.29f,.76f,c*.622f);
            Stroke(p,p+v*.47f,r,.67f,c);
            Stroke(p,p-v*.49f,r,2,c*.834f);
            Stroke(p-v*.49f,p+v*.43f,1.15f,.46f,c*1.18f);
        }
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=4};
        tex.SetPixels32(data);tex.Apply();
        if(!studyOnly)StoreLight(ref tex,"Sunshower leaves");
        Random.state=state;
        return tex;
    }
}
