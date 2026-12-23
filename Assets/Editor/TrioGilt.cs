using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Monoline capitals built as bent brass sections on the face of the sign.
        static void Letters(string text,V p,float size,int col,int k,bool stacked=false){
            for(int j=0;j<text.Length;j++){
                float n=j-(text.Length-1)*.5f;
                V q=p-(stacked?V.up*1.364f:V.right)*n*size;
                V Point(float u,float v)=>q+size*new V(-u,v-.5f,0);
                void Pen(params float[] path){
                    for(int i=0;i<path.Length-2;i+=2)Span(Point(path[i],path[i+1]),Point(path[i+2],path[i+3]),.105f*size,.089f*size,col,k);
                }
                switch(text[j]){
                    case 'L': Pen(-.28f,1,-.28f,0,.36f,0);break;
                    case 'U': Pen(-.33f,1,-.33f,.21f,-.17f,0,.17f,0,.33f,.21f,.33f,1);break;
                    case 'M': Pen(-.361f,0,-.361f,1,0,.485f,.361f,1,.361f,0);break;
                    case 'A': Pen(-.353f,0,0,1,.353f,0);Pen(-.24f,.326f,.24f,.326f);break;
                    case 'F': Pen(-.3f,0,-.3f,1,.351f,1);Pen(-.3f,.55f,.252f,.55f);break;
                    case 'O': Loop(q,V.right*.357f*size,V.up*.499f*size,.058f*size,col,22);break;
                    case 'R': Pen(-.313f,0,-.313f,1,.166f,1,.312f,.879f,.312f,.648f,.183f,.516f,-.31f,.516f);Pen(-.091f,.52f,.367f,0);break;
                }
            }
        }
        static void RayFan(V p,float r,int count,int c,int k=brass){
            for(int j=-count;j<=count;j++){
                float a=1.371f*j/count,b=a+.331f/count;
                V q=p+(V.up*Mathf.Cos(a)+V.right*Mathf.Sin(a))*r;
                V d=p+(V.up*Mathf.Cos(b)+V.right*Mathf.Sin(b))*r*.921f;
                Span(p,q,r*.025f,.036f,c,k);
                if(j%2==0)Face(p,q,d,c,k);
                if(j<count){
                    float t=1.371f*(j+1)/count;
                    V v=p+(V.up*Mathf.Cos(t)+V.right*Mathf.Sin(t))*r;
                    Span(q,v,r*.034f,.044f,c,k);
                }
            }
            Pod(p+V.forward*.04f,.148f*r,.148f*r,.061f*r,honey,brass,14);
        }
        static void Flute(V p,float h,float r,int s){
            B(p.x,p.y,p.z-.114f,r*2.261f,h*1.24f,.164f,lacquer,marble);
            Tube(p-V.up*h*.5f,p+V.up*h*.5f,r,creamLight,opalGlass,10,-1,true);
            for(int i=-1;i<=1;i+=2){
                Disc(p+V.up*i*.512f*h,1.225f*r,h*.079f,antique,brass,12);
                Disc(p+V.up*i*.599f*h,.629f*r,h*.109f,honey,brass,10);
            }
            for(int j=0;j<4;j++){
                V v=p+Polar(j*1.047f)*r;
                Tube(v-V.up*h*.5f,v+V.up*h*.5f,r*.076f,antique,brass,6);
            }
        }
        static void Chevron(float x,float y,float z,float size){
            for(int i=-1;i<=1;i+=2){
                V tip=new V(x+size*i*.239f,y+.077f*size,z);
                Span(new V(x,y+size*.418f,z),tip,.031f*size,.036f,antique,brass);
                Span(tip,new V(x,y-size*.418f,z),.031f*size,.036f,antique,brass);
                Span(tip,new V(x+.234f*i*size,y-.418f*size,z),.029f*size,.025f,antique,brass);
            }
            B(x,y-.019f,z,.025f*size,.835f*size,.052f,honey,brass);
        }
        static void SuiteDoor(bool main,int style){
            B(0,1.556f,.199f,3.527f,3.641f,.627f,lacquer,marble);
            B(0,1.337f,.54f,2.358f,2.812f,.136f,antique,brass);
            B(0,1.358f,.622f,2.204f,2.703f,.054f,0x251b19,oak);
            for(int s=-1;s<=1;s+=2){
                B(.541f*s,1.458f,.658f,.96f,2.22f,.064f,0x706055,pane);
                B(.538f*s,.422f,.709f,.939f,.309f,.056f,antique,brass);
                for(int j=0;j<3;j++)B((1.221f+j*.074f)*s,1.274f,.553f,.028f,2.999f,.091f,antique,brass);
                if(main||style%3==0){
                    for(int k=0;k<4;k++)Chevron(.545f*s,.89f+k*.437f,.715f,.624f);
                }else{
                    for(int k=-1;k<=1;k++)B(.551f*s+.203f*k,1.382f,.707f,.031f,1.799f,.031f,antique,brass);
                    B(.55f*s,1.377f,.718f,.491f,.431f,.032f,lacquer,marble);
                    Chevron(.55f*s,1.377f,.749f,.423f);
                }
                Tube(new V(s*.123f,.819f,.832f),new V(s*.123f,1.598f,.832f),.036f,honey,brass,10,-1,true);
                for(float j=.894f;j<1.59f;j+=.604f)B(.123f*s,j,.762f,.062f,.061f,.159f,antique,brass);
                if(main||style%2==0)Flute(new V(s*1.514f,1.793f,.646f),.847f,.139f,1);
                else Pod(new V(s*1.557f,1.961f,.611f),.153f,.181f,.157f,0xffce81,opalGlass,12);
                RayFan(new V(s*.54f,2.029f,.727f),.486f,5,antique);
            }
            B(0,.044f,.556f,3.321f,.175f,1.357f,0x353334,marble);
            B(0,.099f,1.24f,3.276f,.022f,.033f,antique,brass);
            if(main){
                B(1.999f,1.589f,.466f,.508f,.867f,.747f,basalt,marble);
                B(1.998f,1.589f,.849f,.457f,.821f,.041f,honey,brass);
                B(1.998f,1.589f,.873f,.42f,.787f,.039f,night,marble);
                Number14(1.998f,1.589f,.914f,.287f,honey,glow);
            }
            for(int j=0;j<3;j++){
                float w=3.7f-1.014f*j;
                B(0,2.852f+.143f*j,.62f,w,.159f,.461f,antique,brass);
                B(0,2.806f+.143f*j,.86f,w,.05f,.063f,creamLight,glow);
            }
            if(style%2==0)RayFan(new V(0,3.224f,.822f),.59f,8,antique);
        }
        static void LumaEntry(){
            // Small neighbourhood cinema set into the base of an apartment house.
            B(0,1.556f,.091f,8.68f,4.136f,.491f,basalt,marble);
            for(int s=-1;s<=1;s+=2){
                float x=s*2.723f;
                Pane(x,1.454f,.453f,1.885f,2.555f,2,1,antique,0x90522b,glow);
                for(int j=0;j<4;j++){
                    B(x,1.941f-.465f*j,.531f,1.927f,.024f,.04f,antique,brass);
                    B(x+.53f*s,1.501f,.581f,.051f,2.476f,.07f,lacquer,marble);
                }
                Flute(new V(s*3.989f,1.563f,.417f),1.102f,.154f,1);
            }
            Tray(0,.432f,.593f,2.712f,1.184f,1.723f,.698f,lacquer,marble);
            Tray(0,1.082f,.583f,2.814f,.131f,1.783f,.716f,antique,brass);
            Pane(0,2.018f,1.243f,1.645f,1.761f,3,2,antique,0xb76726,glow);
            for(int s=-1;s<=1;s+=2){
                B(s*.972f,1.949f,.901f,.347f,1.758f,.798f,lacquer,marble);
                Flute(new V(s*.985f,1.969f,1.334f),1.27f,.112f,1);
            }
            RayFan(new V(0,.219f,1.478f),.731f,8,antique);
            Tray(0,3.027f,.94f,8.471f,.564f,2.327f,.695f,lacquer,marble);
            for(int j=0;j<3;j++)Tray(0,2.864f+j*.152f,.951f,8.541f,.052f,2.39f,.709f,j==1?honey:antique,j==1?glow:brass,.018f);
            for(int j=-7;j<=7;j++)Disc(new V(.469f*j,2.724f,1.825f),.054f,.067f,creamLight,opalGlass,10);
            // The blade reads down the street, the smaller fascia reads from across it.
            B(0,3.612f,2.125f,3.552f,.73f,.595f,night,marble);
            Letters("LUMA",new V(0,3.61f,2.465f),.507f,honey,glow);
            for(int j=0;j<3;j++){
                B(0,5.878f,1.396f,.476f-j*.132f,5.227f+j*.418f,1.521f+j*.131f,j==0?basalt:antique,j==0?marble:brass);
                B(0,6.213f,2.177f+j*.074f,.51f-j*.131f,4.397f+j*.446f,.055f,creamLight,glow);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<4;j++){
                    float y=7.574f-1.084f*j;
                    const string marks="LUMA";
                    int before=pts.Count;
                    Letters(marks[j].ToString(),V.zero,.717f,honey,glow);
                    Quaternion rot=Quaternion.Euler(0,s*90,0);
                    for(int k=before;k<pts.Count;k++){
                        pts[k]=new V(s*.269f,y,1.46f)+rot*pts[k];normals[k]=rot*normals[k];
                    }
                }
            }
            Hit(0,.583f,.87f,2.9f,2.311f,1.353f);
        }
    }
}
