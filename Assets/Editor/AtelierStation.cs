using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Portico {
            public static void Station(Transform root){
                Folder("156   Four minutes",root);
                // Both sides tell the same time as the distant station.
                const float z=4.57f, arm=1.095f, dial=3.281f;
                const int bronzeGreen=0x29524a, lip=0xbf8039, ironBlack=0x1e302e;
                Begin("156   The bracket",3.352f,G(z),z,180);
                B(.037f,4.067f,0,.102f,.859f,.298f,bronzeGreen,polished);
                B(.09f,4.023f,0,.075f,.612f,.197f,ironBlack,polished);
                foreach(float y in new[]{3.743f,4.388f})
                    Tube(new V(.073f,y,0),new V(.151f,y,0),.041f,lip,polished,12,.028f,true);
                B(.727f,4.012f,0,1.389f,.087f,.138f,bronzeGreen,polished);
                B(.71f,4.065f,0,1.363f,.025f,.113f,lip,polished);
                Edge(new V(.108f,4.285f,0),new V(.984f,4.046f,0),.044f,ironBlack,polished);
                for(int j=0;j<3;j++){
                    float r=.098f-j*.028f;
                    Loop(new V(.239f+j*.192f,4.073f+r,0),X*r,Y*r,.012f,ironBlack);
                }
                Disc(new V(1.386f,4.017f,0),.079f,.147f,lip,polished,16);
                Disc(new V(arm,3.884f,0),.051f,.248f,ironBlack,polished,16);
                for(int s=-1;s<=1;s+=2){
                    Disc(new V(arm,dial+s*.507f,0),.102f,.051f,lip,polished,24);
                    Disc(new V(arm,dial+s*.478f,0),.117f,.031f,bronzeGreen,polished,24);
                }
                V p=new V(arm,dial,0);
                Tube(p-.102f*Z,p+.102f*Z,.49f,bronzeGreen,polished,64,-1,true);
                for(int s=-1;s<=1;s+=2)
                    Tube(p+s*.087f*Z,p+s*.125f*Z,.51f,ironBlack,polished,64,.493f,true);
                Clock(p+.119f*Z,.468f);
                Finish();
                Begin("156   The other face",3.352f-arm,G(z)+dial,z);
                Clock(.119f*Z,.468f);
                Finish();

                // The parapet of the original station is the locating surface.
                // Supports fall on its piers and leave each of the five doors open.
                Begin("156   Station awning",27.24f,square,99.1f,195);
                const int frame=0x273733, copper=0x4f7561;
                B(0,.082f,1.311f,19.76f,.186f,2.976f,0xdfa65f,high);
                B(0,.193f,1.007f,19.53f,.09f,2.248f,bone,high);
                Box(new V(0,5.57f,1.88f),X*10.026f,Y*.076f,new V(0,-.248f,1.926f),copper,high);
                B(0,5.31f,3.795f,20.14f,.298f,.189f,frame,high);
                B(0,5.476f,3.807f,20.223f,.063f,.224f,0xd88e43,high);
                B(0,5.081f,3.348f,19.92f,.234f,.143f,frame,high);
                for(int j=-3;j<3;j++){
                    float x=3.81f*(j+.5f);
                    Tube(new V(x,-.065f,3.35f),new V(x,5.362f,3.35f),.093f,frame,high,10,.056f);
                    B(x,.38f,3.35f,.416f,.784f,.42f,0xc57733,high);
                    B(x,.785f,3.35f,.502f,.128f,.48f,bone,high);
                    B(x,4.192f,3.35f,.231f,.198f,.23f,copper,high);
                    Edge(new V(x,4.21f,3.347f),new V(x,5.56f,1.07f),.091f,frame,high);
                    for(int s=-1;s<=1;s+=2)
                        Edge(new V(x,4.166f,3.351f),new V(x+s*.928f,5.105f,3.351f),.079f,frame,high);
                }
                for(int j=-2;j<=2;j++){
                    float x=3.81f*j;
                    B(x,3.83f,.144f,2.49f,.156f,.217f,0x824024,high);
                    B(x,2.02f,.16f,.074f,3.74f,.163f,0x3b3930,high);
                    B(x,6.38f,.09f,1.147f,.112f,.328f,0xf8bd73,high);
                    for(int u=-1;u<=1;u++)B(x+u*.591f,4.738f,.147f,.061f,1.673f,.104f,0x906338,high);
                }
                Finish(false);
            }
        }
    }
}
