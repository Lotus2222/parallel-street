using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    // The forward vector of the inner flight points uphill in -Z. Use a
    // right-handed frame on BOTH flights. A reversed closed box otherwise
    // lets its far wall, stair edges and the shadow pass show through.
    static void StairBand(V centre,V flight,float halfWidth,float halfHeight,int col,int kind){
        V x=V.right*(Mathf.Sign(flight.z)*halfWidth),y=V.up*halfHeight;
        PlainBox(centre,x,y,flight*.5f,col,kind);
        // Bake the inclined profile, not a solid rectangle blocking the whole stairwell.
        const int slices=32;
        for(int j=0;j<slices;j++)
            Mass(centre+flight*((j+.5f)/slices-.5f),x,y,flight*(.5f/slices),kind);
    }
    static void Treads(V start,V pitch,float width,int count){
        V half=V.right*(Mathf.Sign(pitch.z)*width*.5f);
        V advance=V.forward*(pitch.z/count);
        // A single sawtooth section. The lighter nosing and riser are adjacent
        // parts of the same surface, with no overlaid faces or open slits.
        void Span(V a,V b,int c){
            Quad(a-half,b-half,b+half,a+half,c,cast);
        }
        for(int j=0;j<count;j++){
            V a=start+pitch*(j/(float)count),b=start+pitch*((j+1f)/count);
            V lip=b-advance;
            Span(a,lip-V.up*.038f,ash);
            Span(lip-V.up*.038f,lip-V.up*.008f,pale);
            Span(lip-V.up*.008f,lip+advance*.029f,pale);
            Span(lip+advance*.029f,lip+advance*.18f,pale);
            Span(lip+advance*.18f,b,ash);
            // Cap the exposed side of the steps down to the stringer.
            V low=a-V.up*.108f, high=b-V.up*.108f;
            Quad(low+half,lip+half,b+half,high+half,ash,cast);
            Quad(low-half,high-half,b-half,lip-half,ash,cast);
        }
    }

    // One run between successive inhabited decks. The solid balustrade
    // follows the stair pitch, so the landings read as folds in one ribbon.
    static void FoldedStair(int id,int side,float at,float baseY,float edge,int flights){
        Begin("Folded stair-"+id);
        const int steps=19;
        const float run=5.32f, pad=1.44f;
        float front=id==1?2.54f:2.39f,width=edge-front,lane=width*.5f;
        float x=side*(front+width*.5f);
        float xx=side*(front+.095f);
        for(int i=0;i<=flights;i++){
            float y=baseY+i*story,sign=i%2==0?1:-1;
            float a=at+(i%2)*run, b=a+run*sign,mid=a-sign*pad*.5f;
            B(x,y-.149f,mid,width,.298f,pad,ash,form);
            B(xx,y+.407f,mid,.19f,.814f,pad,lime,form);
            B(xx,y+.838f,mid,.212f,.048f,pad,pale,cast);
            V end=new V(xx,y+1.028f,a-pad*sign);
            Tube(end,new V(xx,y+1.028f,a),.026f,enamel,metal,10);
            Tube(end,end-V.up*.21f,.026f,enamel);
            B(x+side*.095f,y+.432f,a-(pad-.08f)*sign,width-.19f,.864f,.16f,lime,form);
            Tube(end,end+V.right*(width-.19f)*side,.026f,enamel);
            V inside=end+V.right*(width-.19f)*side;
            Tube(inside,inside-V.up*.19f,.023f,enamel);
            if(i==flights)break;
            // Two separate lanes. A returning flight never crosses the
            // headroom of someone arriving on the outer flight.
            float outer=side*(front+(i%2)*lane);
            float axis=outer+side*lane*.5f, curb=outer+side*.095f;
            V pitch=new V(0,story,sign*run);
            V rail=new V(curb,y+1.028f,a);
            V start=new V(axis,y,a);
            V middle=start+pitch*.5f;
            StairBand(middle-V.up*.185f,pitch,lane*.5f,.113f,soffit,form);
            Treads(start,pitch,lane-.036f,steps);
            StairBand(new V(curb,y+.371f,a)+pitch*.5f,pitch,.095f,.443f,lime,form);
            StairBand(new V(curb,y+.838f,a)+pitch*.5f,pitch,.106f,.024f,pale,cast);
            Tube(rail,rail+pitch,.028f,enamel,metal,10);
            V other=rail+V.right*side*(lane-.154f);
            Tube(other,other+pitch,.026f,steel);
            for(int j=0;j<=5;j++){
                V c=rail+pitch*j*.2f;
                Tube(c,c-V.up*.23f,.019f,enamel);
                V stem=other+pitch*j*.2f;
                Tube(stem,stem-V.up*1.11f,.021f,steel);
            }
            Tube(other-V.up*.51f,other+pitch-V.up*.51f,.016f,steel);
        }
        for(int j=0;j<2;j++){
            float z=at+(j==0?-.51f:run+.72f);
            float high=(flights%2==j?flights:flights-1)*story;
            // Place the bearings at the back of each landing, clear of
            // the turn between the two flights.
            float lip=at+(j==0?-pad+.126f:run+pad-.126f);
            for(int q=-1;q<=1;q+=2)
                B(x+q*(width*.5f-.32f),baseY+high*.5f-1,lip,.316f,high+2,.235f,ash,form);
            if(j==1)B(x,baseY+story*.5f-1,z,width-.37f,story+2,.33f,ash,form);
        }
        // A solid plinth at the foot, screened services in the recess.
        B(x,baseY-.731f,at-pad*.5f,width-.064f,.866f,pad-.032f,ash,form);
        B(x,baseY-.537f,at+1.24f,width-.16f,.976f,2.48f,ash,form);
        for(int i=0;i<21;i++){
            float z=at+1.64f+i*.153f, y=story*(z-at)/run-.36f;
            B(side*(front+.294f),baseY+(y-.65f)*.5f,z,.086f,y+.65f,.055f,steel,metal);
        }
        Hit(x,baseY+.74f,at+run*.5f,width,4.8f,run+2*pad);
        Finish();
        if(id==1){
            Begin("Mail at 13",side*(front+.08f),G(at+3.93f),at+3.93f,-side*90);
            Boxes(0,1.083f,0);
            for(int i=-1;i<=1;i+=2)B(0,1.083f+i*.29f,-.19f,1.18f,.052f,.12f,steel,metal);
            Hit(0,1.08f,0,1.27f,.787f,.39f);
            Finish();
        }
    }

    static void ServiceCore(int side,float z,float front,float baseY,int levels,int number){
        Begin("Lift-"+number,side*front,baseY,z,-90*side);
        float top=levels*story+2.13f;
        B(0,top*.5f-1.5f,-1.9f,2.14f,top+3,3.09f,soffit,form);
        for(int i=-1;i<=1;i+=2){
            float u=i>0?.74f:-.56f;
            B(u,top*.5f-1.492f,-.226f,i>0?.714f:1.073f,top+3,.492f,lime,form);
            B(i*1.064f,top*.5f-1.48f,-1.78f,.19f,top+3,3.49f,ash,form);
        }
        B(.18f,top*.5f-1,-.325f,.386f,top+2,.086f,0x192e35,glass);
        for(int j=0;j<2*levels+1;j++)B(.175f,j*story*.5f,-.175f,.41f,.16f,.31f,ash,cast);
        B(0,top+.075f,-1.78f,2.48f,.16f,3.77f,pale,cast);
        B(0,top-.10f,-.021f,2.33f,.041f,.107f,0x635f53,metal);
        Hit(0,.5f,-1.75f,2.32f,8,3.6f);
        Finish();

        // Cast metal block numbers face uphill, legible along the approach.
        if(side>0)Begin("Landing-"+number,side*(front+.993f),baseY,z-1.207f);
        else{
            Begin("Landing-"+number,-front+.063f,baseY,z+.56f,-90);
            group.localScale=new V(.59f,.59f,.69f);
        }
        float center=side>0?2.56f:1.76f;
        B(0,center,0,1.675f,1.486f,.064f,0xbd5028);
        void Stroke(float x1,float y1,float x2,float y2){
            Edge(new V(x1,center+y1,-.048f),new V(x2,center+y2,-.048f),.124f,0xf3dec0,metal,.032f);
        }
        Stroke(-.328f,-.48f,-.328f,.48f);
        Stroke(-.571f,.245f,-.335f,.434f);
        Stroke(.003f,.406f,.518f,.406f);
        Stroke(number==16?.019f:.092f,.0f,.516f,.0f);
        if(number==13)Stroke(.51f,.467f,.51f,-.004f);
        Stroke(.508f,-.005f,.508f,-.424f);
        Stroke(.512f,-.406f,.003f,-.406f);
        if(number==16)Stroke(.018f,.46f,.018f,-.465f);
        Finish();
    }

    static void Link(){
        float y=3*story-1.67f;
        Begin("High gallery",.895f,y,24.51f);
        B(0,-.164f,0,8.8f,.327f,2.13f,soffit,form);
        for(int d=-1;d<=1;d+=2){
            B(0,-.226f,d*1.017f,8.56f,.483f,.239f,ash,form);
            B(0,.338f,d*1.014f,8.54f,.632f,.163f,lime,form);
            B(0,.657f,d*1.014f,8.55f,.058f,.19f,pale,cast);
            for(int j=-4;j<=4;j++)B(j*1.06f,.864f,d*1.019f,.06f,.482f,.064f,steel,metal);
            B(0,.886f,d*1.019f,8.55f,.039f,.044f,steel,metal);
            B(0,1.119f,d*1.019f,8.56f,.046f,.1f,enamel,metal);
            B(d*3.82f,-.437f,0,1.12f,.326f,1.816f,ash,form);
        }
        Finish();
    }

    static void GardenEdge(int side,float start,float end,float edge){
        Begin("Raised bed-"+side+"-"+Mathf.RoundToInt(start),edge*side,G((start+end)*.5f),(start+end)*.5f,-side*90);
        float len=end-start;
        B(0,-.18f,-.89f,len,1.29f,1.79f,ash,form);
        B(0,.48f,-.104f,len+.104f,.104f,.31f,lime,cast);
        B(0,.481f,-.934f,len-.17f,.106f,1.29f,0x544c39);
        for(int i=0;i<len/.53f;i++){
            float u=i*.53f-len*.5f+.245f;
            int c=Pick(0x6a7f38,0x4d6334,0x707e3a);
            Bush(new V(u,.654f,-.473f),new V(.334f,R(.18f,.379f),.399f),c,71,.72f);
            if(i%3!=1)continue;
            for(int j=0;j<28;j++)
                Blade(new V(u,.525f,-.263f),new V(R(-.36f,.36f),R(.24f,.8f),R(-.31f,.31f)),.033f,0x928e46,.68f);
        }
        Hit(0,-.16f,-.85f,len,1.38f,1.77f);
        Finish();
    }

    static void Court(int id,int side,float start,float end,float edge,float low){
        float width=end-start;
        float z=(start+end)*.5f;
        Begin("Yard-"+id,side*edge,G(z),z,-side*90);
        B(0,1.704f,-3.21f,width+.6f,6.68f,6.42f,0x9f6e51,clay);
        B(0,5.16f,-1.28f,width+.76f,.406f,3.58f,lime,form);
        for(int j=-1;j<=1;j++){
            Window(j*width*.31f,3.56f,0,width*.21f,1.49f,steel);
            for(int k=-1;k<=0;k++)B(j*width*.31f,1.03f+k*.585f,.066f,width*.246f,.48f,.136f,ash,form);
        }
        B(0,-.243f,2.98f,width,.46f,6.01f,ash,cast);
        Finish();
        GardenEdge(side,start+.24f,end-.41f,low);
    }

    static void BackWall(){
        Begin("North end",0,G(-16.8f),-16.8f);
        B(0,3.95f,-3.93f,25,12,7.86f,0xa05e3c,clay);
        for(int j=0;j<=3;j++){
            float y=story*j;
            B(0,y-.13f,.88f,25,.363f,2.18f,ash,form);
            if(j==3)break;
            for(int k=-2;k<=2;k++){
                float x=k*4.93f;
                Window(x-.53f,y+1.53f,0,2.715f,1.62f,steel);
                Porch(x+1.28f,y,.024f,0xae582f,2);
                B(x-2.4f,y+1.48f,.84f,.324f,3.14f,1.891f,ash,form);
                Balcony(x,y,4.93f,j==1,j==1&&k==0);
            }
            B(0,y+.42f,1.84f,25,.85f,.205f,ash,form);
        }
        Finish();
    }
}
