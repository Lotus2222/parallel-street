using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    const int panel=14,reflecting=15,indoor=16,luminous=17,microdistrict=18,
        lighted=19,beacon=20,supper=21,worn=22,neon=23,birch=24;
    const int pine=0x376563,sea=0x529194,redrail=0xac5337;
    const float endWall=18.33f, apartment=2.84f;

    static void Evening(Transform root){
        Random.InitState(196704);
        Folder("21   First light",root);
        Flats(1,-1,-16f,6,3.02f,4.36f,4,0xbf9377,true);
        Flats(2, 1,-13.65f,8,3.12f,4.07f,5,0xcac3af,false);
        Flats(3,-1,endWall,7,2.901f,3.62f,5,0xd6cdaf,false);
        Flats(4, 1,20.95f,6,2.93f,4.07f,4,0xb88764,true);
        Flats(5,-1,41.8f,4,3.14f,6.18f,5,0xbcbcb1,false);
        Flats(6, 1,43.1f,3,3.24f,6.87f,3,0xd2c19d,true);
        StartCourt();
        Mural();
        EveningYard(root);
        ScienceClub(root);
        RadioCity(root);
    }
    // The picture plane has its own UV channel. The entire texture including
    // its original edges fits the actual panel, with side returns and a drip cap.
    static void Picture(float width,float height,int c){
        int offset=pts.Count;
        Quad(new V(-width/2,-height/2,0),new V(-width/2,height/2,0),
             new V(width/2,height/2,0),new V(width/2,-height/2,0),c);
        ids[offset]=Vector2.zero;ids[offset+1]=Vector2.up;
        ids[offset+2]=Vector2.one;ids[offset+3]=Vector2.right;
    }
    static void Mural(){
        const float x=-8.25f;
        float y=G(endWall)+7.23f;
        Begin("Glass tesserae setting",x,y,endWall-.17f);
        B(0,0,0,8.54f,12.72f,.383f,0xbdac91,panel);
        B(0,6.34f,-.08f,8.64f,.115f,.526f,0x6a6971,metal);
        B(0,-6.371f,-.064f,8.65f,.16f,.494f,0x868073);
        for(int i=-1;i<=1;i+=2)B(4.206f*i,0,-.182f,.078f,12.55f,.047f,0x8c7969);
        Finish();
        var old=mat;mat=Surface("Smalt");
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/FirstLight.png");
        if(!tex)throw new System.Exception("Missing FirstLight mosaic");
        mat.SetTexture("_MainTex",tex);EditorUtility.SetDirty(mat);
        Begin("First Light",x,y,endWall-.371f);Picture(8.32f,12.48f,0xffffff);Finish();
        mat=old;
    }
    static void Flats(int id,int side,float start,int bays,float pitch,float face,int levels,int color,bool masonry){
        float width=bays*pitch,at=start+width*.5f;
        float zero=G(at)+1.03f,top=levels*apartment;
        Begin("District-"+id,side*face,zero,at,-side*90);
        int plinth=id==1||id==3?0x6c807e:id==2?0x809497:0x8a7063;
        B(0,top*.5f-1.66f,-4.62f,width,top+3.32f,9.24f,Tone(color,.61f),masonry?clay:panel);
        B(0,-1.78f,-4.59f,width+.097f,3.63f,9.41f,plinth,panel);
        B(0,.069f,-4.51f,width+.158f,.107f,9.49f,0xbab5a4);
        B(0,top+.058f,-4.57f,width+.54f,.276f,9.95f,0x9b9587,panel);
        B(0,top+.268f,-4.59f,width+.69f,.115f,10.13f,0x52595f,metal);
        for(int q=-1;q<=1;q+=2){
            B(width*q*.5f,top*.5f,-4.594f,.112f,top,9.244f,color,masonry?clay:panel);
            if(!masonry)for(int k=1;k<levels;k++)
                B((width*.5f+.056f)*q,k*apartment,-4.59f,.031f,.029f,9.23f,0x918d83);
            // A row of small staggered landings on the other end.
            if(id==3&&q>0)continue;
            for(int f=0;f<levels;f++){
                float cy=.99f+apartment*f;
                B((width*.5f+.064f)*q,cy,-3.35f,.118f,1.56f,1.44f,0x54535b);
                B((width*.5f+.14f)*q,cy,-3.35f,.071f,1.39f,1.29f,
                    f==1||f==4?0xe3a560:0x45566d,f==1||f==4?indoor:reflecting);
                B((width*.5f+.199f)*q,cy,-3.35f,.09f,1.49f,.067f,0x85817a);
                B((width*.5f+.201f)*q,cy-.763f,-3.35f,.312f,.096f,1.57f,0xa69588);
            }
        }
        float pipe=width*.5f-.21f;
        for(int j=0;j<bays;j++){
            float u=side*(j+.5f-bays*.5f)*pitch;
            float porchY=G(at+side*u)-zero;
            int entryIndex=id==2?6:id==3?4:1;
            bool entry=j==entryIndex||(id==2&&j==1);
            if(!entry && porchY<-.52f){
                B(u,-.42f,.101f,1.122f,.426f,.096f,0x35363d);
                for(int t=-4;t<=4;t++)B(u+t*.121f,-.418f,.176f,.022f,.41f,.022f,0x717879,worn);
            }
            for(int l=0;l<levels;l++){
                float y=l*apartment;
                int tint=Tone(color,R(.948f,1.015f));
                B(u,y+apartment*.5f,.025f,pitch-.028f,apartment-.029f,.133f,tint,masonry?clay:panel);
                if(entry&&l==0){FrontDoor(id,j,u,porchY);continue;}
                bool balcony=!entry&&l>0&&((j+id)%3==0||j==2||j==bays-1);
                int habit=(j*5+l*7+id*13+j*l*3)%11;
                if(id==2&&j==5&&l==0||id==4&&j==2&&l==0)habit=10;
                else if(habit==10)habit=7;
                if(id==2&&j==5&&l==1)habit=6;
                if(id==4&&j==3&&l==0)habit=2;
                float glassY=y+(entry?.486f:1.435f);
                float w=entry?1.13f:balcony?2.09f:habit==2?1.98f:1.643f;
                Kitchen(u,glassY,.1f,w,balcony?1.89f:1.491f,entry?l%4:habit,balcony);
                if(balcony){
                    Loggia(u,y,j,l,id,habit);
                    if(id==2&&j==7&&l==1||id==3&&j==5&&l==1||id==4&&j==2&&l==2)BalconyAntenna(u,y);
                }
            }
            if(id==2&&j==6)DoorFourteen(u,porchY);
            if(entry){
                B(u,top+.617f,-2.91f,2.844f,1.21f,2.67f,0xbdb4a6,panel);
                B(u,top+1.217f,-2.91f,3.156f,.155f,2.99f,0x756c6a);
                for(int q=0;q<4;q++)B(u,top+.319f+q*.142f,-1.548f,1.31f,.066f,.126f,0x494244);
                if(j==entryIndex)Aerial(u,top+1.236f,-2.18f);
            }
        }
        for(int q=-1;q<=1;q+=2){
            float u=pipe*q;
            float baseY=G(at+side*u)-zero;
            Tube(new V(u,baseY+.32f,.233f),new V(u,top,.233f),.075f,0x7b7470,worn,10);
            for(int l=0;l<levels;l++)B(u,l*apartment+.44f,.227f,.19f,.083f,.193f,0x595657,worn);
            Tube(new V(u,top-.47f,.233f),new V(u,top+.14f,.43f),.09f,0xa9a394,worn,8,.15f);
            Tube(new V(u,baseY+.32f,.233f),new V(u,baseY+.119f,.481f),.074f,0x88837d,worn,10);
        }
        Finish();
    }
    static void Aerial(float x,float y,float z){
        B(x,y+1.394f,z,.042f,2.8f,.041f,0x40434c,metal);
        B(x,y+2.54f,z,2.562f,.038f,.042f,0x4f5053,metal);
        for(int j=-3;j<=3;j++)B(x+j*.366f,y+2.55f,z,.036f,.036f,.86f-j*.128f,0x474447,metal);
        Wire(new V(x,y+2.17f,z),new V(x+1.91f,y-1.16f,z),.119f,.014f);
    }
    static void StartCourt(){
        Begin("Uphill court",0,G(-17),-17);
        B(0,4.858f,-3.8f,28,12.97f,7.6f,0xb8927d,clay);
        for(int i=-4;i<=4;i++)for(int f=0;f<4;f++)
            Kitchen(i*3.087f,f*apartment+1.44f,0,1.74f,1.46f,(i*i+f*5)%9,false);
        B(0,11.33f,-3.75f,29,.319f,7.99f,0x6c717a);
        Finish();
    }
}
