using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class SteamTown
    {
        static void Mill(float x,float z,float top,float w,float depth,bool detail){
            float f=z-depth*.5f;
            int paint=Pick(0x814535,0x845035,0x67423b,0x563831,0x765949);
            B(x,(top-19)*.5f,z,w,top+19,depth,paint,detail?works:town);
            B(x,top,z,w+.459f,.508f,depth+.421f,0x514037,town);
            for(int s=-1;s<=1;s+=2){
                Box(new V(x,top+.737f,z+s*depth*.25f),V.right*w*.511f,V.up*.122f,new V(0,-1.11f,s*depth*.272f),0x34383e,town);
                Face(new V(x+s*w*.5f,top,z-depth*.5f),new V(x+s*w*.5f,top+1.948f,z),new V(x+s*w*.5f,top,z+depth*.5f),paint,town);
            }
            int count=Mathf.FloorToInt(w/2.83f);
            for(int i=0;i<count;i++){
                float u=x+w*((i+.5f)/count-.5f);
                if(detail)B(u-w*.45f/count,(top-12)*.5f,f-.151f,.336f,top+12,.492f,paint,works);
                for(float y=top-1.78f;y> -11;y-=3.436f){
                    bool light=R()<.245f;
                    B(u,y,f-.112f,1.443f,2.165f,.236f,light?Pick(0xf4b967,0xcc8740,0x996644):0x31333a,light?lit:town);
                    if(detail){
                        B(u,y,f-.267f,.081f,2.18f,.087f,soot,town);
                        B(u,y+.472f,f-.248f,1.539f,.088f,.14f,soot,town);
                        B(u,y-1.18f,f-.241f,1.752f,.131f,.34f,0x80634d,town);
                    }
                }
            }
            for(int j=0;j<2;j++)B(x+(j-.5f)*w*.751f,top+1.536f,z,1.407f,R(4.24f,6.31f),1.13f,paint,town);
        }
        static void Chimney(float x,float z,float top,float size){
            V p=new V(x,top,z);
            Tube(new V(x,-15,z),p,size*1.53f,0x83422c,works,18,size,true);
            for(int j=0;j<3;j++)Tube(p-V.up*(.562f+j*.696f),p-V.up*(.439f+j*.696f),size*1.123f,soot,town,18);
            if(size>.721f&&z<228){
                float r=size*1.535f;
                Loop(p-V.up*3.62f,V.right*r,V.forward*r,.109f,0x372f2c,18);
                Loop(p-V.up*2.72f,V.right*r,V.forward*r,.049f,0x2b2929,18);
                for(int l=0;l<9;l++){
                    V dir=new V(Mathf.Cos(.69813f*l),0,Mathf.Sin(.69813f*l));
                    Tube(p+dir*r-V.up*3.66f,p+dir*r-V.up*2.73f,.041f,soot,town,5);
                    Tube(p+dir*size-V.up*4.68f,p+dir*r-V.up*3.63f,.064f,soot,town,5);
                }
                for(int k=-1;k<=1;k+=2)
                    Edge(p+new V(.28f*k,0,-size*1.26f),p+new V(.28f*k,-8.19f,-size*1.39f),.081f,soot,town);
                for(int j=0;j<18;j++)B(x,top-.477f*j,z-size*(1.26f+.007f*j),.676f,.052f,.064f,soot,town);
            }
            Tube(p-V.up*.261f,p+V.up*.249f,size*1.21f,0x594036,town,18,-1,true);
        }
        static void Dome(float x,float z,float y,float r){
            V centre=new V(x,y,z);
            Tube(new V(x,-11,z),centre,r*.98f,0x85462b,works,32,-1,true);
            Tube(centre-V.up*.473f,centre,r*1.067f,stone,town,32,-1,true);
            V Point(int i,int j){
                float a=i*Mathf.PI/16,t=j*Mathf.PI/24;
                return centre+r*new V(Mathf.Cos(t)*Mathf.Cos(a),1.21f*Mathf.Sin(t),Mathf.Cos(t)*Mathf.Sin(a));
            }
            for(int i=0;i<32;i++){
                for(int j=0;j<11;j++){
                    V a=Point(i,j),b=Point(i,j+1),c=Point(i+1,j+1),d=Point(i+1,j);
                    Quad(a,b,c,d,0x477268,copper);
                    if(i%2==0)Edge(a,b,.126f,0x9c663d,brass);
                }
                if(i%2!=0)continue;
                V dir=(Point(i,0)-centre).normalized;
                Tube(centre+dir*r-V.up*4.62f,centre+dir*r-V.up*.52f,.263f,stone,town,9);
                V p=Point(i+1,0)-V.up*2.43f;
                Box(p,new V(-dir.z,0,dir.x)*.523f,V.up*1.48f,dir*.1f,i%3==0?glow:soot,i%3==0?lit:town);
            }
            V cap=centre+V.up*r*1.162f;
            Tube(cap,cap+V.up*2.314f,r*.213f,0xcc9156,lit,12,-1,true);
            Tube(cap+V.up*2.314f,cap+V.up*4.417f,r*.287f,verdigris,copper,12,.13f,true);
            Tube(cap+V.up*4.4f,cap+V.up*6.2f,.088f,gold,brass,8,.013f);
        }
        static void City(){
            Random.InitState(67019);
            Begin("CH mist district");
            B(0,-14,238,698,2,324,0x463f3c,town);
            for(int i=0;i<6;i++){
                float z=102+i*36.71f;
                for(float x=-z*1.17f;x<z*1.17f;){
                    float w=R(9.9f,23.17f);
                    float top=R(1.12f,8.633f)+i*2.466f+Mathf.Min(8,Mathf.Abs(x)*.064f);
                    if(Mathf.Abs(x)<19)top-=5;
                    Mill(x,z+R(-6,5),top,w,R(8.01f,17.197f),i==0);
                    if(R()<.398f)Chimney(x+w*.21f,z+6.71f,top+R(5.8f,21.3f),R(.504f,1.181f));
                    x+=w+R(.918f,3.516f);
                }
            }
            for(int s=-1;s<=1;s+=2)for(int j=0;j<6;j++)
                Mill(26.47f*s,-22+j*15.5f,R(5,11.28f),12.33f,13.265f,true);
            Finish(false);
            Begin("CH water tower");
            const float tx=-12.74f,tz=123.8f;
            B(tx,2.711f,tz,9.79f,30.89f,9.78f,red,works);
            for(int s=-1;s<=1;s+=2){
                B(tx+s*4.21f,5.72f,tz-4.309f,1.57f,29.21f,1.77f,old,works);
                B(tx+s*4.21f,20.57f,tz-4.309f,1.85f,.411f,2.12f,stone,town);
                Tube(new V(tx+s*4.21f,20.66f,tz-4.309f),new V(tx+s*4.21f,24.51f,tz-4.309f),1.09f,green,copper,6,.06f,true);
            }
            B(tx,13.73f,tz,10.343f,.601f,10.91f,stone,town);
            B(tx,19.64f,tz,10.314f,1.026f,10.43f,0x746344,town);
            B(tx,17.181f,tz,8.41f,5.69f,9.931f,0x765340,works);
            Dial(new V(tx,16.644f,tz-5.38f),2.783f,coal,true);
            for(int j=-1;j<=1;j++){
                B(tx+1.73f*j,8.112f,tz-5,.792f,8.913f,.22f,soot,town);
                B(tx+1.73f*j,10.788f,tz-5.17f,.574f,2.66f,.238f,glow,lit);
            }
            Tube(new V(tx,20.063f,tz),new V(tx,23.7f,tz),6.061f,verdigris,copper,8,2.27f,true);
            Tube(new V(tx,23.7f,tz),new V(tx,25.9f,tz),2.271f,0xefb469,lit,8,-1,true);
            Tube(new V(tx,25.9f,tz),new V(tx,30.65f,tz),2.782f,green,copper,8,.043f,true);
            Tube(new V(tx,30.41f,tz),new V(tx,32.343f,tz),.117f,gold,brass,8,.066f);
            Dome(-19.89f,88.96f,4.07f,7.38f);
            Dome(35.11f,108.75f,7.15f,5.438f);
            Mill(-34.77f,84.665f,2.63f,19.97f,16.384f,true);
            Mill(33.729f,83.12f,1.11f,19.958f,14.19f,true);
            Chimney(11.365f,112.87f,22.655f,1.243f);
            Chimney(15.892f,114.236f,18.468f,.928f);
            Chimney(-29.487f,116.95f,24.469f,1.245f);
            Chimney(53.556f,91.4f,19.512f,1.042f);
            Finish(false);
        }
        static void Zeppelin(){
            Begin("CH packet airship");
            // A tapered linen envelope, circumferential hoops and longitudinal tapes.
            V Hull(int i,int a,float scale=1){
                float t=i*Mathf.PI/24f;
                float at=-Mathf.Cos(t);
                float r=Mathf.Sin(t)*(1+.151f*at)*scale;
                return new V(13.418f*at,4.219f*r*Mathf.Cos(a*Mathf.PI/16),4.171f*r*Mathf.Sin(a*Mathf.PI/16));
            }
            for(int i=0;i<24;i++){
                for(int j=0;j<32;j++){
                    int col= i==6||i==19?0x853219:j%2==0?0xc99a51:0xb78c4b;
                    Quad(Hull(i,j),Hull(i+1,j),Hull(i+1,j+1),Hull(i,j+1),col,silk);
                    if(j%2==0)Edge(Hull(i,j,1.008f),Hull(i+1,j,1.008f),.074f,0x412a14,silk);
                    if(i%3==0||i==23||i==7||i==19)Edge(Hull(i,j,1.009f),Hull(i,j+1,1.009f),.131f,0x412b1a,silk);
                }
            }
            for(int i=0;i<4;i++){
                V d=i==0?V.up:i==1?V.down:i==2?V.forward:V.back;
                V a=V.left*12.89f,b=V.left*13.772f+d*4.311f,c=V.left*11.262f+d*4.267f,e=V.left*6.321f+d*.918f;
                Quad(a,b,c,e,0xa34828,silk);
                Edge(a,b,.087f,soot,town);Edge(b,c,.087f,soot,town);Edge(c,e,.087f,soot,town);
                Edge(b,e,.067f,gold,town);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=-3;j<=3;j++){
                    V p=new V(1.71f*j,-4.884f,s*.835f);
                    Edge(p,new V(2.716f*j,-2.015f,s*2.321f),.099f,soot,silk);
                    B(p.x,-5.469f,p.z,1.157f,.72f,.117f,glow,lit);
                }
            }
            B(0,-5.514f,0,12.227f,1.53f,1.603f,0x362017,silk);
            B(0,-4.756f,0,12.47f,.271f,2.024f,old,brass);
            B(.97f,-6.375f,0,5.74f,.671f,1.27f,0x4d3423,town);
            Tube(new V(-6,-5.52f,0),new V(-7.34f,-5.52f,0),.362f,old,brass,12,.144f,true);
            drive.airship=group;Finish(false);
            Begin("CH airscrew",-7.29f,-5.52f,0);
            for(int j=0;j<4;j++){
                float a=j*Mathf.PI/2;
                V d=new V(0,Mathf.Sin(a),Mathf.Cos(a));
                Edge(V.zero,d*1.398f,.165f,old,wood);
            }
            drive.propeller=group;group.SetParent(drive.airship,true);
            Finish(false);
        }
        static void Steam(){
            Material previous=mat;
            mat=Surface("Vapour");
            Begin("CH cloudlets");group.gameObject.layer=29;
            void Jet(float x,float y,float z,float size,float rise,float period,int n,int tint,byte density){
                for(int i=0;i<n;i++){
                    int start=pts.Count;
                    var col=ColorFor(tint);col.a=density;
                    for(int j=0;j<4;j++){
                        pts.Add(new V(x,y,z));normals.Add(new V(size,rise,period));
                        ids.Add(new Vector2(j,(i+.11f)/n));paint.Add(col);
                    }
                    Tri(start,start+1,start+2);Tri(start,start+2,start+3);
                }
            }
            Jet(-29.487f,24.469f,116.95f,8.514f,15.8f,18.3f,16,0x554c48,103);
            Jet(11.365f,22.655f,112.87f,7.214f,14.981f,13.652f,18,0x5a514b,105);
            Jet(15.892f,18.468f,114.236f,5f,12.41f,16,13,0x888482,89);
            Jet(53.556f,19.512f,91.4f,6.91f,11,12.52f,16,0x78614a,99);
            Jet(-6.9f,-7.971f,75.8f,2.663f,8.13f,7.841f,16,0xe8d8bf,82);
            Jet(17.44f,2.306f,74.15f,3.73f,7.81f,5.346f,18,0xf4e2c3,117);
            Jet(-7.348f,-7.652f,57.76f,1.783f,4.76f,5.207f,14,0x9a958e,65);
            Jet(3.136f,G(23.941f)+2.844f,23.941f,1.209f,3.36f,3.427f,17,0xfce5cd,104);
            Jet(-2.922f,G(11.81f)+1.324f,11.81f,.837f,2.14f,3.23f,13,0xe6d4c4,88);
            Jet(2.386f,G(32)+.035f,32,.98f,2.683f,4.834f,15,0xeacda9,72);
            Jet(-2.315f,G(4.95f)+.02f,4.95f,.487f,1.097f,2.857f,12,0xf4cb94,56);
            Finish(false);
            var mesh=group.GetComponent<MeshFilter>().sharedMesh;
            mesh.bounds=new Bounds(new V(5,17,67),new V(202,112,172));
            UnityEditor.EditorUtility.SetDirty(mesh);mat=previous;
        }
    }
}
