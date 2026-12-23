using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void StairLight(int side,float z,int colour,int id){
            Lot("WK   Red stair "+id,side,z,5.514f);
            B(0,4.572f,.159f,5.782f,9.891f,.446f,paper,wall);
            for(int j=0;j<3;j++){
                float y=.071f+3.11f*j;
                B(-2.268f,y,.993f,1.141f,.167f,2.31f,paper,wall);
                B(2.124f,y+1.555f,1.157f,1.382f,.164f,2.41f,paper,wall);
                for(int i=0;i<2;i++){
                    int dir=i==0?1:-1;
                    float front=i==0?1.914f:.801f;
                    for(int m=0;m<11;m++){
                        float x=dir*(-1.687f+.307f*(m+.5f)),stepY=y+(m+11*i)*1.555f/11;
                        B(x,stepY,front,.32f,.135f,1.018f,0xc8b9a3,stone);
                        if((m+2)%3==0)B(x,stepY+.416f,front+.484f,.029f,.901f,.029f,lead,rail);
                    }
                    float y0=y+i*1.555f;
                    Span(At(-1.762f*dir,y0-.126f,front+.541f),At(1.744f*dir,y0+1.397f,front+.541f),.244f,.096f,colour,wall);
                    Span(At(-1.762f*dir,y0+.839f,front+.472f),At(1.744f*dir,y0+2.374f,front+.472f),.049f,.054f,lead);
                }
            }
            for(int j=0;j<=6;j++)B(-2.881f+.96f*j,4.629f,2.591f,.054f,9.813f,.104f,lead,rail);
            for(int s=-1;s<=1;s+=2){
                B(s*2.879f,4.71f,1.311f,.067f,9.62f,.081f,lead,rail);
                for(int j=0;j<=9;j++)B(s*2.881f,j*1.034f,1.292f,.084f,.052f,2.591f,lead,rail);
            }
            for(int j=0;j<=9;j++)B(0,j*1.034f,2.587f,5.844f,.056f,.107f,lead,rail);
            B(0,9.421f,1.25f,5.912f,.233f,2.99f,paper,wall);
            B(0,-.217f,1.25f,5.865f,.483f,2.819f,lead,stone);
            B(3.812f,1.471f,.343f,1.301f,3.008f,.46f,blue,wall);
            B(3.614f,1.293f,.671f,.729f,2.293f,.244f,lead,pane);
            B(3.616f,2.533f,1.437f,1.802f,.123f,2.45f,paper,wall);
            Hit(0,1,2.471f,5.847f,3.52f,.458f);
            Finish();
            Material last=mat;
            mat=Surface("StairGlass");Lot("WK   Sunlight through steel",side,z,5.514f);
            Quad(At(-2.875f,0,2.552f),At(2.875f,0,2.552f),At(2.875f,9.371f,2.552f),At(-2.875f,9.371f,2.552f),0xa8daff);
            for(int s=-1;s<=1;s+=2){
                float x=2.857f*s;
                Quad(At(x,0,.32f),At(x,0,2.561f),At(x,9.37f,2.561f),At(x,9.371f,.32f),0x75a3c4);
            }
            Finish(false);mat=last;
            Lot("WK   Breakfast",side,z+4.16f,3.36f);
            B(0,-.055f,.466f,3.32f,.369f,1.458f,0xcfc9b8,stone);
            int furniture=pts.Count;
            Disc(new V(-.164f,.811f,.557f),.458f,.048f,paper,wall);
            Disc(new V(-.164f,.402f,.557f),.036f,.823f,lead,rail,10);
            Disc(new V(-.164f,.004f,.557f),.318f,.054f,lead,rail,16);
            Disc(new V(-.12f,.902f,.59f),.081f,.123f,yellow,wall,16);
            Loop(new V(-.043f,.909f,.59f),V.right*.058f,V.up*.043f,.012f,yellow,14);
            GlazePot(new V(-.374f,.843f,.487f),.355f,0x964b21,true);
            for(int s=-1;s<=1;s+=2){
                float x=s*.97f;
                for(int t=-1;t<=1;t+=2){
                    float q=.533f+.228f*t;
                    V lastPt=new V(x+s*.224f,.011f,q);
                    foreach(V pt in new[]{At(x-s*.212f,.011f,q),At(x-s*.271f,.069f,q),At(x-s*.271f,.382f,q),
                        At(x-s*.211f,.452f,q),At(x+.213f*s,.452f,q),At(x+s*.349f,.838f,q)})
                    {Tube(lastPt,pt,.016f,lead);lastPt=pt;}
                }
                B(x,.451f,.533f,.476f,.052f,.461f,red,wall);
                Span(At(x+s*.249f,.584f,.533f),At(x+s*.351f,.844f,.533f),.048f,.455f,red,wall);
            }
            for(int i=furniture;i<pts.Count;i++)pts[i]+=V.up*.135f;
            Hit(0,.437f,.492f,2.619f,1.08f,1.008f);
            Finish();
        }
    }
}
