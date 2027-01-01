using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        const int cafeBlue=0x132442, cafeIron=0x112537, cafeGold=0xd67b33,
                  cafeBrass=0x86371e, cafeMilk=0xffedbc;

        // Each turned section meets the next at the same rim. Alternating warm
        // and cool bands read as painted edges even in the shadow of the awning.
        static void CafeBand(V p,float y,float r,float top,float end,int color,int tag,int n=10,bool cap=false){
            Tube(p+Y*y,p+Y*top,r,color,tag,n,end,cap);
        }
        static void CafeLine(V a,V b,float radius,int color,int tag){
            Tube(a,b,radius,color,tag,5);
        }

        // A continuous curved rod. Transporting the frame along the centre line
        // keeps the highlight unbroken around a full bend in the back.
        static void Bentwood(System.Func<float,V> curve,int count,float radius,int colour,V axis){
            V u=axis;
            V[] last=new V[8],ring=new V[8];
            for(int j=0;j<=count;j++){
                float t=j/(float)count;
                V c=curve(t),tangent=(curve(Min(1,t+.002f))-curve(Max(0,t-.002f))).normalized;
                V v=V.Cross(tangent,u).normalized;
                u=V.Cross(v,tangent).normalized;
                for(int k=0;k<8;k++)ring[k]=c+radius*(u*Cos(k*PI*.25f)+v*Sin(k*PI*.25f));
                for(int k=0;k<8;k++){
                    int next=(k+1)%8;
                    if(j==0)Face(c,ring[next],ring[k],0x512131,Ink);
                    else{
                        int paint=k==2?0x651f22:k==3?0x1e2130:k==6?0xf58a36:colour;
                        Quad(last[k],last[next],ring[next],ring[k],paint,k==3?Ink:Wood);
                    }
                    if(j==count)Face(c,ring[k],ring[next],colour,Wood);
                }
                var tmp=last;last=ring;ring=tmp;
            }
        }
        // Small horizontal streaks of dark paint follow the light on the apron.
        // Keep them separate from the foot pads and each other in depth.
        static void CafeShade(V p,V away,float size,bool underTable=false){
            V across=V.Cross(Y,away);
            void Mark(float along,float offset,float back,float length,float width,float lift,int c){
                V q=p+size*(away*along+across*offset)+Y*lift;
                V a=away*size*.77f,b=across*(width*size*.68f);
                V r=q-a*back,t=q+a*length;
                Quad(r-b*.32f,r+b*.48f,q+b*.81f,q-b,c,Ink,Y);
                Quad(q-b,q+b*.81f,t+b*.27f,t-b*.40f,c,Ink,Y);
            }
            if(underTable){
                Mark(.02f,0,.259f,.325f,.108f,.0021f,0xa24228);
                Mark(.085f,.092f,.202f,.242f,.052f,.0027f,0x882b22);
                Mark(.062f,-.068f,.21f,.19f,.076f,.0033f,0x652326);
                Mark(.095f,.015f,.235f,.24f,.065f,.0039f,0x482338);
            }else{
                Mark(.031f,0,.081f,.134f,.042f,.0045f,0x68262a);
                Mark(.009f,-.001f,.046f,.089f,.027f,.0051f,0x162335);
                Mark(.056f,.017f,.021f,.104f,.011f,.0057f,0x432539);
            }
        }
        static void CaneSeat(V p,V right,V facing,int colour){
            CafeBand(p,.407f,.198f,.424f,.211f,0x441d27,Ink,24,true);
            CafeBand(p,.424f,.211f,.455f,.21f,colour,Wood,24);
            CafeBand(p,.455f,.21f,.461f,.205f,0xc65626,Wood,24,true);
            CafeBand(p,.461f,.188f,.464f,.185f,0x502129,Ink,24,true);
            // Two directions of split cane on the circular seat.
            for(int k=-9;k<=9;k++){
                float f=k*.0189f,half=Sqrt(.179f*.179f-f*f);
                V x=right*half,z=facing*half;
                V center=p+Y*.465f+facing*f,cross=p+Y*.466f+right*f;
                V w=facing*.0087f,s=right*.0042f;
                Quad(center-x-w,center-x+w,center+x+w,center+x-w,k%2==0?0xd98034:0xbe5925,Wood,Y);
                Quad(cross-z-s,cross+z-s,cross+z+s,cross-z+s,k%3==0?0xeea341:0xdb8733,Wood,Y);
            }
        }
        static void Chair(V p,V facing,V away){
            V right=V.Cross(Y,facing);
            int chestnut=Shade(0xbf4522,.126f);
            // Round seat ring, four splayed legs, rear pair swept into a single hoop.
            CaneSeat(p,right,facing,chestnut);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                V Leg(float t){
                    float flare=(1-t)*(1-t);
                    return p+Y*(.014f+.427f*t)+right*i*(.128f+.037f*flare)+
                        facing*j*(.138f+.042f*flare+(j<0?.01f:0)*flare-.011f*Sin(t*PI));
                }
                V foot=Leg(0);
                Bentwood(Leg,6,.0168f,chestnut,right);
                CafeBand(foot,-.014f,.019f,.011f,.018f,0x3f1922,Ink,7,true);
                CafeShade(foot-Y*.014f,away,1);
            }
            Bentwood(t=>p+Y*.288f+Rad(t*circle)*.185f,24,.009f,0x8c321f,Y);
            // Raised bentwood bow with a smaller, inverted horseshoe inside it.
            V Bow(float t){
                float f=Min(t,1-t)*4;
                if(f<1){
                    float s=t<.5f?-1:1;
                    return p+right*s*(.128f+.067f*Sin(f*PI*.5f))+Y*(.439f+.308f*f)
                        -facing*(.138f+.053f*f);
                }
                float angle=(t-.25f)*PI*2;
                return p-right*(.195f*Cos(angle))+Y*(.747f+.164f*Sin(angle))
                    -facing*(.191f+.058f*Sin(angle));
            }
            Bentwood(Bow,32,.0204f,chestnut,facing);
            V Loop(float t){
                float a=PI*t;
                return p-right*(.195f*Cos(a))+Y*(.736f-.167f*Sin(a))
                    -facing*(.19f+.01f*Sin(a));
            }
            Bentwood(Loop,16,.0137f,0xa43722,facing);
        }

        static void CafeTable(V p,float angle,V away){
            CafeShade(p,away,1,true);
            // Curved tripod feet and scrolls beneath the marble.
            for(int i=0;i<3;i++){
                V u=Rad(angle+i*PI*2/3);
                V a=p+Y*.185f,b=p+u*.086f+Y*.094f,c=p+u*.216f+Y*.078f,e=p+u*.262f+Y*.029f;
                Tube(a,b,.032f,cafeIron,Metal,7,.024f);
                Tube(b,c,.025f,cafeIron,Metal,7,.018f);
                Tube(c,e,.018f,cafeIron,Metal,7,.028f);
                CafeBand(e,-.029f,.033f,0,.029f,cafeBlue,Metal,8,true);
                CafeShade(e-Y*.029f,away,1.15f);
                CafeLine(b+Y*.021f,c+Y*.017f,.007f,cafeBrass,Metal);
                Tube(p+Y*.546f,p+u*.082f+Y*.655f,.019f,cafeIron,Metal,6);
                Tube(p+u*.082f+Y*.655f,p+u*.211f+Y*.71f,.018f,cafeIron,Metal,6);
            }
            CafeBand(p,.066f,.035f,.112f,.063f,cafeBlue,Metal,10,true);
            CafeBand(p,.112f,.063f,.19f,.042f,cafeIron,Metal);
            CafeBand(p,.19f,.042f,.213f,.056f,cafeBrass,Metal);
            CafeBand(p,.213f,.056f,.247f,.027f,cafeBlue,Metal);
            CafeBand(p,.247f,.027f,.556f,.025f,cafeIron,Metal);
            CafeBand(p,.556f,.025f,.583f,.042f,cafeBrass,Metal);
            CafeBand(p,.583f,.042f,.636f,.038f,cafeBlue,Metal);
            CafeBand(p,.636f,.038f,.704f,.117f,cafeIron,Metal);
            CafeBand(p,.704f,.346f,.715f,.375f,cafeBlue,Ink,24,true);
            CafeBand(p,.715f,.375f,.738f,.376f,0x244743,Metal,24);
            CafeBand(p,.738f,.376f,.748f,.371f,0x72a692,Metal,24);
            V o=p+Y*.754f;
            for(int i=0;i<24;i++){
                V a=Rad(i*PI/12),b=Rad((i+1)*PI/12);
                int c=i<5?0xdce6bb:i<15?0x638e84:0x9fc094;
                Quad(o+b*.371f-Y*.006f,o+a*.371f-Y*.006f,o+a*.357f,o+b*.357f,c,Metal,Y);
                Quad(o+b*.357f,o+a*.357f,o+a*.349f,o+b*.349f,0x32546b,Ink,Y);
                Face(o,o+b*.349f,o+a*.349f,0xb1d4bd,Ceramic);
            }
        }

        // A coffee service in ivory earthenware with a cobalt saucer.
        static void CafeCup(V p,V outwards){
            CafeBand(p,0,.06f,.009f,.093f,cafeBlue,Ceramic,12);
            CafeBand(p,.009f,.093f,.017f,.094f,0x5f9da4,Ceramic,12,true);
            CafeBand(p,.017f,.034f,.042f,.046f,cafeMilk,Ceramic,12);
            CafeBand(p,.042f,.046f,.098f,.056f,0xffefc4,Ceramic,12);
            CafeBand(p,.098f,.056f,.104f,.056f,0x286690,Ceramic,12,true);
            CafeBand(p,.104f,.048f,.106f,.047f,0x522717,Ceramic,12,true);
            V Handle(float t)=>p+outwards*(.044f+.045f*Sin(t))+Y*(.065f+.026f*Cos(t));
            for(int j=0;j<7;j++)Tube(Handle(j*PI/7),Handle((j+1)*PI/7),.006f,cafeMilk,Ceramic,5);
        }
        static void CafeWine(V p){
            CafeBand(p,0,.042f,.006f,.04f,0x75c8cb,Ceramic,10,true);
            CafeBand(p,.006f,.009f,.075f,.006f,cafeMilk,Ceramic,6);
            CafeBand(p,.075f,.009f,.094f,.037f,0x267484,Ceramic,10);
            CafeBand(p,.094f,.037f,.12f,.043f,0x9b3039,Ceramic,10,true);
            CafeBand(p,.12f,.043f,.154f,.038f,0x71b4b2,Ceramic,10);
            CafeBand(p,.154f,.038f,.158f,.039f,cafeMilk,Ceramic,10);
            CafeLine(p+X*.042f+Y*.106f,p+X*.038f+Y*.154f,.004f,0xffefac,Ceramic);
        }
        static void CafeBottle(V p){
            CafeBand(p,0,.043f,.019f,.048f,cafeBlue,Ceramic,10,true);
            CafeBand(p,.019f,.048f,.064f,.048f,0x155745,Ceramic);
            CafeBand(p,.064f,.048f,.145f,.048f,0xe7bf59,Ceramic);
            CafeBand(p,.145f,.048f,.179f,.048f,0x155745,Ceramic);
            CafeBand(p,.179f,.048f,.225f,.017f,0x247058,Ceramic);
            CafeBand(p,.225f,.017f,.285f,.016f,0x0f5145,Ceramic,8);
            CafeBand(p,.285f,.02f,.3f,.02f,0x963931,Ceramic,8,true);
            CafeLine(p+X*.044f+Y*.186f,p+X*.017f+Y*.224f,.006f,0x72af8e,Ceramic);
        }
        // Chair offsets use polar degrees, distance in metres, and a small turn
        // relative to the tabletop. Offsets belong to this particular terrace.
        static void Bistro(V p,float angle,int service,params V[] seats){
            V away=(Z+X*(.21f*Sin(p.x))).normalized;
            CafeTable(p,angle*Deg2Rad,away);
            foreach(var s in seats){
                V direction=Rad(s.x*Deg2Rad);
                Chair(p+direction*s.y,-Rad((s.x+s.z)*Deg2Rad),away);
            }
            V t=p+Y*.754f;
            if(service==1)CafeCup(t-X*.141f,Z);
            if(service==2)Sunflowers(t,3,.589f,1.14f);
            if(service==3){
                CafeBottle(t-Z*.113f);
                CafeWine(t+X*.172f+Z*.089f);
            }
        }

        static void CafeLamp(V p,float height){
            V tip=p+Y*height,foot=tip-Y*.824f;
            HaloPoint(foot+Y*.265f,.91f);
            CafeBand(p,-.026f,.17f,.06f,.17f,cafeBlue,Metal,12,true);
            CafeBand(p,.06f,.17f,.103f,.124f,cafeIron,Metal,12);
            CafeBand(p,.103f,.124f,.143f,.128f,cafeBrass,Metal,12);
            CafeBand(p,.143f,.128f,.527f,.093f,cafeIron,Metal,12);
            CafeBand(p,.527f,.093f,.57f,.111f,cafeBlue,Ink,12);
            CafeBand(p,.57f,.111f,.625f,.071f,cafeIron,Metal,12);
            CafeBand(p,.625f,.071f,.649f,.074f,cafeBrass,Metal,12);
            Tube(p+Y*.649f,foot-Y*.19f,.074f,cafeIron,Metal,12,.046f);
            for(int i=0;i<8;i++){
                V n=Rad(i*PI*.25f);
                CafeLine(p+Y*.649f+n*.074f,foot-Y*.19f+n*.046f,.008f,i%3==0?0x477775:cafeBlue,Metal);
            }
            int neck=pts.Count;
            CafeBand(foot,-.19f,.046f,-.143f,.08f,cafeBlue,Metal);
            CafeBand(foot,-.143f,.08f,-.112f,.075f,cafeGold,Metal);
            CafeBand(foot,-.112f,.075f,-.059f,.059f,cafeIron,Metal);
            CafeBand(foot,-.059f,.059f,0,.153f,cafeBlue,Metal,6);
            CafeBand(foot,0,.153f,.046f,.161f,cafeBrass,Metal,6,true);
            for(int j=0;j<6;j++){
                V u=Rad(j*PI/3),v=Rad((j+1)*PI/3);
                V a=foot+Y*.046f+u*.156f,b=foot+Y*.046f+v*.156f;
                V c=foot+Y*.484f+v*.244f,d=foot+Y*.484f+u*.244f;
                Quad(a,d,c,b,j%2==0?0xffed91:0xffd661,Glow);
                Tube(a,d,.017f,cafeBlue,Metal,6,.02f);
                CafeLine(a+u*.016f,d+u*.019f,.004f,cafeGold,Metal);
            }
            CafeBand(foot,.484f,.268f,.511f,.269f,cafeBlue,Metal,6,true);
            CafeBand(foot,.511f,.269f,.536f,.281f,cafeBrass,Metal,6);
            CafeBand(foot,.536f,.281f,.665f,.101f,cafeIron,Metal,6);
            CafeBand(foot,.665f,.101f,.699f,.094f,cafeBlue,Metal,9);
            CafeBand(foot,.699f,.094f,.728f,.042f,cafeBrass,Metal,9);
            CafeBand(foot,.728f,.042f,.824f,.004f,cafeBlue,Metal,8,true);
            // Distance to the hinge. The cast-iron post stays fixed below it.
            for(int i=neck;i<pts.Count;i++)
                ids[i]=new Vector2(ids[i].x,Max(0,pts[i].y-foot.y+.19f));
        }
    }
}