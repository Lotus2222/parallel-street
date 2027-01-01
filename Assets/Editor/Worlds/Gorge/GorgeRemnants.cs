using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // A shallow fold keeps the sprays readable from both ends of the alley.
            // Coordinates are in the current house's local frame.
            static void Spray(V root,V width,V up,int cell,int color,float anchor=.5f){
                V normal=V.Cross(width,up).normalized;
                            for(int i=0;i<=3;i++){
                    float x=i/3f;
                    for(int j=0;j<=2;j++){
                        float y=j*.5f;
                        V p=root+(x-anchor)*width+up*(y-(cell%2==1?1:0));
                        float curve=(1-4*(x-.5f)*(x-.5f))*.053f+Sin(y*PI)*.048f;
                        p+=normal*(width.magnitude*curve);
                        int b=pts.Count;
                        Pt(p,normal,color,foliage);
                        ids[b]=new Vector2(foliage+(.003f+.5f*(cell%2)+.494f*x)*.25f,.003f+.5f*(cell/2)+.494f*y);
                        if(i*j>0){Tri(b-4,b-1,b);Tri(b-4,b,b-3);}
                    }
                }
            }
            static void SideWeeds(V p,float width,float height){
                float a=R(0,PI);
                for(int i=0;i<3;i++){
                    float f=R(.64f,1.02f);
                    Spray(p-Y*(height*.056f),Rad(a+i*1.079f)*width*f,
                        (Y+Rad(a+i*2)*R(.02f,.25f))*height*f,0,Tone(0xd9ceac,R(.66f,1.05f)));
                }
            }
            static void Jar(V p,float r,int c,bool bush){
                Tube(p,p+Y*r*1.36f,r*.647f,c,rough,18,r,true);
                Ring(p+Y*r*1.299f,X*r,Z*r,r*.074f,c,rough,18);
                Tube(p+Y*r*1.363f,p+Y*r*1.377f,r*.927f,0x443831,rough,18,-1,true);
                if(bush)SideWeeds(p+Y*r*1.367f,r*3.48f,r*3.34f);
            }
            static void Fig(V p,float h,int side){
                V knee=p+Y*h*.466f-X*side*.192f;
                V crown=knee+Y*h*.481f-X*side*.694f;
                Tube(p-Y*.22f,knee,.24f,0x463b2e,wood,15,.154f);
                Tube(knee,crown,.159f,0x564739,wood,13,.082f);
                for(int i=0;i<8;i++){
                    float t=tau*i/8+.235f;
                    Tube(p+Y*R(.17f,.57f),p+Rad(t)*.57f-Y*.06f,.096f,frame,wood,7,.037f);
                    V a=V.Lerp(knee,crown,R(.12f,.98f));
                    V b=a+Rad(t)*R(.44f,1.27f)-X*side*R(.388f,1.26f)+Y*R(.69f,2.44f);
                    Tube(a,b,.076f,0x463d34,wood,9,.043f);
                    for(int j=0;j<5;j++){
                        float yaw=t+j*1.371f;
                        V end=b+Rad(yaw)*R(.37f,1.09f)+Y*R(.34f,1.198f);
                        Tube(b,end,.033f,0x39342c,wood,7,.012f);
                        V outDir=Rad(yaw)*R(1.12f,1.98f);
                        Spray(end,-outDir,(Y+Rad(yaw+PI*.51f)*R(-.64f,.64f))*R(.8f,1.45f),3,Tone(0xf6edd5,R(.69f,1.06f)),1);
                    }
                }
            }
        }
    }
}
