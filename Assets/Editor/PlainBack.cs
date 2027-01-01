using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void BackStreet(){
            // Keep the closed gate just behind the shared uphill stop.
            Begin("PN Workers compound",0,G(-14),-14.205f);
            B(0,-.151f,-16.01f,59,.27f,32.713f,pnShale,Mason);
            for(int s=-1;s<=1;s+=2){
                B(s*8.96f,.911f,-.089f,13.967f,2.337f,.381f,0x975745,Brick);
                B(s*8.965f,.112f,-.068f,13.943f,.613f,.461f,0x737267,Mason);
                B(s*8.97f,2.086f,-.071f,13.956f,.104f,.489f,pnCream,Mason);
                for(int i=0;i<5;i++){
                    float x=(2.237f+3.069f*i)*s;
                    B(x,1.025f,-.066f,.536f,2.697f,.598f,0x985345,Brick);
                    B(x,2.376f,-.067f,.642f,.122f,.685f,pnShale,Mason);
                    B(x,2.47f,-.067f,.518f,.09f,.571f,pnCream,Mason);
                }
                B(1.012f*s,.993f,.023f,1.981f,1.746f,.116f,pnTeal,Steel);
                for(int k=0;k<15;k++){
                    float x=(.088f+.132f*k)*s;
                    B(x,.992f,.092f,.042f,1.674f,.046f,0x366666,Steel);
                    B(x,1.979f,.058f,.024f,.433f,.032f,pnIron,Steel);
                    if(k%2==0)Tube(new V(x,2.20f,.057f),new V(x,2.291f,.057f),.045f,pnIron,Steel,5,.003f);
                }
                for(int k=0;k<4;k++)
                    B(1.011f*s,new[]{.159f,.983f,1.805f,2.161f}[k],.116f,2.021f,.071f,.046f,0x243e3e,Steel);
                for(int k=0;k<2;k++){
                    B(s*(.042f+1.877f*k),1.15f,.118f,.079f,2.114f,.068f,pnIron,Steel);
                    B(s*1.879f,.366f+1.17f*k,.149f,.398f,.061f,.064f,pnShale,Steel);
                }
                B(s*.155f,1.106f,.163f,.043f,.379f,.092f,pnChrome,Steel);
                PnLoop(new V(s*1.012f,1.336f,.161f),X*.244f,Y*.244f,.017f,pnShale,16);
                for(int j=0;j<8;j++){
                    float t=PI*j/4;
                    V hub=new V(s*1.012f,1.336f,.161f),d=X*Cos(t)+Y*Sin(t);
                    Edge(hub+d*.063f,hub+d*.244f,.018f,pnShale,Steel);
                }
            }
            B(0,.99f,.203f,.645f,.071f,.054f,0x9a8660,Steel);
            B(-.102f,.931f,.23f,.115f,.147f,.062f,0x867847,Steel);
            B(-2.314f,1.47f,.271f,.123f,.292f,.092f,pnIron,Steel);
            B(-2.314f,1.508f,.322f,.084f,.109f,.024f,pnChrome,Steel);
            // Letterboxes beside the entrance.
            B(3.612f,1.307f,.159f,1.562f,.894f,.159f,0x535e5e,Steel);
            for(int i=0;i<4;i++)for(int j=0;j<3;j++){
                float x=3.061f+i*.366f,y=1.038f+j*.269f;
                B(x,y,.251f,.352f,.251f,.054f,j==1&&i==2?0xabaaa6:0x839592,Steel);
                B(x,y+.054f,.283f,.244f,.026f,.014f,pnJoint,Steel);
                B(x-.048f,y-.045f,.284f,.181f,.066f,.011f,pnCream,Steel);
                B(x+.113f,y-.045f,.286f,.031f,.032f,.019f,pnJoint,Steel);
            }
            // Close the alley behind the bank. Leave a view of the high floors.
            B(-10.48f,1.524f,2.301f,8.988f,4.35f,4.02f,0x9a6d54,Brick);
            B(-10.48f,3.711f,2.301f,9.243f,.173f,4.168f,pnShale,Mason);
            Finish();

            void CourtRow(int row,float x,float z,float yaw,int count,int levels,int c){
                Begin("PN Residence "+row,x,1.002f,z,yaw);
                float width=3.091f*count,h=levels*3.014f+.471f;
                B(0,h*.5f-.573f,-4,width,h+1.146f,8,c,row==0?Brick:Mason);
                B(0,h,-4,width+.346f,.229f,8.42f,pnShale,Mason);
                B(-2,h+.841f,-3,4.7f,1.971f,3.63f,pnCream,Mason);
                B(-2,h+1.884f,-3,4.962f,.153f,3.82f,pnShale,Mason);
                for(int i=0;i<count;i++){
                    float at=(i-(count-1)*.5f)*3.091f;
                    if(i%3==0){
                        B(at+1.407f,h*.5f,.11f,.147f,h,.121f,pnShale,Steel);
                        V a=new V(at,h,-1.367f);
                        Tube(a,a+Y*2.735f,.033f,pnShale,Steel,6);
                        Edge(a+Y*2.437f-X*.852f,a+Y*2.437f+X*.852f,.031f,pnShale,Steel);
                        for(int n=-2;n<=2;n++){
                            V t=a+Y*2.437f+X*n*.347f;
                            Edge(t-Z*.421f,t+Z*.421f,.021f,pnShale,Steel);
                        }
                    }
                    for(int j=0;j<levels;j++){
                        float y=1.796f+j*3.014f;
                        bool lit=(i*17+j*7+row*3)%19==2&&row==2;
                        bool bay=i%3==1&&j>0;
                        float depth=bay?.811f:.117f;
                        if(bay){
                            B(at,y-.412f,.365f,2.73f,2.502f,.741f,pnCream,Tile);
                            B(at,y+.823f,.358f,2.875f,.141f,1.066f,pnShale,Mason);
                        }
                        PnWindow(at,y,depth,bay?2.523f:1.916f,1.505f,bay?4:2,pnShale,lit);
                        B(at,y-.799f,depth,2.23f,.091f,.292f,pnCream,Mason);
                        if(!bay&&(i+j)%3==2){
                            B(at+.377f,y-1.205f,.199f,.841f,.53f,.41f,pnChrome,Steel);
                            Tube(new V(at+.421f,y-1.205f,.416f),new V(at+.421f,y-1.205f,.443f),.195f,pnShale,Steel,12,-1,true);
                        }
                    }
                }
                Finish(false);
            }
            CourtRow(0,-6.6f,-23.84f,0,6,4,0x996452);
            CourtRow(1,12.1f,-29.38f,-9,6,5,0xbaafa1);
            CourtRow(2,-12.4f,-42.3f,4,9,7,0xaea28d);
            CourtRow(3,12.24f,-48.4f,-7,7,7,0x777b79);
            PnGrid();
        }
        static void PnGrid(){
            Begin("PN Distribution");
            V[] poles={
                P(3.725f,-12.1f),P(3.36f,-2.239f),P(3.422f,11.856f),
                P(3.945f,22.02f),P(3.945f,24.14f),P(3.951f,35.171f),P(8.39f,48.397f)
            };
            for(int i=0;i<poles.Length;i++){
                V p=poles[i];
                Tube(p-Y*.073f,p+Y*8.647f,.167f,0xa6a198,Mason,12,.107f,true);
                Tube(p,p+Y*.346f,.207f,pnShale,Mason,12,.198f,true);
                for(int j=0;j<4;j++)Tube(p+Y*(.364f+j*.149f),p+Y*(.508f+j*.149f),.173f,
                    j%2==0?0xc4903d:pnJoint,Steel,12);
                for(int j=0;j<2;j++){
                    float y=6.232f+j*1.88f;
                    V a=p+Y*y-X*(i<3?.644f:.141f);
                    Edge(a-X*.461f,p+Y*y+X*.332f,.075f,pnIron,Steel);
                    Edge(p+Y*(y-.382f),a-X*.392f,.049f,pnIron,Steel);
                    for(int k=-1;k<=1;k++){
                        V basePin=a+X*(k*.386f);
                        Tube(basePin,basePin+Y*.241f,.034f,pnIron,Steel,6);
                        for(int ring=0;ring<3;ring++){
                            V q=basePin+Y*(.08f+ring*.052f);
                            Tube(q,q+Y*.039f,.073f,0xb3b5a5,Steel,8,.048f,true);
                        }
                        V pin=basePin+Y*.232f;
                        if(i>0)PnCable(pin,pin+poles[i-1]-poles[i],(p.z-poles[i-1].z)*(.041f+.009f*j),j==0?.013f:.011f);
                    }
                }
                if(i==1||i==2){
                    V a=p+Y*5.13f;
                    B(a.x-.17f,a.y,a.z,.154f,.488f,.37f,pnIron,Steel);
                    PnLoop(a-X*.243f-Y*.389f,Y*.226f,Z*.181f,.024f,pnJoint,14);
                    PnCable(a,new V(i==1?5.479f:6.028f,a.y-.681f,a.z),.383f,.028f);
                }
            }
            V t=(poles[3]+poles[4])*.5f+Y*4.018f;
            void Unit(float x,float y,float z,float w,float h,float d,int c){
                B(t.x+x,t.y+y,t.z+z,w,h,d,c,Steel);
            }
            Unit(0,-.656f,0,1.389f,.153f,2.676f,pnIron);
            Unit(0,0,0,.938f,1.175f,1.497f,0x68817f);
            Unit(0,.608f,0,1.11f,.087f,1.603f,pnChrome);
            for(int s=-1;s<=1;s+=2){
                for(int n=0;n<15;n++)Unit(s*.523f,0,-.646f+n*.092f,.271f,.902f,.043f,pnShale);
                Edge(t+Y*(-.689f)+X*.553f*s,t-Y*1.573f+Z*1.06f*s,.075f,pnShale,Steel);
            }
            for(int i=-1;i<=1;i++){
                V pin=t+Z*.473f*i+Y*.661f;
                Tube(pin,pin+Y*.303f,.046f,pnIron,Steel,7);
                for(int j=0;j<4;j++)Tube(pin+Y*(j*.065f),pin+Y*(j*.065f+.043f),.104f,pnCream,Steel,8,.065f,true);
                PnCable(pin+Y*.294f,poles[4]+Y*6.456f+X*(i*.386f-.141f),.192f,.018f);
            }
            Finish();
        }
    }
}