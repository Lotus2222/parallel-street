using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static void Flight(){
                Begin("CN   Posta aerea",0,22.55f,220.4f);
                solid=false;
                Tube(At(-4,-.291f,0),At(2.139f,0,0),.187f,coral,painted,14,.708f,true);
                Tube(At(2.132f,0,0),At(2.973f,0,0),.73f,steel,rail,14,.66f,true);
                B(-3.337f,.07f,0,1.39f,1.084f,.176f,rosso,painted);
                B(-3.191f,-.167f,0,1.412f,.156f,3.769f,coral,painted);
                B(.34f,.571f,0,1.343f,.355f,.745f,steel,crystal);
                for(int j=0;j<2;j++){
                    float y=j==0?-.548f:1.584f;
                    B(.931f,y,0,2.093f,.139f,13.88f,0xffcd81,painted);
                    B(1.93f,y,0,.143f,.191f,13.93f,coral,painted);
                    for(int s=-1;s<=1;s+=2){
                        B(.931f,y,s*6.618f,2.094f,.153f,.749f,coral,painted);
                        for(int k=0;k<3;k++){
                            float z=(1.062f+k*2.344f)*s,x=j*1.406f+.16f;
                            Edge(At(x,-.57f,z),At(x+.171f,1.61f,z),.074f,steel,rail);
                            if(k<2)Edge(At(x,-.54f,z),At(x+.121f,1.573f,z+s*2.344f),.036f,steel,rail);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    V p=At(1.216f,-1.322f,s*.887f);
                    Edge(At(.091f,-.449f,0),p,.093f,steel,rail);
                    Edge(At(1.908f,-.447f,0),p,.093f,steel,rail);
                    Tube(p,p+s*.193f*Z,.403f,nero,rail,16,-1,true);
                }
                var post=Drive(Traction.Machine.Post,0);
                Finish(false);
                Begin("CN   Elica",3.076f,0,0);
                B(0,0,0,.156f,.174f,3.764f,iron,rail);
                Tube(At(-.17f,0,0),At(.43f,0,0),.255f,copper,brass,12,.094f,true);
                group.SetParent(post.transform,false);
                Drive(Traction.Machine.Propeller,0);
                Finish(false);post.Pose(2);
            }
        }
    }
}
