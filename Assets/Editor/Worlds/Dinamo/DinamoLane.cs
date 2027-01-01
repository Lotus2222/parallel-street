using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            const int lime=0xf3d7a0,trav=0xffe7bc,tan=0xc69b71,clay=0xb76c45,tuff=0x9b8066,
                steel=0x253844,iron=0x142933,dull=0x526064,cobalt=0x18576b,verde=0x1e6363,ice=0x77a3a2,
                coral=0xdf3c1b,rosso=0xa32b1c,copper=0xe89737,nero=0x101c25;
            const int grate=239,crystal=240,dome=241,painted=242,polish=243,bulb=244,facet=245,bunting=246;
            static readonly V X=V.right,Y=V.up,Z=V.forward;
            const float bed=-19.8f;
            public static void Build(string label){
                Platform(label,tuff,wall,bed,0x896853,stone,true);
                StartKerbs();
                Frontage(-1,-8,4.45f,12,4,0);
                Frontage(1,-7.79f,3.97f,12.39f,3,1);
                Frontage(-1,4,3.85f,12,2,2);
                Frontage(1,4.57f,3.68f,12.3f,4,3);
                Frontage(-1,16.5f,5.54f,13,6,4);
                Frontage(1,16.79f,4.17f,12.19f,3,5);
                Frontage(-1,29.55f,4.02f,13.1f,3,6);
                Frontage(1,29.4f,5.48f,13.1f,7,7);
                Frontage(-1,40.8f,5.7f,9.45f,1,8);
                Frontage(1,39.9f,4.02f,7.95f,2,9);
                Begin("CN   Converter arch and upper terminus",0,G(-14),-14.31f);
                B(0,4,-4,34,11,8,tan,wall);
                B(0,2.65f,.04f,6.34f,5.44f,.18f,steel,rail);
                for(int j=-18;j<=18;j++)B(.166f*j,2.45f,.167f,.13f,5.19f,.088f,dull,rail);
                for(int s=-1;s<=1;s+=2){
                    B(1.545f*s,2.71f,.234f,2.794f,.155f,.077f,copper,rail);
                    Edge(At(.118f*s,.09f,.29f),At(2.98f*s,2.71f,.29f),.13f,iron,rail);
                    B(.093f*s,2.61f,.236f,.152f,5.117f,.135f,iron,rail);
                    Grille(1.551f*s,3.69f,.274f,2.579f,1.546f,5,3);
                    for(int k=0;k<=3;k++)B(.229f*s,1.07f+.416f*k,.311f,.217f,.106f,.147f,antique,brass);
                }
                for(int s=-1;s<=1;s+=2){
                    B(3.32f*s,3,.12f,.59f,7.96f,.86f,trav,wall);
                    B(5.96f*s,3,.05f,4.68f,7.8f,.19f,clay,brickwork);
                    Grille(5.96f*s,3.25f,.244f,3.66f,4.85f,5,6);
                }
                B(0,5.32f,.24f,6.83f,.67f,.58f,rosso,rail);
                Print(14,At(0,5.332f,.54f),3.953f,.59f,Z);
                Grille(0,7.57f,.12f,5.74f,3.24f,11,3);
                B(0,9.65f,0,17,.333f,1.622f,steel,rail);
                for(int j=0;j<5;j++)B(-6+j*3,12+j*.42f,-2,.8f,5+j*.84f,1.53f,lime,wall);
                Finish();
                Lift("Mercato",At(-4.11f,G(16.5f)+.343f,15.02f),90,1,6,3.34f,1.9f,0);
                Lift("Posta",At(4.05f,G(29.4f)+.343f,27.08f),-90,1,7,3.34f,1.9f,1);
                LaneFittings();
                EndKerbs();
                Terminal();
                Centrale();
                District();
                LowerDecks();
                Tracks();
                Flight();
                SteamJets();
            }

            // The atlas is laid out like a type case. Tangent is screen-right as seen
            // from the street. Negative and positive street sides read the same way.
            static void Print(int tile,V p,float w,float h,V normal,V right=default){
                V u=right==V.zero?V.Cross(normal,Y).normalized:right;
                V v=V.Cross(u,normal).normalized;
                int start=pts.Count;
                for(int j=0;j<4;j++){
                    int a=j==1||j==2?1:0,b=j>1?1:0;
                    pts.Add(p+u*((a-.5f)*w)+v*((b-.5f)*h));
                    normals.Add(normal);ids.Add(new Vector2(260+tile,a));
                    paint.Add(new Color32(255,255,255,(byte)(255*b)));
                }
                Tri(start,start+2,start+1);Tri(start,start+3,start+2);
            }
            static void Board(int tile,float x,float y,float z,float w,float h,int rim=steel){
                B(x,y,z,w+.082f,h+.087f,.088f,rim,rail);
                B(x,y,z+.046f,w+.026f,h+.026f,.019f,copper,brass);
                Print(tile,At(x,y,z+.058f),w,h,Z);
            }
            static void Dial(V p,V normal,float r,int tile=12){
                Tube(p-normal*.18f*r,p+normal*.11f*r,r*1.13f,steel,rail,48,-1,true);
                Tube(p+normal*.108f*r,p+normal*.147f*r,r*1.047f,copper,brass,48,-1,true);
                Print(tile,p+normal*(.15f*r+.002f),2*r,2*r,normal);
            }
            static void Grille(float x,float y,float z,float w,float h,int bays,int rows,int c=steel,bool window=true){
                B(x,y,z,w,h,.084f,window?0x396172:nero,window?pane:rail);
                for(int j=0;j<=bays;j++)B(x+w*(j/(float)bays-.5f),y,z+.069f,j%4==0?.072f:.035f,h+.07f,.092f,c,rail);
                for(int j=0;j<=rows;j++)B(x,y+h*(j/(float)rows-.5f),z+.068f,w+.09f,j==0||j==rows?.081f:.039f,.083f,c,rail);
                B(x,y-h*.5f-.061f,z+.085f,w+.26f,.105f,.32f,tan,stone);
            }
            static void Frontage(int side,float z,float face,float width,int floors,int id){
                Lot("CN   Via Volta "+id,side,z,face);
                int c=new[]{clay,lime,tan,trav,lime,clay,trav,tan,clay,lime}[id];
                bool lift=id==4||id==7;
                float half=width*.5f;
                B(0,1.321f,-4,width-.035f,4.45f,8,c,id==2||id==6||id==9?brickwork:wall);
                B(0,.03f,.063f,width,1.054f,.176f,0x786c58,stone);
                B(0,.546f,.117f,width,.132f,.171f,tan,stone);
                for(int k=-1;k<=1;k+=2){
                    B(k*(half-.227f),1.662f,.163f,.38f,4.364f,.425f,tan,wall);
                    B(k*(half-.227f),.244f,.202f,.511f,1.751f,.542f,tuff,stone);
                }
                int trim=id%3==0?verde:steel;
                if(id==3)Door14();
                else if(id==2)Tickets();
                else if(lift){
                    Grille(0,1.967f,.11f,11.2f,2.98f,20,4);
                    for(int s=-1;s<=1;s+=2){
                        Board(s>0?0:9,3.91f*s,1.923f,.35f,1.2f,1.866f);
                        B(s*5.195f,1.61f,.38f,.37f,4.467f,1.17f,lime,wall);
                    }
                }else if(id==6||id==8||id==1){
                    Grille(0,2.035f,.094f,width-1.06f,2.64f,18,4,steel);
                    for(int a=-1;a<=1;a+=2)B(2.06f*a,1.649f,.269f,.348f,4.31f,.57f,tan,wall);
                    B(0,2.978f,.45f,4.8f,.154f,1.37f,steel,rail);
                    Board(id==6?7:14,0,2.615f,.382f,3.6f,.525f);
                    for(int k=-2;k<=2;k++){
                        float x=k*.723f;
                        B(x,1.434f,.426f,.691f,1.612f,.516f,verde,rail);
                        Dial(At(x,1.76f,.743f),Z,.239f,13);
                        for(int j=-1;j<=1;j++)B(x+.156f*j,1.15f,.742f,.074f,.23f,.105f,copper,brass);
                        for(int j=0;j<3;j++)B(x,.79f+.058f*j,.715f,.491f,.021f,.057f,nero,metal);
                    }
                }else{
                    for(int s=-1;s<=1;s+=2)Grille(s*(half*.61f),1.96f,.112f,half*.639f,2.29f,5,3,trim);
                    B(0,1.32f,.144f,2.36f,2.77f,.31f,trim,rail);
                    for(int j=-1;j<=1;j+=2){
                        B(j*.498f,1.293f,.31f,.956f,2.536f,.109f,id==5?rosso:cobalt,oak);
                        Grille(j*.501f,1.81f,.373f,.69f,1.238f,2,3);
                        Tube(At(.139f*j,.962f,.438f),At(.139f*j,1.288f,.437f),.033f,copper,brass);
                    }
                    B(0,0,.317f,2.68f,.213f,.881f,tan,stone);
                    if(id==5)Board(9,-3.19f,1.865f,.391f,1.23f,1.834f);
                    if(id==9)Board(11,2.424f,1.845f,.387f,2.16f,.464f);
                }
                B(0,3.519f,.08f,width+.012f,.302f,.74f,lime,wall);
                for(int j=0;j<floors;j++){
                    float y=3.681f+3.34f*j,u=-Min(4,j)*(lift?.87f:.493f);
                    B(0,y+1.62f,u-4.19f,width-.024f,3.4f,8.38f,c,wall);
                    B(0,y+.086f,u+.194f,width,.235f,1.42f,trim,rail);
                    for(int jx=-1;jx<=1;jx++){
                        float x=jx*width*.316f,a=width*.267f;
                        Grille(x,y+1.758f,u+.095f,a,1.952f,4,2,trim);
                        if((jx+id+j)%4==0){
                            for(int v=0;v<10;v++)B(x,y+2.66f-.079f*v,u+.211f,a,.071f,.075f,0xcf9d64,oak);
                        }
                        if(j<3&&(id+jx+j)%3!=0){
                            float lip=u+.932f;
                            B(x,y+.122f,lip-.477f,a+.144f,.18f,1.229f,lime,wall);
                            for(int b=-5;b<=5;b++)B(x+a*b/10,y+.635f,lip+.078f,.023f,.875f,.035f,trim,rail);
                            for(int b=0;b<2;b++)B(x,y+.407f+b*.689f,lip+.082f,a+.111f,.05f,.071f,trim,rail);
                            for(int k=-1;k<=1;k+=2)B(x+k*a*.5f,y+1.095f,lip-.368f,.063f,.063f,.922f,trim,rail);
                        }
                    }
                    for(int q=-1;q<=1;q+=2){
                        float x=q*(half-.136f);
                        B(x,y+1.599f,u+.11f,.253f,3.33f,.473f,trav,wall);
                        for(int v=0;v<4;v++){
                            B(q*(half+.006f),y+1.748f,u-1.31f-v*1.72f,.135f,1.892f,1.23f,steel,crystal);
                            B(q*(half+.046f),y+2.24f,u-1.31f-v*1.72f,.194f,.085f,1.31f,tan,wall);
                        }
                    }
                    if(lift)B(id==4?1.48f:-2.32f,y+.087f,u*.5f+.228f,2.255f,.231f,1.37f-u,iron,rail);
                    if(j==floors-1){
                        B(0,y+3.406f,u-3.857f,width+.453f,.29f,9.77f,trav,wall);
                        B(0,y+3.596f,u-3.857f,width+.688f,.131f,9.91f,steel,rail);
                        for(int r=0;r<3;r++)Tube(At(1.8f+r*.65f,y+3.6f,u-2),At(1.8f+r*.65f,y+4.5f+.37f*r,u-2),.193f,rosso,rail,12,-1,true);
                    }
                }
                for(int q=-1;q<=1;q+=2){
                    float x=q*(half-.524f);
                    Tube(At(x,-.56f,.302f),At(x,6.94f,.302f),.073f,0x446266,rail,14);
                    for(int a=0;a<6;a++)Tube(At(x,a*1.217f,.302f),At(x,a*1.217f+.065f,.302f),.089f,steel,rail,12);
                }
                Finish();
            }
        }
    }
}
