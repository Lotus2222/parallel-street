using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;
public static partial class BuildLane {
    static partial class Meridian {
        static void PanelFin(float x,float y,float top,float depth,int tint,bool full){
            float t=full?.63f:.398f;
            V a=P3(x,y,depth-.368f),b=P3(x,top,depth-.368f);
            Box((a+b)*.5f+Z*.233f,X*.076f,(b-a)*.5f,Z*.283f,chalk,stone);
            Edge(a+Z*.42f,b+Z*(.42f+t),.069f,full?tint:brass,enamel,.164f);
            for(int i=-1;i<=1;i+=2){
                V h=X*.074f*i;
                Quad(a+Z*.38f+h,b+Z*.38f+h,b+Z*(.42f+t)+h,a+Z*.42f+h,chalk,stone);
            }
        }
        static void Display(int id,float w,int color){
            if(id==3||id==10){
                // Circular listening booths and a rack of twelve-inch sleeves.
                for(int j=-2;j<=2;j++){
                    float x=w*j*.147f;
                    Tube(P3(x,2.176f,-1.64f),P3(x,2.176f,-1.538f),.489f,jet,enamel,34,-1,true);
                    Tube(P3(x,2.176f,-1.521f),P3(x,2.176f,-1.496f),.173f,j%2==0?oxide:cream,lit,22,-1,true);
                    Hoop(P3(x,2.176f,-1.533f),.353f,.006f,brass,steel);
                    B(x,1.077f,-1.214f,.936f,.882f,.636f,0xaa6638,wood);
                    for(int i=-3;i<=3;i++)B(x+i*.126f,1.441f,-1.041f,.094f,R(.21f,.49f),.064f,Pick(chalk,oxide,teal,brass),facing);
                }
            }else if(id==2||id==11||id==8){
                // Airline travel bureau. The desktop model has swept wings,
                // a tailplane and two engine nacelles.
                B(0,1.03f,-2.013f,w*.78f,.894f,1.33f,petrol,facing);
                Tray(0,1.53f,-2.012f,w*.806f,.111f,1.416f,.39f,brass,steel);
                V c=P3(.487f,2.271f,-1.784f);
                Strut(c-X*.17f-Y*.69f,c,.043f,brass);
                Pod(c,1.693f,.191f,.186f,cream,enamel,20);
                for(int i=-4;i<7;i++)Pod(c+P3(i*.144f,.026f,.17f),.043f,.033f,.016f,jet,glazing,8);
                for(int s=-1;s<=1;s+=2){
                    Edge(c,c-X*.647f+Z*s*1.28f,.102f,chalk,enamel,.498f);
                    Pod(c+P3(-.199f,-.14f,s*.557f),.387f,.134f,.137f,teal,enamel,12);
                }
                Edge(c-X*1.151f,c-X*1.536f+Y*.607f,.258f,oxide,enamel,.063f);
                Hoop(c-Z*1.937f,1.011f,.033f,brass,steel);
                for(int k=-1;k<=1;k+=2)Pendant(P3(k*w*.318f,3.41f,-1.73f),.618f,false);
            }else{
                for(int j=-2;j<=2;j++){
                    float x=w*.134f*j;
                    if(j%2==0)Pendant(P3(x,3.503f,-1.372f),.373f+.105f*j,false);
                    if(j==0){
                        Tube(P3(x,.551f,-1.43f),P3(x,1.047f,-1.43f),.163f,brass,steel,20,.097f);
                        Pod(P3(x,1.063f,-1.43f),.563f,.065f,.43f,chalk,enamel);
                    }else if(Abs(j)==2){
                        Tube(P3(x,.57f,-1.91f),P3(x,1.169f,-1.91f),.223f,teal,enamel,22,.327f,true);
                        for(int k=0;k<11;k++){
                            V top=P3(x+R(-.467f,.47f),R(1.48f,2.43f),-1.902f+R(-.383f,.457f));
                            Strut(P3(x,1.137f,-1.91f),top,.013f,0x387446,enamel);
                            Bush(top,P3(.237f,.405f,.219f),Pick(0x477831,0x567e26,0x307159),26,.51f);
                        }
                    }else{
                        V p=P3(x,1.15f,-1.94f);
                        Tube(p-Y*.602f,p,.262f,brass,steel,16,.083f,true);
                        Pod(p,.704f,.181f,.503f,oxide,enamel,16);
                        Pod(p+Y*.283f-Z*.288f,.649f,.476f,.254f,color,enamel,18);
                    }
                }
                B(-.66f,2.493f,-4.199f,3.32f,.719f,.107f,petrol,wood);
                for(int i=0;i<11;i++)B(-2.08f+.274f*i,2.458f,-4.087f,.106f,.406f,.117f,brass,steel);
            }
        }
    }
}
