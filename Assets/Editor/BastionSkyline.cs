using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Three landmarks with different construction histories. The sight line
            // between the torch, the seven points and the hoist stays free of masonry.
            static void LostCity(){
                const int limestone=0xa99a80,soot=0x4a4540,brick=0x914e39;
                // Narrow stepped telephone exchange. The north corner has fallen out,
                // leaving the switch rooms, roof tank and antenna on the remaining pier.
                Begin("Fort - telephone exchange",-55.09f,-10.32f,148.78f,161);
                group.localRotation*=Quaternion.Euler(4.21f,0,5.61f);
                Slab(new V(1.612f,14.182f,-.881f),8.854f,29.541f,10.397f,0x8c7961,cast);
                Slab(new V(.553f,21.871f,-.91f),5.524f,21.087f,7.644f,limestone,cast);
                Slab(new V(.87f,31.619f,-.887f),3.911f,4.986f,6.413f,0x877461,cast);
                for(int j=0;j<7;j++){
                    float x=-2.661f+j*1.392f;
                    float h=29.523f-.38f*Abs(j-3);
                    Beam(new V(x,0,4.379f),new V(x,h,4.379f),.437f,limestone,cast);
                    if(j==6)continue;
                    for(int n=0;n<8;n++){
                        if(n==7&&j==0)continue;
                        V a=new V(x+.722f,5.716f+2.974f*n,4.354f);
                        Slab(a,1.091f,2.167f,.166f,soot,darkIron);
                        if((j+n*2)%5==0)Slab(a-Y*.296f,.979f,.152f,.548f,limestone,cast);
                    }
                }
                for(int j=0;j<9;j++){
                    float w=j<5?7.5f:7.378f-1.343f*(j-5);
                    V a=new V(-2.627f-w*.467f,2.916f*j+.461f,-.386f);
                    Slab(a,w,.344f,9.16f,limestone,cast);
                    for(int n=-1;n<=1;n++){
                        V post=a+X*n*w*.412f+Z*4.163f;
                        Beam(post,post+Y*(j>5?R(1.02f,3.437f):2.962f),.367f,0x7b7165,cast);
                    }
                    Slab(a+Y*1.442f-Z*2.83f,w,2.931f,3.483f,0x67554b,cast);
                    if(j<5)Slab(a+Y*.94f+Z*4.29f,w,.976f,.347f,brick,cast);
                }
                for(int j=0;j<6;j++){
                    float h=R(1.122f,4.888f);
                    V a=new V(R(-8.027f,-4.647f),23.634f,R(-2,3));
                    Beam(a-Y*2.89f,a+Y*h,.108f,iron);
                }
                V roof=new V(1.15f,34.111f,-.954f);
                Beam(roof,roof+Y*5.279f,.171f,coal);
                Wire(roof+Y*5,roof+X*2.214f-Y*2.867f,.078f,.056f);
                for(int j=0;j<4;j++)Beam(roof+Y*(4.061f+j*.27f)-X*.78f,roof+Y*(4.061f+j*.27f)+X*.78f,.083f,iron);
                Finish(false);

                // Lower boiler hall on the valley floor, below the exchange.
                Begin("Fort - pump house",-33.65f,-9.814f,128.611f,193);
                Slab(new V(-1.34f,5,-.177f),12.415f,10.863f,6.481f,brick,cast);
                for(int i=0;i<4;i++){
                    V b=new V(-6.76f+i*3.078f,10.229f,-.214f);
                    PlainBox(b+Y*.765f+X*1.339f,X*1.617f+Y*.892f,Y*.13f,Z*3.498f,soot,steel);
                    Slab(b+Y*.75f+X*2.886f,.137f,1.747f,6.896f,iron);
                    Slab(b-Y*2.153f+X*1.271f+Z*3.344f,2.397f,2.371f,.24f,0x4c403a,darkIron);
                }
                V stack=new V(4.387f,0,-1.73f);
                Tube(stack,stack+Y*19.103f,1.224f,0x986350,cast,14,.74f,true);
                for(int i=0;i<3;i++){
                    V q=stack+Y*(14.31f+1.774f*i);
                    Tube(q,q+Y*.795f,.936f-i*.05f,0xc4ab85,cast,14);
                }
                Slab(new V(-.266f,4.699f,3.143f),5.681f,5.751f,.262f,iron,darkIron);
                Finish(false);

                // Curved motor lodge on the old exit ramp. The burnt ends of the
                // cantilevered decks stop at different angles around the stair core.
                Begin("Fort - motor lodge",58.667f,-9.938f,149.163f,205);
                group.localRotation*=Quaternion.Euler(-4,0,-12.306f);
                Tube(-Y,Y*22.619f,5.027f,0x777264,cast,27,-1,true);
                Slab(new V(7.816f,10.94f,-.427f),10.749f,22.914f,9.577f,0x9e8b71,cast);
                for(int j=0;j<7;j++){
                    float h=3.119f+j*3.237f;
                    V center=Y*h;
                    Slab(center+X*8.982f,9.338f,.416f,11.954f,limestone,cast);
                    for(int n=0;n<3;n++){
                        if(j==6)break;
                        Slab(center+X*(6.622f+n*2.457f)+Y*1.476f+Z*4.453f,1.921f,2.424f,.171f,soot,darkIron);
                    }
                    int broken=j==6?6:j==5?3:j==4?1:0;
                    for(int i=2+broken;i<22;i++){
                        float theta=i*tau79/22;
                        V d=Rad(theta),e=Rad(theta+tau79/22),t=(d+e).normalized;
                        V mid=center+t*5.712f;
                        PlainBox(mid,(e-d)*3.531f,Y*.213f,t*1.442f,limestone,cast);
                        if(i%2==0)Beam(mid,mid+Y*(j<6?3.294f:R(.48f,1.763f)),.267f,limestone,cast);
                        if(j<6){
                            Quad(center+d*5.133f,center+e*5.133f,center+e*5.133f+Y*2.894f,center+d*5.133f+Y*2.894f,soot,darkIron);
                            if(j<4||i%3==0)PlainBox(mid+t*1.192f+Y*.713f,(e-d)*3.54f,Y*.616f,t*.131f,brick,cast);
                        }
                    }
                }
                V crown=new V(7.344f,22.562f,.59f);
                for(int s=-1;s<=1;s+=2){
                    V toe=crown+X*4.287f*s;
                    Beam(toe,toe+Y*4.562f,.183f,iron);
                    Beam(toe-Z*3.182f,toe+Y*4.562f,.164f,rust);
                }
                Sign(crown+Y*3.52f+Z*.117f,"MOTEL",10.296f,2.863f,0x813528,0xe4c698);
                Finish(false);
            }
        }
    }
}
