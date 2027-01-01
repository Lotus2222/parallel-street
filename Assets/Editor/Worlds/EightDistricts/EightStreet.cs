using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        const float court=-8.8f;
        const int bottle=0x255448,terracotta=0xb95c37,porcelain=0xfff2cc,pond=0x446b77;
        static readonly string[] district={"Night on the Plain","Pomegranate","Service spine","Orchards","Salvage City","Rue des Heures","Lift Seven","Les deux heures","The millstream","The last wheel","Dongmentou","The fell parish","Tidelands","Impression Sunrise","Sunshower","Shambhala","German Expressionism","Three Gorges","Arles","Matera"};
        static readonly int[] render={0xcdb389,0xffdcd2,0,0xadb0a7,0,0,0xffedc8,0x887050};
        static readonly int[] trim={0x37635c,0x6bbacb,0,0x39464d,0,0,0x3e7363,0x52321e};
        static readonly int[] soil={0x9a9769,0x73bbcf,0,0x6c767a,0,0,0x83a546,0x526236};
        public static GameObject[] Districts(int first=0,int end=int.MaxValue){
            var worlds=new GameObject[StreetIndex.ExtraCount];
            for(int index=first;index<worlds.Length&&index<end;index++){
                int i=StreetIndex.Style(StreetIndex.FirstExtra+index);
                string label=district[index];
                Random.InitState(7630+(i==15?12:i)); // Preserve the original Via Volta seed.
                string letter=index<14?((char)('M'+index)).ToString():"A"+(char)('A'+index-14);
                var root=worlds[index]=new GameObject(letter+"   "+label);
                Folder(label,root.transform);
                if(i==0){Plain.Build();root.SetActive(false);continue;}
                if(i==7){Bastion.Build();root.SetActive(false);continue;}
                if(i==1){Nar.Build();root.SetActive(false);continue;}
                if(i==18){Shambhala.Build();root.SetActive(false);continue;}
                if(i==20){Gorge.Build();root.SetActive(false);continue;}
                if(i==21){Arles.Build();root.SetActive(false);continue;}
                if(i==22){Matera.Build();root.SetActive(false);continue;}
                if(i==19){Expressionism.Build();root.SetActive(false);continue;}
                if(i==17){Sunshower.Build(root);root.SetActive(false);continue;}
                if(i==16){Sunrise.Build(root);root.SetActive(false);continue;}
                if(i==15){Opal.Build();root.SetActive(false);continue;}
                if(i==14){Moor.Build();root.SetActive(false);continue;}
                if(i==13){Haifeng.Build(label);root.SetActive(false);continue;}
                if(i==12){Portico.Build(label);root.SetActive(false);continue;}
                if(i==11){Marsh.Build(label);root.SetActive(false);continue;}
                if(i==10){EmpireStreet(label);root.SetActive(false);continue;}
                if(i==9){PumpStreet(label);root.SetActive(false);continue;}
                if(i==8){ParisStreet(label);root.SetActive(false);continue;}
                Platform(label,render[i],wall,court,soil[i],i==1?180:i>=6?lawn:path,true);
                StartKerbs();
                for(int s=-1;s<=1;s+=2)for(int j=-1;j<=3;j++){
                    float z=4.57f+11.83f*j+(s<0?-.92f:0);
                    float x=3.84f+R(0,.35f)+(i==7?.97f:i==6?1.01f:i==1?.69f:0);
                    Lot(label+" home "+s+" "+j,s,z,x);
                    int a=(s<0?5:0)+j+1;
                    switch(i){
                        case 3: FrameHouse(a);break;
                        case 6: CoOp(a);break;
                        case 7: Burrow(a);break;
                    }
                    Occupied(i,a);
                    RoofLine(i,a);
                    if(j==3)EndWindows(i,a,s);
                    Finish();
                }
                Begin(label+" return",0,G(-16),-16);
                B(0,4,-3,28,10,6,render[i],i==7?oak:wall);
                UpperCourt(i);
                B(0,9,-2.84f,28,.31f,6.89f,trim[i],rail);
                Uphill(i);
                if(i==7||i==0)Hip(0,9.15f,-3.11f,14.15f,3.72f,i==7?3.5f:2.13f,i==7?0x495526:0x784c35);
                Finish();
                Begin(label+" lookout");
                Lookout(i);
                Loggias(i);
                Finish();
                Begin(label+" street life");
                Neighbours(i);
                Footings(i);
                Finish();
                if(i==0||i==6||i==7){
                    int count=i==7?8:i==6?5:4;
                    for(int t=0;t<count;t++){
                        int side=t%2==0?-1:1;
                        float z=4.57f+11.83f*(i==7?t/2:t*4/count)+(side<0?-.92f:0);
                        z+=side*(side>0&&t<2?2.22f:2.63f);
                        if(i==0)z-=side*.67f;
                        LaneTree(i,t,side,z);
                    }
                }
                EndKerbs();
                Begin(label+" gardens",0,court,0);
                Courts(i);
                Beyond(i);
                Finish();
                Begin(label+" distant city",0,court,0);
                Skyline(i);
                Finish(false);
                if(i==6)Fans();
                if(i==3)Commuters();
                root.SetActive(false);
            }
            return worlds;
        }
        static void HouseBase(int i,float h,int c,int k,float width=11.57f){
            B(0,h*.5f-.34f,-3.5f,width,h+.68f,7,c,k);
            B(0,.02f,.034f,width+.06f,1.04f,.161f,Tone(trim[i],1.21f),i==7?oak:stone);
            B(0,h,-3.5f,width+.138f,.243f,7.63f,trim[i],slate);
            FacadeServices(i,h);
        }
        static void Entry(int i,int a,float x,int color){
            int edge=trim[i];
            if(a%3==0)color=Tone(color,.76f);
            if(a%3==2)color=Tone(color,1.28f);
            if(a!=1&&i==1)color=a%3==1?0x69b6b3:a%3==2?0xb59fcf:0xe58e84;
            if(i==0&&a>4){color=0x733e30;edge=0x6f4933;}
            if(i==7&&a%2==0)color=0x91442a;
            B(x,1.29f,.106f,1.81f,2.76f,.222f,edge,rail);
            B(x,1.23f,.239f,1.49f,2.47f,.079f,color,i==3?rail:oak);
            if(i==1||i==7){
                float r=.364f;
                CirclePane(x,1.72f,.287f,r,i==1?0xafdded:honey,i==7?glow:pane);
                if(i==1)BathRing(At(x,1.72f,.341f),r,.059f,porcelain);
                else Loop(At(x,1.72f,.341f),V.right*r,V.up*r,.059f,antique);
                if(i==7)for(int k=-1;k<=1;k++)B(x+.182f*k,1.72f,.372f,.022f,.714f,.028f,lead,rail);
            }else if(i==3){
                B(x,1.855f,.29f,.74f,.39f,.087f,lead,rail);
                B(x,1.855f,.34f,.63f,.312f,.061f,0x2e454c,pane);
                for(int l=0;l<5;l++)B(x,.41f+.05f*l,.291f,.738f,.021f,.026f,lead,rail);
            }else Pane(x,1.771f,.293f,1.232f,1.02f,i==6?4:2+a%2,a%2+1,edge,pond,pane);
            Joinery(i,a,x,edge,color);
            B(x,0,.295f,1.992f,.205f,.771f,0x93816e,stone);
            if(a==1){
                // The door and capsule window in the baths leave a 515 mm pier.
                float u=x-(i==1?1.143f:1.315f),y=1.85f,z=i==1?.403f:.697f;
                Orbital.Panel(u,y,z,i==1?.391f:.46f,.36f,.09f,.062f,edge,rail);
                B(u,y,i==1?.188f:.335f,.084f,.214f,i==1?.38f:.669f,edge,rail);
                Number14(u,y,z+.062f,.196f,porcelain,glow);
            }
        }
        static void ArcBand(V p,float rx,float ry,float w,float depth,int c,int k,float start=0,float length=PI,int n=24){
            V Point(float t)=>p+At(rx*Cos(t),ry*Sin(t),0);
            for(int j=0;j<n;j++)Span(Point(start+length*j/n),Point(start+length*(j+1)/n),w,depth,c,k);
        }
        static void CirclePane(float x,float y,float z,float r,int c,int k,int n=24){
            V p=At(x,y,z);
            Tube(p,p+V.forward*.04f,r,c,k,n,-1,true);
        }
        static void Fall(V p,int c,float len,int count){
            for(int k=0;k<count;k++){
                V top=p+V.right*R(-.61f,.61f);
                float l=R(.32f,1)*len;
                for(float y=0;y<l;y+=.103f){
                    V next=top+At(R(-.048f,.048f),-.11f,R(-.01f,.053f));
                    Tube(top,next,.011f,bottle,leaf,4);
                    Blade(top,At(R(-.18f,.18f),-.175f,.065f),.078f,Tone(c,R(.74f,1.35f)));
                    top=next;
                }
            }
        }
        static void Lookout(int i){
            int c=trim[i];
            B(0,grade+.073f,52,26,.18f,.39f,render[i],stone);
            for(int j=-7;j<=7;j++){
                float x=j*1.66f-.83f;
                V p=At(x,grade+.16f,52);
                if(i==7){
                    Tube(p,p+At(R(-.19f,.19f),R(.93f,1.28f),.01f),.083f,c,oak,7,.052f,true);
                    Tube(p+V.up*.19f,p+At(1.66f,.71f,0),.042f,c,oak);
                    Fall(p+V.up*.7f,0x799231,.62f,4);
                }else{
                    B(x,grade+.591f,52,.069f,.923f,.074f,c,rail);
                    if(i==0)for(int l=1;l<8;l++)B(x+l*.2075f,grade+.56f,52,.022f,.81f,.027f,j==1?0x855535:c,rail);
                    if(i==3||i==6)for(int l=1;l<=3;l++)B(x+.83f,grade+.184f+l*.197f,52,1.66f,.027f,.036f,c,rail);
                    if(i==1){
                        // Two short sockets stop at the float, leaving its centre open.
                        V centre=p+At(.83f,.461f,0);
                        BathRing(centre,.264f,.056f,j%3==0?0xff7057:0xffce98,true);
                        for(int s=-1;s<=1;s+=2){
                            B(centre.x+s*.57f,centre.y,52,.52f,.038f,.049f,c,rail);
                            B(centre.x+s*.334f,centre.y,52,.063f,.078f,.081f,0x59748f,rail);
                        }
                    }
                }
            }
            for(int t=-4;t<=4;t++){
                float x=t*1.66f-.83f;
                B(x,grade+.189f,52,.156f,.067f,.176f,c,i==7?oak:rail);
                if(i!=7)B(x,grade+.94f,52,.123f,.066f,.118f,c,rail);
            }
            for(int j=-4;j<=4;j++){
                float x=j*1.66f;
                if(i==1||i==3||i==6){
                    B(x,grade+.271f,52,1.605f,.063f,.054f,c,rail);
                    if(i==6)for(int k=-2;k<=2;k++)
                        Tube(At(x+.299f*k-.125f,grade+.261f,52),At(x+.299f*k+.128f,grade+.939f,52),.011f,0x788979,rail,6);
                    if(i==3)for(int s=-1;s<=1;s+=2){
                        V v=At(x+s*.82f,grade+.477f,51.949f);
                        B(v.x,v.y,v.z,.127f,.712f,.076f,0x677377,rail);
                        for(int k=0;k<3;k++)CirclePane(v.x,v.y-.24f+.233f*k,51.887f,.023f,0xa6a898,rail,8);
                    }
                }
                if(i==0&&j%2==0)B(x,grade+.301f,52,1.649f,.039f,.071f,c,rail);
                if(i==7)Tube(At(x-.838f,grade+.791f,52),At(x+.819f,grade+1.181f,52),.031f,0x55412a,oak);
            }
            B(0,grade+.994f,52,26,.083f,.119f,i==1?paper:c,i==7||i==6?oak:rail);
        }
    }
}
