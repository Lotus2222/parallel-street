using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            // Courses meander across the slope. Adjacent blocks share the same warped
            // edge profile, then lose small chips independently around their top faces.
            static void Paving(){
                var state=Random.state;
                Random.InitState(10824);
                for(float z=-15;z<52.16f;){
                    float d=R(.358f,.789f);
                    for(float x=-3.113f;x<3.1f;){
                        float w=R(.392f,1.156f);
                        if(x+w>2.83f)w=3.113f-x;
                        float offset=R(.003f,.012f),sx=R(-.009f,.009f),sz=R(-.009f,.009f);
                        float seed=R(0,2);
                        int c=Tone(Pick(0xb5a386,0xa09482,0xa6947d,0xb9a48a,0x92887e,0xc4ad8d),R(.868f,1.094f));
                        float k=Clamp01((Abs(x)-1.55f)/1.31f);
                        V Point(float a,float b){
                            float u=x+w*a,v=z+d*b;
                            u+=.038f*Sin(v*3.41f+u)*Clamp01(3.113f-Abs(u));
                        v+=.096f*Sin(u*2.16f+v*.722f)+.046f*Sin(4.11f*u-2.46f*v);
                            return Land(u,v,offset+sx*(a-.5f)+sz*(b-.5f));
                        }
                        V middle=Point(.5f,.5f);
                        var rim=new V[20];var bevel=new V[20];
                        for(int j=0;j<4;j++){
                            for(int t=0;t<5;t++){
                            float f=t==0?R(.027f,.097f):t==4?R(.903f,.973f):t*.25f+R(-.054f,.054f);
                            V edge=j==0?Point(0,f):j==1?Point(f,1):j==2?Point(1,1-f):Point(1-f,0);
                                float chip=R(.006f,.016f);
                                if(R()<.117f+k*.114f)chip+=R(.009f,.045f);
                                int i=j*5+t;
                                V radial=(middle-edge).normalized;
                                rim[i]=edge+radial*(.008f+chip);
                                bevel[i]=edge+radial*.006f-Y*(chip*.363f+.011f);
                            }
                        }
                        V normal=At(-sx/w,1,.072f-sz/d).normalized;
                        for(int j=0;j<20;j++){
                            V a=rim[j],b=rim[(j+1)%20];
                            int index=pts.Count;
                            Pt(middle,normal,c,stone,seed);Pt(a,normal,c,stone,seed);Pt(b,normal,c,stone,seed);
                            Tri(index,index+1,index+2);
                            Quad(a,bevel[j],bevel[(j+1)%20],b,Tone(c,R(.76f,.977f)),stone,default,seed);
                        }
                        x+=w;
                    }
                    z+=d;
                }
                // Small petals and grit settle against the kerb, particularly along the garden.
                for(int i=0;i<2083;i++){
                    float z=R(-12,48),x=Pick(-1,1)*(3.072f-Pow(R(),3)*1.473f);
                    if(z>31&&Abs(x)<2.32f)continue;
                    V p=Land(x,z,.0151f);
                    float r=R(.005f,.028f);
                    V u=Polar(R(0,tau))*r,v=V.Cross(u,Y)*R(.351f,.93f);
                    int dye=i%7==0?Pick(0xf57e67,0xe4c235,0x993030):Pick(0x654d34,0x967d64,0xe0c193,0x82755f);
                    Face(p-u,p+v,p+Y*.009f+u,dye,stone);
                    Face(p-u,p+Y*.009f+u,p-v,Tone(dye,.763f),stone);
                }
                Random.state=state;
            }
        }
    }
}
