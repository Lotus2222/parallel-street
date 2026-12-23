using UnityEngine;
using V = UnityEngine.Vector3;

public static partial class BuildLane
{
    static V P(float x,float z,float h=0)=>new V(x,G(z)+h,z);
    static void Strip(float x0,float x1,float z0,float z1,float h,int c,int k=0){
        Quad(P(x0,z0,h),P(x0,z1,h),P(x1,z1,h),P(x1,z0,h),c,k);
    }
    static void Cover(float x,float z,float r){
        V c=P(x,z,.009f),right=V.right,into=new V(0,-.072f,1);
        V normal=V.Cross(into,right).normalized;
        // Cast rim, locking slots and anti-slip lozenges on the inclined plane.
        Tube(c-normal*.02f,c-normal*.002f,r+.041f,0x323434,metal,48,-1,true);
        Tube(c,c+normal*.004f,r+.018f,0x595755,metal,48,-1,true);
        c+=normal*.006f;
        for(int i=0;i<32;i++){
            float t=i*Mathf.PI/16,u=(i+1)*Mathf.PI/16;
            Face(c,c+(right*Mathf.Sin(t)+into*Mathf.Cos(t))*r,c+(right*Mathf.Sin(u)+into*Mathf.Cos(u))*r,0x43494b,metal);
        }
        Loop(c,right*r,into*r,.006f,0x282824,48);
        Loop(c,right*r*.82f,into*r*.82f,.006f,0x827f71,40);
        Loop(c,right*r*.267f,into*r*.267f,.004f,0xa5a293,28);
        for(int j=0;j<24;j++){
            float a=j*Mathf.PI/12;
            V t=right*Mathf.Cos(a)+into*Mathf.Sin(a),b=V.Cross(normal,t);
            V at=c+t*r*.916f;
            if(j%6==0){
                Box(at,b*.031f,normal*.003f,t*.012f,0x191e21,metal);
            }else Edge(at-b*.019f,at+b*.019f,.007f,0x777665);
        }
        for(int j=-1;j<=1;j++){
            V mid=c+right*j*.029f;
            Edge(mid-into*.028f,mid+into*.028f,.011f,0x969485);
        }
        for(int j=-3;j<=3;j++)for(int l=-3;l<=3;l++){
            if(j*j+l*l>12||j*j+l*l<3)continue;
            Edge(c+right*r*(j*.21f-.066f)+into*r*(l*.21f-.061f),c+right*r*(j*.21f+.066f)+into*r*(l*.21f+.061f),.012f,0x676761);
        }
    }
    static void Lane(Transform afternoon){
        Folder("01   Slope");
        Transform shared=parent;
        Begin("Street");
        Strip(-2.017f,2.017f,-15,52,0,0x757879,asphalt);
        Hit(0,G(19)-.163f,19,24,.323f,68.43f,Mathf.Atan(.072f)*Mathf.Rad2Deg);
        for(int s=-1;s<=1;s+=2){
            Strip(2*s,9*s,-15,52,-.012f,0x93928a);
            for(int i=0;i<68;i++){
                float z=i-15;
                if(z>=52){R();continue;} // Keep subsequent seeded variations stable.
                int colour=Tone(0xb6b3a8,R(.91f,1.025f));
                // Cut the drain into a solid kerb rather than drawing a flat grate.
                V course=new V(0,-.072f,1);
                V vertical=new V(0,1,.072f).normalized;
                void Kerb(float left,float right,float from,float to){
                    Box(P((left+right)*s*.5f,z+(from+to)*.5f,-.034f),
                        V.right*((right-left)*.5f),vertical*.047f,course*((to-from)*.5f),colour,0);
                }
                bool drain=(i+(s+1)*2)%9==0;
                if(drain){
                    Kerb(2.016f,2.335f,0,.064f);Kerb(2.016f,2.335f,.569f,.998f);
                    Kerb(2.016f,2.052f,.064f,.569f);Kerb(2.316f,2.335f,.064f,.569f);
                }else Kerb(2.016f,2.335f,0,.998f);
                Strip(2.018f*s,2.331f*s,z+.985f,z+1,.012f,0x63696a);
                Strip(1.999f*s,2.016f*s,z,z+1,.012f,0x54585b);
                Strip(2.331f*s,2.342f*s,z,z+1,.012f,0x575d61);
                if(drain){
                    Strip(2.052f*s,2.316f*s,z+.066f,z+.565f,-.007f,0x151819,metal);
                    for(int j=0;j<12;j++)Box(P(2.184f*s,z+.09f+j*.041f,.002f),V.right*.132f,vertical*.013f,course*.0084f,0x595c5b,metal);
                    for(int j=0;j<3;j++)Box(P((2.064f+.119f*j)*s,z+.316f,.005f),V.right*.008f,vertical*.013f,course*.253f,0x676966,metal);
                    for(int j=0;j<4;j++){
                        V at=P((2.064f+(j%2)*.238f)*s,z+.09f+(j/2)*.451f,.019f);
                        Tube(at,at+vertical*.004f,.009f,0x888780,metal,6,-1,true);
                    }
                }
            }
            for(int j=0;j<150;j++){
                float z=R(-14,52),x=s*(j%4==0?R(1.99f,2.012f):R(2.324f,2.73f));
                if(j%2==0){
                    for(int k=0;k<7;k++)Blade(P(x,z,.012f),new V(R(-.069f,.069f),R(.055f,.207f),R(-.086f,.086f)),.013f,Pick(0x708041,0x919650,0x4b7035),.26f);
                }
                else Blade(P(x*R(.54f,.99f),z,.023f),new V(R(-.07f,.07f),0,.075f),.023f,Pick(0x967440,0xce994e,0x98a254),.04f);
            }
            // A continuous kerb inside the boundaries keeps side gaps out of the route.
            Hit(s*5.075f,-1,19,4.06f,14,68);
        }
        Cover(-.63f,5,.326f);Cover(.76f,19,.28f);Cover(-.4f,39,.336f);
        group.gameObject.layer=28; // Exclude the receiver from the wet-road mirror.
        Finish();
        Begin("Hill anchors");
        float y=G(52);
        Hit(0,y+.175f,52,29,4,.4f);
        B(0,G(-14)+.42f,-14,24,2.26f,.28f,0xaba99b,brick);
        B(0,G(-14)+1.555f,-14,24,.082f,.38f,0xd2cdbc);
        Hit(0,G(-14)+.4f,-14,24,3,.35f);
        Finish();
        Folder("02   Doorways",afternoon);
        Begin("Rear court",0,G(-16),-16);
        B(0,2, -4,19,9,7,0xe2d4bd);
        for(int i=-2;i<=2;i++)for(int j=0;j<2;j++)Window(i*3.4f,j*2.79f+1.83f,-.5f,1.95f,1.45f,0x4f6466);
        Roof(19,7,6.5f,-4,1,0xe2d4bd);Finish();

        Home(0,-1,-8.2f,9.6f,2.79f,2.53f,2,1,0xd5d7cf,0x616865,0xbab7aa,false,true);
        Home(1,-1,2.64f,10.23f,2.73f,1.91f,3,0,0xe4dcc5,0x526965,0xaaa797,true);
        Home(2,-1,13.8f,9.42f,2.56f,3.25f,2,1,0xe7e1cd,0x645e55,0xbdb9ac,false,true);
        Home(3,-1,24.6f,10.28f,2.96f,1.81f,3,2,0xd5d7ce,0x606971,0xaba89e,true);
        Home(4,-1,35.76f,10.66f,2.54f,2.64f,2,1,0xe7ddc4,0x575654,0xc3beb2,false,true);
        Home(5,-1,46.95f,10.46f,3.17f,4.63f,2,2,0xc2ccb9,0x67665c,0xb6b6aa,false);
        Home(6,1,-8.7f,9.41f,2.68f,2.37f,3,2,0xbfc7ca,0x4d656c,0xa3a39c,true);
        Home(7,1,1.94f,10.55f,2.817f,3.25f,2,1,0xe6d5bf,0x57585a,0xbcb9b2,false,true);
        Home(8,1,13.26f,10.30f,2.59f,2.18f,2,1,0xe5e2d3,0x496565,0xaaa598,false);
        Home(9,1,24.28f,10.43f,2.68f,2.15f,4,0,0xd8c8b3,0x69615c,0xc4bbae,true);
        Home(10,1,35.2f,9.78f,2.84f,2.86f,2,1,0xf0e6cc,0x6a645b,0xbab6ac,false,true);
        Home(11,1,46.62f,11.77f,3.2f,4.77f,2,2,0xdce1d8,0x677578,0xb7b4ad,true);

        Folder("03   Leaves and pots",afternoon);
        Tree(0,-3.67f,-6,5.4f,1.21f,0x69943b);
        Tree(1,3.95f,5.9f,7.47f,-1.42f,0x63873e);
        Tree(2,-4.07f,11.94f,5.99f,.91f,0x58843c);
        Tree(3,3.85f,17.4f,4.01f,-.61f,0x80923a);
        Tree(4,-3.7f,30.8f,6.73f,.93f,0x819b49);
        Tree(5,4.29f,37.8f,4.73f,-.61f,0x548455);
        Tree(6,-4.92f,47.2f,4.29f,-.05f,0x748a33);
        Tree(7,5.25f,50.8f,4.39f,.15f,0x57834a);
        Tree(8,2.96f,-14.725f,6.07f,-1.4f,0x729c52);
        Planters(1,-1,2.43f,4.64f,4);Planters(2,1,2.17f,11.14f,3);
        Planters(3,-1,2.41f,16.2f,2);Planters(4,1,2.27f,22.12f,5);
        Planters(5,-1,2.16f,32f,3);Planters(6,1,2.66f,44.67f,3);
        parent=shared;
        // The same bicycle is the landmark in every world. Keep both its
        // mesh and its collider under the permanent street, outside each era.
        Bike(2.453f,4.57f,1);
        Folder("04   Wires",afternoon);
        float[] zs={-10.1f,7.17f,25.43f,45.3f};
        for(int j=0;j<zs.Length;j++)Pole(j,1,2.256f,zs[j],j%2==1);
        Begin("Cable");
        for(int j=0;j<zs.Length-1;j++){
            float a=zs[j],b=zs[j+1];
            for(int k=0;k<3;k++){
                float x=k==0?2.59f:k==1?1.576f:2.936f;
                Wire(P(x,a,k==0?5.911f:8.217f),P(x,b,k==0?5.911f:8.217f),k==0?.96f:.62f,k==0?.021f:.013f);
            }
            Wire(P(2.256f,a,6.935f),P(-5.58f,a+4,5.14f),.487f,.014f);
            Wire(P(2.256f,b,5.89f),P(-5.2f,b-4.64f,5.744f),.64f,.012f);
        }
        Finish();
    }

