using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Scavenged furnace lining, on a cradle tilted towards the dock.
            // Each socket is open all the way back to its extractor fan.
            static void FurnaceMask(){
                Begin("Fort - kiln gate",0,34.76f,-45.84f);
                group.localRotation=Quaternion.Euler(30,0,0);
                local=group.localToWorldMatrix;
                const int bone=0xd7c499,shadeBone=0x8e7656,gasket=0x17171a,brassPlate=0xb38444;
                Tube(-Z*9.2f,-Z*3.63f,8.783f,iron,steel,36,7.603f,true);
                Tube(-Z*4.76f,-Z*3.04f,7.319f,gasket,darkIron,32,6.934f,true);
                // Disused bull gear, now bolted through the furnace cradle.
                V centerRing=-Z*4.98f;
                Ring(centerRing,X*10.236f,Y*10.236f,.832f,0x57382a,steel,48);
                Ring(centerRing+Z*.747f,X*10.311f,Y*10.311f,.167f,brassPlate,steel,48);
                for(int i=0;i<36;i++){
                    V v=Arc79(tau79*i/36),u=V.Cross(v,Z);
                    PlainBox(centerRing+v*11.123f,v*.694f,u*.51f,Z*.609f,i%3==0?0x8f492e:iron,steel);
                    if(i%2==0)Beam(centerRing+v*6.357f,centerRing+v*10.17f,.79f,0x874331);
                    Bolt(centerRing+v*9.961f+Z*.81f,.147f);
                }
                for(int s=-1;s<=1;s+=2){
                    V F(float x,float y,float d)=>new V(x*s,y,d);
                    // Loft the brow, bridge and malar plates around the aperture.
                    V[] rim={
                        F(.865f,1.016f,2.51f),F(2.332f,1.761f,2.76f),F(4.068f,2.365f,2.544f),
                        F(5.327f,2.143f,1.908f),F(6.018f,1.331f,1.427f),F(5.975f,.131f,1.286f),
                        F(5.427f,-.948f,1.396f),F(4.25f,-1.705f,1.743f),F(3.03f,-1.824f,2.155f),
                        F(2.077f,-1.522f,2.396f),F(1.327f,-.813f,2.478f),F(.851f,.095f,2.621f)};
                    V[] shell={
                        F(0,3.534f,2.636f),F(2.284f,4.104f,2.377f),F(4.688f,4.632f,1.743f),
                        F(6.728f,4.194f,.287f),F(7.314f,2.754f,-.238f),F(6.966f,.138f,-.24f),
                        F(7.678f,-2.165f,.744f),F(6.322f,-3.363f,.835f),F(4.57f,-3.71f,1.47f),
                        F(1.41f,-3.513f,2.926f),F(.522f,-1.218f,3.078f),F(0,-.754f,3.157f)};
                    V center=F(3.491f,.31f,0);
                    V Band(int i,int j){
                        V a=rim[i],b=shell[i];
                        switch(j){
                            case 0:return new V(a.x,a.y,-2.666f);
                            case 1:return a-Z*.407f;
                            case 2:return a;
                            case 3:return V.Lerp(a,b,.254f)+Z*(i<4?.54f:.225f);
                            case 4:return V.Lerp(a,b,.678f)+Z*(i>=5&&i<=7?.596f:.342f);
                            default:return b;
                        }
                    }
                    for(int i=0;i<rim.Length;i++){
                        int k=(i+1)%rim.Length;
                        for(int j=0;j<5;j++){
                            int c=j==0?0x322921:j==1?shadeBone:j==2?0xf2d9a1:j==3?bone:0xbba27a;
                            if(i==5||i==8)c=Tone(c,.859f);
                            V p=Band(i,j),q=Band(k,j),r=Band(k,j+1),t=Band(i,j+1);
                            Face(p,q,r,c,j<2?steel:enamel);Face(p,r,t,c,j<2?steel:enamel);
                        }
                        if(i>=3&&i<=7){
                            V a=shell[i],b=shell[k];
                            Quad(a,b,new V(b.x,b.y,-4.479f),new V(a.x,a.y,-4.479f),shadeBone,steel);
                        }
                        if(i==3||i==5||i==8||i==10){
                            for(int j=2;j<5;j++)Beam(Band(i,j),Band(i,j+1),.069f,0x4c392b);
                        }
                        if(i%2==0)Bolt(Band(i,4)+Z*.037f,.106f,brassPlate);
                    }
                    // A recessed drive hub stays visible between the cheeks, including
                    // in the low-angle view from the far end of the street.
                    Tube(center-Z*2.842f,center-Z*1.808f,2.743f,0x100e0c,darkIron,28,-1,true);
                    Ring(center-Z*1.683f,X*1.692f,Y*1.692f,.113f,0x57422c,steel,26);
                    for(int j=0;j<13;j++){
                        float t=j*tau79/13;
                        V a=Arc79(t),b=Arc79(t+.161f),c=center-Z*1.625f;
                        Quad(c+a*.521f,c+b*.482f,c+b*1.659f-Z*.022f,c+a*1.577f+Z*.19f,
                             j%3==0?0x544431:0x332e29,steel);
                    }
                    Tube(center-Z*1.723f,center-Z*1.285f,.674f,0x59412c,steel,18,.511f,true);
                    Ring(center-Z*1.199f,X*.382f,Y*.382f,.082f,0xa35024,steel,18);
                    Tube(center-Z*1.3f,center-Z*1.159f,.253f,0xffbb54,bulb,14,-1,true);
                    // Hammered cranium. The iron splice plates run back towards the crown.
                    V[] top={F(0,8.921f,-2.525f),F(2.676f,8.545f,-2.821f),
                             F(5.066f,7.567f,-3.33f),F(6.857f,5.715f,-3.925f)};
                    V Cap(int i,float t){
                        V u=V.Lerp(shell[i],top[i],t);
                        return u+Y*(.477f*Sin(t*PI))+Z*Sin(t*PI)*1.221f;
                    }
                    for(int j=0;j<5;j++){
                        float u=j*.2f,v=(j+1)*.2f;
                        for(int i=0;i<3;i++){
                            Quad(Cap(i,u),Cap(i+1,u),Cap(i+1,v),Cap(i,v),i==2?0xb9a178:bone,enamel);
                            Beam(Cap(i+1,u),Cap(i+1,v),.071f,i==2?iron:shadeBone);
                            if(j==0||j==3)Bolt(Cap(i+1,v)+Z*.026f,.095f,0x70543b);
                        }
                        V a=Cap(3,u),b=Cap(3,v);
                        Quad(a,b,b-Z*4.485f,a-Z*4.485f,0x6e5140,steel);
                        if(s==1)Beam(Cap(0,u),Cap(0,v),.116f,shadeBone);
                    }
                    for(int i=0;i<3;i++)Quad(top[i],top[i+1],top[i+1]-Z*4.77f,top[i]-Z*4.77f,0x786247,steel);

                    // Pierced nasal plate. The jaw is a double bank of iron dampers.
                    V a0=shell[11],a1=shell[10],a2=shell[9],a3=F(.464f,-3.764f,3.23f),a4=F(0,-3.295f,3.326f);
                    V hollow=F(.471f,-2.873f,1.535f);
                    V[] edge={a0,a1,a2,a3,a4};
                    for(int j=0;j<4;j++){
                        Face(edge[j],edge[j+1],hollow,gasket,darkIron);
                        Beam(edge[j],edge[j+1],.131f,0x967750);
                    }
                    Face(a0,a4,hollow,gasket,tyre);
                    V[] gum={a4,a3,a2,shell[8],F(4.169f,-5.073f,1.838f),F(2.238f,-4.776f,2.926f),F(0,-4.722f,3.134f)};
                    for(int j=0;j<gum.Length-1;j++)Face(gum[j],gum[j+1],F(1.79f,-4.246f,3.338f),j>2?0xb8a07c:bone,enamel);
                    Face(gum[6],gum[0],F(1.79f,-4.246f,3.338f),bone,enamel);
                    for(int j=0;j<5;j++){
                        float x=.453f+.892f*j;
                        float z=3.062f-.089f*x*x;
                        V tooth=F(x,-5.554f-.027f*x*x,z);
                        Slab(tooth,.788f,1.427f,.943f,j==4?shadeBone:0xe1cf9b,enamel,.161f);
                        Bolt(tooth+Y*.327f+Z*.478f,.079f,iron);
                        Slab(tooth-Y*1.427f-Z*.159f,.789f,1.041f,.775f,j==3&&s==1?0x9e6a35:tan,enamel,.126f);
                    }
                    V[] jaw={F(0,-7.485f,3.126f),F(2.764f,-7.733f,2.568f),F(4.411f,-7.388f,1.603f),
                             F(5.588f,-4.576f,.416f),F(6.468f,-4.117f,-.076f)};
                    V[] chin={F(0,-9.815f,2.368f),F(2.641f,-9.394f,2.107f),F(5.107f,-8.754f,1.056f),
                              F(6.858f,-5.427f,-.431f),F(6.468f,-4.117f,-1.068f)};
                    for(int j=0;j<4;j++){
                        Quad(jaw[j],jaw[j+1],chin[j+1],chin[j],j<2?0xb6a17c:0x907359,enamel);
                        Quad(chin[j],chin[j+1],chin[j+1]-Z*3.116f,chin[j]-Z*3.116f,iron,steel);
                        Beam(jaw[j],jaw[j+1],.179f,shadeBone);
                        Bolt(V.Lerp(jaw[j],chin[j],.487f)+Z*.085f,.155f,iron);
                    }
                    V hinge=F(6.568f,-4.491f,.257f);
                    Tube(hinge-Z*3.947f,hinge,.817f,iron,steel,16,-1,true);
                    Gear(hinge+Z*.072f,.95f,brassPlate,14);
                    Beam(hinge-Y*.167f,chin[2]+Y*.416f,.283f,rust);
                    V lug=F(8.04f,.244f,-1.448f);
                    Tube(lug-Z*4.846f,lug,2.337f,iron,steel,26,-1,true);
                    Gear(lug+Z*.179f,2.292f,rust,20);
                    RotorHub(lug+Z*.503f,1.529f,brassPlate);
                    for(int j=0;j<3;j++){
                        V start=hinge+F(.578f+j*.508f,.011f,.023f);
                        V end=F(11.652f+j*.931f,-4.086f+.746f*j,-4.33f);
                        Hose(start,start+F(.977f,-7.358f-.584f*j,1.319f),end+F(.574f,-4.363f,.31f),end,
                            j==2?.413f:.291f,j==1?rust:gasket,steel,18);
                        Tube(start-Y*.694f,start+Y*.314f,.477f,0x82634c,steel,11,-1,true);
                        Tube(end-Y*.317f,end+Y*1.081f,.521f,brassPlate,steel,12,-1,true);
                    }
                }
                Slab(new V(0,-6.399f,-1.898f),9.061f,5.635f,5.007f,gasket,darkIron);
                Finish();
            }
        }
    }
}
