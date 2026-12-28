using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Expressionism {
        const int stucco=701,wood=702,roof=703,brush=704,glow=705,path=706,wrought=707,backdrop=708,type=709;
        const int soot=0x15131e,carbon=0x272334,pitch=0x100f1a,lead=0x413e50,slate=0x364354,
            pearl=0xede0b6,butter=0xffdf8e,lamp=0xf2c170,oxblood=0x774538,pewter=0x9d9383;
        static V X(float x)=>V.right*x;
        static V Y(float y)=>V.up*y;
        static V Z(float z)=>V.forward*z;
        static V Dir(float a)=>new V(Cos(a),0,Sin(a));
        static void Bar(V a,V b,float w,float t,int c,int k=wood)=>Edge(a,b,w,c,k,t);
        static void LaneHouses(){
            // Frontages are stepped in plan as well as tilted in elevation.
            // Leave clear gaps for two stair alleys and the forked trees.
            Home(1,-10.41f,4.97f,4.13f,8.7f,4.9f,-.65f,.84f,0xa69388);
            Home(1,-3.95f,4.11f,2.13f,5.78f,3.2f,.48f,-.36f,0xb5956f);
            Home(1,3.19f,4.43f,4.72f,7.13f,4.89f,-.88f,1.55f,0xcebc95,true);
            Home(1,12.86f,5.16f,4.27f,6.2f,6.43f,1.19f,.79f,0x938776);
            Home(1,21.04f,4.12f,3.34f,8.47f,3.71f,-.81f,1.69f,0xc19c7b);
            Home(1,30.14f,4.93f,4.46f,7.24f,4.6f,1.03f,-.56f,0xbdb6a3);
            Home(1,39.37f,4.29f,3.68f,5.37f,5.36f,-.69f,1.49f,0x998478);
            Home(1,48.64f,5.38f,4.31f,8.11f,6.45f,1.27f,1.48f,0xc5b694);
            Home(-1,-10.1f,4.24f,4.6f,6.66f,4.18f,.79f,1.27f,0xa3a398);
            Home(-1,-.69f,4.76f,4.09f,8.11f,5.05f,-1.19f,.68f,0xc1b5a1);
            Home(-1,7.25f,4.97f,3.59f,5.19f,4.72f,-.56f,-.28f,0xd0b996);
            Home(-1,15.27f,4.15f,3.54f,7.69f,4.97f,.81f,1.4f,0x989989);
            Home(-1,24.94f,4.87f,3.79f,6.43f,5.18f,-1.14f,1.38f,0xb37f5e);
            Home(-1,33.63f,4.24f,3.81f,8.82f,3.46f,.82f,1.16f,0xbaa988);
            Home(-1,41.87f,5.23f,3.16f,5.46f,4.67f,-.41f,-.44f,0xb8b5a0);
            Home(-1,49.16f,4.17f,3.67f,7.5f,5.59f,.78f,1.53f,0x987d73);
            Begin("DX Alley floors");
            for(int s=-1;s<=1;s+=2){
                Box(P(s*10.2f,19,-1.34f),X(7.5f),Y(1.312f),new V(0,-.072f,1)*34,0x534755,stucco);
                Box(P(s*13,19,1.02f),X(.34f),Y(2.36f),new V(0,-.072f,1)*34,carbon,wood);
            }
            Finish();
        }
        static void Home(int side,float z,float front,float w,float h,float rise,float lean,float outwards,int c,bool home=false){
            string lot=home?"Fourteen":(side>0?"East ":"West ")+RoundToInt(z*10);
            Begin("DX "+lot,side*front,G(z),z,-90*side+R(-3.2f,3.2f));
            float skew=R(-.127f,.127f),apex=w*R(.25f,.69f)*(lean>0?-1:1);
            // Corners move in two axes. Keep a plumb lower reveal so the
            // normal window encounters can use the actual inner panes.
            V F(float u,float y,float depth=0){
                float v=y+skew*u*Max(0,(y-3.2f)/(h-3.2f));
                float t=Max(0,(v-3.2f)/(h-3.2f));
                return new V(u+lean*t,v,depth+outwards*t);
            }
            float bottom=-1.41f;
            V a=F(-w,h),b=F(w,h),peak=new V(apex+lean,h+rise,outwards);
            void Storey(float low,float high,int color){
                V p=F(-w,low),q=F(w,low),u=F(-w,high),v=F(w,high);
                Quad(p,q,v,u,color,stucco);
                Quad(q-Z(6.3f),p-Z(6.3f),u-Z(6.3f),v-Z(6.3f),lead,stucco);
                for(int s=-1;s<=1;s+=2){
                    V j=s<0?p:q,k=s<0?u:v;
                    Quad(j,k,k-Z(6.3f),j-Z(6.3f),Tone(c,s<0?.62f:.47f),stucco);
                    Bar(j+Z(.063f),k+Z(.063f),.165f,.15f,soot);
                    Face(j+X(.009f*s),k+X(.009f*s),j-Z(4.87f)+X(.009f*s),lead,brush);
                    Bar(j,k-Z(4.64f),.16f,.134f,carbon);
                    Bar(k,j-Z(2.3f),.129f,.112f,soot);
                }
            }
            Mass(group.TransformPoint(new V(0,h*.45f,-3)),X(w),Y(h*.55f),Z(3),stucco);
            Storey(bottom,3.2f,c);Storey(3.2f,h,Tone(c,R(.82f,1.09f)));
            Face(a,b,peak,Tone(c,.79f),stucco);
            Face(a-Z(6.3f),b-Z(6.3f),peak-Z(6.3f),lead,stucco);
            V ridge=peak+Z(.68f)+Y(.059f);
            for(int s=-1;s<=1;s+=2){
                V e=s<0?a:b,l=V.LerpUnclamped(peak,e,1.107f)+Z(.68f)+Y(.059f);
                V r=ridge-Z(7.25f),m=l-Z(7.25f);
                Quad(l,ridge,r,m,s<0?0x484150:0x2c2939,roof);
                Quad(l-Y(.17f),ridge-Y(.17f),r-Y(.17f),m-Y(.17f),soot,wood);
                Bar(l,ridge,.226f,.271f,soot);
                Bar(l,m,.233f,.201f,soot);
                Bar(l+Z(.147f)+Y(.037f),ridge+Z(.147f)+Y(.037f),.04f,.039f,pearl);
                for(int t=1;t<13;t++){
                    float k=t/14f;
                    V at=V.Lerp(l,ridge,k),end=V.Lerp(m,r,k);
                    Face(at+Y(.023f),at+Y(.112f),V.Lerp(at,end,R(.3f,.97f))+Y(.041f),Pick(lead,soot,carbon),brush);
                }
                Face(e+Z(.044f),peak+Z(.044f),e-X(s*w*.58f)+Z(.044f),s<0?lead:soot,brush);
            }
            V flue=V.Lerp(ridge,a,.44f)-Z(R(1.4f,4.4f)),top=flue+Y(rise*.56f)+X(lean*.71f);
            Bar(flue-Y(2.22f),top,.544f,.66f,0x4b3540);
            Bar(top,top+Y(.224f),.81f,.83f,carbon);
            Bar(top+Y(.18f),top+Y(.27f),.862f,.88f,pewter);
            V railL=F(-w,3.2f,.13f),railR=F(w,3.2f,.13f);
            Bar(railL,railR,.211f,.235f,carbon);
            Bar(railL+Y(.117f),railR+Y(.117f),.037f,.261f,pearl);
            // Blocks of black distemper painted straight onto the flats.
            int sign=lean>0?1:-1;
            for(int j=0;j<2;j++){
                float high=j==0?3.2f:h,low=j==0?-.68f:3.2f;
                V l=F(-sign*w,low,.018f),r=F(sign*w,low,.018f);
                V n=F(-sign*w,high,.018f),m=F(sign*w,high,.018f);
                Face(l,n,V.Lerp(r,l,j==0?.28f:.76f),j==0?0x423948:lead,brush);
                Face(m,n,V.Lerp(l,r,j==0?.42f:.87f)+Z(.011f),Tone(c,.52f),brush);
                Face(r+Z(.022f),m+Z(.022f),V.Lerp(n,l,.64f)+Z(.022f),0x6a5550,brush);
                for(int k=0;k<9;k++){
                    float t=R(.04f,.82f);
                    V p=V.Lerp(n,m,t)+Z(.045f);
                    Face(p,p+X(R(.017f,.087f)),V.Lerp(p,l,R(.28f,.93f))+Z(.025f),Pick(carbon,pewter,lead),brush);
                }
            }
            float door=home?-.51f:R(-.17f,.17f);
            Door(door,side,z,sign,home);
            if(w>2.4f)for(int s=-1;s<=1;s+=2)Window(F,s*(home&&s>0?3.16f:Max(w*.63f,2.089f)),1.81f,Min(w*.37f,1.59f),1.91f,-s,true,home||R()>.66f);
            int bays=w>3.55f?3:2;
            for(int j=0;j<bays;j++){
                float x=(j-(bays-1)*.5f)*(w*1.83f/bays);
                Window(F,x,h*.5f+1.55f,Min(w*.394f,1.47f),Min(2.61f,(h-3.32f)*.67f),j%2==0?sign:-sign,false,R()<.39f);
            }
            // A canted timber sill and the white return on the corner
            // keep the painted side readable from the opposite direction.
            Bar(F(-w,-.072f*side*-w+.29f,.093f),F(w,-.072f*side*w+.29f,.093f),.117f,.152f,carbon);
            for(int s=-1;s<=1;s+=2){
                V e=s<0?a:b,k=F(w*s,3.2f,0);
                Bar(k-Z(6.1f),k,.143f,.179f,pitch);
                Bar(k-X(-s*.083f),e+X(s*.083f),.049f,.052f,pewter);
                Bar(e,e-Z(6.3f),.194f,.226f,pitch);
                Bar(e-Z(5.86f),k-Z(5.86f),.162f,.218f,pitch);
            }
            V attic=V.Lerp(V.Lerp(a,b,.5f),peak,.36f)+Z(.217f);
            Diamond(attic,.55f,.86f,soot,wood);
            Diamond(attic+Z(.022f),.359f,.647f,R()<.58f?lamp:slate,glow);
            Bar(attic+Z(.055f)-Y(.689f),attic+Z(.055f)+Y(.68f),.061f,.057f,soot);
            Finish();
        }
    }
}
