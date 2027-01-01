using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Matera
    {
        // Local to a frontage, +z points into the alley. These all share its mesh.
        static V CraftRad(float t)=>new V(Cos(t),0,Sin(t));
        static V CraftArc(float t)=>new V(Cos(t),Sin(t),0);
        static void CraftBlock(V p,float w,float h,float d,int c,int k=Limestone){
            RoundBox(p,V.right*(w*.5f),V.up*(h*.5f),V.forward*(d*.5f),
                Min(.013f,Min(w,Min(h,d))*.24f),c,k);
        }

        // The panels share a mitred profile. The outer bevel beds in the leaf,
        // with a narrow highlight on the bead and a dark return to the field.
        static void PanelBead(V p,float w,float h,int tint){
            V Corner(int i,float inset,float z){
                float u=w*.5f-inset,v=h*.5f-inset;
                return p+new V((i+1)%4<2?-u:u,i%4<2?-v:v,z);
            }
            void Band(float a,float za,float b,float zb,float shade){
                for(int i=0;i<4;i++)
                    Quad(Corner(i,a,za),Corner(i+1,a,za),Corner(i+1,b,zb),Corner(i,b,zb),Tone(tint,shade),Timber);
            }
            Band(.017f,.138f,.024f,.158f,.75f);
            Band(.024f,.158f,.031f,.158f,1.48f);
            Band(.031f,.158f,.052f,.142f,1.16f);
        }
        static void Knocker(V p,bool detailed){
            // An unbroken elliptical sweep, including the join at the hinge.
            int turns=detailed?32:18,sides=detailed?10:6,start=pts.Count;
            for(int i=0;i<turns;i++){
                float t=i*2*PI/turns;
                V centre=p+new V(.061f*Cos(t),.076f*Sin(t),0);
                V radial=new V(.076f*Cos(t),.061f*Sin(t),0).normalized;
                for(int j=0;j<sides;j++){
                    float a=j*2*PI/sides;
                    V n=radial*Cos(a)+Z*Sin(a);
                    Pt(centre+n*.013f,n,Tone(0xb38949,.93f+.13f*Sin(a)),Gold);
                }
            }
            for(int i=0;i<turns;i++){
                int a=start+i*sides,b=start+((i+1)%turns)*sides;
                for(int j=0;j<sides;j++){
                    int k=(j+1)%sides;
                    Joint(a+j,b+j,b+k,a+k);
                }
            }
        }
        static void DoorDetail(V p,float w,float h,int tint,bool special){
            const int bronze=0x92633b,brass=0xd8a669;
            for(int s=-1;s<=1;s+=2){
                V leaf=p+X*(s*w*.25f);
                PanelBead(leaf+Y*(h*.247f),w*.5f-.24f,h*.26f,tint);
                PanelBead(leaf+Y*(h*.69f),w*.5f-.24f,h*.41f,tint);

                // Pivot and cup connect each loose brass ring to its backplate.
                V ring=p+new V(s*.131f,1.036f,.191f);
                Knocker(ring+Z*.026f-Y*.046f,special);
                Tube(ring-Z*.07f,ring-Z*.008f,.072f,bronze,Gold,14,.069f);
                Tube(ring+Y*.029f-Z*.006f,ring+Y*.029f+Z*.048f,.021f,brass,Gold,10,.016f,true);
                Tube(ring-Y*.118f-Z*.061f,ring-Y*.118f+Z*.012f,.029f,bronze,Gold,10,.017f,true);

                V foot=p+X*s*(w*.5f+.09f)+Y*.153f;
                CraftBlock(foot,.212f,.219f,.328f,0xcbb491);
                CraftBlock(foot+Y*.118f,.226f,.036f,.356f,0xe2caa5);
                for(int i=0;i<2;i++){
                    V hinge=p+new V(s*(w*.5f-.006f),h*(i==0?.206f:.798f),.159f);
                    Tube(hinge-Y*.068f,hinge+Y*.068f,.019f,wrought,Iron,8,-1,true);
                    V strap=hinge-X*(s*.046f);
                    CraftBlock(strap,.075f,.063f,.014f,0x544437,Iron);
                    Tube(strap+Z*.004f,strap+Z*.015f,.011f,bronze,Gold,6,.008f,true);
                }
                if(!special)continue;
                V shoe=leaf+Y*(h*.062f)+Z*.164f;
                CraftBlock(shoe,w*.5f-.083f,.068f,.011f,0x69523b,Iron);
                for(int j=-2;j<=2;j++){
                    V nail=shoe+X*(j*w*.096f);
                    Tube(nail,nail+Z*.012f,.009f,brass,Gold,6,.006f,true);
                }
            }
            if(!special)return;
            V centre=p+Y*h+Z*.094f;
            // Follow the spokes around the glowing fanlight.
            for(int i=0;i<24;i++){
                V a=CraftArc(PI*i/24),b=CraftArc(PI*(i+1)/24);
                Tube(centre+a*(w*.196f),centre+b*(w*.196f),.013f,0x775137,Iron,6);
            }
            V boss=centre+Y*.087f;
            Tube(boss-Z*.032f,boss+Z*.014f,.074f,wrought,Iron,16,.061f,true);
            Tube(boss+Z*.012f,boss+Z*.037f,.047f,bronze,Gold,12,.022f,true);
        }

        static void WindowDetail(V p,float w,float h,bool shutters,int shutter){
            // Keep the continuous observer pane. Only the missing wood returns
            // at the top and bottom and the shutter hardware project forward.
            for(int s=-1;s<=1;s+=2){
                V frame=p+Y*(s*(h*.5f-.012f))+Z*.131f;
                CraftBlock(frame,w-.123f,.075f,.082f,wrought,Timber);
                if(!shutters)continue;
                V leaf=p+X*s*(w*.729f+.14f)+Z*.15f;
                for(int dir=-1;dir<=1;dir+=2){
                    CraftBlock(leaf+X*dir*(w*.204f)+Z*.042f,w*.047f,h*.845f,.032f,Tone(shutter,1.17f),Timber);
                    V pin=leaf-X*s*(w*.224f)+Y*dir*(h*.448f)+Z*.045f;
                    Tube(pin-Y*.051f,pin+Y*.051f,.017f,0x544733,Iron,7,-1,true);
                    V rivet=pin+X*s*(w*.408f);
                    Tube(rivet+Z*.007f,rivet+Z*.022f,.013f,0xac8351,Gold,6,.008f,true);
                }
            }
        }

        // x, y, z form a right-handed frame of semi-axes. A single vertex per pole.
        static void CraftOval(V p,V x,V y,V z,int color,int kind,int sides=8,int rows=4){
            V nx=x/x.sqrMagnitude,ny=y/y.sqrMagnitude,nz=z/z.sqrMagnitude;
            int bottom=pts.Count;
            Pt(p-y,-y.normalized,color,kind);
            for(int j=1;j<rows;j++){
                float a=PI*(j/(float)rows-.5f);
                int start=pts.Count;
                for(int i=0;i<sides;i++){
                    V u=CraftRad(2*PI*i/sides)*Cos(a)+V.up*Sin(a);
                    Pt(p+x*u.x+y*u.y+z*u.z,(nx*u.x+ny*u.y+nz*u.z).normalized,color,kind);
                }
                for(int i=0;i<sides;i++){
                    int m=start+i,n=start+(i+1)%sides;
                    if(j==1)Tri(bottom,m,n);
                    else{Tri(m-sides,m,n);Tri(m-sides,n,n-sides);}
                }
            }
            int top=pts.Count;
            Pt(p+y,y.normalized,color,kind);
            for(int i=0;i<sides;i++)Tri(top-sides+i,top,top-sides+(i+1)%sides);
        }

        // A scrolled wrought-iron arm carries a tapered six-pane street lamp.
        static void Lantern(V p){
            const int black=0x332f32,bronze=0x715744;
            V y=V.up,z=V.forward,bulb=p+z*.58f;
            // The wall face sits behind the projecting cornice. Sink the mounting
            // block into it, so the bracket stays grounded even in side views.
            CraftBlock(p+new V(0,.156f,-.106f),.092f,.538f,.234f,black,Iron);
            CraftBlock(p+new V(0,.156f,.018f),.123f,.582f,.056f,black,Iron);
            for(int s=-1;s<=1;s+=2){
                V pin=p+new V(0,.156f+.225f*s,.044f);
                Tube(pin,pin+z*.022f,.024f,bronze,Iron,6,.019f,true);
            }
            Edge(p+new V(0,.399f,.02f),bulb+y*.399f,.036f,black,Iron);
            V last=p+new V(0,-.037f,.039f);
            for(int i=1;i<=9;i++){
                float f=i/9f;
                V q=p+new V(0,-.037f+.436f*Sin(f*PI*.5f),.039f+.493f*(1-Cos(f*PI*.5f)));
                Tube(last,q,.014f,black,Iron,5);last=q;
            }
            V curl=p+new V(0,.304f,.152f);
            last=curl+y*.096f;
            for(int i=1;i<=12;i++){
                float a=i*PI*.146f;
                V q=curl+(y*Cos(a)-z*Sin(a))*(.096f-.0045f*i);
                Tube(last,q,.010f,black,Iron,4);last=q;
            }
            for(int i=0;i<6;i++){
                V a=CraftRad(i*PI/3),b=CraftRad((i+1)*PI/3);
                V lo=bulb-y*.179f,hi=bulb+y*.174f;
                V u=lo+a*.112f,v=lo+b*.112f,w=hi+b*.168f,t=hi+a*.168f;
                int n=pts.Count;
                V normal=V.Cross(t-u,v-u).normalized;
                Pt(u,normal,0xffad54,LampGlass);Pt(t,normal,0xffeeb1,LampGlass);
                Pt(w,normal,0xffeeb1,LampGlass);Pt(v,normal,0xffad54,LampGlass);
                Tri(n,n+1,n+2);Tri(n,n+2,n+3);
                Tube(u,t,.011f,black,Iron,5);
                Edge(u,v,.024f,bronze,Iron);Edge(t,w,.025f,black,Iron);
                Face(lo+a*.127f,lo+b*.127f,bulb-y*.245f,black,Iron);
                V lip=hi+y*.017f;
                // Close the underside of the eave around the six panes.
                Quad(t,w,hi+b*.204f,hi+a*.204f,bronze,Iron);
                Quad(hi+a*.204f,lip+a*.204f,lip+b*.204f,hi+b*.204f,black,Iron);
                Quad(lip+a*.204f,bulb+y*.305f+a*.057f,bulb+y*.305f+b*.057f,lip+b*.204f,
                    i%2==0?0x574941:0x453c37,Iron);
                Tube(lip+a*.204f,bulb+y*.305f+a*.057f,.005f,bronze,Iron,5);
            }
            Tube(bulb+y*.302f,bulb+y*.341f,.064f,black,Iron,12,.074f,true);
            Tube(bulb+y*.339f,bulb+y*.429f,.034f,bronze,Iron,8,.022f,true);
            Tube(bulb-y*.235f,bulb-y*.322f,.037f,bronze,Iron,8,.008f,true);
            Glow(bulb,1.2f,0xffab4c);
        }

        // Rolled rim, hollow lip and recessed soil. The returned point is the root.
        static V CraftPot(V p,float r,float h){
            int c=Pick(0xc36645,0xbb5c3c,0xd57c53,0xaa543c);
            V H(float f)=>p+V.up*(h*f);
            const int m=14;
            Tube(H(-.026f),H(.08f),r*.61f,Tone(c,.74f),Clay,m,r*.623f,true);
            Tube(H(.08f),H(.79f),r*.623f,c,Clay,m,r*.943f);
            Tube(H(.79f),H(.82f),r*.943f,Tone(c,.67f),Clay,m,r);
            Tube(H(.82f),H(.976f),r,c,Clay,m);
            Tube(H(.976f),H(1),r,Tone(c,1.23f),Clay,m,r*.854f);
            Tube(H(1),H(.88f),r*.854f,Tone(c,.68f),Clay,m,r*.824f);
            Tube(H(.86f),H(.885f),r*.83f,0x52392d,Tufa,m,-1,true);
            return H(.88f);
        }

        static V CraftBend(V a,V b,V c,float t)=>V.Lerp(V.Lerp(a,b,t),V.Lerp(b,c,t),t);

        // Sweep a subtly fluted section around the bend. The dark furrows twist
        // along the branch, and continue down to the flared foot of the trunk.
        static void CraftLimb(V a,V b,V c,float r,float tip,float twist,int count,int sides){
            V forward=V.Cross(c-a,V.right).normalized;
            for(int j=0;j<=count;j++){
                float t=(float)j/count;
                V centre=CraftBend(a,b,c,t);
                V axis=V.Lerp(b-a,c-b,t).normalized;
                V u=V.Cross(axis,forward).normalized;
                forward=V.Cross(u,axis);
                float radius=Lerp(r,tip,t)+r*.23f*Exp(-t*12);
                int start=pts.Count;
                for(int m=0;m<sides;m++){
                    float theta=m*2*PI/sides;
                    float ang=theta+.724f*t;
                    float ridge=Sin(theta*3+twist+t*1.62f)+.47f*Sin(theta*5+twist);
                    V n=u*Cos(ang)+forward*Sin(ang);
                    V vertex=centre+n*(radius*(1+.137f*ridge));
                    Pt(vertex,(n+axis*.061f).normalized,Tone(0x74614e,.91f+.19f*ridge+.07f*Sin(4*ang)),Timber);
                }
                if(j==0)continue;
                for(int m=0;m<sides;m++){
                    int l=start+m,h=start+(m+1)%sides;
                    Tri(l-sides,l,h);Tri(l-sides,h,h-sides);
                }
            }
        }

        static void CraftBlade(V a,V d,V side,int col){
            V n=V.Cross(d,side).normalized,u=side.normalized;
            float w=side.magnitude;
            V m=a+d*.32f+n*(.25f*w),p=a+d*.688f+n*(.158f*w);
            V lo=(n-.36f*u).normalized,hi=(n+.36f*u).normalized;
            int k=pts.Count;
            Pt(a,n,Tone(col,.67f),Greenery);
            Pt(m-side,lo,col,Greenery);
            Pt(p-side*.83f,lo,Tone(col,1.08f),Greenery);
            Pt(a+d-n*(.35f*w),n,Tone(col,1.19f),Greenery);
            Pt(p+side*.83f,hi,Tone(col,.95f),Greenery);
            Pt(m+side,hi,Tone(col,.86f),Greenery);
            Pt(a+d*.481f+n*(.524f*w),n,Tone(col,1.11f),Greenery);
            for(int i=0;i<6;i++)Tri(k+i,k+(i+1)%6,k+6);
        }

        static void Olive(V p,float scale){
            V root=CraftPot(p,.29f*scale,.467f*scale);
            V y=V.up*scale,lean=CraftRad(R(0,2*PI))*scale;
            V bend=root+y*.312f+lean*.124f,fork=root+y*.678f-lean*.047f;
            CraftLimb(root-y*.024f,bend,fork,.051f*scale,.024f*scale,1,9,13);
            float phase=R(0,2*PI);
            for(int i=0;i<6;i++){
                V outwards=CraftRad(phase+2.4f*i)*scale;
                V start=CraftBend(root-y*.024f,bend,fork,.565f+i*.087f);
                V elbow=start+outwards*R(.135f,.29f)+y*R(.104f,.245f);
                V crown=elbow+outwards*(.263f-.037f*i)+y*(.289f+.047f*i);
                elbow+=CraftRad(phase+2.4f*i+PI*.5f)*(.092f*scale*Sin(i*4.4f));
                CraftLimb(start,elbow,crown,.021f*scale,.004f*scale,i,6,7);
                for(int j=0;j<6;j++){
                    V branch=CraftBend(start,elbow,crown,.39f+j*.122f);
                    float angle=j*2.4f+i+phase;
                    V tip=branch+CraftRad(angle)*R(.163f,.297f)*scale+y*R(.012f,.23f);
                    float tilt=Pick(-1,0,1)*.358f;
                    V joint=(branch+tip)*.5f+y*(.036f+.022f*Cos((angle+tilt)*2));
                    // One terminal shoot and two side shoots. Each node carries
                    // a pair of opposite leaves, turned relative to its neighbours.
                    for(int s=0;s<3;s++){
                        float a=angle+(s==0?0:s==1?1.116f:-1.264f)+tilt;
                        V baseTwig=s==0?branch:s==1?V.Lerp(branch,joint,.63f):joint;
                        V end=s==0?tip:baseTwig+CraftRad(a)*(.176f*scale)+y*(.051f+.094f*Sin(a+i));
                        V mid=(baseTwig+end)*.5f+y*(.036f+.022f*Cos(a*2));
                        Tube(baseTwig,mid,(s==0?.006f:.0037f)*scale,0x726349,Timber,4,.0028f*scale);
                        Tube(mid,end,.0028f*scale,0x7c7850,Timber,3,.00076f*scale);
                        V right=CraftRad(a+PI*.5f);
                        for(int l=0;l<5;l++){
                            float f=.183f*l+R(.098f,.226f);
                            float twist=a+1.48f*l+R(-.32f,.32f);
                            float length=R(.079f,.147f)*scale;
                            float width=R(.011f,.019f)*scale;
                            int c=Pick(0x6c814f,0x8c995f,0x617841,0xabb487,0x495d38);
                            V origin=f<.5f?V.Lerp(baseTwig,mid,2*f):V.Lerp(mid,end,2*f-1);
                            V axis=(f<.5f?mid-baseTwig:end-mid).normalized;
                            V across=V.Cross(axis,right).normalized;
                            V spread=right*Cos(twist)+across*Sin(twist);
                            for(int sign=-1;sign<=1;sign+=2){
                                V d=(axis*(.71f+f*.47f)+spread*sign+V.up*(.155f+.24f*Sin(twist))).normalized;
                                V side=V.Cross(d,across+right*.62f).normalized;
                                CraftBlade(origin,d*length,side*width,Tone(c,sign<0?.82f:1.025f));
                            }
                            if(l==4)CraftBlade(end,axis*length*.76f,right*width*.79f,0x9eaa73);
                        }
                    }
                }
            }
        }

        static void Geranium(V p,float scale){
            V root=CraftPot(p,.17f*scale,.214f*scale),y=V.up*scale;
            float phase=R(0,2*PI);
            for(int i=0;i<24;i++){
                float a=phase+i*2.4f;
                V outward=CraftRad(a),side=CraftRad(a+PI*.5f);
                float extent=R(.068f,.201f),lift=R(.041f,.192f);
                V stalk=root+outward*(extent*scale)+y*lift;
                V knee=root+outward*(extent*.47f*scale)+y*(lift*.62f+.052f);
                Tube(root,knee,.0044f*scale,0x475b29,Greenery,4,.0036f*scale);
                Tube(knee,stalk,.0036f*scale,0x648445,Greenery,4,.002f*scale);
                int c=Pick(0x5f813b,0x789647,0x528644,0x405e2b);
                // Scalloped pelargonium blades with a darker horseshoe marking.
                float r=(.061f+.013f*Sin(a*3))*scale;
                V Point(int j,float f){
                    float t=Lerp(-2.537f,2.537f,j/21f);
                    float lobe=j%3==0?.815f:1;
                    float z=Cos(t)*lobe+.28f;
                    float sag=(.44f+.432f*Sin(a))*z+.279f*f-.187f*lobe;
                    return stalk+(outward*z+side*Sin(t)*lobe-V.up*sag)*(r*f);
                }
                for(int j=0;j<21;j++){
                    V m=Point(j,.62f),n=Point(j+1,.62f);
                    Face(stalk,n,m,Tone(c,j%3==1?1.11f:.962f),Greenery);
                    V l=Point(j,.754f),u=Point(j+1,.754f);
                    Quad(m,n,u,l,Tone(c,.74f),Greenery);
                    Quad(l,u,Point(j+1,1),Point(j,1),Tone(c,1.05f),Greenery);
                }
            }
            for(int i=0;i<7;i++){
                float a=phase+2.4f*i;
                V head=root+CraftRad(a)*(scale*.062f*Sqrt(i))+y*R(.177f,.294f);
                V bend=(root+head)*.5f+CraftRad(a+.42f)*(.037f*scale);
                Tube(root,bend,.005f*scale,0x607641,Greenery,5,.004f*scale);
                Tube(bend,head,.004f*scale,0x75874b,Greenery,5,.003f*scale);
                for(int k=0;k<9;k++){
                    V outwards=CraftRad(a+k*2.4f),side=V.Cross(V.up,outwards);
                    V normal=(outwards*(1-k*.102f)+V.up*(.116f+k*.133f)).normalized;
                    V q=head+normal*(.052f*scale)+y*.009f;
                    Tube(head,q,.00193f*scale,0x8c6235,Greenery,3,.0036f*scale);
                    V up=V.Cross(normal,side);
                    int c=Pick(0xe52d3c,0xff5946,0xfe3128,0xd81f3b);
                    for(int j=0;j<5;j++){
                        float t=a+k*1.65f+j*2*PI/5;
                        float size=(.027f+.004f*Sin(t*2))*scale;
                        V length=(side*Cos(t)+up*Sin(t))*size;
                        V w=V.Cross(normal,length)*.448f;
                        V tip=q+length+normal*(.319f*size);
                        V middle=q+length*.63f+normal*(.196f*size);
                        V ridge=middle-normal*(.151f*size);
                        Face(q,middle-w,ridge,Tone(c,.828f),Greenery);
                        Face(q,ridge,middle+w,c,Greenery);
                        Face(ridge,middle-w,tip-w*.57f,c,Greenery);
                        Face(ridge,tip-w*.57f,tip+w*.57f,Tone(c,1.18f),Greenery);
                        Face(ridge,tip+w*.57f,middle+w,Tone(c,1.054f),Greenery);
                    }
                    V centre=q+normal*.004f*scale;
                    V u=side*.0035f*scale,v=up*.0035f*scale;
                    Quad(centre-u-v,centre+u-v,centre+u+v,centre-u+v,0xffcb7b,Greenery,normal);
                }
            }
        }

        static void Cactus(V p,float scale){
            V root=CraftPot(p,.235f*scale,.323f*scale);
            // Flattened, branching prickly pear pads. The tip is the next joint.
            V Pad(V foot,V reach,float twist,bool fruit){
                V longAxis=reach*(scale*.52f),n=CraftRad(twist);
                V wide=V.Cross(longAxis,n).normalized*(.54f*longAxis.magnitude);
                V front=V.Cross(wide,longAxis).normalized;
                V q=foot+longAxis*.89f;
                CraftOval(q,wide,longAxis,front*.035f*scale,Pick(0x588055,0x759454,0x537959,0x638651),Greenery,9,5);
                for(int j=0;j<14;j++){
                    float u=Sin(j*2.4f)*Sqrt(j*.055f),v=Cos(j*2.4f)*Sqrt(j*.055f);
                    V spot=q+wide*u+longAxis*v+front*(.0355f*scale*Sqrt(1-u*u-v*v));
                    V dy=longAxis*.043f,dx=wide*.054f;
                    Face(spot-dx,spot+dx,spot+dy,0xc0bd70,Greenery);
                }
                if(fruit)for(int i=-1;i<=1;i++){
                    V berry=q+longAxis*(1.09f-.13f*Abs(i))+wide*.52f*i;
                    CraftOval(berry,V.right*.024f*scale,V.up*.038f*scale,V.forward*.024f*scale,
                        Pick(0xe57135,0xd6403a,0xbe343e),Greenery,6,3);
                }
                return q+longAxis*.88f;
            }
            float angle=R(1.02f,1.96f);
            V a=Pad(root,new V(.016f,.409f,0),angle,false);
            V b=Pad(a,new V(.094f,.356f,-.045f),angle+.42f,false);
            Pad(b,new V(-.024f,.304f,.041f),angle-.18f,true);
            V c=Pad(a-new V(.068f,.045f,0)*scale,new V(-.238f,.243f,.069f),angle-.84f,false);
            Pad(c,new V(-.071f,.28f,.009f),angle,true);
            Pad(b-new V(-.066f,.055f,0)*scale,new V(.218f,.198f,.08f),angle+.26f,true);
            Pad(root+new V(.076f,.027f,.037f)*scale,new V(.185f,.27f,.091f),angle-.85f,false);
        }

        // Recessed arched panel, projecting keystone and individual wedge joints.
        static void CraftNiche(V p,float radius,float band,float depth,float rise,int stone,int back,int k){
            V y=V.up,x=V.right,z=V.forward;
            // Continue the side cheeks and vaulted surround back into the wall.
            // The flat backing and fan meet exactly along the spring line.
            V inset=z*.116f,basePoint=p+z*.0345f;
            Quad(basePoint-x*radius-y*rise,basePoint+x*radius-y*rise,
                basePoint+x*radius,basePoint-x*radius,back,k);
            for(int s=-1;s<=1;s+=2){
                V q=p+x*((radius+.5f*band)*s)+z*(depth*.45f);
                CraftBlock(q-y*(rise*.5f)-inset*.5f,band,rise,depth*1.1f+.116f,stone);
                CraftBlock(q-y*.034f,band*1.39f,.066f,depth*1.33f,0xe9d4af);
                CraftBlock(q-y*(rise-.059f),band*1.33f,.12f,depth*1.26f,stone);
            }
            for(int i=0;i<13;i++){
                V a=CraftArc(PI*i/13),b=CraftArc(PI*(i+1)/13);
                Face(p+z*.0345f,p+a*radius+z*.0345f,p+b*radius+z*.0345f,back,k);
                float r=radius+band*(i==6?1.32f:1);
                V lip=z*(depth+(i==6?.026f:0));
                V u=p+a*radius,v=p+a*r,w=p+b*r,t=p+b*radius;
                int color=Tone(stone,i==6?1.13f:.92f+.08f*Cos(21*i));
                Quad(u+lip,v+lip,w+lip,t+lip,color,Limestone);
                Quad(u-inset,u+lip,t+lip,t-inset,Tone(color,.81f),Limestone);
                Quad(v-inset,w-inset,w+lip,v+lip,color,Limestone);
                if(i==6){
                    Quad(u,v,v+lip,u+lip,color,Limestone);
                    Quad(t,t+lip,w+lip,w,color,Limestone);
                }
            }
        }

        // A painted limestone wayside relief, flanked by ruby votive glasses.
        static void Madonna(V p){
            V y=V.up,z=V.forward,x=V.right;
            const int cream=0xead7b4,blue=0x506c91,ochre=0xe0aa55;
            CraftNiche(p+y*.165f,.278f,.092f,.18f,.625f,cream,0x213552,DimLit);
            CraftBlock(p+new V(0,-.534f,-.023f),.624f,.163f,.19f,0xbda787);
            CraftBlock(p+new V(0,-.49f,.15f),.86f,.078f,.34f,cream);
            CraftBlock(p+new V(0,-.555f,.103f),.712f,.079f,.243f,0xc6ac88);
            CraftBlock(p+new V(0,-.6f,.092f),.649f,.056f,.213f,0xd9c2a2);
            for(int i=0;i<9;i++){
                V star=p+y*.165f+CraftArc((i+.5f)*PI/9)*.232f+z*.041f;
                Quad(star-x*.009f,star-y*.016f,star+x*.009f,star+y*.016f,ochre,DimLit);
            }
            V head=p+new V(-.048f,.157f,.117f),child=p+new V(.086f,.002f,.183f);
            Tube(head-z*.078f,head-z*.055f,.137f,ochre,DimLit,24,-1,true);
            CraftOval(head-z*.013f,x*.099f,y*.126f,z*.059f,blue,DimLit,12,6);
            CraftOval(head+z*.029f,x*.066f,y*.087f,z*.039f,cream,Floodlit,10,6);
            CraftOval(head+new V(.016f,-.014f,.066f),x*.008f,y*.019f,z*.012f,0xc9a074,DimLit,5,3);
            for(int s=-1;s<=1;s+=2){
                V eye=head+new V(.01f+.022f*s,.002f,.065f);
                Tube(eye-x*.009f,eye+x*.007f-y*.004f*s,.003f,0x815839,Timber,4);
            }
            // A pleated mantle is carved as a flaring fan, with a gilt lower hem.
            V Mantle(float t,float f){
                float a=(t-.5f)*PI;
                return p+new V(-.05f+.042f*f+(.09f+.127f*f)*Sin(a),
                    .114f-f*.507f-.04f*Cos(2*a),.06f+(.05f+.047f*f+.012f*Sin(13*a))*Cos(a));
            }
            for(int i=0;i<30;i++){
                float a=i/30f,b=(i+1)/30f;
                int c=i>=14&&i<=19?0xae4d42:blue;
                Quad(Mantle(a,0),Mantle(a,.968f),Mantle(b,.968f),Mantle(b,0),Tone(c,1+.126f*Sin(i*1.38f)),DimLit);
                Quad(Mantle(a,.968f),Mantle(a,1),Mantle(b,1),Mantle(b,.968f),ochre,DimLit);
            }
            Tube(child-z*.048f,child-z*.026f,.081f,ochre,DimLit,18,-1,true);
            CraftOval(child,x*.045f,y*.055f,z*.036f,cream,Floodlit);
            V wrap=new V(-.071f,-.106f,0);
            CraftOval(child+wrap,V.Cross(wrap,z).normalized*.062f,wrap,z*.039f,0xefd196,DimLit);
            Tube(p+new V(-.132f,-.116f,.105f),p+new V(.075f,-.167f,.207f),.041f,blue,DimLit,8,.024f,true);
            for(int s=-1;s<=1;s+=2){
                V q=p+new V(s*.20f,-.45f,.235f);
                Tube(q,q+y*.116f,.039f,0xdf4623,DimLit,10,.049f,true);
                Tube(q+y*.11f,q+y*.125f,.05f,0x9f7147,Gold,10,-1,true);
                CraftOval(q+y*.154f,x*.013f,y*.031f,z*.013f,0xffdd72,Flame,6,4);
                Glow(q+y*.16f,.22f,0xff8226);
            }
        }

        // Fountain built against the rock. A half-oval basin leaves room to pass.
        static void Fountain(V p){
            const int stone=0xd5bd99,oxide=0x547466;
            V y=V.up,z=V.forward,x=V.right;
            CraftNiche(p+y*1.297f,.413f,.137f,.212f,1.34f,stone,0xb9a78e,Tufa);
            CraftBlock(p+new V(0,.194f,.166f),1.14f,.425f,.349f,0xb69e82);
            CraftBlock(p+new V(0,.445f,.123f),1.095f,.174f,.223f,0xdcc6a2);
            V Bowl(int i,float h,float scale){
                V d=CraftRad(PI*i/24);
                return p+new V(.664f*d.x*scale,h,.228f+.58f*d.z*scale);
            }
            for(int i=0;i<24;i++){
                void Course(float h,float r,float next,float outer,int c){
                    Quad(Bowl(i,h,r),Bowl(i,next,outer),Bowl(i+1,next,outer),Bowl(i+1,h,r),c,Limestone);
                }
                Course(-.096f,.87f,.061f,.87f,0x937f68);
                Course(.061f,.87f,.399f,.945f,Tone(stone,1-.06f*(i%3)));
                Course(.399f,.945f,.441f,1,0xc2ac8d);
                Course(.441f,1,.524f,1,stone);
                Course(.524f,1,.537f,.973f,0xf8e3ba);
                Course(.537f,.973f,.537f,.824f,0xe2cba7);
                Course(.537f,.824f,.412f,.824f,0x867d67);
                Face(p+new V(0,.46f,.228f),Bowl(i+1,.46f,.824f),Bowl(i,.46f,.824f),0x618c88,Water);
            }
            for(int s=-1;s<=1;s+=2){
                CraftBlock(p+new V(s*.553f,.164f,.106f),.127f,.477f,.267f,stone);
                CraftBlock(p+new V(s*.605f,.48f,.104f),.12f,.11f,.272f,0xe2cba7);
            }
            V tap=p+new V(0,1.08f,.045f);
            Tube(tap-z*.024f,tap+z*.032f,.23f,stone,Limestone,24,.198f,true);
            for(int j=0;j<12;j++){
                V d=CraftArc(j*PI/6),side=V.Cross(z,d);
                V a=tap+z*.031f+d*.086f,b=tap+z*.031f+d*.187f,m=(a+b)*.5f+z*.019f;
                Quad(a,m-side*.026f,b,m+side*.026f,0xe5caa1,Limestone);
            }
            Tube(tap+z*.029f,tap+z*.1f,.097f,oxide,Iron,16,.065f,true);
            Tube(tap+z*.094f,tap+z*.348f,.042f,0x6a7560,Iron,10,.032f);
            for(float d=.125f;d<.354f;d+=.104f)
                Tube(tap+z*d,tap+z*(d+.014f),.048f,0xba8a4f,Gold,12,-1,true);
            V end=tap+z*.401f-y*.114f;
            Tube(tap+z*.342f,end+y*.045f,.038f,oxide,Iron,10);
            Tube(end+y*.059f,end,.04f,oxide,Iron,12,.05f,true);
            V hit=p+new V(0,.46f,.468f);
            Tube(end,hit,.013f,0xbad9d3,Water,7,.007f);
            for(int ring=0;ring<3;ring++){
                float r=.045f+ring*.061f;
                V q=hit+y*.003f;
                for(int j=0;j<18;j++){
                    if((j+ring*4)%7==0)continue;
                    V u=CraftRad(j*PI/9),v=CraftRad((j+1)*PI/9);
                    Quad(q+u*r,q+v*r,q+v*(r+.006f),q+u*(r+.006f),0xc0d4c8,Water);
                }
            }
        }

        // The line over a stair projects beyond the shutters on two iron arms.
        static void AnchoredLaundry(V a,V b){
            void Arm(V tip,float rise){
                V foot=new V(tip.x,tip.y,-.07f);
                CraftBlock(foot+Z*.016f,.081f,.094f,.058f,0x654d41,Iron);
                Tube(foot,tip+Z*.036f,.017f,wrought,Iron,8,.014f,true);
                Tube(foot+Y*rise,V.Lerp(foot,tip,.79f),.012f,0x594336,Iron,6);
                Tube(tip-Z*.023f,tip+Z*.028f,.025f,0x886542,Iron,8,-1,true);
            }
            Arm(a,.27f);Arm(b,-.29f);
            Laundry(a,b);
        }

        // Pegs share the sag of the line. Each folded hem responds differently
        // to the same lateral breeze, leaving gaps between the lengths of linen.
        static void Laundry(V a,V b){
            V y=V.up,span=b-a,along=new V(span.x,0,span.z).normalized;
            V side=V.Cross(along,y);
            float length=span.magnitude,sag=Min(length*.06f,.359f);
            int count=Clamp(RoundToInt(length*.91f),2,6);
            V Line(float t)=>V.Lerp(a,b,t)-y*(4*t*(1-t)*sag);
            for(int i=0;i<24;i++)Tube(Line(i/24f),Line((i+1)/24f),.007f,0x736452,Iron,4);
            int yellow=Random.Range(0,count+2);
            for(int i=0;i<count;i++){
                float u=.084f+i*.832f/count,width=R(.55f,.88f)*.832f/count;
                float h=i%3==1?R(.85f,1.07f):R(.442f,.79f),phase=R(0,2*PI);
                int tint=i==yellow?0xe8bc60:Pick(0xf5efe1,0xd3dfdd,0xd5d2c9,0xd6cab7,0xc3d1dc);
                int hem=i%3==0?0x9b6262:Tone(tint,.85f);
                V Sheet(float t,float f){
                    float wave=Sin(phase+t*16+.7f*f);
                    float drop=f*h+.032f*Sin(PI*t)+.023f*wave*f;
                    float curl=.038f*wave+.162f*Sin(.82f*PI*f)+.092f*f;
                    return Line(u+width*t)-y*drop+side*(curl*Sqrt(f))+along*(.063f*f*f);
                }
                for(int j=0;j<12;j++){
                    float t=j/12f,s=(j+1)/12f;
                    void Fold(float top,float bottom,int color){
                        Quad(Sheet(t,top),Sheet(t,bottom),Sheet(s,bottom),Sheet(s,top),color,Linen);
                    }
                    Fold(0,.25f,tint);Fold(.25f,.61f,tint);Fold(.61f,.91f,tint);
                    Fold(.91f,.94f,hem);Fold(.94f,1,tint);
                }
                for(int n=0;n<2;n++){
                    V q=Line(u+width*(n==0?.033f:.967f));
                    Edge(q-y*.05f,q+y*.057f+along*.019f,.022f,0xac7440,Timber);
                }
            }
        }
    }
}
