using UnityEngine;
using V=UnityEngine.Vector3;

// A single horizontal access deck with maisonettes above it. The slope
// changes the depth of the undercroft and the height of each threshold.
public static partial class BuildLane
{
    const int form=9,clay=10,cast=11,opal=12;
    const int lime=0xbcb6a6, soffit=0x918b7c, ash=0xaca99e, pale=0xcec6b6;
    const int enamel=0xb74421,steel=0x313938;
    const float story=3.24f;

    static void Terraces(Transform root){
        Random.InitState(7253);
        Folder("11   Street decks",root);
        // start of block, bays, bay pitch, edge of slab, level datum, floors
        Wing(1,-1,-14.6f,5,5.8f,5.30f,.19f,4,true);
        Wing(2, 1,-15,4,5.9f,2.88f,.47f,3,false);
        Wing(3,-1,21.2f,4,5.6f,3.36f,-1.67f,5,false);
        Wing(4, 1,17.7f,3,5.4f,5.15f,-1.67f,5,true);
        Wing(5, 1,41.9f,2,5.64f,4.89f,-2.98f,3,false);
        Wing(6,-1,44,2,4.53f,6.22f,-3.05f,3,true);

        Folder("12   Stairs and link",root);
        FoldedStair(1,-1,1.87f,.19f,5.30f,3);
        FoldedStair(2,1,26.11f,-1.67f,5.15f,4);
        ServiceCore(-1,9.72f,2.65f,.19f,4,13);
        ServiceCore(1,18.73f,2.86f,-1.67f,5,16);
        Link();

        Folder("13   Small courts",root);
        BackWall();
        Court(1,1,8.6f,17.7f,11.83f,3.04f);
        Court(2,-1,14.4f,21.2f,10.7f,2.86f);
        Court(3,1,33.9f,41.9f,12.25f,3.32f);
        Tree(50,5.14f,12.65f,7.09f,-.93f,0x859340);
        Tree(51,-4.79f,18.45f,4.3f,.56f,0x738440);
        Tree(52,5.73f,37.86f,6.64f,-.12f,0x7b9143);
        Tree(53,-4.35f,47.68f,5.39f,.47f,0x7c8c42);
        Planters(50,-1,2.48f,4.64f,3);
        Planters(51,1,2.65f,20.83f,2);
        Planters(52,-1,2.61f,35.86f,4);
        Planters(53,1,2.7f,46.7f,3);
        GardenEdge(-1,44.01f,50.37f,3.09f);
        GardenEdge(1,43.21f,49.97f,3.6f);
        GardenEdge(-1,-10.2f,-4.23f,3.13f);
    }

