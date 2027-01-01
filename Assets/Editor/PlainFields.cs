using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void Fields(){
            var farm=new Granary();
            farm.Parcels();
            for(int side=-1;side<=1;side+=2){
                Begin("PN Shoulder wheat "+side);
                farm.Ears(side,9.12f,28.87f,28.15f,40.76f,true);
                farm.Ears(side,9.12f,28.87f,47.24f,55.94f,true);
                Finish(false);
                Begin("PN Spring wheat "+side);
                farm.Ears(side,.05f,26,56.16f,88.7f,false);
                Finish(false);
            }
            // Both alignments recede along the outer fields. No cables
            // cross the faces, furnaces or central gap in the horizon.
            farm.Grid("East circuit",82,111,45,103,5);
            farm.Grid("West circuit",-85,148,-20,121,4);
        }

        sealed class Granary {
            const float soil=-4.65f;
            readonly System.Random rng=new System.Random(13005);
            float Span(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
            static V Ground(float x,float z,float h=0)=>new V(x,soil+h,z);
            static float Track(float z)=>3.62f+.066f*(z-56)+1.34f*Sin(z*.068f);

            public void Parcels(){
                Begin("PN Farm lanes");
                // Edge of the sloped embankment looking back from the fields.
                Quad(Ground(-500,56),Ground(500,56),new V(500,G(56)-.06f,56),
                    new V(-500,G(56)-.06f,56),0x554939,Mason);
                float[] cut={56,72,89,92,119,137,171,208,212,256,337,442,550};
                float[] bounds={1.77f,17,44,89,164,280,600};
                int[] colours={0x50633c,0x4a623a,0x395133,0x637342,0x425c40,0x3e5731,0x57663e};
                for(int i=0;i<cut.Length-1;i++){
                    float lo=cut[i],hi=cut[i+1];
                    int parts=CeilToInt((hi-lo)/(lo>150?13:3));
                    bool ditch=i==2||i==7;
                    for(int k=0;k<parts;k++){
                        float a=Lerp(lo,hi,(float)k/parts),b=Lerp(lo,hi,(k+1f)/parts);
                        V M(float z,float d,float lift=0)=>Ground(Clamp(Track(z)+d,-500,500),z,lift);
                        void Strip(float l,float r,float h,int col,int tag){
                            Quad(M(a,l,h),M(b,l,h),M(b,r,h),M(a,r,h),col,tag,Y);
                        }
                        Strip(-1.77f,1.77f,0,0x8f7a58,Mason);
                        Strip(-.39f,.39f,.046f,0x5a5f37,Grass);
                        for(int s=-1;s<=1;s+=2){
                            Strip(.91f*s-.245f,.91f*s+.245f,.027f,0x685441,Mason);
                            if(ditch)continue;
                            for(int j=0;j<bounds.Length-1;j++){
                                int c=colours[(i*3+j+2+s*2)%colours.Length];
                                float left=s<0?-bounds[j+1]:bounds[j],right=s<0?-bounds[j]:bounds[j+1];
                                Strip(left,right,0,c,Grass);
                                int n=j==0&&lo<137?17:j<2?9:3;
                                float ridge=lo<89?.35f:.27f;
                                for(int f=0;f<n;f++){
                                    float u=Lerp(left,right,(float)f/n),v=Lerp(left,right,(f+1f)/n);
                                    float p=Lerp(u,v,.47f);
                                    int stripe=Tone(c,1+.13f*Sin(f*44+i));
                                    Quad(M(a,u),M(b,u),M(b,p,ridge),M(a,p,ridge),stripe,Grass);
                                    Quad(M(a,p,ridge),M(b,p,ridge),M(b,v),M(a,v),Tone(stripe,.77f),Grass);
                                }
                            }
                        }
                    }
                    if(!ditch)continue;
                    for(int s=-1;s<=1;s+=2){
                        float l=s<0?-500:Track(lo)+1.55f,r=s<0?Track(lo)-1.55f:500;
                        void Cut(float a,float b,float ya,float yb,int colour,int tag){
                            Quad(Ground(l,a,ya),Ground(l,b,yb),Ground(r,b,yb),Ground(r,a,ya),colour,tag);
                        }
                        Cut(lo,lo+.82f,0,-.38f,0x715d44,Mason);
                        Cut(lo+.82f,hi-.82f,-.38f,-.38f,0x445861,996);
                        Cut(hi-.82f,hi,-.38f,0,0x635542,Mason);
                        V bank=Ground(Track((hi+lo)*.5f)+s*1.69f,(hi+lo)*.5f,-.23f);
                        PlainBox(bank,X*.25f,Y*.36f,Z*((hi-lo)*.55f),0x958b7b,Mason);
                    }
                }
                Finish(false);
            }

            // Only the close rows need individual awns. A sheaf of bent
            // blades and a solid spindle give the patch a broken upper edge.
            public void Ears(int side,float left,float right,float start,float end,bool verge){
                for(float x=left;x<right;x+=x<14?.356f:.583f){
                    for(float z=start;z<end;z+=z<63&&x<14?.331f:.62f){
                        float px=side*(x+Span(-.12f,.12f)),pz=z+Span(-.11f,.11f);
                        if(!verge&&Abs(px-Track(pz))<1.98f)continue;
                        V p=new V(px,verge?G(pz)-.067f:soil-.01f,pz);
                        float h=Span(.58f,.87f)+.084f*Sin(x*1.27f+z*.54f);
                        float q=Span(-3.14f,3.14f);
                        V u=Cos(q)*X+Sin(q)*Z,v=V.Cross(Y,u);
                        V lean=u*Span(.035f,.17f);
                        int tint=rng.Next(2)==0?0x607941:0x708549;
                        void LeafTip(V w,V d,float stretch){
                            V tip=p+Y*h*stretch+d;
                            int j=pts.Count;
                            Pt(p-w,Y,0x324527,Grass);Pt(p+w,Y,0x394d2c,Grass);
                            Pt(tip,Y,tint,Grass,1);
                            Tri(j,j+2,j+1);Tri(j,j+1,j+2);
                        }
                        LeafTip(u*.153f,lean+v*.21f,.98f);
                        LeafTip(v*.157f,lean-u*.275f,.81f);
                        if((verge?x>14:z>65||x>14)&&rng.Next(4)!=0)continue;
                        LeafTip(X*.068f,lean,1.04f);
                        V stem=p+Y*(h*.88f)+lean;
                        V neck=stem+Y*.081f+lean*.12f;
                        V spike=stem+Y*.192f+lean*.29f;
                        int seed=rng.Next(2)==0?0x9b9e58:0xa7974b;
                        for(int i=0;i<4;i++){
                            V Axis(int j)=>j%2==0?(j==0||j==4?u:-u):(j==1?v:-v);
                            V l=Axis(i),r=Axis(i+1);
                            int k=pts.Count;
                            Pt(stem,l,tint,Grass,.84f);
                            Pt(neck+l*.033f,l,seed,Grass,.94f);
                            Pt(spike,Y,seed,Grass,1);
                            Pt(neck+r*.033f,r,seed,Grass,.94f);
                            Tri(k,k+3,k+1);Tri(k+3,k+2,k+1);
                        }
                    }
                }
            }

            // Double V suspension towers. The near spans get individual
            // porcelain discs, the distant ones only the dark strings.
            public void Grid(string name,float x,float z,float dx,float dz,int count){
                Begin("PN "+name);
                const int steel=0x505350,dark=0x303535;
                V along=(X*dx+Z*dz).normalized;
                V right=V.Cross(Y,along);
                V[] anchors=new V[5];
                for(int j=0;j<count;j++){
                    V foot=Ground(x+j*dx,z+j*dz);
                    bool near=j<2;
                    V P(float w,float h,float d=0)=>foot+right*w+Y*h+along*d;
                    void Beam(V a,V b,float radius=.085f)=>Tube(a,b,radius,steel,Steel,4);
                    float[] levels={0,4.8f,9.3f,13.3f,17.3f,20.9f,23.7f};
                    float[] width={3.71f,2.91f,2.21f,1.78f,1.27f,1.02f,.87f};
                    for(int k=0;k<levels.Length-1;k++){
                        V Corner(int i,int s,int t)=>P(s*width[i],levels[i],t*width[i]);
                        for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                            V low=Corner(k,s,t),high=Corner(k+1,s,t);
                            if(k==0)PlainBox(low+Y*.26f,X*.46f,Y*.5f,Z*.46f,0x8d897a,Mason);
                            Beam(low,high,.144f);
                            if(near||s==t){
                                Beam(low,Corner(k+1,-s,t));
                                Beam(low,Corner(k+1,s,-t));
                            }
                            if(s==1)Beam(high,Corner(k+1,-s,t));
                            if(t==1)Beam(high,Corner(k+1,s,-t));
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        V tip=P(7.5f*s,31.25f);
                        Beam(P(5.18f*s,29.73f),tip,.113f);
                        Beam(P(6.66f*s,28.47f),tip);
                        for(int t=-1;t<=1;t+=2){
                            V toe=P(.87f*s,23.7f,.87f*t);
                            V rim=P(4.84f*s,28.47f,.81f*t);
                            Beam(toe,rim,.127f);
                            Beam(toe,P(2.5f*s,28.47f,.81f*t),.117f);
                            Beam(P(2.9f*s,26.18f,.81f*t),P(1.78f*s,26.26f,.81f*t));
                            Beam(rim,P(1.78f*s,26.26f,.81f*t));
                        }
                        V E(int i,int t)=>P(-6.66f+i*1.332f,29.12f+.65f*t,.81f*s);
                        for(int i=0;i<10;i++){
                            Beam(E(i,-1),E(i+1,-1),.122f);
                            Beam(E(i,1),E(i+1,1),.122f);
                            int r=i%2==0?1:-1;
                            Beam(E(i,r),E(i+1,-r));
                        }
                        Beam(E(0,1),E(0,-1));
                        Beam(E(10,1),E(10,-1));
                        int cap=s==1?0:10;
                        Beam(E(cap,-1),E(cap,-1)-along*(1.62f*s));
                    }
                    for(int i=0;i<5;i++){
                        V end=i<3?P((i-1)*6.15f,25.42f):P(i==3?-7.5f:7.5f,31.25f);
                        if(i<3){
                            V a=end+Y*3.05f;
                            Beam(a-along*.81f,a+along*.81f);
                            Tube(end,a,.129f,dark,Steel,5);
                            if(near)for(int k=0;k<9;k++){
                                V p=end+Y*(.16f+.311f*k);
                                Tube(p,p+Y*.14f,.226f,0x647269,Steel,6,.137f);
                            }
                        }
                        if(j>0){
                            V last=anchors[i];
                            int spans=near?18:10;
                            for(int k=1;k<=spans;k++){
                                float f=(float)k/spans;
                                V next=V.Lerp(anchors[i],end,f)-Y*((i<3?18:14)*f*(1-f));
                                Tube(last,next,.053f,dark,Steel,4);
                                last=next;
                            }
                        }
                        anchors[i]=end;
                    }
                }
                Finish(false);
            }
        }
    }
}
