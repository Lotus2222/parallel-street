using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Unlisted
    {
        const float yard=-8.31f;
        static float Hill(float x,float z){
            float ridge=8.91f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(69,101,z));
            float side=Mathf.SmoothStep(0,1,Mathf.InverseLerp(4,31,Mathf.Abs(x)));
            float swell=Mathf.SmoothStep(0,1,Mathf.InverseLerp(58,101,z));
            return yard+ridge+side*(3.7f*Mathf.Sin(x*.079f+z*.043f)+4.2f+2.2f*Mathf.Cos(z*.13f))*
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(69,94,z))+
                swell*Mathf.Max(0,z-112)*.042f*(1+Mathf.Sin(x*.055f+z*.034f));
        }
        static void LowerYard(Transform root){
            Folder("UT   Outside the front door",root);
            Begin("UT   The landing has no ceiling");
            B(0,-6.13f,46.17f,135,4.737f,11.7f,0xbcd6ab,ceramic);
            B(0,-3.86f,52.061f,135,.233f,.287f,white,render);
            for(int i=-14;i<=14;i++){
                float x=i*2.64f;
                B(x,-3.679f,52.049f,.13f,.184f,.227f,0xe5e0ce,render);
                Rod(A(x,-3.7f,52.012f),A(x,-2.729f,52.012f),.041f,jade);
                for(int k=1;k<=3;k++)Rod(A(x,-3.721f+.294f*k,52.012f),A(x+2.64f,-3.721f+.294f*k,52.012f),.021f,k==1?white:jade);
                Rod(A(x,-2.72f,52.012f),A(x+2.64f,-2.72f,52.012f),.046f,0x533122,timber);
            }
            for(int s=-1;s<=1;s+=2){
                B(s*4.21f,-3.501f,49.91f,.546f,1.156f,4.186f,white,render);
                B(s*4.21f,-2.891f,49.91f,.614f,.107f,4.186f,jade,ceramic);
                for(int j=0;j<10;j++){
                    if(j==4)continue;
                    float x=s*(5+j*3.517f);
                    B(x,-6.02f,52.25f,.42f,4.66f,.52f,white,render);
                }
            }
            Finish();
            Begin("UT   Artificial grass");
            V Point(float x,float z)=>A(x,Hill(x,z),z);
            for(int i=-132;i<132;i++)for(int j=46;j<224;j+=2){
                Quad(Point(i,j),Point(i,j+2),Point(i+1,j+2),Point(i+1,j),green,grass);
            }
            B(0,yard-.148f,61.15f,3.22f,.37f,17.17f,0xf6eed7,paving);
            for(int j=0;j<32;j++){
                float z=69.47f+j;
                float top=Hill(0,z+.55f)+.135f;
                B(0,top-.485f,z,3.22f,.967f,1.014f,0xe3e0d0,174);
                B(0,top-.037f,z-.481f,3.256f,.074f,.169f,white,render);
            }
            // The stairs do not start at street level. The entire path is
            // visible from the near guardrail, including its impossible end.
            B(0,.661f,101.71f,6.7f,.283f,2.57f,white,render);
            Finish(false);
            Portal();
            Swing();
            Begin("UT   Flowers outside the fence");
            for(int i=0;i<425;i++){
                float x=(i%2==0?-1:1)*R(1.89f,28),z=R(52.52f,83);
                float r=R(.043f,.118f);
                Daisy(Point(x,z),r*R(1.73f,3.31f),r);
            }
            for(int i=0;i<12;i++){
                float x=(i%2==0?-1:1)*R(7,29),z=R(88,129),s=R(.52f,1.42f);
                Daisy(Point(x,z),s*R(4.7f,7.73f),s);
            }
            Daisy(Point(8,73),4.28f,.97f);
            Daisy(Point(9.5f,71.87f),2.62f,.76f);
            Finish();
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<4;i++){
                    float x=s*(i==0?35:i==1?62:i==2?91:78);
                    float z=i==0?124:i==1?153:i==2?118:76;
                    DistantFlat(s,i,x,z);
                }
            }
        }

        static void Portal(){
            Begin("UT   14 at the end of the path",0,.794f,101,180);
            const float w=4.82f,h=8.81f;
            B(0,h*.5f,-.164f,w,h,.301f,black,voidGlass);
            for(int i=-1;i<=1;i+=2){
                B(i*(w/2+.19f),h/2,0,.415f,h,.426f,0xedeee2,enamel);
                B(i*(w/2+.328f),h/2,.262f,.113f,h,.19f,0xeee3cf,render);
                B(i*(w/2+.011f),h/2,.124f,.114f,h,.11f,0x563722,timber);
            }
            B(0,h+.185f,0,w+.859f,.422f,.548f,white,enamel);
            B(0,h+.358f,.247f,w+1.06f,.174f,.241f,white,render);
            Finish();
            float angle=55;
            Begin("UT   The door was left open",-w/2,.806f,100.7f,180+angle);
            // Hinged at the left jamb, swinging out towards the steps.
            B(-w/2,h/2,0,w,h,.267f,0xbd101d,timber);
            for(int i=0;i<2;i++){
                float y=i==0?1.606f:5.531f,ph=i==0?1.786f:4.491f;
                B(-w/2,y,.166f,w-.925f,ph,.139f,0x8f1017,timber);
                B(-w/2,y,.237f,w-1.19f,ph-.288f,.111f,0xe21625,timber);
            }
            Fourteen(-w/2,6.716f,.343f,1.042f,0xffcf79);
            Rod(A(-w/2,5.53f,.266f),A(-w/2,5.53f,.392f),.112f,brass);
            B(-w/2,2.77f,.193f,1.606f,.305f,.173f,brass,steel);
            B(-w+.461f,4.042f,.18f,.354f,1.16f,.15f,brass,steel);
            Pod(A(-w+.461f,4.211f,.374f),.282f,.282f,.312f,0xdab057,steel);
            Finish();
        }
        static void Swing(){
            Begin("UT   Empty play area",-6.15f,yard,64.64f,19);
            B(0,.016f,0,5.79f,.068f,4.14f,0xbd7a46,paving);
            for(int s=-1;s<=1;s+=2){
                V u=A(2.263f*s,3.1f,0);
                for(int k=-1;k<=1;k+=2)Rod(u,A(2.425f*s,0,1.43f*k),.074f,0xb71718,enamel);
                Rod(A(2.36f*s,.9f,-1.046f),A(2.36f*s,.9f,1.046f),.05f,0xe19d13);
                for(int k=-1;k<=1;k+=2){
                    float x=1.025f*s+k*.397f;
                    Rod(A(x,3.08f,0),A(x,.677f,0),.021f,coal);
                    Rod(A(x-.082f,3.1f,0),A(x+.083f,3.1f,0),.117f,0xd79f13);
                }
                B(1.025f*s,.62f,0,.928f,.12f,.412f,0x28468b,enamel);
            }
            Rod(A(-2.49f,3.1f,0),A(2.49f,3.1f,0),.087f,0x20467f);
            Balloon(A(1.436f,.66f,0),A(1.475f,2.089f,-.533f),.255f);
            Finish();
        }
        static void Daisy(V p,float h,float r){
            V head=p+A(h*.14f,h,0);
            Rod(p,head,r*.039f,0x35621d,enamel);
            V up=V.Lerp(A(0,.379f,.926f),A(0,.992f,.126f),Mathf.SmoothStep(0,1,r*3));
            V right=V.right;
            int count=r>.3f?13:7;
            for(int j=0;j<count;j++){
                float a=j*tau/count;
                V dir=right*Mathf.Cos(a)+up*Mathf.Sin(a);
                V side=right*Mathf.Sin(a)-up*Mathf.Cos(a);
                V q=head+dir*.62f*r;
                float v=r*(count==7?.23f:.104f);
                if(count==7){Quad(head,q-side*v,head+dir*r,q+side*v,0xfffbe6,render);continue;}
                V normal=V.Cross(right,up);
                V Petal(float t,float s){
                    float width=.021f+.109f*Mathf.Pow(Mathf.Sin(t*Mathf.PI),.499f);
                    return head+r*(dir*(.139f+.894f*t)+side*s*width+normal*(.111f*Mathf.Sin(4.9f*t)+s*s*.043f));
                }
                for(int l=0;l<7;l++){
                    float t=l/7f,u=(l+1)/7f;
                    for(int lobe=-1;lobe<1;lobe++)
                        Quad(Petal(t,lobe),Petal(u,lobe),Petal(u,lobe+1),Petal(t,lobe+1),0xfffbe2,render);
                }
            }
            Pod(head-V.Cross(right,up)*r*.046f,r*.29f,r*.28f,r*.18f,0xffb910,enamel,r>.3f?18:6);
            if(count>7){
                for(int s=-1;s<=1;s+=2){
                    V start=V.Lerp(p,head,.342f+.108f*s);
                    V end=start+A(s*1.01f*r,.71f*r,0);
                    V along=V.Lerp(start,end,.55f)-V.forward*.184f*r;
                    for(int k=-1;k<=1;k+=2)
                        Quad(start,along+V.up*(.197f*k*r),end,along,k>0?0x678a19:0x47802e,render);
                }
            }
        }
        static void DistantFlat(int s,int i,float x,float z){
            bool upside=(i==0&&s>0)||(i==1&&s<0);
            float h=2.74f*(7+i);
            float y=upside?h+R(12.9f,15.7f):Hill(x,z)-6;
            Begin("UT   Returning block "+s+"_"+i,x,y,z,180+s*R(6,37));
            group.localRotation*=Quaternion.Euler(0,0,upside?188:s*(i==0?12:-6));
            B(0,h/2,-4.707f,15,h,9.4f,0xead8bc,render);
            B(0,h,-4.73f,15.59f,.424f,9.84f,jade,render);
            B(-3,h+.719f,-5,3.8f,1.38f,4.2f,white,render);
            V pole=A(3,h+3.43f,-1.19f);
            Rod(pole-V.up*3.6f,pole,.086f,coal);
            for(int j=0;j<3;j++)
                Rod(pole-A(1.66f,.413f*j,0),pole+A(1.66f,-.413f*j,0),.05f,coal);
            // The upside-down buildings carry exactly the same domestic details.
            for(int side=-1;side<=1;side+=2){
                B(7.256f*side,h*.5f,.131f,.192f,h,.263f,0x40443e,steel);
                for(int j=0;j<7+i;j++){
                    float level=j*2.74f;
                    B(7.256f*side,level+.721f,.175f,.297f,.111f,.317f,white,ceramic);
                    B(6.08f*side,level+.757f,.174f,2.318f,.132f,.522f,white,ceramic);
                    B(6.08f*side,level+1.764f,.143f,1.787f,.071f,.173f,j==i&&upside?red:white,render);
                    B(7.593f*side,level+1.904f,-1.665f,.192f,.092f,1.689f,white,ceramic);
                }
            }
            B(0,h+.379f,-.271f,15.357f,.572f,.53f,white,render);
            if(upside){
                Rod(A(-3,h+.9f,-4),A(-3,h+3.34f,-4),1.12f,0x5b6e81);
                Rod(A(-3,h+3.3f,-4),A(-3,h+3.5f,-4),1.22f,0x303144);
            }
            for(int j=0;j<7+i;j++){
                float top=1.553f+j*2.74f;
                for(int a=-2;a<=2;a++){
                    float px=a*2.957f;
                    B(px,top,.012f,1.714f,1.561f,.063f,0x1f2652,night);
                    B(px,top,.12f,.086f,1.59f,.204f,white);
                    if(Mathf.Abs(a)==1){
                        B(px,top-.781f,.561f,2.67f,.18f,1.38f,white);
                        B(px,top-.389f,1.197f,2.69f,.742f,.13f,jade,ceramic);
                    }
                }
                for(int a=-1;a<=1;a+=2)for(int k=0;k<3;k++)
                    B(a*7.517f,top,-1.666f-3.06f*k,.09f,1.55f,1.67f,black,night);
            }
            Finish();
        }
    }
}
