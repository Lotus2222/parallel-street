using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Sunrise {
        static void Port(){
            // The harbour is open to the north-west. Leave enough open
            // water at several distances for the sun path to move across it.
            Dory(-7.7f,13.75f,161,.92f);
            Dory(-15.4f,21.36f,-13,1.15f);
            Dory(-6.9f,34.46f,-160,1.21f);
            Dory(-22.04f,47.72f,65,1.05f);
            Dory(-9.12f,60.57f,25,1.04f);
            Dory(-2.7f,65.8f,141,1.19f);
            Dory(-16.3f,74.5f,42,1.02f);
            Dory(7.81f,76.5f,147,1.23f);
            Dory(-45.61f,29.3f,18,1.04f);
            Lugger(-23f,4.65f,16,1.05f,true);
            Lugger(-51.2f,15.76f,35,.87f,false);
            Lugger(-35.9f,36.8f,-28,.85f,true);
            Lugger(-48.26f,58.1f,140,1.2f,false);
            Lugger(-58.4f,69.8f,-131,.85f,false);
            Lugger(-40.7f,93.39f,-149,1.12f,true);
            Lugger(16.1f,70.2f,161,.92f,true);
            Lugger(8.33f,91.8f,-23,.95f,false);
            Lugger(23.7f,98.7f,202,1.06f,false);
            Lugger(-64.7f,-12.52f,-94,1.36f,false);
            Begin("IS Jetties");
            Pier(-19.83f,-5.64f,33.45f,true);
            Pier(-18.37f,42,30.68f,true);
            Pier(4.56f,62.4f,21.26f,false);
            Pier(-7.1f,107.86f,45.41f,true);
            Pier(-62.38f,73.4f,40.65f,false);
            Pier(-43.9f,82.6f,36.4f,true);
            Finish(false);
            Begin("IS Bassin du Commerce");
            B(0,tide-.83f,140,284,3.43f,50,0x41555a,stone);
            B(-111,tide-.88f,44,47.8f,3.58f,211,0x384f56,stone);
            B(68,tide-.38f,88,58,4.05f,78,0x405260,stone);
            B(-51,tide-.1f,-46,127,4.83f,42,0x344954,stone);
            for(int j=0;j<15;j++){
                float x=-93+j*9.31f;
                float z=R(121,126),width=R(4.1f,6.05f),height=R(3.21f,9.1f);
                if(x< -12&&x> -50)height=2.45f+height*.157f;
                Warehouse(x,tide+.79f,z,width,height,false);
                Warehouse(-94,tide+.82f,-16+j*9.33f,R(4.09f,6.58f),R(4.7f,10.13f),true);
            }
            for(int i=0;i<8;i++)Warehouse(46,tide+1.45f,55+i*9.88f,5.32f,R(4.7f,9.5f),true);
            foreach(float x in new[]{-53f,-13.43f,-2.26f,9.03f,18.27f}){
                V basePt=new V(x,tide,117);
                float h=R(9,16);
                Tube(basePt,basePt+Up(h),.623f,0x344955,stone,12,.51f,true);
                Tube(basePt+Up(h),basePt+Up(h+.67f),.731f,0x364852,stone,12,.73f,true);
            }
            for(int i=0;i<44;i++){
                float x=R(-84,42),z=R(110.2f,116.44f);
                float height=R(3.01f,13.5f);
                if(x< -19&&x> -44)height=Min(6.57f,height);
                V p=new V(x,tide,z);
                Tube(p,p+Up(height),.118f,iron,metal,6,.056f);
                Tube(p+Up(height*.6f)-East(2.4f),p+Up(height*.6f)+East(2.4f),.064f,iron,metal,5);
                Tube(p+Up(height),p+East(3.14f),.024f,iron,metal,5);
            }
            Finish(false);
            Begin("IS Grues");
            Crane(-58,82.66f,11.56f,18);
            Crane(-39,82.15f,9.23f,32);
            Crane(-7.4f,108,12.97f,149);
            Crane(12.29f,108,10.35f,202);
            Crane(-62,59,10.4f,-19);
            Crane(-62,86,13.77f,-16);
            Crane(-32,-5.5f,8.6f,-26);
            Finish(false);
            Steamer(-48.25f,77.31f,77,1.06f);
            Steamer(1.75f,101.87f,101,.91f);
            Steamer(-69.03f,24.49f,0,1.23f);
            Steamer(30.78f,70.88f,5,1.09f);
        }
        static void Pier(float x,float z,float length,bool alongX){
            V p=new V(x,tide+.923f,z);
            V axis=alongX?V.right:V.forward,side=alongX?V.forward:V.right;
            Box(p,axis*(length*.5f),Up(.174f),side*1.138f,0x53453d,timber);
            int count=CeilToInt(length/2.55f);
            for(int j=0;j<count;j++){
                V c=p+axis*((j+.5f)/count-.5f)*length;
                for(int s=-1;s<=1;s+=2){
                    V q=c+side*s;
                    Tube(q-Up(1.36f),q+Up(j%3==0?.736f:.27f),.166f,tar,timber,10,.142f,true);
                    Edge(q-Up(.818f),q+axis*1.19f,.126f,0x594733,timber);
                }
                if(j%4==0)Box(c+Up(.593f),axis*.78f,Up(.43f),side*.65f,pine,timber);
            }
        }
        static void Warehouse(float x,float y,float z,float w,float h,bool side){
            V p=new V(x,y,z),u=side?V.forward:V.right,n=side?V.right:V.forward;
            int col=Pick(0x6a625c,0x756e65,0x486169,0x5a5357,0x4f5050);
            Box(p+Up(h*.5f),u*w,Up(h*.51f),n*5,col,stone);
            for(int s=-1;s<=1;s+=2){
                V ridge=p+Up(h+2.06f),eave=p+Up(h)+u*(w*s);
                Quad(ridge-n*5.21f,eave-n*5.21f,eave+n*5.21f,ridge+n*5.21f,slate,tuiles);
                V q=p+n*(5*s);
                Face(q+Up(h)-u*w,q+Up(h)+u*w,q+Up(h+2.06f),col,stone);
                for(int j=-2;j<=2;j++)Box(q+Up(h*.68f)+u*(j*w*.353f),u*.49f,Up(.93f),n*.048f,0x313f47,timber);
                Box(q+Up(1.277f),u*1.236f,Up(1.31f),n*.072f,tar,timber);
                if(((int)Abs(x))%3==1)Box(q+Up(h*.68f)+u*(w*.71f)+n*(.045f*s),u*.345f,Up(.537f),n*.04f,0xc88f59,lit);
            }
        }
        static void Crane(float x,float z,float h,float yaw){
            V foot=new V(x,tide+1.1f,z),u=Polar(yaw*Deg2Rad),v=Polar(yaw*Deg2Rad+PI*.5f);
            V top=foot+Up(h),end=foot+u*(h*.77f)+Up(h*.867f);
            Tube(foot,top,h*.029f,iron,metal,9,.147f,true);
            for(int s=-1;s<=1;s+=2){
                V b=foot+v*(s*.776f);
                Tube(b,top-Up(h*.16f),.135f,iron);
                Tube(b+Up(1.13f),end,.119f,iron);
                Tube(end+v*.093f*s,top,.042f,tar,metal,5);
                Tube(top,foot-u*1.84f+v*(s*.29f),.047f,tar,metal,5);
            }
            Box(foot+Up(2.01f)-u*.628f,u*1.344f,Up(.56f),v*.67f,0x3e4b54,timber);
            Tube(end,end-Up(.57f*h),.032f,iron,metal,5);
            Loop(end-Up(.57f*h),u*.23f,Up(.31f),.058f,iron,12);
            Loop(foot-v*.718f+Up(1.64f),u*.821f,Up(.821f),.083f,tar,16);
        }
        static void Smoke(){
            Begin("IS Morning air");
            void Trail(V p,float width,float reach,float height){
                for(int j=0;j<26;j++){
                    float u=j/25f;
                    V c=p+East(-reach*u)+Up(height*(1-Exp(-5.33f*u))+.41f*Sin(11*u))+North(u*reach*.24f);
                    float r=width*(.34f+1.68f*Sqrt(u))*(.89f+.17f*Sin(27*u));
                    int index=pts.Count;
                    for(int s=-1;s<=1;s+=2){
                        Pt(c+Up(s*r),V.forward,0x344459,0,s);
                        ids[ids.Count-1]=new Vector2(u,s);
                    }
                    if(j>0)Joint(index-2,index,index+1,index-1);
                }
            }
            Trail(new V(-48.25f,tide+8.22f,77.31f),1.63f,21.28f,6.9f);
            Trail(new V(1.75f,tide+7.2f,101.87f),2.27f,25.97f,9.54f);
            Trail(new V(-69.03f,tide+9.61f,24.49f),1.96f,15.81f,7.23f);
            Trail(new V(30.78f,tide+8.49f,70.88f),1.64f,22.82f,5.66f);
            Finish(false);
        }
    }
}
