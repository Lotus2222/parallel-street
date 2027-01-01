using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void GardenBelow(){
        Begin("MX terraces");
        B(0,-10.616f,81,167,1.28f,59,0xbb9574,cantera);
        B(0,-10.231f,75.68f,51,.607f,25,0xd2ad81,cantera);
        B(0,-7.792f,52.836f,56,6.95f,1.683f,0xa98a71,cantera);
        // Beds below the lookout retain the upper path. The public steps
        // continue the slope but are outside the playable length of the lane.
        for(int row=0;row<3;row++){
            float z=53.65f+row*3.454f,y=-4.32f-row*1.87f;
            for(int i=0;i<11;i++){
                float t=y-(i+1)*.17f;
                B(3.43f,t-.729f,z+.134f+i*.268f,3.23f,1.458f,.268f,0xc59872,cantera);
                B(3.43f,t-.046f,z+.275f+i*.268f,3.22f,.081f,.037f,0x8f745c);
            }
            B(3.43f,y-2.02f,z+3.201f,3.23f,.3f,.506f,0xb48c6e,cantera);
            foreach(float x in new[]{1.994f,4.89f}){
                V a=new V(x,y+.718f,z+.09f),b=new V(x,y-1.05f,z+2.906f);
                Edge(a,b,.052f,iron);
                Edge(b,b+V.forward*.627f,.052f,iron);
                for(int j=0;j<3;j++){
                    V p=V.Lerp(a,b,j*.5f);
                    Edge(p,p-V.up*1.14f,.034f,iron);
                }
            }
            foreach(int s in new[]{-1,1}){
                float x=s<0?-13.211f:20.067f;
                int wall=row==1?0xbc5535:obsidian;
                float bed=y-1.157f;
                B(x,bed-1.24f,z+1.716f,30,2.484f,3.449f,wall,row==1?stuccoMX:lava);
                B(x,bed+.019f,z+1.71f,29.68f,.048f,3.04f,0x665137,55);
                B(x,bed+.087f,z+3.341f,30.035f,.194f,.251f,0xc49a73,cantera);
                B(x-s*14.914f,bed+.066f,z+1.654f,.168f,.161f,3.33f,0xb88c67,cantera);
                for(int j=0;j<58;j++){
                    V p=new V(x+R(-14.61f,14.61f),bed+.052f,z+R(.306f,3.067f));
                    if(j%5==0&&Mathf.Abs(p.x)<10)Agave(p,R(.481f,.941f));
                    else Bush(p,new V(.629f,.391f,.649f),Pick(0x5f752a,0x464f23,0x818535,0x797847),41,1.13f);
                }
            }
        }
        // The flowers along the upper edge are seen up close from behind the rail.
        for(int i=0;i<17;i++){
            V p=new V(1.299f-i*.491f,-5.401f,54.292f+R(-.199f,.187f));
            Bush(p,new V(.414f,.379f,.47f),Pick(0x456e28,0x70842b),69,.89f);
            if(i%5==4)continue;
            for(int j=0;j<13;j++){
                V top=p+new V(R(-.305f,.305f),R(.18f,.531f),R(-.37f,.31f));
                Tube(p,top,.005f,0x526f22,0,4);
                Petals(top,new V(.079f,.066f,.079f),Pick(0xf89c1a,0xf77913,0xffb330),8,.689f);
            }
        }
        // Clay paths break through the darker basalt, with gardens along the way.
        for(int j=0;j<3;j++){
            float x=new[]{-6.94f,11.69f,-21.17f}[j],z=new[]{67.29f,74.58f,66.34f}[j];
            B(x,-9.63f,z,7.5f,.612f,4.5f,obsidian,lava);
            B(x,-9.35f,z,7.7f,.149f,4.67f,0xd49b65,cantera);
            B(x,-9.26f,z,7.06f,.125f,4.01f,0x607432);
            for(int i=0;i<54;i++){
                V p=new V(x+R(-3.36f,3.36f),-9.18f,z+R(-1.76f,1.76f));
                Bush(p,new V(.476f,.457f,.443f),Pick(0x677d2b,0x8b8c32,0x41633a),55,1.014f);
            }
        }
        for(int i=0;i<4;i++){
            float x=-1.37f+i*3.41f;
            for(int s=-1;s<=1;s+=2)B(x+.847f*s,-9.71f,77.58f,.237f,.491f,.66f,obsidian,lava);
            for(int j=0;j<5;j++)B(x,-9.42f,77.31f+j*.14f,2.494f,.107f,.132f,0x75462e,cedar);
        }
        // A city sculpture built of two thin, offset, folded planes on one step.
        B(.746f,-9.811f,72.45f,5.17f,.31f,4,0x827163,cantera);
        B(.746f,-9.572f,72.45f,3.21f,.202f,2.871f,0x856b52,cantera);
        void Fold(V a,V b,V c,int paint){
            V thick=V.forward*.168f;
            Face(a,b,c,paint,stuccoMX);Face(a+thick,c+thick,b+thick,paint,stuccoMX);
            Quad(a,b,b+thick,a+thick,paint,stuccoMX);Quad(b,c,c+thick,b+thick,paint,stuccoMX);Quad(c,a,a+thick,c+thick,paint,stuccoMX);
        }
        Fold(new V(-.5f,-9.53f,72),new V(.81f,-4.58f,72.27f),new V(1.11f,-9.53f,73.51f),0xd64926);
        Fold(new V(.51f,-9.49f,71.5f),new V(2.84f,-6.11f,71.44f),new V(1.89f,-9.49f,72.1f),0xe9931d);
        B(-17.71f,-7.841f,84,32.2f,4.29f,.521f,0xb64946,stuccoMX);
        B(15.34f,-8.393f,86,30,3.21f,.58f,0xe3a04d,stuccoMX);
        // The far path rises towards the houses instead of ending at a blank wall.
        for(int i=0;i<12;i++){
            B(-.526f,-10.6f+i*.165f,83.74f+i*.354f,2.39f,1.397f,.356f,0xae8254,cantera);
        }
        B(-.509f,-9.311f,89.61f,2.44f,2.737f,3.89f,0xb28157,cantera);
        foreach(float x in new[]{-13.44f,-8.83f,-6.9f,-5.37f,4.721f,6.36f,12.1f}){
            Cypress(new V(x,-9.93f,82.91f),R(4.27f,8.18f),R(.661f,.955f));
            Bush(new V(x,-9.49f,82.37f),new V(.93f,.723f,.855f),0x486c36,82,1.42f);
        }
        Finish();
        Jacaranda(new V(-7.69f,-9.19f,67.16f),1.08f,.46f,2,false);
        Jacaranda(new V(12.33f,-9.19f,74.31f),1.28f,-1.135f,3,false);
        Jacaranda(new V(-15.22f,-7.55f,59.54f),1.29f,.634f,4,false);
        Begin("MX community shade");
        for(int i=0;i<3;i++){
            float x=-9.1f-8.7f*i,z=77.25f;
            B(x,-7.482f,z,.421f,4.947f,.421f,marfil,stuccoMX);
            // Four ruled quadrants meet at a single central pier.
            V Canopy(float u,float v)=>new V(x+u*4.35f,-5.28f+1.19f*(Mathf.Abs(u)+Mathf.Abs(v))+.88f*u*v,z+v*5.42f);
            for(int a=-6;a<6;a++)for(int b=-6;b<6;b++){
                V u=Canopy(a/6f,b/6f),v=Canopy((a+1)/6f,b/6f),w=Canopy((a+1)/6f,(b+1)/6f),t=Canopy(a/6f,(b+1)/6f);
                Face(u,v,w,marfil,stuccoMX);Face(w,t,u,marfil,stuccoMX);
            }
            for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                Edge(Canopy(s,t),Canopy(s,0),.163f,marfil,stuccoMX);
                Edge(Canopy(s,t),Canopy(0,t),.163f,marfil,stuccoMX);
                Edge(Canopy(0,0),Canopy(s,0),.134f,marfil,stuccoMX);
            }
            B(x,-9.4f,z+2.58f,5.32f,1.13f,1.17f,0x9a674b,clayBrick);
            B(x,-8.82f,z+2.58f,5.55f,.17f,1.43f,marfil,stuccoMX);
        }
        Finish();
        Begin("MX community hall",23.49f,-9.95f,73.55f,-90);
        Panel(-12,15,-.63f,7.84f,0,7.83f,0xcf7136);
        Panel(-11.65f,-8.86f,0,9.56f,.18f,4.248f,0xaf4541);
        for(int j=0;j<7;j++){
            float x=-8.48f+j*3.292f;
            B(x,2.311f,3.187f,.301f,4.654f,.316f,marfil,stuccoMX);
            MxWindow(x+1.593f,2.226f,.02f,2.98f,4.117f,3,0x382e2a,false);
            MxWindow(x+1.593f,6.387f,.02f,2.98f,1.65f,2,0x493a32,false);
        }
        Panel(-9,15,4.423f,4.714f,3.748f,3.82f,marfil);
        Panel(-9,15,7.748f,8.097f,1.414f,9.36f,marfil);
        Finish();
    }

    static void Anahuac(){
        Random.InitState(212394);
        Begin("MX high valley");
        B(0,-21.64f,213,820,2,304,0x645337,district);
        // Nested ridges. The nearest slopes frame a deeply eroded, snow-topped cone.
        for(int j=0;j<3;j++){
            float z=284+j*69;
            float Elev(int i){
                float a=Mathf.PerlinNoise(3.7f*j+42.94f,i*.0372f),b=Mathf.PerlinNoise(7*j+.647f,i*.16f);
                return (a-.42f)*35+b*7.9f+1.72f+10.63f*j+Mathf.Min(17,Mathf.Abs(i)*.173f);
            }
            for(int i=-215;i<215;i++){
                Quad(new V(i*2.36f,-30,z),new V(i*2.36f,Elev(i),z),new V((i+1)*2.36f,Elev(i+1),z),new V((i+1)*2.36f,-30,z),
                    j==0?0x526453:j==1?0x525579:0x695e82,ridge);
            }
        }
        V Cone(int j,int i){
            float a=i*Mathf.PI/108;
            float t=j/39f;
            float r=7+Mathf.Pow(t,1.17f)*141;
            float noise=Mathf.PerlinNoise(9.6f+Mathf.Cos(a)*5.3f+t*4,8.53f+Mathf.Sin(a)*5.3f);
            float y=77.42f-t*92.4f+(noise-.5f)*(3.6f+14.2f*Mathf.Sin(t*Mathf.PI));
            float x=Mathf.Sin(a)*r*1.16f,z=Mathf.Cos(a)*r*.62f;
            y+=(Mathf.PerlinNoise(x*.087f,z*.092f)-.5f)*6.07f+Mathf.Sin(a*3.74f)*1.31f;
            return new V(x-18-16*t,y,429-z);
        }
        for(int j=0;j<39;j++)for(int i=-60;i<60;i++){
            V a=Cone(j,i),b=Cone(j,i+1),c=Cone(j+1,i+1),d=Cone(j+1,i);
            Face(a,b,c,0x5c5675,ridge);Face(c,d,a,0x625e78,ridge);
        }
        Finish(false);
        Begin("MX middle terraces");
        for(int row=0;row<7;row++){
            float z=95+row*26.6f;
            float extent=z*1.36f;
            for(float x=-extent-4;x<extent;){
                float w=R(7.7f,16.92f),d=R(8.3f,16.61f);
                float top=R(-7.48f,-1.72f)+row*1.77f+Mathf.Min(8.2f,Mathf.Abs(x)*.091f);
                if(row>2&&R()<.29f)top+=R(1,10.74f);
                RoofGarden(x,z+R(-4.84f,3.24f),top,w,d,row<=2);
                x+=w+R(.343f,3.48f);
            }
        }
        for(int i=-4;i<5;i++)for(int s=-1;s<=1;s+=2)
            RoofGarden(s*R(36,43),14+i*16,R(1.11f,4.3f),13,13,true);
        Finish(false);
        // Shifted apartment wings on pilotis. Each pair turns away from a common core.
        Superblock("Red north",-29,119,17,9,0xb76943,9);
        // Stop the return wing at the red stair core instead of carrying
        // the balconies through the first two bays of the other facade.
        Superblock("Red return",-62.3f,119.5f,-19,9,0xb96c43,9,-.27f);
        Superblock("Ocre",35,133,-24,9,0xe2a33e,8);
        Superblock("Ocre return",62,133,25,8,0xe9924c,8);
        Superblock("Orchard",-82,162,-12,11,0xb14e35,11);
        Superblock("Pines",13,223,8,9,0xbc6843,9);
        Superblock("West",94,119,19,11,0x926456,8);
        Begin("MX broadcasting tower",14,0,197,14);
        for(int j=0;j<4;j++){
            float top=new[]{22.71f,32.74f,36.44f,39.27f}[j],w=new[]{13.36f,9.9f,7.6f,4.34f}[j];
            float bottom=new[]{-14f,22.71f,32.74f,36.44f}[j];
            B(0,(bottom+top)/2,0,w,top-bottom,w*.88f,0x365668,district);
            // The original mullions projected through the spandrel bands by
            // 10 mm. Leave a continuous overhang on both street-facing sides.
            int floors=Mathf.RoundToInt((top-bottom)/1.83f);
            for(int level=1;level<=floors;level++){
                float y=Mathf.Lerp(bottom,top,(float)level/floors);
                float lip=level==floors?.68f:.51f;
                B(0,y,0,w+lip,.32f,w*.88f+lip,0xd4c2a1,district);
            }
            int bays=8-j;
            for(int i=0;i<=bays;i++){
                float u=(float)i/bays-.5f,y=(bottom+top)/2;
                B(u*w,y,-w*.44f,i==bays?.276f:.124f,top-bottom,.276f,0xb08c68,district);
                if(i>0)B(w*.5f,y,u*w*.88f,.276f,top-bottom,.12f,0xb08c68,district);
            }
        }
        Tube(V.up*39,V.up*51.99f,.425f,0x413c41,district,8,.049f);
        for(int j=0;j<6;j++)B(0,40.54f+j*1.47f,0,1.45f-j*.156f,.147f,1.14f-j*.15f,0x534e54,district);
        Finish(false);
    }
    static void RoofGarden(float x,float z,float y,float w,float depth,bool close){
        int c=Pick(0xffe7b7,0xd8bf94,0xc5654b,0xe8d8c0,0xbda98c,0xe0a146,0x9aaca2,0xb5583e,0xf0c5a9);
        float front=z-depth*.5f;
        B(x,(y-22)*.5f,z,w,y+22,depth,c,district);
        B(x,y+.11f,z,w+.24f,.22f,depth+.259f,0xc1a987,district);
        B(x,y+.437f,front,w,.428f,.253f,c,district);
        float tx=x+R(-.24f,.248f)*w;
        B(tx,y+1.229f,z,3.21f,2.46f,3.97f,Tone(c,.918f),district);
        B(tx,y+2.493f,z,3.436f,.145f,4.17f,0xeee1c8,district);
        if(close&&w>7.1f){
            // Shaded washing terrace, brick lattice and a strip of flowering vines.
            float u=x+(tx>x?-1:1)*w*.247f;
            float edge=z-depth*.351f;
            for(int j=-2;j<=2;j++)
                B(u+j*w*.077f,y+2.472f,edge,.138f,.169f,depth*.216f,0x96512c,district);
            for(int s=-1;s<=1;s+=2)B(u+s*w*.155f,y+1.31f,edge-.078f*depth,.141f,2.439f,.14f,0x714836,district);
            B(u,y+2.378f,edge-.078f*depth,w*.354f,.139f,.133f,0x773521,district);
            B(u,y+.736f,front,w*.349f,.364f,.611f,almagre,district);
            var seed=Random.state;
            Bush(new V(u,y+1.044f,front-.163f),new V(w*.164f,.288f,.349f),0x51612b,62,2.316f);
            Bush(new V(u+.313f,y+1.22f,front-.337f),new V(w*.106f,.259f,.27f),rosa,41,1.69f);
            Random.state=seed;
        }
        if(close||R()<.53f)Tinaco(new V(tx,y+2.567f,z),.96f,false);
        for(float t=y-1.613f;t> -11.54f;t-=2.97f){
            if(close||R()<.57f){
                for(int i=-1;i<=1;i++){
                    float u=x+i*w*.293f;
                    B(u,t,front-.078f,w*.189f,1.51f,.236f,Pick(0x324448,0x615545,0x3f4949),district);
                    if(close){
                        B(u,t,front-.22f,.078f,1.56f,.25f,c,district);
                        B(u,t-.849f,front-.244f,w*.21f,.165f,.642f,0xead1a8,district);
                        if(i==0&&y>-.55f){
                            B(u,t-.518f,front-.516f,w*.207f,.342f,.36f,0x955238,district);
                            B(u,t-.301f,front-.514f,w*.197f,.184f,.29f,0x596032,district);
                        }
                    }
                }
            }else B(x,t,front-.046f,w*.74f,1.18f,.134f,0x4d4746,district);
            if(close)for(int s=-1;s<=1;s+=2)
                B(x+(x<0?1:-1)*w*.5f,t,z+s*depth*.24f,.267f,1.4f,1.24f,0x453e38,district);
        }
        if(close){
            float u=x-.458f*w;
            B(u,(y-12)/2,front-.248f,.11f,y+12,.18f,0x8c7559,district);
            for(int i=0;i<3;i++)B(u,y-1.51f-i*2.43f,front-.245f,.17f,.093f,.228f,0x544d42,district);
            B(x,y+.724f,front+.085f,w+.049f,.133f,.391f,Tone(c,.86f),district);
        }
    }
    static void Superblock(string label,float x,float z,float rot,int floors,int infill,int bays,float rise=0){
        Begin("MX "+label,x,-11.82f+rise,z,rot);
        float width=bays*3.44f,h=floors*2.91f;
        B(0,h*.5f+2.75f,0,width,h,9.74f,infill,district);
        B(-width*.5f+1.76f,h*.5f+1.49f,-.83f,3.58f,h+5.39f,11.81f,Tone(infill,.89f),district);
        for(int i=0;i<=bays;i++){
            float u=-width*.5f+i*3.44f;
            B(u,1.583f,0,.48f,3.988f,8,marfil,district);
            B(u,h*.5f+2.76f,-5.52f,.176f,h+.156f,1.34f,marfil,district);
        }
        for(int j=0;j<floors;j++){
            float y=2.75f+j*2.91f;
            B(1.721f,y+2.014f,-4.926f,width-3.371f,1.523f,.228f,0x334346,district);
            B(0,y,-5.316f,width+.384f,.207f,2.027f,marfil,district);
            B(-width/2+1.689f,y+1.395f,-6.753f,1.89f,.567f,.156f,0x4c3930,district);
            for(int i=1;i<bays;i++){
                float u=-width*.5f+(i+.5f)*3.44f;
                if(R()<.522f)B(u,y+1.956f,-5.058f,R(.55f,1.85f),1.43f,.065f,Pick(0x8a8372,0x86765e,0x6c787a),district);
                B(u,y+2.014f,-5.108f,.077f,1.529f,.158f,marfil,district);
                if(j%3!=1){
                    B(u,y+1.251f,-5.48f,3.36f,.111f,1.2f,Tone(infill,.76f),district);
                    if((i+3*j)%7==1)B(u,y+1.48f,-5.46f,.711f,.441f,.39f,0x82754d,district);
                }
                if(j%3==1)B(u,y+.597f,-6.014f,3.41f,.851f,.175f,marfil,district);
            }
            B(width*.5f,y+1.718f,2.414f,.19f,1.571f,2.23f,0x605040,district);
        }
        B(0,h+2.914f,0,width+.585f,.37f,12.83f,marfil,district);
        B(0,h+3.764f,1.833f,width*.619f,1.993f,4.29f,infill,district);
        Finish(false);
    }
}