    static void CityBlock(float x,float z,float w,float d,float top,int c,bool detail){
        int style=Random.Range(0,5);
        int rim=Tone(c,.96f);
        float front=z-d*.5f, mid=top*.5f-20;
        B(x,mid,z,w,top+40,d,c,far);
        // Shallow parapets and clusters of small roof services catch the sun.
        B(x,top,z,w+.24f,.26f,d+.24f,0x83939b,far);
        B(x,top+.31f,front,w+.33f,.53f,.22f,rim,far);
        for(int s=-1;s<=1;s+=2)B(x+w*.5f*s,top+.31f,z,.27f,.53f,d,c,far);
        float tx=x+R(-.27f,.27f)*w;
        B(tx,top+.89f,z,w*.29f,1.8f,d*.41f,Tone(c,1.1f),far);
        if(detail||R()<.47f){
            B(tx,top+1.836f,z,w*.29f+.23f,.18f,d*.45f,rim,far);
            for(int j=0;j<3;j++){
                float v=x-.31f*w+1.56f*j;
                B(v,top+.58f,z-d*.34f,1.23f,.9f,1.12f,0xb6bdb6,far);
                B(v,top+1.03f,z-d*.34f,1.04f,.08f,.89f,0x6a7a81,far);
            }
            if(R()<.5f){
                Tube(new V(tx,top,z),new V(tx,top+4.7f,z),.049f,0x535f67,6,5);
                B(tx,top+4.4f,z,1.74f,.066f,.065f,0x667984,far);
            }
        }
        float h=R(2.89f,3.51f);
        int face=Pick(0x465f70,0x354854,0x536777,0x637a83);
        int count=Mathf.Max(3,(int)(w/2.56f));
        for(float y=top-h*.63f;y> -25;y-=h){
            if(detail&&style!=0&&style!=3){
                for(int side=-1;side<=1;side+=2){
                    float u=x+side*w*.485f;
                    B(u,y,front-.184f,.112f,h+.056f,.19f,Tone(c,.643f),far);
                    B(u,y+.66f,front-.303f,.193f,.077f,.154f,0x808789,far);
                }
            }
            if(style==0 || style==3){
                B(x,y,front-.06f,w*.89f,h*.67f,.165f,face,far);
                B(x,y-.69f,front-.59f,w*.933f,.32f,1.23f,c,far);
                B(x,y-.31f,front-1.17f,w*.928f,.62f,.09f,rim,far);
                B(x,y+.11f,front-1.17f,w*.928f,.107f,.09f,0x617782,far);
            }else{
                for(int i=0;i<count;i++){
                    float u=x+(i+.5f-count*.5f)*w/count;
                    int tint=R()>.85f?Tone(c,.765f):Tone(face,R(.73f,1.48f));
                    B(u,y,front-.062f,w/count*(style==1?.45f:.74f),h*(style==1?.52f:.67f),.165f,tint,far);
                    if(detail) B(u,y-h*.33f,front-.155f,w/count*.76f,.113f,.26f,c,far);
                }
            }
            if(detail||style==4){
                B(x,y+1.02f,front-.145f,w,.152f,.38f,Tone(c,.94f),far);
                for(int q=-1;q<=1;q+=2){
                    B(x+(x>0?-1:1)*w*.5f,y,z+d*.26f*q,.132f,h*.448f,d*.23f,face,far);
                }
            }
        }
        if(style==0||style==3)for(int i=1;i<count;i++)
            B(x+(i/(float)count-.5f)*w,top*.5f-12,front-.25f,.225f,top+24,.7f,c,far);
        if(detail)B(x-w*.426f,mid,front-.315f,.128f,top+40,.276f,Tone(c,.8f),far);
    }
    static void Tower(float x,float z,float w,float top,int c,bool aerial){
        float h=top+21,y=top-h*.5f;
        B(x,y,z,w,h,w*.77f,c,far);
        B(x+.21f*w,y+1.5f,z+.41f*w,w*.7f,h+3,w*.65f,Tone(c,.84f),far);
        B(x-.065f*w,top+.98f,z,w*.71f,2,w*.57f,0xa3b0b2,far);
        B(x-.18f*w,top+2,z,w*.32f,2.1f,w*.48f,0xd8d9cd,far);
        for(int s=-1;s<=1;s+=2){
            float side=x+s*(w*.5f+.046f);
            for(int j=0;j<4;j++)B(side,y,z+w*(-.289f+j*.18f),.17f,h-.78f,w*.131f,0x516b81,far);
            for(float level=top-3.27f;level> -20;level-=3.27f)
                B(side,level,z,.319f,.64f,w*.789f,Tone(c,.91f),far);
            B(x+s*w*.32f,top+1.827f,z-w*.293f,.54f,3.817f,.55f,c,far);
        }
        if(aerial){
            Tube(new V(x,top+2,z),new V(x,top+13.2f,z),.38f,0x405460,6,7,.102f);
            B(x,top+3.6f,z,1.76f,1.76f,2.4f,0x8d9695,far);
            B(x+3.5f,top+3.6f,z,.169f,5.23f,.169f,0x505962,far);
        }
        float f=z-w*.385f;
        for(int j=0;j<6;j++)B(x+w*(j-2.5f)*.162f,y,f-.075f,w*.133f,h-.71f,.21f,0x4e758d,far);
        for(float t=top-3.27f;t> -20;t-=3.27f)
            B(x,t,f-.205f,w,.59f,.35f,Tone(c,.88f),far);
        B(x+w*.34f,y,f-.21f,.74f,h+1,.57f,0xe4dfcf,far);
    }
    static void City(Transform afternoon){
        Folder("05   Other side of the valley",afternoon);
        Random.InitState(7641);
        int[] palette={0xe9e0d1,0xcdbfad,0xe2e0d7,0xe4ded0,0xb7c5c7,0x9fb5c0,0xc99883,0xc5c7c4};
        for(int k=0;k<7;k++){
            Begin("Town-"+k);
            float z=new float[]{80,105,132,166,207,260,312}[k];
            for(float x=-z*1.01f-19;x<z*1.08f;){
                float w=R(8,14)+k*.873f;
                float y=R(-17,-10)+k*3.89f;
                if(k>1&&R()<.47f)y+=R(4,9)+k*1.73f;
                if(k>3&&R()<.22f)y+=R(4,15);
                if(k<=2)y-=Mathf.Max(0,6-Mathf.Abs(x)*.13f);
                if(k>=2 && k<6)y-=Mathf.Max(0,1-Mathf.Abs(x)*.037f)*12f;
                if(k<=2&&Mathf.Abs(x)<13)y-=4;
                if(k==6)y+=12;
                CityBlock(x,z+R(-5,5),w,R(8,15),y,Pick(palette),k<3);
                x+=w+R(1,4);
            }
            Finish(false);
        }
        Begin("Afternoon skyline");
        // Offset office crowns beyond the last residential row.
        Tower(-38,288,17.83f,58.67f,0x7c989f,false);
        Tower(59,286,13.33f,39.51f,0xb7bbb6,true);
        Tower(37,285,17.71f,51.3f,0xb9c6c9,false);
        Tower(6.9f,236,12.81f,43f,0xb1c8ce,true);
        Tower(-10.8f,183f,11.3f,24.86f,0xe4d6ba,false);
        Tower(32.57f,234f,16.24f,30.1f,0xcaad96,false);
        Tower(77,209,13,47,0xc8d9d9,false);
        Tower(-85,226,16,43,0xb9bec2,false);
        Tower(-69,227,12,35,0xa7ced6,false);
        for(int side=-1;side<=1;side+=2)for(int i=-5;i<6;i++)
            CityBlock(side*R(27,35),i*15,12,11,R(2,9),Pick(palette),true);
        Finish(false);
        // Keep the ridge and the first part of the descent in all worlds.
        Folder("06   Ridge and trees");
        Begin("Ridge and upper ground");
        for(int row=0;row<2;row++){
            float z=354+row*96;
            for(int a=-160;a<160;a++){
                float y(float t)=>19+row*27+Mathf.PerlinNoise(t*.051f,1+row*2)*36+Mathf.PerlinNoise(t*.49f,4)*5;
                Quad(new V(a*4,-70,z),new V(a*4,y(a),z),new V(a*4+4,y(a+1),z),new V(a*4+4,-70,z),row==0?0x456276:0x4d6e82,far);
            }
        }
        B(0,-25,206,680,1,319,0x78927e,far);
        Box(new V(0,-1.21f,16),V.right*38,V.up*.033f,new V(0,-.072f*36,36),0x788776,0);
        Finish(false);
        HillsidePlanting();
    }
}
