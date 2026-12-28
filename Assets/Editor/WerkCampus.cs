using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Meridian {
        public static void Campus(Transform root){
            Random.InitState(19267);
            lens=Surface("MeridianGlass");
            Folder("91   School of applied arts",root);
            Begin("DM upper walk");
            B(0,-5.981f,18.6f,88,4.31f,66.91f,0x947d66,brickwork);
            for(int s=-1;s<=1;s+=2){
                Verge(s,25,0xbbafa1,156);
                Box(P(s*2.57f,18.5f,.012f),X*.071f,Y*.019f,P(0,33.5f),0x745743,brickwork);
            }
            Fence(true);Finish();
            HouseBlock(-1,-8.69f,4.18f,10.34f,3,false,0);
            HouseBlock(1,-8.96f,5.18f,10.24f,2,false,1);
            Workshop("DM stair hall",-1,3.02f,3.81f,12.87f,3,true);
            HouseBlock(1,2.91f,4.06f,12.68f,4,true,2);
            Workshop("DM printing",1,16.18f,4.56f,13.338f,2,false);
            HouseBlock(-1,15.41f,5.97f,11.77f,2,false,3);
            Workshop("DM studios",-1,29.18f,4.37f,15.26f,3,false);
            HouseBlock(1,29.36f,4.65f,12.88f,3,true,4);
            Workshop("DM textile hall",1,41,5.61f,10.18f,2,true);
            HouseBlock(-1,41.86f,6.84f,9.73f,2,false,5);
            Passage();
            Begin("DM uphill",0,G(-14),-14.45f);
            B(0,2,-3,37,6.61f,6,0x93432e,brickwork);
            B(0,3.29f,.06f,22,1.64f,.092f,0x44616a,clear);
            Joinery(22,2.47f,1.64f,19,soot,iron,.155f);
            B(0,5.25f,0,29,.196f,1.52f,creamWhite,render);Finish();
            Folder("92   Linden and reading garden",root);
            CampusStreet();
            Folder("93   Administration, workshop and stage",root);
            var exhibition=root.gameObject.AddComponent<Exhibition>();
            Grounds(exhibition);
            exhibition.Pose(0);
        }
        static void WindowStrip(float width,float y,float z,int n,float h){
            B(0,y,z,width-.022f,h-.008f,.062f,0x314749,clear);
            B(0,y-h*.5f,z+.052f,width+.155f,.108f,.224f,soot,iron);
            B(0,y+h*.5f,z+.014f,width+.08f,.089f,.117f,soot,iron);
            B(0,y+h*.228f,z+.057f,width,.039f,.047f,soot,iron);
            for(int i=0;i<=n;i++){
                float u=width*(i/(float)n-.5f);
                B(u,y,z+.066f,.062f,h,.084f,soot,iron);
                if(i<n&&(i%5==1||i%7==0)){
                    float drop=h*(i%3==0?.66f:.372f);
                    B(u+.5f*width/n,y+.5f*(h-drop),z+.038f,width/n-.077f,drop,.009f,0xc4b194,render);
                }
            }
        }
        static void Balustrade(float x,float y,float z,float w,float length){
            B(x,y,z+length*.5f,w+.238f,.18f,length+.1f,creamWhite,render);
            for(int s=-1;s<=1;s+=2){
                float a=x+s*w*.5f;
                B(a,y+.49f,z+length,.047f,.96f,.047f,soot,iron);
                for(int i=0;i<4;i++)Strut(P3(a,y+.314f+i*.222f,z),P3(a,y+.314f+i*.222f,z+length),.019f,soot,iron);
            }
            for(int i=0;i<4;i++)Strut(P3(x-w*.5f,y+.314f+i*.222f,z+length),P3(x+w*.5f,y+.314f+i*.222f,z+length),.021f,soot,iron);
        }
        static void HouseBlock(int s,float z,float x,float w,int floors,bool studios,int id){
            Begin("DM student wing "+id,x*s,G(z),z,-90*s);
            float h=floors*3.177f+.53f;
            int c=id==2?oxideRed:id==4||id==1?ultra:id==3?ochre:soot;
            B(0,h*.5f-.16f,-4,w,h+1.14f,8,creamWhite,render);
            B(0,.104f,.043f,w+.028f,1.182f,.203f,0x753929,brickwork);
            B(0,h+.513f,-4,w+.346f,.202f,8.493f,0xdcdad1,render);
            B(0,h+.663f,-4,w+.32f,.104f,8.48f,soot,iron);
            B(w*.19f,h+1.289f,-3.06f,w*.32f,1.964f,3.475f,0xd8d4c6,render);
            if(id==2||id==4){
                for(int j=-1;j<=1;j++)Tube(P3(.453f*j,h+.29f,-1.3f),P3(.453f*j,h+1.76f,-1.3f),.034f,soot,iron);
                Strut(P3(-w*.46f,h+1.5f,-.268f),P3(w*.46f,h+1.5f,-.268f),.027f,soot,iron);
                for(int j=-4;j<=4;j++)Strut(P3(j*w*.113f,h+.544f,-.268f),P3(j*w*.113f,h+1.5f,-.268f),.028f,soot,iron);
            }
            for(int j=0;j<floors;j++){
                float bottom=.59f+3.177f*j;
                if(studios&&j>0){
                    for(int a=-1;a<=1;a++){
                        float u=a*w*.293f;
                        B(u,bottom+1.23f,.042f,1.324f,2.48f,.066f,soot,iron);
                        B(u,bottom+1.325f,.087f,1.127f,2.097f,.078f,0x34555a,clear);
                        B(u,bottom+1.291f,.144f,.044f,2.213f,.052f,soot,iron);
                        B(u,bottom+1.992f,.139f,1.201f,.056f,.043f,soot,iron);
                        B(u+.434f,bottom+1.136f,.166f,.037f,.23f,.056f,0xbbad94,iron);
                        Balustrade(u,bottom+.02f,.125f,1.89f,1.247f);
                    }
                }else WindowStrip(w-1.18f,bottom+1.399f,.034f,RoundToInt(w/1.25f),1.51f);
            }
            float door=id==2?1.392f:-1.49f;
            B(door,1.581f,.288f,3.64f,3.85f,.418f,id==2?creamWhite:c,render);
            B(door,1.661f,.528f,2.028f,2.682f,.152f,soot,iron);
            B(door,1.628f,.627f,1.897f,2.544f,.074f,c,iron);
            for(int j=-1;j<=1;j+=2){
                B(door+j*.479f,2.04f,.689f,.729f,1.297f,.061f,0x33505a,clear);
                B(door+j*.116f,1.496f,.728f,.037f,.631f,.051f,0xdbc594,iron);
            }
            B(door,3.159f,.474f,4.596f,.158f,2.14f,creamWhite,render);
            for(int i=0;i<3;i++)B(door,.212f-i*.151f,.616f+i*.236f,2.481f,.186f,.332f,0x958870,140);
            if(id==2){
                Letters("14",P3(door-1.434f,2.311f,.526f),.417f,soot,iron,.82f);
                B(door-1.441f,1.719f,.535f,.497f,.39f,.112f,0x262629,iron);
                for(int j=0;j<4;j++)B(door-1.543f+.065f*j,1.734f,.601f,.04f,.264f,.024f,0xbdac84,iron);
            }
            for(int j=-1;j<=1;j+=2)Pod(P3(door+j*1.04f,2.956f,.884f),.129f,.138f,.129f,0xffe5ab,bulb);
            Hit(0,1,-1.01f,w,3.5f,2.38f);Hit(door,1,.417f,2.676f,3,1.56f);
            Finish();
        }
        static void Workshop(string label,int side,float z,float setback,float w,int floors,bool stairs){
            float x=side*setback,y=G(z);
            int bays=RoundToInt(w/1.35f);
            Begin(label,x,y,z,-90*side);
            B(0,-.079f,-3.18f,w+.086f,1.181f,6.53f,0x873f2c,brickwork);
            B(0,1.7115f*floors,-6.24f,w-.168f,3.423f*floors+.5f,.315f,0xdccfba,render);
            for(int s=-1;s<=1;s+=2)B((w-.189f)*s*.5f,1.47f*floors,-3.267f,.185f,3.53f*floors,6.354f,0xbab4a2,render);
            for(int j=0;j<floors;j++){
                float level=.53f+j*3.423f;
                B(0,level,-3.197f,w,.243f,6.029f,creamWhite,render);
                B(0,level+.186f,-.143f,w,.35f,.083f,soot,iron);
                Joinery(w,level,3.304f,bays,soot,iron);
                B(0,level+1.533f,.031f,w,.042f,.098f,soot,iron);
                for(int k=0;k<bays;k++){
                    float u=w*((k+.5f)/bays-.5f);
                    if(k%3==2){
                        B(u,level+1.737f,.093f,.351f,.059f,.084f,soot,iron);
                        for(int row=-1;row<=1;row++)B(u,level+1.944f+.169f*row,.057f,.056f,.158f,.058f,soot,iron);
                    }
                    if(k%3==1)Pendant(P3(u,level+3.297f,-2.84f),.613f,true);
                    if(k%3==0)B(u,level+1.629f,-2.82f,.327f,3.512f,.397f,0xa49d88,render);
                }
                if(stairs){
                    int d=j%2==0?1:-1;
                    for(int i=0;i<19;i++){
                        float u=(i-9)*.294f*d;
                        B(u,level+.135f+i*.18f,-1.191f,.296f,.216f,1.603f,0xb94421,render);
                        if(i%3==0)B(u,level+.683f+i*.18f,-.449f,.037f,.975f,.052f,soot,iron);
                    }
                    Edge(P3(-2.871f*d,level+.037f,-.357f),P3(2.81f*d,level+3.437f,-.357f),.162f,ochre,iron);
                    Strut(P3(-2.67f*d,level+1.177f,-.449f),P3(2.67f*d,level+4.417f,-.449f),.047f,soot,iron);
                    B(3.486f*d,level+3.438f,-1.31f,1.482f,.164f,1.822f,ochre,render);
                    B(-w*.327f,level+1.684f,-5.938f,3.59f,3.445f,.1f,ultra,render);
                }else{
                    for(int s=-1;s<=1;s+=2){
                        V table=P3(s*2.61f,level+.952f,-1.312f);
                        B(table.x,table.y,table.z,3.426f,.097f,1.282f,0xb78356,plank);
                        for(int a=-1;a<=1;a+=2){
                            V end=table+X*a*1.267f;
                            for(int b=-1;b<=1;b+=2)Strut(end,end+Z*.516f*b-Y*.84f,.038f,soot,iron);
                            B(end.x,level+1.207f,end.z,.462f,.46f,.35f,creamWhite,render);
                            B(end.x+.21f,level+1.387f,end.z,.239f,.569f,.331f,s<0?oxideRed:ultra,render);
                        }
                        Tube(table+Y*.167f,table+Y*.743f,.321f,ochre,iron,24,-1,true);
                    }
                }
            }
            B(0,.593f+floors*3.423f,-3.196f,w+.284f,.271f,6.861f,creamWhite,render);
            B(0,.808f+floors*3.423f,-3.196f,w+.302f,.147f,6.9f,soot,iron);
            Hit(0,1.16f,-1.44f,w,3.7f,3.092f);
            Finish();
            Glaze(label,x,y,z,-90*side,bays,w,3.321f,floors,3.423f,true,.53f);
        }
        static void Passage(){
            Begin("DM passage",0,G(21.67f),21.67f,180);
            B(0,7.793f,0,13.42f,5.536f,3.62f,creamWhite,render);
            B(0,5.021f,0,13.497f,.207f,3.729f,0x46443f,iron);
            for(int j=0;j<2;j++){
                WindowStrip(11.6f,6.212f+j*2.474f,1.872f,13,1.412f);
                B(0,6.212f+j*2.474f,-1.879f,11.85f,1.472f,.143f,0x2b4145,clear);
                for(int i=-6;i<=6;i++)B(i*.912f,6.212f+j*2.474f,-1.959f,.071f,1.497f,.075f,soot,iron);
            }
            for(int s=-1;s<=1;s+=2)B(s*3.591f,2.43f,0,.375f,5.22f,2.159f,soot,iron);
            B(0,10.549f,0,13.627f,.167f,3.939f,soot,iron);
            Letters("WERK",P3(-3.228f,9.941f,1.901f),.712f,soot,iron,1.094f);
            for(int k=-1;k<=1;k++)B(k*2.923f,4.865f,0,.216f,.089f,2.661f,0xffedc0,bulb);
            Finish();
        }
    }
}
