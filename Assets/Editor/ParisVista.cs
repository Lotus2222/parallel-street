using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Balustrade(){
            float y=grade,z=52.06f;
            B(0,y+.064f,z,32,.209f,.387f,0x9a9487,stone);
            B(0,y+.189f,z,32,.071f,.455f,0xb7b0a5,stone);
            for(int j=-7;j<=7;j++){
                float x=j*1.93f;
                B(x,y+.64f,z,.074f,.912f,.079f,soot,rail);
                B(x,y+.343f,z,.123f,.265f,.118f,soot,rail);
                Disc(At(x,y+.986f,z),.078f,.052f,soot,rail,12);
                if(j==7)continue;
                for(int k=0;k<10;k++){
                    float u=x+k*.193f;
                    if(k>0)Thin(u,y+.656f,z,.022f,.757f,.023f,soot);
                    Loop(At(u+.0965f,y+.924f,z),V.right*.092f,V.up*.082f,.011f,soot,12);
                    if(k%2==0)Loop(At(u+.0965f,y+.56f,z),V.right*.093f,V.up*.251f,.012f,soot,16);
                }
            }
            for(int j=0;j<3;j++)B(0,y+(j==0?.31f:j==1?.839f:1.038f),z,27.1f,j==2?.067f:.027f,j==2?.1f:.042f,soot,rail);
            for(int s=-1;s<=1;s+=2){
                StreetSide(s,4.14f,47.48f,52,.717f,.442f,0xb3ac9a,ashlar);
                StreetSide(s,4.14f,47.48f,52,.82f,.547f,0xd0ccc1,stone);
                LampParis(P(3.246f*s,50.356f,-.019f),1.19f);
                // End walls and a worn two-line ad visible on the uphill return.
                float end=s<0?47.6f:48.2f,x=s*(s<0?7.31f:7.45f);
                float h=G((end+(s<0?41.8f:42.8f))*.5f);
                if(s<0){
                    Thin(x,h+6.839f,end+.02f,5.994f,3.041f,.081f,0xa6a6a6,wall);
                    SignParis(24,x,h+7.456f,end+.068f,5.86f,1.217f);
                    SignParis(25,x,h+6.178f,end+.068f,5.86f,1.339f);
                }
                for(int j=0;j<2;j++){
                    float u=x-1.078f+j*2.818f;
                    Pane(u,h+1.911f,end+.04f,1.039f,1.603f,2,3,0x676764,0x393939);
                    B(u,h+1.068f,end+.092f,1.308f,.142f,.331f,0xc7bfac,stone);
                }
                Tube(At(x+2.966f,grade,end+.1f),At(x+2.966f,h+(s<0?12.51f:6.69f),end+.1f),.068f,pewter,zinc);
                // The upper street continues behind the parapet.
                for(int i=0;i<5;i++){
                    float u=(15.264f+i*9.21f)*s;
                    int fl=2+i%2;
                    FrontParis(u,grade,45.78f,9.21f,fl,4,Pick(0xdedccf,0xa7a69a),1);
                    float vx=u-1.44f*s;
                    LampParis(P(u+1.83f*s,50.7f),1.04f);
                    LowerTree(P(vx,49.623f),R(4.69f,6.439f),Pick(0x4b5045,0x545545,0x68644c));
                    B(vx,G(49.623f)+.109f,49.623f,2.487f,.384f,1.332f,0x928f81,stone);
                    B(vx,G(49.623f)+.315f,49.623f,2.314f,.046f,1.185f,0x403f36,lawn);
                }
                B(s*35,grade+.16f,z,43,.63f,.392f,0xc5bfb4,stone);
            }
        }
        static void LampParis(V p,float scale){
            V at(float h)=>p+V.up*h*scale;
            Tube(at(0),at(.19f),.215f,soot,rail,12,.196f,true);
            Tube(at(.18f),at(.973f),.161f,soot,rail,12,.121f,true);
            Tube(at(.91f),at(3.314f),.087f,soot,rail,12,.044f);
            foreach(float h in new[]{.901f,1.021f,3.141f,3.244f})Disc(at(h),.134f,.057f,0x302f2c,rail,12);
            Tube(at(3.27f),at(3.374f),.061f,soot,rail,6,.19f);
            Tube(at(3.374f),at(3.901f),.172f,0xe5ddc9,glow,6,.289f,true);
            for(int j=0;j<6;j++){
                V u=Polar(tau*j/6);
                Tube(at(3.355f)+u*.177f,at(3.911f)+u*.302f,.02f,soot,rail,6);
            }
            Tube(at(3.901f),at(4.096f),.368f,soot,rail,6,.118f,true);
            Tube(at(4.084f),at(4.294f),.091f,soot,rail,10,.012f);
        }
        static void Quartier(string id){
            // Continue the elevated pavement around the corners, with a closed
            // facade across its width so it never ends on the sky.
            for(int s=-1;s<=1;s+=2){
                Begin(id+" pavement return "+s,49.1f*s,grade,49.71f,-90*s);
                FrontParis(0,0,0,19.38f,4,6,0xb9b6aa,0);
                Finish();
            }
            Begin(id+" boulevard",0,court,0);
            B(0,.027f,61.25f,294,.073f,8.64f,0x656462,1);
            foreach(int s in new[]{-1,1}){
                float z=61.25f+4.346f*s;
                B(0,.051f,z+2.194f*s,278,.239f,4.335f,0xa29f93,path);
                B(0,.091f,z,275,.216f,.226f,0xbfbbae,stone);
                for(int j=-15;j<=15;j++){
                    Thin(j*5.2f,.067f,61.25f,2.25f,.006f,.073f,0xd6ceba,wall);
                    if(j%3==0)LampParis(At(j*5.2f+5*s,.166f,z+s*.64f),1);
                }
                // Retaining wall below the lookout, with recessed sandstone buttresses.
                for(int j=0;j<11;j++){
                    B(s*(2.25f+j*4.5f),2.24f,52.445f,.592f,4.819f,.73f,0xada796,ashlar);
                    B(s*(2.25f+j*4.5f),4.741f,52.45f,.858f,.233f,.932f,0x938c82,stone);
                }
                for(int k=0;k<5;k++){
                    float x=s*(13.15f+k*11.56f);
                    LowerTree(At(x,.17f,67.194f),R(5.3f,8.1f),Pick(0x434535,0x665e49,0x565441));
                    if(k>0)LowerTree(At(x+3*s,.17f,54.758f),R(5.1f,7.8f),0x5e5c45);
                }
            }
            B(0,4.767f,52.351f,110,.319f,.398f,0xaaa696,ashlar);
            for(int k=-4;k<=4;k++)Thin(-13.31f,.072f,61.25f+.87f*k,2.16f,.011f,.318f,0xdcd7c6,wall);
            Colonne(At(6.961f,.168f,55.061f));
            for(int j=0;j<2;j++){
                float x=-6.57f-3.209f*j;
                for(int s=-1;s<=1;s+=2){
                    B(x+s*.917f,.418f,54.22f,.111f,.532f,.481f,soot,rail);
                    B(x+s*.917f,.856f,53.929f,.077f,.89f,.077f,soot,rail);
                }
                for(int k=0;k<4;k++){
                    Thin(x,.691f,54.014f+k*.124f,2.411f,.068f,.107f,0x5e4f3c,oak);
                    Thin(x,.885f+k*.12f,53.95f,2.411f,.099f,.08f,0x5e4f3c,oak);
                }
            }
            Finish();
            Begin(id+" left bank car",.87f,court+.065f,58.155f);
            Berline(0x282726);
            Finish();
            Begin(id+" station wagon",10.48f,court+.065f,64.398f,180);
            Berline(0xaaa497);
            Finish();
            Begin(id+" passing cab",-92,court+.065f,60.272f);
            Berline(0x55524a);
            group.gameObject.AddComponent<Boulevard>();
            Finish();
            // Leave the roof valley open across the centre. Stagger the second ridge
            // and close the side sight lines well beyond both ends of the lower street.
            for(int s=-1;s<=1;s+=2){
                Begin(id+" distant turn "+s,96.1f*s,court,61.17f,-90*s);
                FrontParis(0,0,0,22.26f,5,7,0xb1b0aa,0);
                Finish(false);
                float end=s==-1?7.45f:6.91f;
                for(int j=0;j<8;j++){
                    float width=R(8.474f,13.2f);
                    float x=(end+width*.5f)*s,z=69.946f+R(.02f,1.87f);
                    end+=width;
                    Begin(id+" shops "+s+" "+j,x,court+.173f,z,180);
                    int floors=j==0?s<0?1:2:j==1?3:Random.Range(1,5);
                    int tint=Pick(0xe9e6dc,0xc3bfb4,0xbdb8ae,0xd5cebe);
                    int shop=j==0?s==-1?4:14:j==1?s<0?10:18:16;
                    if(j<4)Maison(0,width,floors,RoundToInt(width/2.52f),shop,tint,Pick(0x35332f,0x4c4b42),j%3);
                    else FrontParis(0,0,0,width,floors+1,4,tint,-1);
                    Finish();
                }
            }
            Begin(id+" descending alley",0,court,0);
            B(.16f,.066f,79.76f,14.41f,.171f,23.582f,0x918d81,path);
            Station();
            // A line of bollards at the foot of the place.
            for(int j=0;j<9;j++){
                if(j==4||j==5)continue;
                V u=At(-5.22f+1.371f*j,.17f,66.542f);
                Tube(u,u+V.up*.701f,.068f,soot,rail,10,.056f,true);
                Disc(u+V.up*.599f,.069f,.083f,0xd3cec3,rail,10);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<3;j++){
                    float x=s*(6.13f-j*.56f),z=73+j*5.2f;
                    B(x,.451f,z,1.124f,.745f,4.409f,0x9a9585,ashlar);
                    LowerTree(At(x,.78f,z),R(4.61f,6.82f),0x5f5d44);
                }
            }
            Finish();
            for(int layer=0;layer<5;layer++){
                float z=new[]{94,119,157,207,288}[layer];
                float x=-175;
                Begin(id+" ridge "+layer,0,court,z,180);
                while(x<175){
                    float w=R(8.6f,17.6f),u=x+.5f*w;
                    int levels=Random.Range(3,6)+layer;
                    if(Abs(u)<9+layer*7)levels=layer+2;
                    else if(layer==1||layer==2)levels+=Random.Range(0,3);
                    float front=R(-6,4);
                    int shade=Pick(0xb4aea3,0x9a9589,0xebe4d5,0xd2cabe,0xdad7d0);
                    if(layer==0&&Abs(u)<13){
                        MaisonFond(u,front,w,shade);
                    }else FrontParis(u,0,front,w,levels,RoundToInt(w/2.62f),shade,layer);
                    x+=w;
                }
                Finish(layer==0);
            }
            Begin(id+" tower",-3.36f,court-2.6f,301);
            Eiffel();
            Finish(false);
        }
        static void MaisonFond(float x,float z,float w,int col){
            // A low workshops row allows the more distant, uneven ridges to show.
            float y=4.09f;
            Thin(x,y*.5f-.435f,z-4,w,y+.87f,8,col,wall);
            Thin(x,1.831f,z+.137f,w-.221f,3.68f,.291f,0x454442,oak);
            int n=RoundToInt(w/1.77f);
            for(int i=0;i<n;i++){
                float u=x+w*((i+.5f)/n-.5f);
                Pane(u,1.909f,z+.297f,w/n-.164f,2.083f,2,2,0x57514b,0x292826);
            }
            Thin(x,3.227f,z+.275f,w-.091f,.579f,.43f,0x3c3935);
            SignParis(x<0?10:14,x,3.241f,z+.505f,w*.668f,.479f);
            Hip(x,y,z-4,w*.5f,4.147f,1.551f,0x646368);
            Thin(x+w*.342f,5.08f,z-2.98f,.655f,2.44f,1.224f,0x958573,wall);
        }
        static void Station(){
            // An iron Métro stair enclosure on the far pavement.
            float x=1.551f,z=71.836f;
            Thin(x,.249f,z+2.275f,3.661f,.302f,4.572f,0x79756e,stone);
            Thin(x,.402f,z+2.275f,3.167f,.021f,4.581f,0x171717);
            for(int j=0;j<8;j++){
                Thin(x,.415f+j*.032f,z+j*.279f,3.143f,.029f,.094f,0x8d8982,stone);
            }
            for(int s=-1;s<=1;s+=2){
                float u=x+1.714f*s;
                Tube(At(u,.14f,z),At(u,3.994f,z),.082f,soot,rail,12);
                Disc(At(u,.58f,z),.153f,.879f,soot,rail,12);
                Disc(At(u,3.872f,z),.172f,.138f,soot,rail,12);
                Pod(At(u,4.19f,z),.252f,.323f,.252f,milk,glow,14);
                Thin(u,1.404f,z+2.27f,.108f,.086f,4.618f,soot);
                for(int j=1;j<=22;j++)Thin(u,.842f,z+.207f*j,.042f,1.189f,.048f,soot);
                Edge(At(u,2.519f,z),At(x+.828f*s,3.515f,z),.055f,soot);
                Loop(At(x+s*1.46f,3.174f,z),V.right*.216f,V.up*.264f,.028f,soot,14);
            }
            Thin(x,1.404f,z+4.55f,3.465f,.086f,.099f,soot);
            for(int j=-8;j<=8;j++)Thin(x+.192f*j,.848f,z+4.55f,.042f,1.09f,.049f,soot);
            Thin(x,3.553f,z,3.447f,.097f,.146f,soot);
            Thin(x,3.439f,z,2.633f,.786f,.191f,soot);
            Imprint(23,At(x,3.439f,z-.101f),V.right*2.582f,V.up*.742f);
        }
        static void FrontParis(float x,float y,float z,float w,int levels,int bays,int col,int layer){
            float h=levels*2.997f+.963f;
            Thin(x,y+h*.5f-.327f,z-4,w,h+.654f,8,col,wall);
            float roof=y+h;
            Thin(x,roof,z-4,w+.095f,.263f,8.464f,0x827e75,stone);
            float dy=R(1.05f,2.194f);
            int c=Pick(0x3d4042,0x565657,0x717275,0x726f68);
            foreach(int s in new[]{-1,1}){
                V a=At(x,roof,z-4+s*4.246f),b=At(x,roof+dy,z-4+s*3.112f),d=At(x,roof+dy+.787f,z-4),r=V.right*w*.5f;
                Quad(a-r,a+r,b+r,b-r,c,zinc);
                Quad(b-r,b+r,d+r,d-r,Tone(c,1.34f),zinc);
                V g=At(x+s*w*.5f,roof-.01f,z-4);
                Quad(g-V.forward*4.22f,g+V.forward*4.22f,g+At(0,dy,3.112f),g+At(0,dy,-3.112f),col,wall);
                Face(g+At(0,dy,3.112f),g+At(0,dy,-3.112f),g+At(0,dy+.787f,0),col,wall);
                float u=x+s*(w*.5f-.647f),v=z-R(2.069f,6.92f),cap=roof+dy+R(1.476f,3.311f);
                Thin(u,(roof+cap)*.5f,v,.838f,cap-roof,1.68f,0x9b8f81,wall);
                Thin(u,cap,v,1.005f,.239f,1.934f,0x605c5a);
                for(int j=-1;j<2;j++)Thin(u+.273f*j,cap+.38f,v,.175f,.69f,.199f,0x56493e);
            }
            for(int j=0;j<bays;j++){
                float u=x+w*((j+.5f)/bays-.5f);
                if(dy>1.31f){
                    Thin(u,roof+.751f,z-.341f,1.24f,1.373f,1.189f,0x8a8a89,zinc);
                    Thin(u,roof+.738f,z+.262f,.876f,1.084f,.051f,0x363536,pane);
                    Thin(u,roof+1.46f,z-.306f,1.415f,.129f,1.426f,0x444445,zinc);
                }
                for(int k=0;k<levels;k++){
                    float v=y+2.124f+2.993f*k;
                    Thin(u,v,z+.051f,1.183f,1.783f,.127f,Pick(0x373638,0x625f5b,0x2c2b2a,0x888784),pane);
                    if(layer>2)continue;
                    Thin(u,v,z+.145f,.066f,1.78f,.067f,col);
                    Thin(u,v+.395f,z+.146f,1.186f,.061f,.065f,col);
                    Thin(u,v-.94f,z+.17f,1.472f,.126f,.399f,0xbab7b1,stone);
                    if(k==1||k==levels-1){
                        Thin(u,v-.343f,z+.336f,1.313f,.052f,.066f,soot);
                        for(int m=-2;m<=2;m++)Thin(u+.303f*m,v-.615f,z+.336f,.036f,.594f,.053f,soot);
                    }
                }
            }
        }
        static void Eiffel(){
            const int grey=0x262728;
            float[] heights={0,3,6,9,12,15,18,21,24,27,30,34,38,42,46,50,54,58,62,66,70,74};
            float Width(float y)=>1.058f+13.43f*Exp(-y/17.83f)+.018f*(74-y);
            float Rib(float y)=>.37f+2.92f*Exp(-y/26);
            // Laced box girders, with all four faces modelled and open between platforms.
            for(int face=0;face<4;face++){
                V axis=Quaternion.Euler(0,90*face,0)*V.right;
                V deep=Quaternion.Euler(0,90*face,0)*V.forward;
                V Pylon(float y,float dir,float k)=>V.up*y+deep*Width(y)+axis*dir*(Width(y)+k*Rib(y)*.5f);
                for(int s=-1;s<=1;s+=2){
                    for(int j=1;j<heights.Length;j++){
                        float y=heights[j-1],v=heights[j];
                        float r=.086f+.155f*Exp(-y/26);
                        for(int k=-1;k<=1;k+=2){
                            Tube(Pylon(y,s,k),Pylon(v,s,k),r,grey,rail,5);
                            Tube(Pylon(y,s,k),Pylon(v,s,-k),r*.612f,grey,rail,5);
                        }
                        Tube(Pylon(y,s,-1),Pylon(y,s,1),r*.83f,grey,rail,5);
                        if(y>=30)Tube(Pylon(y,s,-1),Pylon(v,-s,-1),r*.875f,grey,rail,5);
                    }
                    V Arch(int k){
                        float t=k*PI/42;
                        float y=4.01f+8.01f*Sin(t);
                        return axis*(s*10.519f*Cos(t))+deep*Width(y)+V.up*y;
                    }
                    for(int j=0;j<21;j++){
                        V u=Arch(j);
                        Tube(u,Arch(j+1),.274f,grey,rail,6);
                        if(j>=6&&j%2==0)Tube(u,axis*V.Dot(axis,u)+deep*Width(15)+V.up*15,.104f,grey,rail,5);
                    }
                }
                foreach(float y in new[]{15f,30f}){
                    Tube(Pylon(y,-1,1),Pylon(y,1,1),.739f,grey,rail,8);
                    for(int i=-6;i<=6;i++){
                        V a=Pylon(y,-1,1),b=Pylon(y,1,1);
                        float u=(i+6)/13f;
                        Tube(V.Lerp(a,b,u),V.Lerp(a,b,u+.075f)+V.up*1.719f,.157f,grey,rail,5);
                        Tube(V.Lerp(a,b,u+.075f),V.Lerp(a,b,u)+V.up*1.719f,.157f,grey,rail,5);
                    }
                }
            }
            foreach(float y in new[]{15f,30f,74f}){
                float w=2*Width(y)+Rib(y)+.97f;
                Thin(0,y,0,w,1.03f,w,grey);
                Thin(0,y+1.72f,0,w-.44f,.45f,w-.44f,grey);
            }
            Tube(V.up*74,V.up*77,.978f,grey,rail,12,.647f);
            Tube(V.up*77,V.up*84,.396f,grey,rail,8,.11f);
            Disc(V.up*79,.73f,.293f,grey,rail,10);
        }
    }
}