    // All wings face along local +Z. Ground levels follow the slope one bay
    // at a time while the upper decks remain on a shared horizontal datum.
    static void Wing(int id,int side,float start,int count,float bay,float edge,float datum,int levels,bool gallery){
        float length=count*bay,z=start+length*.5f,half=length*.5f,top=levels*story;
        Begin("Slab-"+id,side*edge,datum,z,-side*90);
        int wall=gallery?0x976046:0xa26d51;
        const float face=-2.38f;
        B(0,top*.5f-1.55f,face-3.35f,length,top+3.1f,6.7f,wall,clay);
        // Returns with ribbon windows, a solid party wall and deep reveals.
        for(int dir=-1;dir<=1;dir+=2){
            B((half+.07f)*dir,top*.5f-1.1f,-5.62f,.16f,top+2.2f,6.54f,ash,form);
            B((half+.23f)*dir,top*.5f-1.1f,-3.18f,.22f,top+2.2f,1.17f,lime,form);
            for(int f=0;f<levels;f++){
                float y=f*story+1.64f;
                B((half+.17f)*dir,y,-5.16f,.06f,1.51f,2.35f,steel);
                B((half+.21f)*dir,y,-5.16f,.064f,1.37f,2.19f,0x263437,glass);
                B((half+.27f)*dir,y-.76f,-5.16f,.33f,.118f,2.51f,pale,cast);
                B((half+.26f)*dir,y,-5.61f,.08f,1.43f,.074f,steel,metal);
            }
        }
        // Projected slabs, overhanging copings, recessed drip lines.
        for(int f=1;f<=levels;f++){
            float y=f*story;
            B(0,y-.157f,-4.59f,length+.44f,.314f,9.17f,soffit,form);
            B(0,y-.225f,-.116f,length+.53f,.412f,.326f,lime,form);
            B(0,y-.42f,-.113f,length+.46f,.07f,.119f,0x645f52);
            B(0,y-.036f,-.075f,length+.57f,.082f,.32f,pale,cast);
            if(f==levels){
                B(0,y+.208f,-.17f,length+.52f,.382f,.25f,ash,form);
                B(0,y+.426f,-.168f,length+.64f,.062f,.36f,0x655f55,metal);
                B(half*.41f,y+.85f,-4.37f,3.79f,1.7f,3.7f,ash,form);
                B(half*.41f,y+1.71f,-4.37f,4.14f,.21f,4.16f,pale,form);
            }
        }
        for(int j=0;j<=count;j++){
            float u=j*bay-half;
            int tint=(j%2==1)?lime:ash;
            // Paired cross-walls and beams let the depth of the span read.
            B(u,top*.5f-1.23f,-.56f,.41f,top+2.46f,.83f,tint,form);
            B(u,top*.5f-1.23f,-2.16f,.26f,top+2.46f,.73f,ash,form);
            if(edge<3.27f)Hit(u,1,-.56f,.43f,7,.86f);
            for(int f=1;f<=levels;f++){
                float y=f*story;
                B(u,y-.43f,-1.37f,.42f,.49f,2.86f,ash,form);
                if(f==levels)continue;
                if(!gallery || j==0 || j==count)
                    B(u,y+1.51f,-1.36f,.207f,3.02f,2.33f,ash,form);
                if(!gallery && j%2==1)
                    B(u,y+1.53f,.074f,.27f,3.14f,.475f,lime,form);
            }
            if(j==count)continue;
            u+=bay*.5f;
            float sill=G(z+side*u)-datum+.245f;
            for(int f=0;f<levels;f++){
                float y=f==0?sill:f*story;
                bool entry=f==0||gallery&&f%2==1;
                int colour=Pick(0x9a492b,0xcc612f,0x466968,0x7d4130,0xbf792e);
                if(id==2 && j==3||id==1 && j==1)colour=0xd95721;
                float w=bay-2.64f;
                if(entry)Porch(u+bay*.5f-1.17f,y,face,colour,1+id);
                else Window(u+bay*.5f-1.17f,y+1.61f,face,1.03f,1.46f,steel);
                B(u-.776f,y+1.43f,face+.027f,w+.31f,1.93f,.083f,0x684332,clay);
                Window(u-.776f,y+1.47f,face+.068f,w,1.65f,steel);
                B(u-.776f,y+2.049f,face+.27f,w+.08f,.047f,.076f,steel,metal);
                B(u-.776f,y+.563f,face+.18f,w+.28f,.103f,.4f,ash,form);
                if(f==0){
                    B(u,y-.64f,-1.7f,bay-.16f,1.27f,1.71f,ash,form);
                    B(u,y-.065f,-1.72f,bay-.096f,.13f,1.83f,pale,cast);
                    for(int a=0;a<2;a++)B(u,y-.537f-.155f*a,-.654f+.3f*a,bay-.408f,.75f,.319f,lime,cast);
                    if(edge<3.31f)Hit(u,y-.51f,-1.22f,bay-.42f,1.06f,1.98f);
                    if((j+id)%3==1)Boxes(u-1.25f,y+.83f,face+.43f);
                    if((j+id)%3==0)Bench(u-.95f,y,-1.46f);
                }else{
                    bool open=gallery && f%2==1;
                    bool stair=id==1&&j==1 || id==4&&j==2;
                    bool bridge=(id==3&&j==3||id==4&&j==1)&&f==3;
                    if(!stair&&!bridge)Balcony(u,y,bay,open,(f+j+id)%3==0);
                    if(bridge){
                        float link=(24.51f-z)*side;
                        float a=u-bay*.5f+.18f,b=u+bay*.5f-.18f;
                        if(link-a>1.2f)Rail((a+link-1.03f)*.5f,y,-.13f,link-1.03f-a,1.07f,steel);
                        if(b-link>1.2f)Rail((b+link+1.03f)*.5f,y,-.13f,b-link-1.03f,1.07f,steel);
                    }
                    if(!stair&&!bridge && (id+f+3*j)%7==0){
                        B(u,y+2.15f,-.69f,bay-.41f,.038f,.038f,steel,metal);
                        Cloth(u-.78f,y+2.15f,-.69f,.77f,1.02f,0xe7dfcc);
                        Cloth(u+.11f,y+2.15f,-.69f,.65f,.79f,0x829b9d);
                    }
                }
            }
        }
        for(int q=-1;q<=1;q+=2){
            float u=q*(half-.3f);
            Tube(new V(u,-1.66f,-.365f),new V(u,top,-.365f),.061f,0x4c504b,metal,10);
            for(float y=-.5f;y<top;y+=1.62f)B(u,y,-.36f,.17f,.048f,.161f,steel,metal);
        }
        Finish();
    }
    static void Balcony(float u,float y,float w,bool open,bool green){
        if(open)Rail(u,y,-.116f,w-.37f,1.07f,steel,.134f);
        else{
            B(u,y+.453f,-.0005f,w-.088f,.77f,.246f,lime,form);
            B(u,y+.86f,0,w-.071f,.062f,.273f,pale,cast);
            B(u,y+1.096f,.018f,w-.061f,.048f,.068f,steel,metal);
            for(int j=-2;j<=2;j++)B(u+j*w*.22f,y+.968f,.018f,.035f,.259f,.044f,steel,metal);
        }
        if(green){
            float x=u+w*.17f;
            B(x,y+.88f,-.238f,1.6f,.37f,.54f,ash,form);
            for(int j=-1;j<=1;j++)
                Bush(new V(x+j*.49f,y+1.194f,-.14f),new V(.32f,.215f,.245f),0x758042,41,.68f);
        }
    }
    static void Porch(float x,float y,float z,int color,int id){
        B(x,y+1.16f,z+.056f,1.4f,2.32f,.116f,0x353531);
        B(x+.155f,y+1.034f,z+.131f,.926f,2.037f,.066f,color);
        B(x-.477f,y+1.033f,z+.133f,.31f,2.03f,.066f,0x7c7862,glass);
        B(x,y+2.19f,z+.131f,1.24f,.149f,.058f,0x9c9d8c,glass);
        B(x+.119f,y+.818f,z+.169f,.282f,.066f,.031f,0x996d41,metal);
        B(x+.119f,y+.826f,z+.19f,.253f,.022f,.009f,dark);
        B(x-.176f,y+1.037f,z+.212f,.038f,.326f,.08f,0xc4b08b,metal);
        Address(id,x+.882f,y+1.52f,z+.02f);
        B(x,y+2.387f,z+.294f,1.828f,.13f,.657f,ash,form);
        B(x,y+2.31f,z+.364f,.471f,.055f,.127f,0xffdfaa,opal);
        B(x,y+.018f,z+.34f,.95f,.034f,.45f,0x5e4933);
    }
    static void Boxes(float x,float y,float z){
        B(x,y,z,1.27f,.787f,.32f,steel,metal);
        for(int j=-1;j<=1;j++)for(int f=-1;f<=1;f++){
            float a=x+j*.411f,b=y+f*.249f;
            B(a,b,z+.173f,.393f,.236f,.046f,Pick(0xb24520,0xac4422,0xcd5829));
            B(a,b+.04f,z+.21f,.31f,.035f,.039f,0x39332c,metal);
            B(a+.071f,b-.051f,z+.199f,.11f,.042f,.01f,0xe1d7c1);
        }
    }
    static void Bench(float x,float y,float z){
        for(int j=-1;j<=1;j++)B(x,y+.438f,z+j*.152f,1.86f,.067f,.136f,0x926144);
        for(int j=-1;j<=1;j+=2)B(x+j*.7f,y+.204f,z,.196f,.415f,.455f,ash,form);
    }
}
