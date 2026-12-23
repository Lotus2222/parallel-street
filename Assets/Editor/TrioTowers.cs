using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        const float sq=-9.47f;
        static void Spire(int id,float x,float z,float yaw,float w,int floors,int steps,bool lit,bool near=false){
            Begin("LU   Setback "+id,x,sq,z,yaw);
            int cladding=Pick(0x775448,0x867568,0x787377,0x634a41,0x56474a);
            float y=0;
            int bays=(int)(w/2.737f);
            for(int j=0;j<steps;j++){
                float width=w*(1-j*.749f/steps),d=width*.91f;
                int rows=j==0?floors:Mathf.Max(2,floors/(j+3));
                float h=3.265f*rows;
                B(0,y+h*.5f,0,width,h,d,cladding,facade);
                B(0,y+h-.211f,0,width+.485f,.411f,d+.482f,0x3e3537,marble);
                if(id<16){
                    for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){
                        for(int k=0;k<3;k++){
                            float mast=width*(.164f-.039f*k);
                            V v=At(a*(width*.5f-.313f-k*.297f),y+h,b*(d*.5f-.339f-k*.297f));
                            B(v.x,v.y+.423f*mast,v.z,.441f,mast,.452f,0x966b37,brass);
                            B(v.x,v.y+.938f*mast,v.z,.417f,.116f*mast,.438f,honey,glow);
                        }
                    }
                }
                if(lit||j==steps-1)B(0,y+h-.433f,0,width+.216f,.148f,d+.23f,j%2==0?0xf0a348:0xd7883d,glow);
                for(int t=0;t<4;t++){
                    V f=Polar((t-1)*Mathf.PI*.5f),side=V.Cross(f,V.up);
                    float front=t%2==0?d:width,span=t%2==0?width:d;
                    int count=Mathf.Max(2,bays-j);
                    for(int l=0;l<count;l++){
                        float grid=span/(float)count;
                        V p=f*front*.5f+side*((l+.5f)*grid-span*.5f);
                        V b=p+V.up*(y+.5f*h);
                        Box(b,side*(.366f*grid),V.up*(h*.496f),f*.083f,0x282331,marble);
                        for(int i=0;i<rows;i++){
                            if(id>=20&&R()>.385f)continue;
                            bool on=R()<.384f;
                            int tint=on?Pick(0xffc871,0xe28e43,0xfad9a3,0x9f6a47):Pick(0x2a3449,0x212531,0x263048);
                            Box(p+f*.151f+V.up*(y+1.63f+i*3.265f),side*(grid*.287f),V.up*.886f,f*.086f,tint,on?glow:pane);
                        }
                        if(id<20&&l%2==0)Box(b+f*.261f,side*.047f,V.up*(h*.465f),f*.052f,0x352a28,rail);
                        if(lit&&(l==0||l==count-1||j>0)){
                            Box(b+side*grid*.438f+f*.146f,side*.14f,V.up*(h*.485f),f*.167f,cladding,stone);
                            Box(b+side*grid*.438f+f*.332f,side*.048f,V.up*h*.486f,f*.048f,honey,glow);
                        }
                    }
                }
                if(near&&j==0){
                    for(int s=-1;s<=1;s+=2){
                        B(s*(width*.5f-.79f),h*.5f,-d*.5f-.29f,.547f,h,.814f,0x957552,brass);
                        B(s*(width*.5f-.79f),h*.5f,-d*.5f-.724f,.131f,h*.879f,.092f,honey,glow);
                    }
                    B(0,2.114f,-d*.5f,7,.799f,2.917f,antique,brass);
                    B(0,1.89f,-d*.5f,6.863f,.188f,3.044f,creamLight,glow);
                }
                y+=h;
            }
            if(lit&&id==1){
                // Scalloped fan crown, seen above the setback terraces.
                for(int i=0;i<4;i++){
                    float size=5.781f-i*.953f;
                    V p=new V(0,y+.264f+i*2.433f,-4.916f+i*.081f);
                    ArchFace(0,p.y,p.z,size,i%2==0?0xfcd17d:0xf1a43b,glow);
                    for(int j=0;j<20;j++){
                        V D(float t)=>new V(Mathf.Cos(t*Mathf.PI/20),Mathf.Sin(t*Mathf.PI/20),0);
                        V a=p+D(j)*size,b=p+D(j+1)*size;
                        Span(a,b,.148f,.229f,creamLight,glow);
                        if(j%2==0)Face(a+V.back*.19f,b+V.back*.19f,p+D(j+.5f)*size*.624f+V.back*.19f,night,marble);
                    }
                    B(0,p.y-.115f,0,size*1.486f,1.044f,6.836f,0x715334,brass);
                }
                Tube(new V(0,y,0),new V(0,y+19.46f,0),1.248f,honey,glow,12,.068f,true);
                for(int j=0;j<4;j++){
                    float lip=-5.34f+j*.076f;
                    B(0,y+.511f+2.477f*j,lip,9.99f-1.68f*j,.433f,.326f,0x613810,brass);
                    B(0,y+.791f+2.477f*j,lip,9.99f-1.68f*j,.165f,.409f,creamLight,glow);
                }
            }else if(lit&&(id==2||id==5||id==3)){
                int rings=id==3?5:3;
                for(int j=0;j<rings;j++){
                    float w0=w*(.43f-.057f*j);
                    B(0,y+.816f+1.679f*j,0,w0,1.726f,w0*.867f,0x514040,marble);
                    B(0,y+1.564f+1.679f*j,0,w0+.21f,.341f,w0*.867f+.213f,honey,glow);
                }
                if(id==2){
                    Disc(new V(0,y+6.47f,0),1.91f,3.77f,creamLight,glow,16);
                    Disc(new V(0,y+8.47f,0),2.412f,.52f,antique,brass,16);
                    Pod(new V(0,y+8.92f,0),1.963f,1.627f,1.963f,0x9f7354,brass,16);
                }
            }else if(lit){
                float size=w*.129f;
                for(int s=-3;s<=3;s++){
                    float r=1-.199f*Mathf.Abs(s);
                    float h=size*(id%2==0?3.76f:2.592f)*r;
                    B(s*size*.355f,y+h*.5f,0,size*.36f,h,size*1.86f,0x926836,brass);
                    for(int t=-1;t<=1;t+=2)B(s*size*.355f,y+h*.5f,t*size*.941f,size*.211f,h*.936f,.08f,creamLight,glow);
                }
                for(int s=-1;s<=1;s+=2){
                    Span(new V(0,y+size*4.21f,-size),new V(s*size*1.413f,y,-size),size*.21f,.38f,honey,glow);
                    Span(new V(0,y+size*3.437f,-size),new V(s*size*1.137f,y,-size),size*.114f,.42f,antique,glow);
                }
                Tube(new V(0,y+size,0),new V(0,y+size*5.93f,0),.329f,honey,glow,10,.097f,true);
            }
            Finish(false);
        }
        static void LumaSquare(Transform root){
            Folder("LU   Observatory plaza",root);
            Spire(1,.14f,156,0,25,13,5,true);
            Spire(2,-31,138,16,18,9,4,true);
            Spire(3,35,146,-19,19,9,3,true);
            Spire(4,59,129,-22,18,8,4,true);
            Spire(5,-55,129,18,20,8,3,true);
            for(int j=0;j<15;j++)Spire(20+j,(j-7)*24,193+R(-7,21),R(-20,20),R(13,18.5f),Random.Range(6,17),3,j%4==1);
            for(int s=-1;s<=1;s+=2){
                Spire(9+s,32*s,84,-s*24,19,5,2,false,true);
                Spire(12+s,26*s,56,-s*38,15,s<0?5:4,2,false,true);
                Spire(15+s,25*s,107,-s*13,16,6,2,false,true);
                Spire(18+s,14*s,-36,180+20*s,27,10,4,s<0);
                for(int k=0;k<5;k++)Spire(40+k+(s+1)*3,(52+k*6)*s,24+k*19,-s*54,14,Random.Range(5,11),3,k==3);
            }
            Begin("LU   Pavilion",0,sq,104,180);
            B(0,4.141f,0,33,8.29f,11,0x725346,facade);
            for(int i=-6;i<=6;i++){
                float x=i*2.46f;
                Pane(x,4.26f,5.56f,1.773f,6.424f,2,4,0x3b3334,0xae622f,glow,.082f);
                B(x+1.216f,4.611f,5.836f,.319f,9.201f,.936f,0xd2b07c,stone);
                B(x+1.216f,5.041f,6.324f,.077f,7.172f,.069f,creamLight,glow);
            }
            for(int j=0;j<4;j++){
                float w=22.91f-j*4.137f;
                B(0,8.49f+j*.831f,1,w,1,11.122f,night,marble);
                B(0,8.72f+j*.831f,1,w+.095f,.115f,11.42f,honey,glow);
            }
            B(0,7.54f,6.584f,8.47f,6.652f,.813f,lacquer,marble);
            RayFan(new V(0,5.289f,7.11f),4.117f,13,honey,glow);
            for(int j=0;j<3;j++)B(0,3.916f+j*.211f,6.518f,13.882f-j, .135f,4.674f,creamLight,glow);
            Finish();
            Begin("LU   Reflecting steps");
            V basin=new V(0,sq,74.828f);
            Disc(basin,12,.409f,0x686165,stone,64);
            Disc(basin+V.up*.201f,11.4f,.149f,antique,brass,64);
            Disc(basin+V.up*.262f,11.221f,.217f,basalt,marble,64);
            Disc(basin+V.up*.372f,10.827f,.061f,0x275568,pool,64);
            Disc(basin+V.up*.613f,2.91f,.692f,lacquer,marble,12);
            for(int i=0;i<12;i++){
                V d=Polar(i*tau/12);
                float height=3+2.42f*Mathf.Abs(d.z);
                V v=basin+d*1.528f;
                Tube(v+V.up*.9f,v+V.up*height,.439f,antique,brass,8,.112f);
                Tube(v+d*.272f+V.up*.946f,v+d*.272f+V.up*(height-.065f),.091f,creamLight,glow,7);
                V light=basin+10.99f*d+V.up*.419f;
                Disc(light,.159f,.063f,honey,glow,10);
            }
            Pod(basin+V.up*5.618f,1.238f,1.238f,1.238f,creamLight,opalGlass,24);
            Loop(basin+V.up*5.618f,V.up*1.686f,V.right*1.686f,.091f,honey,36);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<8;j++){
                    float z=54.12f+5.731f*j;
                    B(s*16.98f,sq+.208f,z,3.512f,.518f,5.67f,lacquer,marble);
                    Border(s*16.98f,sq+.461f,z,3.261f,5.437f,.76f,0x395041);
                    if(j%2==0)LowerTree(new V(s*16.97f,sq+.39f,z),5.879f,0x497052);
                    V lum=new V(13.17f*s,sq,z);
                    Disc(lum,.419f,1.05f,antique,brass,10);
                    Disc(lum+V.up*1.79f,.101f,3.076f,lacquer,rail,10);
                    Flute(lum+V.up*3.469f,1.594f,.261f,s);
                }
                for(int j=0;j<17;j++){
                    float x=s*(2.476f+j*2.067f);
                    B(x,sq+.21f,56.89f,1.86f,.522f,1.003f,basalt,marble);
                    B(x,sq+.474f,56.89f,1.863f,.108f,1.04f,0x795647,oak);
                }
            }
            Finish();
        }
    }
}
