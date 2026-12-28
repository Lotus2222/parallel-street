using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void Blossom(V p,float r,int color,int k=bloom){
            for(int j=0;j<2;j++)for(int i=0;i<8;i++){
                float a=(i+.5f*j)*circle/8;
                Petal(p,p+Rad(a)*r*(.97f-.4f*j)+Y*r*(.49f+.44f*j),
                    Rad(a+PI*.5f)*r*(.32f-.09f*j),Rad(a)*r*.123f-Y*.08f*r,Shade(color,.103f),k);
            }
            Oval(p+Y*.41f*r,.302f*r,.302f*r,.302f*r,k==bloom?lamp:buff,k,7,3);
        }
        // Four-armed goddess in relief, seated on a double lotus. Positive Z is out of the wall.
        static void Sri(V p,float s,bool close,int form=0){
            V A(float x,float y,float d)=>p+new V(x,y,d)*s;
            int flesh=close?0xd39554:0xe1ac72, trim=close?0xf8ca77:buff,cloth=close?0xb9703a:honey;
            void Form(V a,float u,float v,float d,int color)=>Oval(a,u*s,v*s,d*s,color,sandstone,close?14:7,close?9:5);
            void Limb(V a,V b,float r,float end,int c){
                Tube(a,b,r*s,c,sandstone,close?11:7,end*s);
                Form(b,end,end,end,c);
            }
            void Bangle(V a,V b,float t,float r){
                Tube(V.Lerp(a,b,t-.053f),V.Lerp(a,b,t+.053f),r*s,trim,sandstone,9,r*s,true);
            }
            Tube(A(0,1.23f,-.034f),A(0,1.23f,.048f),.72f*s,caramel,sandstone,28,.692f*s,true);
            Ellipse(A(0,1.23f,.053f),X*.663f*s,Y*.663f*s,.034f*s,trim,sandstone,28);
            LotusWheel(A(0,1.23f,.058f),.627f*s,18,sand);
            Form(A(0,.145f,.21f),.723f,.164f,.39f,cloth);
            for(int j=-5;j<=5;j++){
                float f=j/5.5f;
                Petal(A(.588f*f,.237f,.545f-.257f*f*f),A(.758f*f,.009f,.547f-.291f*f*f),
                    X*s*.073f,Z*s*.102f,trim,sandstone);
            }
            Form(A(.035f,.512f,.239f),.341f,.264f,.208f,cloth);
            Form(A(-.01f,.824f,.22f),.205f,.342f,.168f,flesh);
            Form(A(-.035f,1.015f,.233f),.315f,.241f,.178f,flesh);
            Tube(A(-.015f,1.07f,.233f),A(0,1.365f,.26f),.119f*s,flesh,sandstone,10,.085f*s);
            Form(A(0,1.416f,.258f),.196f,.235f,.179f,flesh);
            Form(A(0,1.33f,.289f),.149f,.138f,.141f,flesh);
            Form(A(0,1.353f,.438f),.034f,.067f,.034f,flesh);
            Form(A(0,1.288f,.427f),.053f,.016f,.009f,cloth);
            Turn(A(0,1.523f,.254f),s,trim,sandstone,12,0,.211f,.063f,.225f,.084f,.181f,.233f,.14f,.263f,.157f,.319f,.084f,.401f,.005f);
            for(int side=-1;side<=1;side+=2){
                V hip=A(side*.103f,.53f,.201f),knee=A(side*.49f,.414f,.377f),heel=A(-side*.172f,.41f,.502f+side*.05f);
                Limb(hip,knee,.169f,.137f,cloth);Limb(knee,heel,.131f,.073f,flesh);
                Bangle(knee,heel,.84f,.098f);
                Form(heel+X*(-side*.064f*s),.147f,.06f,.073f,flesh);
                V shoulder=A(.244f*side-.036f,1.08f,.212f);
                Form(shoulder,.112f,.115f,.112f,flesh);
                for(int arm=0;arm<=1;arm++){
                    V elbow=arm==0?A(.38f*side,.784f,.316f):A(.576f*side,.879f,.143f);
                    V hand=arm==1?A(.67f*side,1.178f,.296f):side>0?A(.235f,.605f,.509f):A(-.409f,1.001f,.495f);
                    Limb(shoulder,elbow,.097f,.067f,flesh);Limb(elbow,hand,.076f,.044f,flesh);
                    Bangle(shoulder,elbow,.39f,.102f);Bangle(elbow,hand,.849f,.061f);
                    Form(hand,.065f,.079f,.041f,flesh);
                    if(arm==1){
                        Tube(hand-Y*.118f*s,hand+Y*s*.144f,.012f*s,trim,sandstone,6);
                        V tool=hand+Y*.179f*s;
                        if(form<0&&side>0){
                            Tube(hand,tool+Y*.21f*s,.013f*s,trim,sandstone,6);
                            for(int k=-1;k<=1;k+=2){
                                V v=tool+X*.079f*k*s+Y*.03f*s;
                                Tube(tool-Y*.064f*s,v,.016f*s,trim,sandstone,6);
                                Tube(v,v+Y*.111f*s,.018f*s,trim,sandstone,6,.005f*s);
                            }
                        }else if(form>0&&side<0){
                            Ellipse(tool,X*s*.144f,Y*s*.144f,.023f*s,trim,sandstone,16);
                            LotusWheel(tool,.139f*s,9,trim);
                        }else if(form>0){
                            Form(tool,.085f,.124f,.078f,trim);
                            Ellipse(tool+Z*.076f*s,X*.06f*s,Y*.06f*s,.011f*s,cloth,sandstone,11);
                            Tube(tool,tool+Y*s*.197f+X*.067f*s,.052f*s,trim,sandstone,6,.015f*s);
                        }else Blossom(hand+Y*.114f*s,.162f*s,trim,sandstone);
                    }else if(side<0&&close){
                        for(int i=-2;i<=2;i++){
                            V a=hand+X*(i*s*.021f)+Y*.029f*s;
                            Limb(a,a+Y*((.103f-i*i*.007f)*s),.013f,.008f,flesh);
                        }
                    }
                }
                Form(A(.183f*side,1.389f,.258f),.051f,.092f,.053f,flesh);
                if(close){
                    Ellipse(A(.194f*side,1.294f,.31f),X*s*.039f,Y*s*.069f,.013f*s,trim,sandstone,11);
                    Form(A(.074f*side,1.398f,.426f),.051f,.011f,.011f,umber);
                    Edge(A(side*.018f,1.445f,.437f),A(side*.119f,1.453f,.412f),.012f*s,caramel,sandstone);
                    for(int j=0;j<4;j++)Edge(A(side*(.173f+j*.015f),.712f,.355f),A(side*(.283f+j*.061f),.433f,.537f),s*.017f,honey,sandstone);
                }
            }
            if(form<0){
                Ellipse(A(.172f,1.821f,.379f),X*.101f*s,Y*.074f*s,.021f*s,trim,sandstone,12,PI,circle);
                for(int j=0;j<5;j++){
                    V v=A(.071f*j-.184f,1.764f,.226f);
                    Tube(v,A(.026f*j-.239f,1.247f,.243f),.027f*s,cloth,sandstone,6);
                }
            }
            for(int i=0;i<(close?3:1);i++)
                Ellipse(A(-.027f,1.175f,.409f+i*.009f),X*s*(.141f+i*.037f),Y*s*(.128f+i*.076f),s*.018f,trim,sandstone,14,PI,circle);
            Form(A(-.027f,.9f,.422f),.042f,.057f,.024f,trim);
            if(close){
                Form(A(0,1.486f,.433f),.019f,.026f,.014f,lac);
                Form(A(.005f,.686f,.252f),.243f,.042f,.198f,trim);
                LotusWheel(A(0,1.579f,.478f),s*.063f,8,brass,gold);
            }
        }
        static void Kudu(V p,float r,int c,bool full){
            Tube(p-Z*r*.051f,p+Z*r*.06f,r,caramel,sandstone,14,r*.89f,true);
            Ellipse(p+Z*.108f*r,X*r,Y*r,r*.172f,c,sandstone,full?16:9,-.43f,PI+.43f);
            V peak=p+Y*r*1.38f+Z*.118f*r;
            Petal(p+Y*r*.64f,peak,X*r*.302f,Z*r*.187f,buff,sandstone);
            if(full)LotusWheel(p+Z*r*.125f,r*.772f,9,buff);
            else Tube(p+Z*r*.051f,p+Z*r*.178f,.487f*r,c,sandstone,8,.298f*r,true);
            for(int j=-1;j<=1;j+=2)
                Edge(p+X*r*.859f*j-Y*r*.339f,p+X*r*1.3f*j-Y*r*.494f,r*.147f,c,sandstone);
        }
        static void Niche(V p,float s,bool near,int form=0){
            Block(p+Y*s*1.27f,2.26f*s,2.54f*s,.47f*s,honey);
            Block(p+Y*s*1.24f+Z*s*.239f,1.81f*s,2.24f*s,.072f*s,0x8d542e);
            Block(p+Y*s*.135f+Z*s*.318f,2.54f*s,.292f*s,.939f*s,caramel);
            Block(p+Y*s*.277f+Z*s*.414f,2.38f*s,.116f*s,.98f*s,buff);
            for(int j=-1;j<=1;j+=2)Column(p+X*j*1.065f*s+Z*s*.409f,2.566f*s,.153f*s,sand,near?1:0);
            Block(p+Y*s*2.614f+Z*s*.229f,2.84f*s,.129f*s,1.25f*s,buff);
            Course(p+Y*s*2.677f+Z*s*.229f,2.99f*s,.24f*s,1.31f*s,.218f*s,honey);
            Kudu(p+Y*2.749f*s+Z*.89f*s,.426f*s,sand,true);
            Sri(p+Y*.338f*s+Z*.32f*s,s,near,form);
        }
    }
}
