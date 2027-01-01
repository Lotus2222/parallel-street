using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            static void KerbScatter(){
                Begin("Fort - gravel and swarf");
                // Small piles sit where blown sand catches against walls and steel
                // posts. Keep mechanical fragments in the workshops and at gates.
                void Foot(float x,float z,float width,float length,bool yard){
                    for(int i=0;i<49;i++){
                        float scale=R(.021f,.146f),u=R(-1,1),v=R(-1,1);
                        float w=scale*(1.28f-.68f*Abs(u*v));
                        V p=P(x+u*width,z+v*length,.009f);
                        float a=R(0,tau79);
                        V b=X*Cos(a)+D*Sin(a),c=X*Sin(a)-D*Cos(a);
                        int col=Pick(0x795737,0x9d7e58,0xb88956,0x644835,0xbd9663,0x80462e);
                        if(i%5==1&&yard){
                            PlainBox(p+N*w*.071f,b*w*.93f,c*w*.395f+N*w*.224f,N*.009f,i%2==0?rust:coal,tin);
                        }else{
                            V q=p+N*R(.13f,.628f)*w;
                            V p0=p+b*w+N*.007f;
                            for(int j=1;j<=5;j++){
                                float t=j*tau79/5;
                                V next=p+b*(w*Cos(t))+c*(w*.736f*Sin(t))+N*.007f;
                                Face(p0,next,q,col,cast);p0=next;
                            }
                        }
                    }
                    if(yard)for(int j=0;j<6;j++){
                        V a=P(x+R(-width,width),z+R(-length,length),.033f);
                        V b=a+X*R(-.136f,.117f)+D*R(-.172f,.174f);
                        Tube(a,b,.015f,iron,tin,7,-1,true);
                        Tube(a,a+(b-a).normalized*.024f,.031f,silver,steel,6,-1,true);
                    }
                }
                Foot(3.539f,-1.375f,.577f,1.018f,true);
                Foot(-3.566f,-1.329f,.783f,.969f,false);
                Foot(3.457f,1.244f,.316f,.711f,false);
                Foot(-3.286f,8.767f,.788f,.713f,true);
                Foot(3.557f,9.357f,.724f,1.372f,true);
                Foot(3.41f,13.331f,.843f,1.259f,true);
                Foot(3.671f,16.82f,.588f,1.195f,true);
                Foot(-3.145f,19.45f,.757f,1.687f,false);
                Foot(-3.389f,28.83f,.815f,1.176f,false);
                Foot(3.76f,23.959f,.982f,1.164f,false);
                Foot(-3.76f,33.128f,.983f,1.134f,false);
                Foot(3.916f,36.594f,.856f,2.367f,true);
                Foot(4.286f,45.522f,1.334f,1.524f,false);
                Foot(-4.386f,43.152f,.822f,1.683f,true);
                Finish();
                // Flanges and a coil of hose beside the compressor.
                Lot("Fort - old rims",1,15.88f,5.399f);
                for(int j=0;j<2;j++){
                    V p=new V(-2.159f,.228f+.134f*j,1.369f);
                    Tube(p,p+Y*.109f,.337f,iron,tin,18,-1,true);
                    Ring(p+Y*.108f,X*.34f,Z*.34f,.038f,j==1?rust:coal,tin,20);
                    for(int l=0;l<8;l++){
                        V q=p+Y*.12f+Rad(l*PI/4)*.25f;
                        Tube(q,q+Y*.021f,.044f,ink,tyre,7,-1,true);
                    }
                }
                V rack=new V(-3.197f,2.515f,.736f);
                Beam(rack-Z*.766f,rack+Z*.221f,.082f);
                for(int i=0;i<6;i++)Ring(rack-Y*(.553f+.013f*i)+Z*(i*.061f-.124f),X*.348f,Y*(.544f+.012f*i),.031f,i>2?soot:0x9f642d,tyre,18);
                Hose(rack+Z*.141f,rack+X*.722f+Z*.138f,rack-X*.383f-Y*1.386f+Z*.133f,rack+X*.178f-Y*1.736f+Z*.274f,.029f,ink);
                Finish();
            }
        }
    }
}
