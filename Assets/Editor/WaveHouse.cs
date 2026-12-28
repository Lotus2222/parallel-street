using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // A late infill tower. The coloured end wall looks back up the incline.
    static void WaveHouse(){
        Begin("Swifts over the reservoir",-30.8f,courtLevel,149,-13.5f);
        const int lime=0xd1b799,plaster=0xd7c2ae,umber=0xa46c56,shadow=0x493e50,stone=0x71606a;
        const int count=14;
        const float top=3*count+.6f;
        B(0,top/2,0,15.89f,top,12.48f,0xbdb1b1,microdistrict);
        B(.44f,top/2,-6.66f,2.347f,top+.55f,.982f,shadow,microdistrict);
        B(-4.39f,top/2,-6.808f,6.961f,top+.71f,1.339f,lime,microdistrict);
        B(-4.39f,28.34f,-7.495f,6.675f,24.817f,.181f,stone,microdistrict);
        PrintFace(new V(-4.39f,28.34f,-7.604f),V.back,6.397f,24.46f,0);
        for(int q=-1;q<=1;q+=2){
            B(-4.39f+q*3.52f,top/2,-7.066f,.234f,top+1.024f,1.2f,plaster,microdistrict);
            B(.433f+q*1.19f,top/2,-7.186f,.198f,top+.99f,.663f,lime,microdistrict);
            B(8.049f*q,top/2,-.73f,.296f,top,2.26f,umber,microdistrict);
        }
        for(int f=0;f<count;f++){
            float y=2.097f+f*3;
            int pane=f%5==0?0xffdfae:f%4==2?0xf4a859:shadow;
            B(.42f,y,-7.171f,1.947f,2.47f,.136f,f%3==1?0xc07b51:0x574451,f%3==1?lighted:microdistrict);
            B(.42f,y,-7.24f,.108f,2.68f,.122f,stone,microdistrict);
            B(.42f,y-.996f,-7.24f,2.429f,.168f,.133f,plaster,microdistrict);
            if(f<5)for(int j=0;j<2;j++){
                B(-6.071f+j*3.31f,y,-7.548f,1.873f,1.64f,.244f,f+j==2?0xf6b660:shadow,f+j==2?lighted:microdistrict);
            }
            // Loggias are partly enclosed, with open corners every other floor.
            B(4.862f,y,-6.328f,5.11f,2.231f,.349f,shadow,microdistrict);
            B(3.62f,y,-6.554f,2.041f,2.076f,.167f,pane,pane==shadow?microdistrict:lighted);
            bool glazed=f==3||f==8||f==10||f==13;
            B(4.906f,y-1.323f,-7.35f,6.29f,.259f,2.56f,plaster,microdistrict);
            B(4.944f,y-.826f,-8.412f,5.99f,.986f,.191f,f%4==3?umber:lime,microdistrict);
            B(4.945f,y-.267f,-8.473f,6.13f,.102f,.134f,stone,microdistrict);
            B(2.055f,y,-7.332f,.271f,2.992f,2.326f,stone,microdistrict);
            if(glazed){
                B(4.967f,y+.43f,-8.346f,5.782f,1.485f,.119f,f==8?0xf8cb8a:0x5d5462,f==8?lighted:microdistrict);
                for(int j=0;j<5;j++)B(2.228f+j*1.398f,y+.423f,-8.45f,.123f,1.59f,.122f,lime,microdistrict);
            }
            if(f%2==0||glazed)B(7.749f,y,-7.378f,.237f,2.866f,2.239f,lime,microdistrict);
            else B(7.79f,y-.813f,-7.365f,.131f,.927f,2.125f,lime,microdistrict);
            for(int q=-1;q<=1;q+=2)for(int j=0;j<3;j++){
                float z=-4.01f+3.66f*j;
                bool lit=(f*7+3*j+q)%9<2;
                B(q*8.103f,y,z,.361f,1.752f,2.124f,lit?0xf7ad61:shadow,lit?lighted:microdistrict);
                B(q*8.27f,y,z+.171f,.169f,1.83f,.118f,stone,microdistrict);
            }
        }
        B(0,top+.12f,-.943f,16.69f,.48f,15.712f,stone,microdistrict);
        B(-1.124f,top+1.562f,-2.15f,6.057f,2.834f,5.368f,0xb49d87,microdistrict);
        B(-1.124f,top+3.122f,-2.15f,6.657f,.347f,5.767f,stone,microdistrict);
        for(int i=-4;i<=4;i++)B(-1.213f+i*.477f,top+1.933f,-4.941f,.297f,1.08f,.3f,shadow,microdistrict);
        for(int q=-1;q<=1;q+=2){
            Tube(new V(6.34f*q,top,2),new V(6.34f*q,top+4.121f+q,2),.076f,shadow,microdistrict,7);
            Wire(new V(6.34f*q,top+3.86f+q,2),new V(-1.17f,top+3.23f,.21f),.853f,.036f,shadow);
        }
        Finish(false);
    }

    // Real dish section z=r²/4f, with focus, ribs, open lattice skirt and bearings.
    static void Reception(){
        Begin("Relay station",36.37f,11.086f,154.48f);
        const int shell=0xdbd0ba,aluminium=0xc1babc,rim=0x675c65,iron=0x494053;
        V n=new V(-.647f,.566f,-.507f).normalized;
        V x=V.Cross(V.up,n).normalized,y=V.Cross(n,x).normalized;
        V o=V.up*6.852f;
        const float radius=7.34f,depth=2.291f;
        V feed=o+n*(radius*radius/(4*depth));
        V P(int i,float r){
            float a=i*PI/18;
            return o+(x*Cos(a)+y*Sin(a))*r*radius+n*(r*r*depth);
        }
        for(int i=0;i<36;i++){
            for(int j=0;j<5;j++){
                float a=j*.181f,b=a+.181f;
                if(j==0)Face(o,P(i,b),P(i+1,b),shell,microdistrict);
                else Quad(P(i,a),P(i,b),P(i+1,b),P(i+1,a),i%3==0?shell:aluminium,microdistrict);
                if(i%2==0)Tube(P(i,a)-n*.07f,P(i,b)-n*.07f,.104f,rim,microdistrict,6);
            }
            Tube(P(i,.905f),P(i+1,.905f),.095f,iron,microdistrict,6);
            Tube(P(i,1),P(i+1,1),.09f,shell,microdistrict,6);
            Tube(P(i,.905f),P(i+1,1),.056f,rim,microdistrict,6);
            Tube(P(i,.905f),P(i,1),.06f,rim,microdistrict,6);
            if(i%9==0)Tube(P(i,.827f),feed,.096f,iron,microdistrict,7);
        }
        Tube(feed-.67f*n,feed+.17f*n,.464f,iron,microdistrict,12,.244f,true);
        Tube(feed+.17f*n,feed+.553f*n,.181f,aluminium,microdistrict,10);
        B(0,.453f,0,6.831f,.929f,6.921f,0x8d7781,microdistrict);
        Tube(V.up*.768f,V.up*1.689f,2.929f,rim,microdistrict,24,2.67f,true);
        Tube(o-2.1f*x,o+2.1f*x,.63f,iron,microdistrict,16,-1,true);
        for(int q=-1;q<=1;q+=2){
            V pin=o+q*1.733f*x;
            for(int side=-1;side<=1;side+=2){
                Tube(pin,V.up*1.234f+q*x*1.755f+V.Cross(x,V.up)*1.78f*side,.319f,iron,microdistrict,9,.475f);
            }
        }
        Finish(false);
    }
}
