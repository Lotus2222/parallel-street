using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Fingers curve round the object, with a flared proximal knuckle and a
            // narrower nail bed. Build sections perpendicular to the centreline.
            static void Finger(V a,V b,V c,V d,float width){
                V Point(float v){
                    float t=1-v;
                    return a*(t*t*t)+b*(3*t*t*v)+c*(3*t*v*v)+d*(v*v*v);
                }
                V Shape(float u,float v){
                    V axis=(Point(v+.002f)-Point(v-.002f)).normalized;
                    V x=V.Cross(axis,Y).normalized,y=V.Cross(x,axis);
                    float f=width*(1.109f-.241f*v+.159f*Bell((v-.35f)/.123f)+.1f*Bell((v-.74f)/.092f));
                    float taper=Sqrt(Max(.0001f,1-Pow(Clamp01((v-.851f)/.15f),2)));
                    return Point(v)+f*taper*(x*Cos(tau79*u)+y*.892f*Sin(tau79*u));
                }
                Surface79(Shape,14,20,patina);
                Mould(t=>Shape(.071f+.381f*t,.604f),width*.049f,0x485946,oxide,9);
            }
            static void Tablet(){
                CastGroup("tablet");
                V book=new V(-8.987f,-12.735f,7.793f);
                V v=(-X*.168f+Y).normalized,u=V.Cross(v,Z);
                V Page(float x,float y,float z=0)=>book+u*x+v*y+Z*z;
                PlainBox(book,u*3.318f,v*5.296f,Z*.748f,0x6d8373,oxide);
                for(int s=-1;s<=1;s+=2){
                    PlainBox(Page(s*3.124f,0,.79f),u*.101f,v*5.147f,Z*.101f,0x9e8259,copper);
                    PlainBox(Page(0,s*5.037f,.79f),u*3.179f,v*.127f,Z*.131f,0x9e8259,copper);
                    PlainBox(Page(0,s*5.247f,0),u*3.366f,v*.127f,Z*.813f,0x4a705d,oxide);
                }
                // Incised Roman date made of strokes in the tablet's own plane.
                void Engrave(string text,float y,float size){
                    for(int i=0;i<text.Length;i++){
                        float x=((text.Length-1)*.5f-i)*size*.81f;
                        V Line(float dx,float dy)=>Page(x-size*dx,y+size*dy,.762f);
                        void Stroke(float ax,float ay,float bx,float by){
                            Beam(Line(ax,ay),Line(bx,by),.114f*size,0x243d36,darkIron);
                            Beam(Line(ax,ay)-v*.083f,Line(bx,by)-v*.083f,.051f*size,0xa49763,copper);
                        }
                        switch(text[i]){
                            case 'I':Stroke(0,.5f,0,-.5f);Stroke(-.187f,.5f,.187f,.5f);Stroke(-.187f,-.5f,.187f,-.5f);break;
                            case 'V':Stroke(-.32f,.5f,0,-.5f);Stroke(.32f,.5f,0,-.5f);break;
                            case 'M':Stroke(-.32f,-.5f,-.32f,.5f);Stroke(-.32f,.5f,0,-.103f);Stroke(0,-.103f,.32f,.5f);Stroke(.32f,.5f,.32f,-.5f);break;
                            case 'D':Stroke(-.27f,-.5f,-.27f,.5f);Stroke(-.27f,.5f,.29f,.271f);Stroke(.29f,.271f,.29f,-.271f);Stroke(.29f,-.271f,-.27f,-.5f);break;
                            case 'C':Stroke(.29f,.48f,-.29f,.48f);Stroke(-.29f,.48f,-.29f,-.48f);Stroke(-.29f,-.48f,.29f,-.48f);break;
                            case 'L':Stroke(-.26f,.5f,-.26f,-.5f);Stroke(-.26f,-.5f,.29f,-.5f);break;
                            case 'X':Stroke(-.27f,.5f,.27f,-.5f);Stroke(.27f,.5f,-.27f,-.5f);break;
                        }
                    }
                }
                Engrave("IV",3.45f,1.326f);Engrave("MDCCL",1.861f,.912f);Engrave("XXVI",.531f,.887f);
                V elbow=new V(-11.494f,-15.413f,1.898f),palm=Page(-3.48f,-1.517f,-.079f);
                Tube(elbow,palm,2.196f,patina,oxide,31,1.161f);
                CastForm(palm,u*1.331f,v*1.893f,Z*1.181f,patina);
                for(int j=0;j<4;j++){
                    float y=-2.816f+j*.813f,w=.388f+.074f*Sin(j*.932f);
                    Finger(Page(-4.124f,y,-.267f),Page(-4.893f,y+.13f,1.838f),Page(-2.27f,y+.269f,1.355f),
                           Page(-1.009f+.226f*Abs(j-2),y+.651f,.939f),w);
                }
                Finish();
            }
            static void RaisedHand(){
                CastGroup("arm and grip");
                // Slight pronation above the elbow. Two muscle groups rise to
                // different heights, then gather into the narrower wrist and heel.
                V a=Elbow,wrist=new V(18.55f,15.533f,3.389f);
                V axis=(wrist-a).normalized,x=V.Cross(axis,Z).normalized,z=V.Cross(x,axis);
                V Arm(float u,float t){
                    float angle=tau79*u;
                    float radial=Cos(angle),front=Sin(angle);
                    float r=2.554f-.968f*t+.283f*Bell((t-.338f)/.222f)
                            -.135f*Bell((t-.08f)/.061f)+.141f*Bell((t-.926f)/.064f);
                    float extensor=Bell((t-.277f)/.28f)*Cos(angle-.487f+t*.788f);
                    float tendon=Bell((t-.844f)/.201f)*Cos(5*angle+t*2.411f);
                    float w=r+.152f*extensor+.195f*Sin(2*angle-.359f+t*.962f)+.078f*tendon;
                    V centre=V.Lerp(a,wrist,t)+x*(.508f*Sin(t*PI)-.182f*Sin(t*tau79))+z*.449f*Sin(t*PI);
                    return centre+x*radial*w+z*front*w*(1-.118f*t);
                }
                Surface79(Arm,52,47,patina);
                Mould(t=>Arm(t,.914f),.12f,0x64887b,oxide);
                Mould(t=>Arm(t,.953f),.075f,0x68877a,oxide);
                V grip=GripCentre;
                V B(float dx,float dy,float dz)=>grip+X*(dx*1.238f)+Y*(dy*1.281f)+Z*(dz*1.212f);
                CastForm(B(.241f,-.253f,-1.019f),X*2.275f,Y*3.196f,Z*1.831f,patina);
                CastForm(wrist+Y*.557f,X*1.848f,Y*2.06f,Z*1.659f,patina);
                CastForm(B(-.963f,-.612f,-.359f),X*1.318f,Y*1.73f,Z*1.232f,patina);
                for(int j=0;j<4;j++){
                    float y=-1.383f+j*.898f,d=.128f*Abs(2-j);
                    Finger(B(1.486f,y-.267f,-.827f),B(2.121f-d,y+.056f,1.843f),
                         B(-.697f,y+.214f,1.836f),B(-1.112f+d,y+.403f,.617f),j==0?.584f:j==3?.63f:.674f);
                    CastForm(B(1.438f-d,y-.153f,-.179f),X*.652f,Y*.672f,Z*.951f,patina,13);
                }
                Finger(B(-.618f,-1.772f,-.961f),B(-2.617f,-1.354f,.18f),B(-1.714f,1.167f,1.744f),B(-.089f,1.56f,1.421f),.723f);
                Finish();
            }
        }
    }
}
