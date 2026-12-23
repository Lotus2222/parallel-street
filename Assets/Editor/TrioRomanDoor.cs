using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void ArchFace(float x,float y,float z,float radius,int c,int k){
            V p=new V(x,y,z),last=p+V.right*radius;
            for(int i=1;i<=28;i++){
                float a=i*Mathf.PI/28;
                V v=p+radius*new V(Mathf.Cos(a),Mathf.Sin(a),0);
                Face(p,last,v,c,k);last=v;
            }
        }
        static void Archivolt(float x,float y,float z,float radius,float width,int c,float rise=1){
            V p=new V(x,y,z),last=p+V.right*radius;
            for(int j=1;j<=24;j++){
                float a=j*Mathf.PI/24;
                V end=p+radius*new V(Mathf.Cos(a),rise*Mathf.Sin(a),0);
                Span(last,end,width,width*1.38f,c,stone);last=end;
            }
        }
        static void Scroll(V p,float radius,int side,int c,int k=stone){
            V last=p+V.right*(side*radius);
            for(int j=1;j<=23;j++){
                float t=j/23f,angle=t*8.56f;
                V v=p+new V(side*Mathf.Cos(angle),Mathf.Sin(angle),0)*(radius*(1-.937f*t));
                Tube(last,v,radius*(.149f-.067f*t),c,k,7);last=v;
            }
        }
        static void Lantern(V p,int mirror){
            V tip=p+V.forward*.709f;
            B(p.x,p.y,p.z,.136f,.51f,.103f,wrought,rail);
            Tube(p,tip,.023f,wrought);
            Tube(p-V.up*.309f,tip-V.forward*.149f,.019f,wrought);
            Tube(tip,tip-V.up*.21f,.017f,wrought);
            V q=tip-V.up*.47f;
            Tube(q-V.up*.236f,q+V.up*.182f,.119f,0xffdd92,opalGlass,6,.185f,true);
            Tube(q+V.up*.184f,q+V.up*.32f,.244f,wrought,rail,6,.051f,true);
            for(int i=0;i<6;i++){
                V n=Polar(tau*i/6);
                Tube(q+n*.118f-V.up*.236f,q+n*.183f+V.up*.198f,.011f,wrought);
            }
            Tube(q-V.up*.352f,q-V.up*.219f,.03f,wrought,rail,6,.15f,true);
        }
        static void PalazzoDoor(int id,float f){
            int wood=id==1?0x663524:Pick(0x416054,0x693921,0x68382a);
            B(0,1.075f,f+.062f,2.06f,2.394f,.205f,shadow,oak);
            ArchFace(0,2.242f,f+.122f,.987f,0x263b39,pane);
            for(int j=0;j<=10;j++){
                float a=j*Mathf.PI/10;
                Tube(new V(0,2.24f,f+.163f),new V(.969f*Mathf.Cos(a),2.24f+.969f*Mathf.Sin(a),f+.163f),.019f,wrought);
            }
            Archivolt(0,2.239f,f+.237f,1.075f,.236f,pale);
            Archivolt(0,2.239f,f+.351f,1.231f,.063f,ivoryStone);
            B(0,3.302f,f+.399f,.316f,.431f,.265f,ivoryStone,stone);
            for(int s=-1;s<=1;s+=2){
                float x=s*.468f;
                B(x,1.101f,f+.188f,.918f,2.234f,.074f,wood,oak);
                for(int j=0;j<3;j++){
                    float y=.439f+j*.677f;
                    B(x,y,f+.244f,.723f,.569f,.067f,Tone(wood,1.36f),oak);
                    B(x,y,f+.277f,.654f,.49f,.041f,Tone(wood,.771f),oak);
                    B(x,y,f+.297f,.562f,.401f,.046f,wood,oak);
                }
                Pod(new V(s*.191f,1.15f,f+.371f),.058f,.059f,.071f,antique,brass,10);
                Loop(new V(s*.191f,1.086f,f+.423f),V.right*.073f,V.up*.085f,.012f,antique,14);
                B(1.081f*s,1.075f,f+.23f,.289f,2.37f,.32f,pale,stone);
                B(1.097f*s,2.211f,f+.248f,.455f,.163f,.417f,ivoryStone,stone);
                B(1.095f*s,.164f,f+.223f,.423f,.48f,.465f,sand,stone);
            }
            B(0,-.103f,f+.407f,2.761f,.342f,.954f,sand,stone);
            Lantern(new V(-1.497f,3.12f,f+.099f),1);
            if(id==1){
                var p=new V(1.57f,1.853f,f+.175f);
                Pod(p,.356f,.309f,.084f,pale,stone);
                Pod(p+V.forward*.048f,.319f,.269f,.065f,0x274d55,tiles);
                Number14(p.x,p.y,p.z+.129f,.28f,pale,stone);
            }
        }
        static void RomanWindow(float x,float y,float z,float w,float h,int motif,int shutters,bool close){
            int wood=Pick(0x593822,0x492a1e,0x63503a);
            Pane(x,y,z+.061f,w,h,2,close?3:2,wood,Pick(0x344041,0x4b5352,0x676457),pane,.047f);
            float top=y+h*.5f;
            for(int s=-1;s<=1;s+=2){
                B(x+s*(w*.5f+.096f),y,z+.117f,.142f,h+.23f,.212f,ivoryStone,stone);
                if(shutters!=0&&close){
                    float a=s*x*1.79f,twist=.082f+.29f*Mathf.Max(0,Mathf.Cos(a));
                    V side=new V(s*Mathf.Cos(twist),0,Mathf.Sin(twist));
                    V front=V.Cross(side,V.up)*s;
                    V p=new V(x+s*(w*.5f+.17f),y,z+.146f)+side*w*.213f;
                    Box(p,side*(w*.212f),V.up*h*.5f,front*.047f,shutters,oak);
                    for(int j=0;j<11;j++)Box(p+V.up*h*(j-5)*.079f+front*.059f,side*w*.174f,V.up*.029f,front*.027f,Tone(shutters,1.29f),oak);
                }
            }
            B(x,y-h*.5f-.077f,z+.145f,w+.547f,.149f,.43f,pale,stone);
            B(x,top+.083f,z+.088f,w+.411f,.198f,.263f,ivoryStone,stone);
            B(x,top+.208f,z+.156f,w+.625f,.099f,.382f,pale,stone);
            if(motif==1){
                Archivolt(x,top+.213f,z+.23f,w*.714f,.119f,pale,.374f);
                B(x,top+.389f,z+.197f,.203f,.299f,.221f,sand,stone);
            }else if(motif==2){
                for(int s=-1;s<=1;s+=2)Span(new V(x,top+.677f,z+.18f),new V(x+s*w*.768f,top+.234f,z+.18f),.116f,.349f,pale,stone);
            }
        }
    }
}
