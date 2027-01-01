using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public static partial class BuildLane {
 static partial class Trio {
  public static partial class Spore {
    const int stalk=1131,cap=1132,gills=1133,disc=1134;
    static V Circle(float a)=>new V(Cos(a),0,Sin(a));
    // UV1 records the offset from each actual mushroom skirt to its
    // folded shape. Stems never move away from their foothold.
    static readonly System.Collections.Generic.List<Vector4> folds=new System.Collections.Generic.List<Vector4>();
    static void FinishCaps(){
        Finish();
        var mesh=group.GetComponent<MeshFilter>().sharedMesh;
        mesh.SetUVs(1,folds);
        folds.Clear();
        if(!studyOnly)UnityEditor.EditorUtility.SetDirty(mesh);
    }
    static void Fungi(){
        folds.Clear();
        // Tall individuals signal each gap between the buildings. The smallest
        // parasol caps appear in rings where the dirt breaks through the flags.
        int[] skin={0xf26538,0xed3666,0x1dbbae,0xffb41a,0xb769e4,0x459ee6,0xf8af93,0xe9dcc4};
        for(int s=-1;s<=1;s+=2){
          Begin("Spore - mycelium "+s);
          for(int i=0;i<43;i++){
            float z=-13+1.54f*i+R(-.54f,.54f);
            if(s==1&&z>2&&z<6.3f||z>15&&z<22.7f)continue;
            float x=R(2.83f,3.76f);
            bool big=(i==1||i==16||i==24||i==31||i==37||i==41);
            if(big){
                float hh=z>48?R(2.8f,4.3f):R(3.21f,6.58f);
                Parasol(Soil(s*(x+.57f),z,-.09f),hh,R(1.45f,2.7f),skin[(i+(s+1)*3)%6],i%3,true);
            }
            int c=skin[Random.Range(0,skin.Length)];
            float h=R(.42f,1.66f)*(z<10||z>27&&z<33?.52f:1);
            int n=Random.Range(4,10);
            for(int j=0;j<n;j++){
                float ht=h*Pow(.77f,j)+R(.034f,.13f);
                float xx=Max(2.34f+ht*.36f,x+R(-.65f,.53f));
                Parasol(Soil(s*xx,z+R(-.86f,.87f),-.036f),ht,ht*R(.32f,.59f),j>4?0xffd5a6:c,i%4,ht>.92f);
            }
          }
          for(int i=0;i<61;i++){
            float z=R(52.1f,74),x=(z>62?R(11.8f,18):R(4.31f,16))*s;
            float h=R(.4f,2.4f);
            if(s>0&&x<10&&z<60)h*=.55f;
            if(z<62&&Abs(x+.53f*(z-51))<1.32f)continue;
            if(i%10==0){h=R(4,9);x=s*R(12.5f,17);}
            Parasol(Soil(x,z,-.12f),h,h*R(.31f,.54f),Pick(skin),i%4,false);
          }
          FinishCaps();
        }
        Begin("Spore - return gate");
        for(int j=0;j<40;j++){
            float x=R(-12,12),z=R(-24,-15.5f),h=R(1.3f,10.8f);
            Parasol(Soil(x,z,-.23f),h,h*R(.21f,.52f),Pick(skin),j%4,false);
        }
        FinishCaps();
    }
    static void Parasol(V p,float h,float r,int col,int type,bool fine){
        float drift=R(0,2*PI);V d=Circle(drift);
        float bend=R(.027f,.16f)*h;
        V Tip(float u)=>p+d*(bend*(u+.38f*Sin(5.1f*u)))+sy*(h*u);
        V centre=Tip(1);
        Q tilt=Q.Euler(R(-16,16),R(0,360),R(-18,18));
        float wobble=R(0,6);
        int segments=fine?44:16;
        V prev=p;float prevRad=r*.237f;
        for(int k=1;k<=5;k++){
            float u=k*.2f;V next=Tip(u);
            float rad=r*(.086f+.144f*Pow(1-u,3)+.057f*Pow(u,4));
            Tube(prev,next,prevRad,Tone(0xf4cea1,.51f+.43f*u),stalk,fine?12:7,rad);
            if(k==4)Tube(next-sy*(r*.076f),next+sy*(r*.04f),r*.233f,0xf5e0ce,stalk,12,r*.112f);
            prevRad=rad;prev=next;
        }
        int firstCap=pts.Count;
        float peak=type==0?.68f:type==1?1.36f:type==2?.132f:.49f;
        float lift=type==2?.51f:type==1?-.14f:.1f;
        V EdgePoint(float a,float f,float y){
            float k=1+.045f*Sin(a*3+wobble)+.024f*Sin(a*7+wobble);
            return centre+tilt*(r*(Circle(a)*f*k+sy*(y+(.064f*Sin(5*a)+.025f*Sin(11*a+wobble)+.015f*Sin(16*a+3*wobble)+lift)*f*f)));
        }

        int rings=fine?9:5;
        void Ring(int row,float rho,float y,float ang,int color,int tag){
            int id=pts.Count;
            for(int j=0;j<=segments;j++){
                float a=2*PI*j/segments;
                V dir=tilt*(Circle(a)*Sin(ang)+sy*Cos(ang));
                Pt(EdgePoint(a,rho,y),dir,color,tag,rho);
                ids[pts.Count-1]=new Vector2(tag+.25f*j/segments,rho);
                int t=id+j;
                if(row>0&&j>0){
                    Tri(t-segments-2,t-1,t);Tri(t-segments-2,t,t-segments-1);
                }
            }
        }
        for(int k=0;k<=rings;k++){
            float a=k*PI*.5f/rings;
            Ring(k,Sin(a),peak*Cos(a),a,Tone(col,.74f+.32f*Sin(a)),cap);
        }
        Ring(rings+1,.993f,-.037f,1.86f,0xffd999,cap);
        Ring(0,.993f,-.037f,2.21f,0xffdea2,gills);
        Ring(1,.54f,-.014f,2.98f,0xfab990,gills);
        Ring(2,.11f,.074f,2.94f,0xffe5a8,gills);
        if(fine)for(int j=0;j<42;j++){
            float a=2*PI*j/42;
            V outer=EdgePoint(a,.988f,-.032f),mid=EdgePoint(a,.54f,-.091f),stem=EdgePoint(a,.12f,.071f);
            Face(outer,mid,stem,j%2==0?0xf0a673:0xf9c481,gills);
            if(h>3&&R()<.31f){
                V tip=outer-sy*R(.18f,.84f);
                Tube(outer,tip,.008f,0xffdc88,lamp,4,.004f);
                Tube(tip,tip-sy*.106f,.032f,0xffda61,lamp,7,.006f,true);
            }
        }
        float phase=.09f+.34f*(1+Sin(p.x*17+p.z*4))*.5f;
        while(folds.Count<firstCap)folds.Add(Vector4.zero);
        for(int j=firstCap;j<pts.Count;j++){
            V localCap=Quaternion.Inverse(tilt)*(pts[j]-centre);
            float skirt=Clamp01(new Vector2(localCap.x,localCap.z).magnitude/r);
            V delta=tilt*new V(-.57f*localCap.x,-r*.53f*skirt*skirt,-.57f*localCap.z)*(fine?.66f:1);
            folds.Add(new Vector4(delta.x,delta.y,delta.z,phase));
        }
    }
    static void Garlands(){
        // Complementary drifts: white amaryllis, saffron, claret and pink poppy.
        int[] petals={0xffeed9,0xffd193,0xff2951,0xc71143,0xff8841,0xfcc628,0xff67ad,0xfffcdf,0x928aff};
        for(int bed=0;bed<6;bed++){
            Begin("Spore - flowerbeds "+bed);
            bool road=bed<2;
            int patches=road?85:98;
            for(int i=0;i<patches;i++){
                float x,z;
                if(road){
                    x=R(2.19f,3.53f)*(bed==0?-1:1);z=R(-13,52);
                    if(x>0&&z>2.7f&&z<6.4f||z>15&&z<22.7f)continue;
                }else{
                    x=R(-13,13);z=bed==2?R(52.3f,56.4f):bed==3?R(56,59.3f):bed==4?R(59.28f,62.9f):R(62.7f,65.8f);
                }
                int col=Pick(petals);
                float ht=R(.23f,.69f)*(road?.81f:1);
                for(int k=0;k<(road?8:15);k++){
                    float u=x+R(-.53f,.53f),v=z+R(-.46f,.46f);
                    float h=ht*R(.63f,1.42f);
                    if(v>54&&v<61&&Abs(u+.53f*(v-51))<1.04f)h*=.26f;
                    V foot=Soil(u,v,-.087f);
                    V head=foot+Circle(R(0,2*PI))*R(.035f,.17f)+sy*h;
                    float r=R(.052f,.14f)*(road?.74f:v<54.1f?.73f:1.04f);
                    if(road&&Abs(u)<1.92f)continue;
                    int green=Pick(0x32634c,0x598640,0x59723b,0x254e3a);
                    var normal=new V(R(-.65f,.65f),R(.45f,1),R(-1.24f,.25f)).normalized;
                    Face(foot-sx*.011f,head,foot+sx*.011f,green,1102);
                    for(int l=0;l<3;l++){
                        V d=Circle(k*13+l*2.1f)*h*.39f;
                        V m=V.Lerp(foot,head,.39f)+d*.67f;
                        V side=V.Cross(sy,d)*.29f;
                        Face(foot,m+side,m+d*.67f+sy*.14f,green,1102);
                        Face(foot,m+d*.67f+sy*.14f,m-side,Tone(green,1.31f),1102);
                    }
                    Q q=Q.FromToRotation(sy,normal);
                    int n=6+i%4;
                    float centreSize=(i%3==0?.23f:.19f);
                    int bronze=i%3==0?0x9e4719:0xfbba37;
                    V pistil=head+normal*r*.12f;
                    bool close=road||v<57;
                    for(int j=0;j<n;j++){
                        float a=j*2*PI/n;
                        V ray=q*Circle(a)*r;
                        V edge=q*Circle(a+PI*.5f)*r*(.64f-.038f*n);
                        V far=head+ray+normal*(r*R(.15f,.55f));
                        V wing=far-ray*.36f+normal*r*.056f;
                        int tone=Tone(col,R(.83f,1.16f));
                        if(close) {
                            int start=pts.Count;
                            V curl=normal*r*.061f;
                            Pt(head,normal,Tone(tone,.49f),1130);
                            Pt(wing+edge,(normal+edge.normalized*.31f).normalized,tone,1130);
                            Pt(far-.083f*ray+.71f*edge+curl,normal,Tone(tone,1.14f),1130);
                            Pt(far-curl*.07f,normal,Tone(tone,1.09f),1130);
                            Pt(far-.083f*ray-.71f*edge+curl,normal,Tone(tone,1.14f),1130);
                            Pt(wing-edge,(normal-edge.normalized*.34f).normalized,tone,1130);
                            for(int h0=1;h0<=4;h0++)Tri(start,start+h0,start+h0+1);
                        }else Quad(head,wing+edge,far,wing-edge,tone,1130);
                        Face(pistil+normal*r*.086f,pistil+ray*centreSize,pistil+q*Circle((j+1)*2*PI/n)*r*centreSize,Tone(bronze,.91f+.23f*Cos(a)),1130);
                    }



                }
            }
            Finish();
        }
    }
    static void SolarDisc(){
        Begin("Spore Choir - Solstice");
        V p=new V(0,3.16f,73.61f);
        const int n=144;
        for(int j=0;j<n;j++){
            float a=j*2*PI/n,b=(j+1)*2*PI/n;
            V Rad(float f)=>sx*Cos(f)+sy*Sin(f);
            Face(p,p+Rad(a)*8.4f,p+Rad(b)*8.4f,0xffbc31,disc);
            V tip=p+Rad((a+b)*.5f)*(j%2==0?10.62f:9.1f);
            Face(p+Rad(a)*8.37f,tip,p+Rad(b)*8.37f,j%2==0?0xffb02e:0xff5774,1153);
        }
        Finish(false);
    }
    static void AirSeeds(){
        Begin("Spore - pollen");
        for(int i=0;i<4100;i++){
            float z=R(-13,76),x=R(-12.6f,12.6f),h=R(.19f,13);
            var p=Soil(x,z,h);
            float r=R(.004f,.022f);
            int c=Pick(0xffefa5,0xffc878,0xe3ff9e,0xfffae8);
            Quad(p-sx*r,p+sy*r*1.38f,p+sx*r,p-sy*r*1.38f,c,1135);
        }
        Finish(false);
    }
  }
 }
}
