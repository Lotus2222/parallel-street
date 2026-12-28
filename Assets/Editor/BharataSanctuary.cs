using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void Sanctuary(){
            V entrance=new V(0,1.825f,9.261f);
            Block(entrance+Y*2.24f,4.022f,4.88f,.876f,walnut,wood);
            for(int j=-1;j<=1;j+=2){
                V panel=entrance+X*j*.814f+Z*.527f;
                Block(panel+Y*2.026f,1.594f,4.16f,.281f,0x743423,wood);
                for(int n=0;n<4;n++){
                    var p=panel+Y*(.579f+n*.953f)+Z*.148f;
                    Block(p,1.314f,.784f,.119f,0x542917,wood);
                    Block(p+Z*.076f,1.149f,.683f,.116f,0x873c1b,wood);
                    LotusWheel(p+Z*.159f,.291f,11,brass,gold);
                    for(int l=-1;l<=1;l+=2)Tube(p+X*.679f*l+Y*.458f,p+X*.679f*l+Y*.458f+Z*.135f,.083f,brass,gold,7,-1,true);
                }
                Block(panel-X*.749f*j+Y*2.117f+Z*.182f,.077f,4.182f,.091f,bronze,metalwork);
                Column(entrance+X*j*1.959f+Z*.679f,4.363f,.286f,buff);
                ShrineLamp(new V(1.814f*j,1.861f,12.576f),1.256f);
                Garland(new V(4.944f*j,6.205f,14.342f),new V(.052f*j,6.191f,14.342f),.699f);
                for(int i=0;i<4;i++){
                    float x=(5.393f+i*1.002f)*j;
                    Block(new V(x,.937f,14.884f),.834f,1.041f,.188f,honey);
                    LotusWheel(new V(x,.942f,14.997f),.383f,9,sand);
                }
                for(int i=0;i<5;i++){
                    V a=new V(j*(12.47f+i*3.754f),.032f,15.353f);
                    Pot(a,.492f,.764f,0xb95424,vessel);
                    for(int k=0;k<5;k++)Flowers(a+Y*.685f+Rad(k*1.257f)*.129f,.826f);
                }
            }
            Block(entrance+Y*4.256f+Z*.533f,4.659f,.39f,.743f,buff);
            LotusWheel(entrance+Y*4.256f+Z*.92f,.377f,12,brass,gold);
            for(int i=-3;i<=3;i++){
                if(i==0)continue;
                V p=new V(i*2.68f,5.956f,14.218f);
                for(int j=0;j<4;j++){
                    Tube(p-Y*.281f*j,p-Y*(.27f+.281f*j),.451f-j*.016f,j%2==0?0xaf3c1c:saffron,painted,12);
                }
            }
        }
        static void RockCourt(){
            Begin("BA Stone garden");
            for(int s=-1;s<=1;s+=2){
                V root=At(6.537f*s,s<0?15.396f:8.322f,-.785f);
                if(s<0){
                    Oval(root,2.429f,3.691f,1.293f,0xb58661,rock,22,16);
                    Oval(root+X*.357f+Z*1.184f,2.539f,2.259f,1.023f,0xa37857,rock,20,13);
                    for(int i=0;i<9;i++)Flowers(At(-3.706f,14.72f+i*.384f),R(.398f,.926f));
                }
                V p=new V(17.292f*s,courtY-.862f,76.261f);
                Oval(p,3.423f,4.271f,2.296f,0xb8916f,rock,21,13);
                Oval(p+X*2.752f*s-Z*.642f,2.337f,3.413f,1.738f,0xc09572,rock,18,12);
                Oval(p-X*2.698f*s-Z*.28f,2.518f,2.734f,2.281f,0x96765d,rock,20,13);
                for(int j=0;j<10;j++)Flowers(p+X*(j-5)*.646f-Z*2.517f+Y*.963f,1.008f);
                Banana(p+Y*1.003f-Z*2.341f+X*s*1.572f,3.249f);
            }
            Finish();
        }
        static void GateInterior(){
            Block(new V(0,1.113f,-7.926f),18.347f,.178f,11.604f,0xb68b5b,stoneTile);
            for(int j=-1;j<=1;j+=2){
                // A view through the upper portico into a sunlit walled courtyard.
                V tree=new V(4.984f*j,1.113f,-7.54f);
                Block(tree+Y*.244f,3.754f,.61f,3.674f,caramel,granite,.048f);
                Block(tree+Y*.579f,3.982f,.134f,3.921f,sand,granite,.041f);
                Palm(tree+Y*.519f,R(7.913f,10.414f),j>0?.161f:3.007f,true);
                Banana(tree+Y*.617f+X*1.311f*j,3.482f);
                for(int k=0;k<13;k++)Flowers(tree+Y*.63f+Rad(k*circle/13)*1.517f,.88f);
                Niche(new V(j*4.529f,1.118f,-15.712f),1.374f,true);
                ShrineLamp(new V(j*1.88f,1.211f,-3.366f),1.17f);
                Garland(new V(j*2.474f,4.026f,.286f),new V(j*.051f,4.095f,.28f),.656f);
                for(int k=0;k<4;k++)
                    Block(new V(j*6.022f,1.853f+.533f*k,-15.766f),10.523f,.177f,.224f,k%2==0?rust:saffron,painted);
                for(int k=0;k<3;k++){
                    V q=new V(j*(1.542f+2.873f*k),5.431f,-10.77f);
                    Kudu(q,.564f,buff,true);
                    Rooflet(q+Y*.447f-Z*1.44f,2.274f,1.596f,2.572f,true);
                }
                V a=new V(1.035f*j,3.244f,-15.449f);
                Block(a,2.001f,4.429f,.553f,0x275c52,wood);
                for(int i=0;i<4;i++){
                    V p=a+Y*(i-1.5f)+Z*.325f;
                    Block(p,1.698f,.838f,.129f,walnut,wood);
                    LotusWheel(p+Z*.075f,.369f,12,brass,gold);
                }
                Block(a+X*1.242f*j+Z*.223f,.389f,4.597f,.655f,rust,painted);
            }
            for(int i=-3;i<=3;i++){
                if(i==0)continue;
                Garland(new V(i*2.97f,5.334f,-11.602f),new V((i-(int)Sign(i))*2.97f+Sign(i)*.102f,5.332f,-11.602f),.559f);
            }
            Block(new V(0,6.015f,-15.014f),19.433f,.481f,5.37f,honey);
            Rooflet(new V(0,6.238f,-14.959f),5.013f,2.613f,3.469f,true);
        }
    }
}
