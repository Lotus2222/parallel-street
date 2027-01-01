using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static V Stack(int j)=>At(-34.4f-5.34f*j,30.6f+j*4.73f,117.27f-2.14f*j);
            static void Centrale(){
                Begin("CN   Centrale di Porta Volta");
                B(-43,2.77f,115,27,39,25,0xac5a38,brickwork);
                B(-43,22.46f,115,27.4f,.821f,25.449f,trav,wall);
                for(int j=0;j<4;j++){
                    V tip=Stack(j),low=At(tip.x,20,tip.z);
                    Tube(low,tip,2.166f,0xc18958,wall,28,1.135f,true);
                    for(int k=0;k<4;k++){
                        V ring=V.Lerp(low,tip,.22f+k*.154f);
                        Disc(ring,2.026f-k*.152f,k==3?.626f:.163f,k==3?trav:steel,rail,26);
                    }
                    Tube(tip-Y*2.786f,tip+Y*.19f,1.324f,clay,painted,28,1.196f,true);
                    for(int n=0;n<3;n++)Disc(tip-Y*(n*.506f),1.396f,.197f,n==0?iron:trav,wall,32);
                    for(int s=-1;s<=1;s+=2){
                        V p=low+s*2.147f*X,q=tip+s*1.223f*X-3.069f*Y;
                        Edge(p,q,.172f,trav,wall);
                    }
                }
                for(int j=0;j<5;j++){
                    float x=-32.07f-j*5.449f;
                    float y=16.335f-j*.753f;
                    V a=At(x,y,102.53f),b=At(x+3.95f,-8.141f,85.978f);
                    V direction=(b-a).normalized;
                    Tube(a,b,1.316f,rosso,painted,20,-1,true);
                    for(int k=0;k<8;k++){
                        V v=V.Lerp(a,b,(k+.41f)/8);
                        Tube(v,v+direction*.269f,1.406f,k%3==0?tan:iron,rail,18,-1,true);
                    }
                    B(x,10.6f,102.2f,3.99f,20.19f,.761f,iron,crystal);
                    for(int k=0;k<4;k++)B(x-1.545f+k*1.034f,10.68f,101.557f,.157f,20.19f,.667f,tan,wall);
                    for(int k=0;k<7;k++)B(x,20.43f-k*3.183f,101.67f,4.28f,.124f,.61f,steel,rail);
                    Edge(a+At(-2.494f,5.769f,-.996f),b+At(-3.663f,-4.273f,-1.271f),1.457f,trav,wall,1.62f);
                    B(x-2.494f,13.53f,101.252f,1.427f,18.243f,2.045f,trav,wall);
                    B(x-2.495f,21.97f,100.327f,1.55f,.555f,1.3f,copper,rail);
                }
                B(-43,19.47f,99.41f,22,2.674f,1.012f,steel,rail);
                Print(7,At(-43,19.527f,98.865f),21.56f,2.336f,-Z);
                for(int k=0;k<9;k++){
                    float z=104.74f+k*2.029f;
                    B(-29.371f,10.382f,z,.35f,21.98f,1.549f,cobalt,crystal);
                    B(-29.016f,10.382f,z-.946f,.912f,22.531f,.384f,tan,wall);
                    for(int row=0;row<6;row++)B(-29.1f,3.34f+row*3.398f,z,.411f,.151f,1.957f,lime,wall);
                }
                B(-42,-9,89.4f,32,22,12,clay,wall);
                B(-42,2,89,32.3f,.57f,12.91f,lime,wall);
                for(int j=-4;j<=4;j++)B(-42+j*3.445f,-2.6f,83.18f,2.586f,7.8f,.326f,iron,crystal);
                // Four conductors head for the traction substations on the left bank only.
                V[] pylon={At(-36,25.56f,104),At(-35.6f,17.34f,81),At(-27,12.174f,65),At(-16.5f,8.281f,46)};
                for(int j=0;j<4;j++){
                    V a=pylon[j];float h=j==0?4:j==3?11.45f:a.y+15;
                    for(int s=-1;s<=1;s+=2){
                        Edge(a+X*(.52f*s),a-Y*h+X*(s*1.587f),.183f,steel,rail);
                        Edge(a+X*3.226f*s,a-Y*1.93f,.127f,steel,rail);
                    }
                    Edge(a-X*3.813f,a+X*3.813f,.249f,steel,rail);
                    for(int k=-2;k<=2;k++)if(k!=0){
                        V u=a+X*k*1.68f;
                        Tube(u,u+Y*1.114f,.104f,steel,rail);
                        for(int b=0;b<4;b++)Disc(u+Y*(.37f+.172f*b),.243f,.091f,trav,stone,10);
                        if(j>0)Wire(u+Y,pylon[j-1]+X*k*1.68f+Y,1.907f,.042f,iron,20);
                    }
                    for(int k=0;k<h/2-1;k++){
                        float w=.52f+2*k/h;
                        Edge(a-Y*(2*k)-X*w,a-Y*(2*k+2)+X*w,.092f,steel,rail);
                        Edge(a-Y*(2*k)+X*w,a-Y*(2*k+2)-X*w,.087f,steel,rail);
                    }
                }
                Finish();
            }

            static void District(){
                Begin("CN   Case a gradinata");
                // Residential slabs retreat by a full gallery on every storey.
                for(int block=0;block<4;block++){
                    float x=new[]{45,72,-77,102}[block],z=new[]{113,104,99,142}[block];
                    int count=new[]{9,7,9,12}[block],s=x<0?-1:1;
                    for(int j=0;j<count;j++){
                        float y=-12.27f+j*4.76f,back=z+j*2.18f;
                        B(x,y,back,26,4.848f,22,tan,wall);
                        B(x,y+.46f,back-11,25.642f,2.743f,.357f,cobalt,crystal);
                        B(x,y-1.57f,back-11.632f,27.523f,.911f,3.148f,trav,wall);
                        B(x,y-.559f,back-13.17f,27.413f,.953f,.148f,clay,wall);
                        B(x,y-.029f,back-13.156f,27.643f,.139f,.281f,iron,rail);
                        B(x-s*13.046f,y+.35f,back,.233f,2.87f,20,steel,crystal);
                        B(x-s*13.6f,y-1.565f,back,1.577f,.946f,22.3f,trav,wall);
                        for(int k=-7;k<=7;k++){
                            B(x+k*1.712f,y+.41f,back-11.29f,.215f,2.857f,.26f,steel,rail);
                            B(x-s*13.15f,y+.41f,back+k*1.384f,.237f,3.197f,.14f,tan,wall);
                        }
                        for(int q=-1;q<=1;q+=2){
                            float u=x+q*8,len=j*2.18f+2.12f;
                            V c=At(u,y-1.46f,z-13.44f+len*.5f);
                            B(c.x,c.y,c.z,2.659f,.371f,len,steel,rail);
                            for(int t=-1;t<=1;t+=2){
                                float v=u+1.227f*t;
                                B(v,c.y+.824f,c.z,.086f,1.467f,len,clay,wall);
                                B(v,c.y+1.654f,c.z,.154f,.186f,len,trav,wall);
                                for(int i=0;i<5;i++)B(v,c.y-1.153f,c.z+len*(i*.21f-.42f),.231f,2.437f,.198f,steel,rail);
                            }
                        }
                    }
                    for(int q=-1;q<=1;q+=2){
                        float h=count*4.76f-10.99f,u=x+q*8;
                        B(u,(h+bed)*.5f,z-14.8f,3.994f,h-bed+1,4.803f,lime,wall);
                        B(u,h+.271f,z-14.8f,4.516f,.881f,5.322f,clay,wall);
                        B(u,(h+bed)*.5f,z-17.19f,2.56f,h-bed-2,.29f,steel,crystal);
                        for(int j=0;j<count;j++){
                            float y=-12.27f+j*4.76f;
                            B(u,y,z-17.38f,2.756f,.285f,.341f,tan,wall);
                            B(u-s*2.028f,y,z-14.86f,.206f,3.944f,2.841f,steel,crystal);
                            for(int v=-1;v<=1;v+=2)B(u-s*2.098f,y,z-14.86f+v*.637f,.136f,4.126f,.129f,trav,rail);
                        }
                        for(int v=-1;v<=1;v+=2)B(u+v*1.198f,(h+bed)*.5f,z-17.471f,.164f,h-bed,.138f,clay,rail);
                        Edge(At(u-s*2.043f,h-4.124f,z-15.775f),At(u-s*2.33f,-10.87f,z-20.59f),1.05f,tan,wall);
                        Edge(At(u,h-4.124f,z-17.41f),At(u,-10.87f,z-21.16f),.32f,rosso,rail);
                    }
                }
                Finish();
                Begin("CN   Cantiere e citta lontana");
                for(int s=-1;s<=1;s+=2){
                    B(s*89,-8,29,71,16,45,clay,wall);
                    for(int i=0;i<11;i++){
                        float x=s*(18+i*6.33f),z=43.8f-5.6f*(i%4),h=R(6,36);
                        B(x,h*.5f-5,z,6.388f,h,11,trav,wall);
                        for(int j=0;j<h/3;j++)B(x,h-7.11f-j*3,z+5.57f,5.17f,1.748f,.27f,cobalt,crystal);
                    }
                    for(int j=0;j<6;j++){
                        float x=s*(63+j*13.67f);
                        B(x,-7.97f,66,12.9f,19,23,clay,wall);
                        for(int k=0;k<6;k++){
                            float z=56.631f+k*3.71f;
                            B(x-s*6.58f,-6.872f,z,.483f,12.974f,3.051f,iron,crystal);
                            B(x-s*6.931f,-8.11f,z-1.707f,.57f,17.996f,.494f,lime,wall);
                            for(int v=-1;v<=1;v++)B(x-s*6.829f,-6.242f+v*3.32f,z,.153f,.203f,3.38f,trav,rail);
                        }
                        B(x,1.67f,66,13.12f,.36f,23.43f,steel,rail);
                    }
                }
                for(int j=0;j<4;j++)for(int k=-12;k<=12;k++){
                    float x=k*15.09f+R(-3,3),z=154+j*40+R(-8,12),w=R(8,17),h=R(14,58)+j*6;
                    if(Abs(x)<28)h*=.51f;
                    int c=Pick(clay,tuff,tan,trav,0xb88452);
                    B(x,h*.5f-11,z,w,h,19,c,wall);
                    B(x,h-10,z,w*.61f,3.51f,12,steel,wall);
                    B(x,h-8.03f,z,w*.82f,.654f,13.64f,lime,wall);
                    if(k%4==0)Tube(At(x,h-7,z),At(x,h+R(2,14),z),.297f,iron,rail,7);
                    for(int u=1;u<h/3.84f;u++)B(x,h-9.9f-u*3.84f,z-9.61f,w*.924f,2.043f,.385f,steel,crystal);
                    for(int s=-1;s<=1;s++)B(x+w*s*.346f,h*.5f-11,z-9.84f,w*.08f,h,.721f,c,wall);
                }
                Finish(false);
            }

            static void SteamJets(){
                Material previous=mat;mat=Surface("Vapour");
                Begin("CN   Vapore del mattino");
                void Jet(V at,float width,float rise,float period,int c,byte alpha){
                    for(int k=0;k<24;k++){
                        int a=pts.Count;
                        var col=ColorFor(c);col.a=alpha;
                        for(int v=0;v<4;v++){
                            pts.Add(at);normals.Add(At(width,rise,period));
                            ids.Add(new Vector2(v,(k+.11f)/24));paint.Add(col);
                        }
                        Tri(a,a+1,a+2);Tri(a,a+2,a+3);
                    }
                }
                for(int i=0;i<4;i++)Jet(Stack(i),7.2f+i*.25f,14.82f,9.4f+i*.74f,0xffedce,94);
                Jet(At(-32,.5f,84),3.55f,8.14f,6.23f,0xfccf9f,97);
                Jet(At(28,-11,72),3.1f,11.8f,7.74f,0xffddaf,91);
                Jet(At(-8,-16,63),1.75f,6.16f,5.761f,0xfde3c4,95);
                Finish(false);
                var mesh=group.GetComponent<MeshFilter>().sharedMesh;
                mesh.bounds=new Bounds(At(-6,22,97),At(135,107,85));
                UnityEditor.EditorUtility.SetDirty(mesh);mat=previous;
            }
        }
    }
}
