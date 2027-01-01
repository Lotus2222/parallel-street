// Secondary lighting. Density at several physical scales provides contact
// with surfaces outside the screen, even when the player looks straight down.
sampler3D _NearMass, _FarMass;
sampler2D _Opposite, _Aggregate;
float3 _StreetSky;
float _Survey,_HasBakes;
float obstruction(float3 p,float3 N){
 float lane=(1.-smoothstep(48.,54.,p.z))*(1.-smoothstep(6.,8.,abs(p.x)));
 float shade=0;
 [branch] if(lane>0. && p.z> -16.){
    float3 pos=p+float3(0.,.072*p.z,0.);
    float3 tc=(pos+float3(8.,1.,16.))/float3(16.,14.4,70.4);
    float3 nrm=(N+float3(0,.072*N.z,0))/float3(16.,14.4,70.4);
    float a=tex3Dlod(_NearMass,float4(tc+nrm*.22, .55)).r;
    float b=tex3Dlod(_NearMass,float4(tc+nrm*.56+float3(0,.009,0),1.81)).r;
    float c=tex3Dlod(_NearMass,float4(tc+nrm*1.31+float3(0,.058,0),3.42)).r;
    shade=lane*(1.-smoothstep(.79,.999,tc.y))*(a*.27+b*.44+c*.49);
 }
 [branch] if(p.z>48. && p.z<176. && abs(p.x)<64.){
    float3 tc=(p+float3(64.,24.,-48.))/float3(128.,64.,128.);
    float3 ns=N/float3(128.,64.,128.);
    float a=tex3Dlod(_FarMass,float4(tc+ns*.97,.42)).r;
    float b=tex3Dlod(_FarMass,float4(tc+ns*2.37+float3(0,.014,0),1.92)).r;
    float c=tex3Dlod(_FarMass,float4(tc+ns*4.36+float3(0,.058,0),3.43)).r;
    shade+=smoothstep(48.,54.,p.z)*(1.-smoothstep(142.,176.,p.z))*(1.-smoothstep(51.,64.,abs(p.x)))*(a*.31+b*.41+c*.44);
 }
 return min(.56,shade);
}
float3 streetReflection(float3 p,float3 r,float lod){
 float3 sky=_StreetSky*(.72+.28*saturate(r.y+.29));
 float3 pavement=_StreetSky*float3(.368,.347,.32);
 float3 env=lerp(pavement,sky,smoothstep(-.39,.49,r.y));
 if(_Survey>.5 || abs(p.x)>8.8 || p.z>56.)return env;
 // Bake spans +/-36 m from z=19. Bottom half looks left, top half right.
 float side=r.x>0.?1.:-1.;
 float t=max(0.,(4.34-p.x*side)/max(.021,abs(r.x)));
 float3 q=p+t*r;
 float2 uv=float2(.5-side*(q.z-19.)/72.,(q.y+7.)/21.);
 float limit=max(abs(uv.x-.5),abs(uv.y-.5));
 float air=smoothstep(.39,.498,limit);
 uv.y=.5*clamp(uv.y,.022,.978)+(side>0?.5:0.);
 float3 buildings=tex2Dlod(_Opposite,float4(saturate(uv),0,lod)).rgb;
 float street=1.-smoothstep(-.18,.57,q.y+.072*q.z);
 return lerp(lerp(buildings,pavement,street),env,air);
}
bool glazing(int k){
 return k==3||k==15||k==16||k==34||k==63||k==72||k==91||k==123||k==129||k==144||k==145;
}
bool hardware(int k){
 return k==4||k==33||k==58||k==59||k==60||k==71||k==124||k==143||k==146||k==153||k==161||k==170||k==190||k==191;
}
bool wash(int k){
 return k==0||k==2||k==7||k==9||k==10||k==11||k==14||k==30||k==31||k==44||k==45||k==53||k==54||k==56||k==57||k==75||k==76||k==90||k==94||k==120||k==121||k==140||k==141||k==147||k==148||k==152||k==156||k==157||k==158||k==160||k==163||k==171;
}
float3 behindPane(float3 col,float index,float v,float3 nrm,float3 eye,float d,bool lit){
 // Project a room behind the glass. Curtain edges move more slowly than
 // the distant back wall and window frames mask the edges of each reveal.
 float seed=floor((index-.5)*.5);
 float u=index-seed*2.-1.;
 // Odd lower endpoint, even upper endpoint.
 
 float2 a=float2(saturate(u),v);
 float2 parallax=float2(dot(cross(float3(0,1,0),nrm),eye),eye.y)/max(.22,dot(nrm,eye));
 float rnd=frac(seed*.61803);
 float2 back=a-parallax*.47;
 float2 edge=abs(a-.5);
 float margin=1.-smoothstep(.446,.501,max(edge.x,edge.y));
 float side=saturate(3.*(max(abs(back.x-.5),abs(back.y-.5))-.47));
 float sill=smoothstep(.75,.91,back.y);
 float2 curtain=a-parallax*.062;
 float textile=.5+.5*cos(curtain.x*83.+sin(curtain.y*3.08+seed)*.71);
 float fold=smoothstep(.304-rnd*.26,.324-rnd*.26,abs(curtain.x-.504)+.021*textile);
 float blind=smoothstep(.63,.658,curtain.y+.31*(rnd-.5));
 float slat=.5+.5*cos(curtain.y*107.);
 float3 room=col*(.74-.41*side+.19*sill+.089*rnd);
 float3 linen=lerp(float3(.51,.45,.36),float3(.32,.41,.425),frac(seed*.381))*(.71+.38*textile);
 if(lit)linen=col*(.67+.22*textile);
 if(rnd>.68) room=lerp(room,linen*(.62+.37*slat),blind);
 else if(rnd>.16) room=lerp(room,linen,fold*.76);
 float3 recessed=lerp(col*.47,room,margin);
 return lerp(col,recessed,(lit?.56:.78)*(1.-smoothstep(14.,41.,d)));
}
#ifndef LANE_LIGHTING_ONLY
float4 finishSurface(v2f i,float4 shaded){
 int k=(int)(i.kind.x+.2);
 float3 p=i.wp;
 float3 view=_WorldSpaceCameraPos-p;
 float d=max(length(view),.015);
 if(_HasBakes<.5||d>154.||k==169||k==173||k==175||k==180||k==96||k==65||k==39||k==48||k==150||k==102||k==103)return shaded;
 float3 eye=view/d,N=normalize(i.n);
 if(dot(eye,N)<0)N=-N;
 float3 L=normalize(_WorldSpaceLightPos0.xyz);
 float sun=SHADOW_ATTENUATION(i);
 float facing=saturate(dot(eye,N));
 float3 c=shaded.rgb;
 float3 raw=i.col.rgb;

 bool glass=glazing(k);
 bool metal=hardware(k);
 bool timber=k==46||k==62||k==77||k==101||k==128||k==142||k==162||k==193;
 bool lit=k==231||k==12||k==16||k==17||k==19||k==20||k==21||k==23||k==36||k==38||k==40||k==42||k==43||k==63||k==64||k==73||k==100||k==123||k==130||k==145||k==154||k==164||k==194;
 float close=1.-smoothstep(11.,34.,d);
 float height=p.y+.072*p.z;
 float3 r=reflect(-eye,N);
 float f=pow(1.-facing,4.);
 float dark=saturate(_Rainport+.32*_LaneDusk+.56*_Clockhaven+.64*(abs(_Trio-2)<.3));
 float2 uv=abs(N.y)>.64?p.xz:float2(abs(N.x)>.64?p.z:p.x,p.y);
 
 float4 mineral=tex2D(_Aggregate,uv);
 float4 grain=tex2D(_Aggregate,uv*.347);
 float3 axis=abs(N.y)>.64?float3(0,0,1):float3(0,1,0);
 float3 across=normalize(cross(axis,N));
 float3 bump=(mineral.x-.5)*across+(mineral.y-.5)*axis;
 if(k>=190&&k<=194){
    float3 hemi=lerp(float3(.453,.393,.323),lerp(float3(.96,.969,1.),_StreetSky,.52),N.y*.5+.5);
    float3 paint=raw*(.94*hemi+sun*max(0.,dot(N,L))*(1.-dark*.87)*float3(.59,.48,.34));
    c=lerp(c,paint,.64-.41*dark);
    if(_Rainport>.5)c+=float3(.081,.178,.185)*(.32+.68*pow(saturate(dot(r,normalize(float3(-.42,1.,-.22)))),5.));
    if(k==192)c*=.82+mineral.b*.27;
    if(k==194)c=raw*(.718+.29*sun)+.22*f;
 }
 float spec=saturate(dot(L,r));
 if(glass){
    if(i.kind.y>=2.99 && abs(N.y)<.15)c=behindPane(c,i.kind.y,i.col.a,N,eye,d,lit);
    float3 normal=normalize(N+(grain.x-.5)*across*.012+(grain.y-.5)*axis*.008);
    float3 bounced=streetReflection(p,reflect(-eye,normal),1.58+.047*min(d,52.));
    float glint=pow(spec,127.)*sun;
    float reflectance=(lit?.083:.254)+(lit?.24:.52)*f;
    c=lerp(c,bounced*1.091,reflectance*(.43+.57*close));
    c+=.242*glint*(1.-dark);
    c*=1.+close*(.046*(grain.b-.5)-.097*smoothstep(.84,.985,mineral.a));
 }else if(metal&&d<49.){
    bool polished=k==60||k==71||k==146||k==191;
    float3 env=streetReflection(p,r,polished?2.36:3.95);
    float3 tint=lerp(float3(.95,.962,.97),raw,polished?.52:.21);
    float3 bounced=env*tint;
    float reflection=polished?.57:(k==190?.245:.12);
    c=lerp(c,bounced*(polished?1.27:1.04),reflection+.31*f);
    c+=sun*(1.-.85*dark)*tint*(.48*pow(spec,polished?72.:28.)+.13*pow(spec,8.));
    c*=1.+.069*(mineral.z-.5)*close;
 }else if(k==5){
    float through=pow(saturate(dot(-eye,L)),3.)*sun;
    c*=.986+close*.22*(grain.b-.5);
    c+=raw*float3(.38,.32,.08)*through*(1.-.89*dark);
 }else if(!lit&&close>0.&&(wash(k)||timber||k==1)){
    bool road=k==1||(k==0&&height<.043&&N.y>.75);
    float roughness=road?.96:timber?.67:.51;
    if(_Aero>.5||_Orbit>.5||_Season==2)roughness*=.56;
    if(_Rime>.5&&road)roughness*=.45;
    float sand=.26*(mineral.z-.5)+.142*(grain.b-.5);
    float relief=dot(bump,L)*(.115+.24*sun)+.102*dot(bump,eye);
    float porous=smoothstep(.76,.96,mineral.w);
    float weather=sand+relief-.159*porous;
    if(timber){
        float t=n(uv*float2(9.,1.6));
        weather+=.119*sin(uv.x*142.+4.21*t+.89*grain.z);
    }
    if(road){
        float a=smoothstep(1.22,2.2,abs(p.x)+.47*(grain.b-.5));
        weather-=.21*a*(.78+.22*grain.b);
        weather+=.07*(grain.a-.5);
    }else if(!timber&&abs(N.y)<.36){
        float rain=n(uv*float2(15.,.718));
        float foot=(1.-smoothstep(.04,.59,height+.24*(grain.z-.5)))*smoothstep(-.22,.03,height);
        weather-=.29*foot+.089*smoothstep(.67,.95,rain+.21*(grain.z-.5));
    }
    c*=1.+weather*roughness*close;
    float shine=pow(saturate(dot(reflect(-eye,normalize(N+bump*.31)),L)),28.);
    c+=.069*shine*sun*(1.-dark)*close;
 }
 float strength=lit?.12:k==5?.59:k==151||k==155?.42:glass?.56:1.;
 if(k==155&&p.z>78.)strength*=.22;
 strength*=1.-.54*smoothstep(57.,106.,d);
 float occ=obstruction(p,N)*strength*(1.-smoothstep(80.,152.,d));
 c*=1.-occ*float3(.958,.956,.911);
 if(k==1||k==0||k==122){
    // Under the tyres and the stand the sill is smaller than one voxel.
    float2 b=p.xz-float2(2.453,4.57);
    float2 tire=float2(b.x,abs(b.y)-.565);
    float feet=exp(-dot(tire*float2(21.,8.),tire*float2(21.,8.)));
    float oval=exp(-dot(b*float2(3.,1.26),b*float2(3.,1.26)));
    c*=1.-(.51*feet+.237*oval)*(1.-smoothstep(.033,.115,abs(height)));
 }
 return float4(c,shaded.a);
}
#endif
