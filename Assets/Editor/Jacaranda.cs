using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    const int stuccoMX=44, lava=45, cedar=46, azulejo=47, pool=48, stream=49, ridge=50, district=51,
        flower=52, cantera=53, clayBrick=54;
    const int marfil=0xe8ddc6, rosa=0xd74269, mango=0xf2ad32, almagre=0xb95433, azul=0x244da0,
        obsidian=0x484443, iron=0x28282a, nogal=0x935231, bronze=0xbb894d;
    static void JacarandaLane(Transform root){
        Random.InitState(143707);
        // Include projecting cups, vines, pots and tree forks at jumping height.
        Trio.StartKerbs();
        Folder("41   Houses behind walls",root);
        RearPatio();
        WalkUp(-1,-8.6f,10.8f,0);
        WalkUp(1,-8.6f,10.8f,1);
        WallOfLight();
        CasaCatorce();
        OrangeCourt();
        WalkUp(1,15.975f,10.05f,2);
        WalkUp(-1,26.65f,11.3f,3);
        OpenStair();
        WalkUp(1,37.05f,11.5f,4);
        WaterGarden();
        Mirador();
        Folder("42   Shade and blossoms",root);
        Jacaranda(new V(-2.76f,G(8.56f),8.56f),1,1.72f,0,true);
        Jacaranda(new V(2.718f,G(30.49f),30.49f),.793f,-1.18f,1,true);
        FlowerDrift();
        EntryShade();
        Trio.EndKerbs();
        Folder("43   Community garden and market",root);
        GardenBelow();
        Folder("44   Highland city",root);
        Anahuac();
    }
    // Local front is +Z. Positive local X is downhill on the east side
    // and uphill on the west side. Leave the whole central band navigable.
    static void Lot(string name,int side,float z,float face=3.09f){
        Begin("MX "+name,side*face,G(z),z,-90*side);
    }
    static void Panel(float l,float r,float bottom,float top,float f,float deep,int c,int kind=stuccoMX){
        if(r<=l||top<=bottom)return;
        B((l+r)/2,(top+bottom)/2,f-deep/2,r-l,top-bottom,deep,c,kind);
    }
    static void RearPatio(){
        Begin("MX high end",0,G(-14),-14);
        Panel(-18,18,-1,2.16f,-.17f,.42f,obsidian,lava);
        Panel(-9,9,-1,1.63f,.177f,.354f,0xd27b51);
        Panel(-1.79f,.868f,.043f,1.91f,.188f,.05f,0x66412c,cedar);
        for(int i=0;i<18;i++)B(-1.69f+i*.144f,.977f,.203f,.136f,1.827f,.046f,Tone(nogal,.72f+(i%4)*.054f),cedar);
        B(-.515f,1.926f,.059f,2.856f,.137f,.359f,iron,metal);
        // A recessed lamp clears the returning player's eyes at the shared stop.
        B(1.36f,1.36f,.173f,.28f,.416f,.066f,iron,metal);
        B(1.36f,1.36f,.206f,.228f,.362f,.023f,0xffe3a8);
        for(int j=-1;j<=1;j++)B(1.36f,1.36f+.094f*j,.222f,.235f,.017f,.022f,bronze,metal);
        Panel(-7,1.4f,-1,6.84f,-1.05f,6,0xefd3ac);
        Panel(1.41f,5.35f,-1,8.35f,-1.46f,5.81f,0xb6432d);
        Panel(5.34f,18,-1,4.3f,-1.02f,5,marfil);
        MxWindow(-2.63f,4.16f,-1.05f,5.2f,1.7f,5,iron,true);
        MxWindow(2.72f,5.62f,-1.46f,.58f,3.21f,1,iron,false);
        Cypress(new V(4.91f,1,-.48f),6.72f,.66f);
        Vine(-4.68f,2.07f,-.1f,1.63f,0xae2247);
        Finish();
    }
    // First house. Massive end piers, one shaded opening cut out of the wall.
    static void WallOfLight(){
        Lot("shadow wall",-1,3.9f);
        Panel(-7.1f,7.1f,-1,5.88f,-3.35f,6.8f,marfil);
        Panel(-4.17f,-1.23f,5.46f,7.44f,-2.82f,4.32f,0xe39b39);
        Panel(-4.65f,7.1f,2.92f,5.25f,0,.39f,rosa);
        Panel(-4.65f,-.17f,.34f,2.92f,0,.41f,rosa);
        Panel(1.69f,7.1f,.68f,2.92f,0,.41f,rosa);
        Panel(-4.666f,-.17f,-1,.353f,.026f,.58f,obsidian,lava);
        Panel(1.69f,7.1f,-1,.693f,.026f,.58f,obsidian,lava);
        // Three thin cuts leave bright, shifting patches on the inner wall.
        for(int i=0;i<4;i++){
            float a=i==0?-4.65f:-3.86f+(i-1)*.54f;
            float b=i==3?7.1f:-4.05f+i*.54f;
            Panel(a,b,5.25f,5.95f,0,.39f,rosa);
        }
        Panel(-4.65f,7.1f,5.95f,6.39f,0,.39f,rosa);
        Panel(-4.634f,-4.31f,.21f,6.39f,-.38f,3.2f,rosa);
        Panel(-7.1f,-4.623f,-1,1.16f,-.41f,.43f,obsidian,lava);
        Panel(-7.1f,-4.65f,1.16f,3.76f,-.47f,.32f,0xd68b2b);
        Panel(-.22f,.01f,.19f,2.955f,-.29f,1.6f,mango);
        Panel(1.52f,1.7f,.19f,2.93f,-.3f,1.6f,mango);
        Panel(-.21f,1.72f,-.4f,2.93f,-1.36f,.39f,mango);
        MxDoor(.77f,.229f,-1.36f,1.28f,2.48f,0x683923);
        Panel(-.194f,1.717f,-.12f,.229f,.112f,1.54f,0x877b68,cantera);
        Panel(-.24f,1.72f,-.24f,.129f,.452f,.35f,0x746957,cantera);
        Hit(.76f,.6f,.069f,1.87f,1.7f,.77f);
        Sconce(2.19f,2.28f,.01f);
        LetterSlot(-.73f,1.42f,.005f);
        // A single wooden waterspout above a buried drain.
        B(-1.89f,4.5f,.067f,.29f,.195f,.28f,0x63422c,cedar);
        B(-1.89f,4.504f,.209f,.222f,.122f,.008f,iron);
        B(-1.89f,4.404f,.145f,.303f,.022f,.292f,0x8b6641,metal);
        RainChain(-1.89f,.251f);
        AgavePot(-3.09f,.389f,.85f,0xa24c31);
        AgavePot(-2.421f,.314f,.54f,0xc7734e);
        Finish();
    }
    static void RainChain(float x,float z){
        float floor=PatioPaving(x,z);
        V At(float y)=>new V(x,y,z);
        // Copper catch cups on a thin tether, terminating in a stone drain.
        Tube(At(floor+.019f),At(4.401f),.009f,0x654029,metal,6);
        for(int i=0;i<14;i++){
            float y=4.182f-.308f*i;
            Tube(At(y),At(y+.119f),.026f,i%3==1?0x598179:0xa3623d,metal,12,.074f);
            Loop(At(y+.119f),V.right*.074f,V.forward*.074f,.006f,bronze,12);
            Tube(At(y-.014f),At(y+.018f),.029f,0x533520,metal,10);
        }
        Tube(At(floor-.024f),At(floor+.046f),.198f,obsidian,lava,24,-1,true);
        Tube(At(floor+.045f),At(floor+.05f),.149f,0x231c18,metal,24,-1,true);
        for(int i=-3;i<=3;i++){
            float u=i*.04f,r=Mathf.Sqrt(.15f*.15f-u*u);
            B(x+u,floor+.054f,z,.014f,.011f,r*2,0x786042,metal);
        }
    }
    static void CasaCatorce(){
        Lot("casa catorce",1,3.875f,3.23f);
        // The bicycle stands at local (.695,0,.777), facing the downhill end.
        Panel(-7.075f,7.075f,-1,6.84f,-3.15f,6.1f,0xe8cb95);
        Panel(-7.087f,1.86f,-1,.202f,.022f,.51f,0x50493f,lava);
        Panel(-7.075f,1.86f,.19f,3.43f,0,.459f,0xf3b339);
        Panel(3.57f,7.075f,-1,3.43f,0,.47f,0xf3b339);
        Panel(1.86f,3.57f,2.54f,3.43f,0,.47f,0xf3b339);
        Panel(1.73f,1.97f,-.24f,2.56f,-.43f,1.03f,azul);
        Panel(3.44f,3.64f,-.29f,2.56f,-.43f,1.12f,azul);
        Panel(1.82f,3.57f,-.36f,2.56f,-1.34f,.46f,azul);
        Panel(1.84f,3.59f,-.38f,-.024f,.229f,1.63f,0x83695a,cantera);
        MxDoor(2.705f,-.024f,-1.34f,1.38f,2.41f,0x8d532f);
        Panel(1.59f,4.26f,2.53f,2.68f,.61f,1.966f,marfil);
        // The blue tilework at the door repeats the compass motif over the spring.
        B(1.325f,1.61f,.018f,.798f,.526f,.053f,0x273548,metal);
        B(1.325f,1.61f,.051f,.763f,.491f,.027f,0xffefcf,stuccoMX);
        for(int s=-1;s<=1;s+=2){
            B(1.325f,1.61f+.213f*s,.067f,.734f,.016f,.009f,azul,stuccoMX);
            for(int j=-1;j<=1;j++)MxCompass(new V(1.325f+.302f*s,1.61f+.129f*j,.068f),.059f,4);
        }
        // Cast numerals. The lettering is read from +Z, hence -X on screen right.
        void Stroke(float ax,float ay,float bx,float by)=>Edge(new V(1.46f-ax,1.46f+ay,.084f),new V(1.46f-bx,1.46f+by,.084f),.043f,iron);
        Stroke(-.075f,.211f,.021f,.289f);Stroke(.014f,.304f,.014f,0);
        Stroke(.276f,.296f,.276f,0);Stroke(.269f,.284f,.118f,.092f);Stroke(.107f,.093f,.346f,.093f);
        LetterSlot(4.135f,1.15f,.01f);
        Sconce(4.135f,1.97f,.01f);
        // The shuttered upper gallery is open to the garden through precast blocks.
        Panel(-5.86f,4.23f,3.25f,3.94f,-.81f,2.41f,marfil);
        Panel(-5.86f,4.23f,5.96f,6.43f,-.81f,2.41f,marfil);
        Panel(-5.86f,-4.39f,3.94f,5.96f,-.81f,2.41f,marfil);
        Panel(3.69f,4.23f,3.94f,5.96f,-.81f,2.41f,marfil);
        MxWindow(-.35f,4.945f,-3.15f,8.02f,2.01f,8,iron,true);
        Celosia(-4.39f,3.94f,-.96f,20,5,.404f,0xe7c493,true);
        Panel(4.204f,7.058f,2.02f,7.22f,-2.41f,3.11f,0xd9783c);
        Vine(5.6f,3.46f,.01f,1.5f,0xc61c54);
        AgavePot(5.19f,.404f,.91f,0xb65833);
        Meter(-1.79f,1.44f,.024f);
        Hit(0,1,-.3f,14.12f,4,.65f);
        Finish();
    }
    // Glazed lozenges meet along their edges. The facets alternate deep cobalt
    // and turquoise, leaving narrow ivory wedges between successive points.
    static void MxCompass(V p,float radius,int count){
        float step=2*Mathf.PI/count;
        V Ray(float i,float r)=>p+new V(Mathf.Cos(step*i),Mathf.Sin(step*i),0)*(radius*r);
        for(int i=0;i<count;i++){
            V tip=Ray(i,1),l=Ray(i-.346f,.43f),r=Ray(i+.346f,.43f);
            Face(p,l,tip,0x163a79,stuccoMX);
            Face(p,tip,r,0x13888d,stuccoMX);
            Face(l,Ray(i-.5f,.72f),Ray(i-.654f,.43f),almagre,stuccoMX);
        }
        Tube(p-V.forward*.006f,p+V.forward*.005f,radius*.20f,mango,stuccoMX,16,-1,true);
    }
    static void OrangeCourt(){
        Lot("pergola and sitting room",-1,16);
        Panel(-5.014f,5.021f,-1,6.31f,-4.65f,5.9f,0xe38130);
        Panel(-5.046f,-3.56f,-1,6.82f,-.14f,4.56f,marfil);
        Panel(3.78f,5.048f,-1,4.92f,-.14f,4.56f,0xe78f35);
        Panel(-3.592f,3.812f,-1,.31f,-.82f,4.08f,0xb68b65,cantera);
        Panel(-3.605f,3.825f,.26f,.51f,.01f,.84f,0x484237,lava);
        Panel(-3.585f,3.805f,-1,.271f,.04f,.84f,obsidian,lava);
        Panel(-3.586f,3.806f,3.52f,3.81f,-.17f,.24f,marfil);
        for(int j=0;j<12;j++){
            if(j==1||j==2)continue; // Open to the sky over the two cypresses.
            float x=-3.44f+.64f*j;
            Panel(x-.073f,x+.073f,3.47f,3.74f,.241f,5.03f,0x73472d,cedar);
        }
        MxWindow(.71f,1.77f,-4.647f,5.36f,2.83f,4,iron,true);
        MxWindow(-.84f,4.9f,-4.647f,4.87f,1.07f,3,iron,false);
        Cypress(new V(-2.755f,.31f,-2.27f),6.51f,.596f);
        Cypress(new V(-1.958f,.31f,-2.79f),5.19f,.482f);
        PatioChair(new V(.94f,.31f,-2.28f),-.48f,0x278477);
        PatioChair(new V(2.53f,.31f,-1.85f),.69f,0xf4ae2c);
        V foot=new V(1.71f,.31f,-1.95f);
        Tube(foot,foot+V.up*.49f,.12f,0x623d30,cedar,12,.074f,true);
        Tube(foot+V.up*.49f,foot+V.up*.545f,.365f,0x764632,cedar,24,-1,true);
        for(int i=0;i<5;i++)Agave(new V(-3.25f+.62f*i,.5f,-.272f),R(.42f,.69f));
        for(int i=0;i<27;i++)B(-3.43f+i*.267f,.9f,-.118f,.019f,.78f,.021f,iron,metal);
        B(.109f,1.31f,-.118f,7.35f,.041f,.062f,iron,metal);
        Vine(3.26f,1.27f,-.061f,.689f,0xd96139);
        Finish();
    }
}
