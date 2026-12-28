using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Sunshower {
            static void Plaque(V p){
                Block(p-Z*.095f,.157f,.91f,.14f,0x4a2919);
                Block(p,.632f,.75f,.118f,0x5a321e,keyaki);
                Block(p+Z*.058f,.587f,.705f,.037f,0xc1894b,crest);
                Block(p+Z*.079f,.568f,.689f,.033f,0x402414,keyaki);
                Block(p+Z*.094f,.525f,.647f,.026f,0x945635,keyaki);
                // Raised numerals sit over a blackened cut, with a short foot to
                // the one. The carved corner brackets catch the lantern light.
                for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                    V corner=p+X*s*.235f+Y*t*.295f+Z*.109f;
                    Block(corner-X*s*.038f,.085f,.009f,.007f,0xd39854,crest);
                    Block(corner-Y*t*.038f,.009f,.085f,.007f,0xd39854,crest);
                    V rivet=corner-X*s*.028f-Y*t*.028f;
                    Tube(rivet,rivet+Z*.009f,.012f,0xa56d36,crest,12,.006f,true);
                }
                for(int j=0;j<2;j++){
                    float z=p.z+.115f+j*.011f;
                    int c=j==0?0x2f1307:0xf8cb7a,k=j==0?keyaki:crest;
                    Number14(p.x+.004f*(1-j),p.y-.005f*(1-j),z,j==0?.348f:.32f,c,k);
                    Block(At(p.x+.12f,p.y-.151f,z),.123f,.026f,.018f,c,k);
                }
                for(int s=-1;s<=1;s+=2){
                    V boss=p+Y*s*.251f+Z*.11f;
                    Tube(boss,boss+Z*.012f,.033f,0x28241c,bronze,18,.021f,true);
                    Tube(boss+Z*.011f,boss+Z*.017f,.016f,0xbd8550,crest,12,.009f,true);
                }
            }
            static void Noren(){
                Tube(At(-.947f,2.58f,.731f),At(.947f,2.58f,.731f),.021f,0x916331,straw,12,-1,true);
                for(int k=-2;k<=2;k++){
                    for(int j=-1;j<=1;j++){
                        float x=k*.351f+j*.126f;
                        Block(At(x,2.549f,.734f),.055f,.091f,.048f,0x204a59,silk);
                    }
                    int start=pts.Count;
                    for(int y=0;y<=6;y++)for(int x=0;x<=14;x++){
                        float u=x/14f,v=y/6f,f=u*tau*1.692f+k;
                        V p=At(k*.351f+(u-.5f)*(.345f-.008f*v)+Sin(k*4f)*v*.007f,
                            2.53f-v*(.468f+.007f*Sin(f)+.009f*Cos(k*1.781f)),
                            .747f+(.005f+.014f*v)*Sin(f)+v*v*(.041f+.025f*Sin(k)));
                        V n=(Z-X*Cos(f)*(.21f+.36f*v)+Y*.14f).normalized;
                        BotanicalVertex(p,n,0x1b4757,curtain,u,v);
                        if(x>0&&y>0){
                            int i=start+15*y+x;
                            Joint(i-16,i-15,i,i-1);
                        }
                    }
                }
            }
            static void DoorPulls(V p,float span,float height){
                for(int s=-1;s<=1;s+=2){
                    V a=p+X*s*.119f+Z*.112f-Y*.065f;
                    Block(a,.058f,.268f,.029f,0x523627);
                    Block(a+Z*.016f,.047f,.231f,.009f,0x2b3029,bronze);
                    for(int j=-1;j<=1;j+=2){
                        V v=a+Y*j*.065f;
                        Tube(v,v+Z*.056f,.013f,0xbf934f,bronze,10);
                    }
                    Tube(a-Y*.069f+Z*.056f,a+Y*.069f+Z*.056f,.011f,0xb89a5d,bronze,10,-1,true);
                }
                Block(p-Y*(height*.5f-.148f)+Z*.099f,span-.19f,.228f,.043f,0x4a2b1e);
                for(int j=0;j<2;j++)Block(p-Y*(height*.5f-.043f+.036f*j)+Z*.132f,span-.07f,.015f,.018f,0xba8755,bronze);
            }
            static void RainChain(V a){
                int n=FloorToInt((a.y-.42f)/.206f);
                for(int j=0;j<n;j++){
                    V q=a-Y*(j*.206f);
                    Tube(q,q-Y*.215f,.0066f,0x624a2a,bronze,6);
                    Tube(q-Y*.048f,q-Y*.128f,.056f,0x756346,bronze,12,.021f);
                    Tube(q-Y*.04f,q-Y*.05f,.061f,0xac7b3f,bronze,12,-1,true);
                    Tube(q-Y*.034f,q-Y*.039f,.05f,0x172f2b,bronze,12,-1,true);
                }
                V p=At(a.x,.064f,a.z);
                Tube(p,p+Y*.261f,.18f,0x727563,rock,16,.261f,true);
                Tube(p+Y*.257f,p+Y*.281f,.232f,0x32362c,granite,16,-1,true);
                Tube(p+Y*.28f,p+Y*.289f,.211f,0x315451,brook,20,-1,true);
                Loop(p+Y*.28f,X*.242f,Z*.242f,.028f,0x6b7463,20);
                for(int j=0;j<6;j++)drops.Add(group.TransformPoint(a-Y*n*.206f+Polar(j*2.4f)*.014f));
            }
            static void Tassel(V p,float size){
                Tube(p,p-Y*(size*.28f),size*.059f,0xc68e49,crest,8);
                Tube(p-Y*size*.208f,p-Y*size*.448f,size*.12f,0xae3216,red,10,size*.087f,true);
                Tube(p-Y*size*.413f,p-Y*size*.5f,size*.104f,0xd39c41,crest,10);
                for(int i=0;i<9;i++)Tube(p-Y*size*.481f,p+(Polar(i*.698f)*.139f-Y*(.95f+.055f*Sin(i*4f)))*size,size*.041f,0xc43416,red,4,size*.036f);
            }
        }
    }
}
