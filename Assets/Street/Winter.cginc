// The lanes below and above the bluff were cleared at different times.
// Compress the snow in a pair of wheel tracks, and break it along the tread.
float3 slush(float2 q,float low,float grain,float road){
 float x=q.x-.13*sin(q.y*.29)-.044*sin(q.y*.84);
 float ridge=n(q*float2(8.3,1.35));
 float drag=n(q*float2(23.,1.81));
 float clump=n(q*float2(4.4,3.3));
 float grit=.26*low+.148*(clump-.5)+.124*(ridge-.5)+.065*grain;
 float axle=abs(abs(x)-.772);
 if(road>.5)axle=abs(abs(abs(x)-1.61)-.813);
 float wheel=1.-smoothstep(.081,.367,axle+grit*1.22);
 float ribbon=1.-smoothstep(.13,.52,axle+grit*.6);
 float paved=1.-smoothstep(1.38,1.82,abs(x)+grit*3.);
 float rub=(.16+.18*n(q*.65))*paved+.16*ribbon+wheel*(.36+.34*drag);
 if(road<.5){
  // Discontinuous heel and toe impressions slightly off-centre.
  float foot=floor(q.y/.683);
  float side=frac(foot*.5)*4.-1.;
  float2 f=float2(q.x+.213*sin(foot*.25)-.109*side,(frac(q.y/.683)-.52)*.683);
  f.x+=.14*f.y*side+.066*(h(foot.xx)-.5);
  float toe=length((f-float2(0,.043))*float2(13.4,9.4));
  float heel=length((f+float2(0,.094))*float2(15.3,15.6));
  rub+=.431*(1.-smoothstep(.53,1.2,min(toe,heel)+grit*4.))*(.14+.86*h(foot.xx+6.8));
 }else rub+=.18;
 float3 powder=float3(.802,.827,.862);
 float3 mud=float3(.344,.353,.354);
 return lerp(powder,mud,saturate(rub-.35*grit))+grit*.52+.042*(drag-.5)+.045*grain;
}

float3 formwork(float2 uv,float low,float grain,float d,float flute){
 float2 st=uv+float2(.424,.15);
 float2 panel=st/float2(2.38,1.19);
 float2 fp=fwidth(uv);
 float cut=saturate(1.-max(fp.x,fp.y)*3.06);
 float seam=max(gridLine(panel.x,.007),gridLine(panel.y,.014));
 float board=gridLine(st.x/.218,.017);
 float ripple=n(uv*float2(39.1,2.4));
 float longMark=n(uv*float2(4.5,.255));
 float drips=n(uv*float2(15.8,.85));
 float stained=smoothstep(.56,.803,longMark*.58+drips*.25+ripple*.17);
 float cloud=n(uv*float2(.408,.237));
 float2 distToHole=(frac(panel*2.)-.5)*float2(1.19,.595);
 float hole=1.-smoothstep(.013,.017+max(fp.x,fp.y),length(distToHole));
 float broad=1.+.23*(cloud-.5)+.17*(longMark-.5)+.157*low+.092*(h(floor(panel))-.5);
 float grit=(.17*grain+.109*(ripple-.5)+.119*(drips-.5))*saturate(1.-d*.015);
 float joint=max(0.,1.-.247*cut*seam-.123*board-.435*cut*hole);
 float corrugation=1.-flute*(.24*gridLine(st.x/.119,.31)+.13*board);
 float3 stone=(broad+grit)*joint*corrugation;
 return stone*(1.-.257*stained*float3(.945,1.,1.071));
}

float4 winter(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float d,float low,float grain,float ground,float sh,int k){
 float up=saturate(N.y);
 float inside=(1.-smoothstep(41.,51.,p.z))*(1.-smoothstep(4.6,9.,abs(p.x)));
 float pavement=k==1||(k==0&&ground<.05&&up>.89&&p.z<52.01);
 float cover=k==122?1.:0.;
 float shine=0.;
 if(pavement>.5||k==126){
  float bend=73.66+3.71*sin(p.x*.064+.17)+.051*p.x;
  base=slush(k==126?float2(p.z-bend,p.x):p.xz,low,grain,k==126?1.:0.);
  shine=.081;
 }else if(k==120||k==121||k==2){
  base*=formwork(uv,low,grain,d,k==121?1.:0.);
  // Soiling around the base of the wall, under the damp plinth.
  base*=1.-.213*inside*(1.-smoothstep(.31,.99,ground+.36*low));
  cover=smoothstep(.81,.96,up+low*.173);
 }else if(k==125){
  float mottled=n(p.xz*.27)+low*.36;
  base=lerp(float3(.385,.382,.379),float3(.683,.715,.744),smoothstep(.18,.587,mottled));
 }else if(k==127){
  float w=n(p.xz*.045)+low*.36;
  base*=.728+.489*smoothstep(.24,.52,w);
 }else if(k==124||k==4){
  float rust=smoothstep(.675,.85,n(uv*float2(11.,5.4))+.51*low+.075*grain);
  base=lerp(base,float3(.357,.224,.17),.52*rust);
  base*=1.+.133*low+.148*grain;
  shine=.116;
  if(k==4)cover=.733*smoothstep(.833,.993,up)*(1.-smoothstep(.67,.78,n(uv*4.8)));
 }else if(k==129){
  float f=n(uv*2.6);
  base+=.137*smoothstep(.47,.84,f+.37*low)+.093*smoothstep(-.52,-.086,E.y);
  shine=.18;
 }else if(k==128)base*=1.+.22*low;
 else if(k==0)cover=smoothstep(.81,.96,up);
 if(cover>.01){
  float3 frosting=float3(.826,.855,.887)+.113*low+.076*grain;
  if(p.z>52.01)frosting*=.888+.159*(n(p.xz*.76)-.5);
  if(k==4)frosting*=.71;
  if(k==122)frosting*=.256+.792*base;
  base=lerp(base,frosting,cover);
 }
 float ndl=saturate(dot(N,L));
 float sun=ndl*lerp(.178,1.,sh);
 float sky=.414+.329*up+.146*N.y+.112*N.x;
 float shade=inside*(1.-smoothstep(0.,8.,ground));
 float3 fill=sky*float3(.933,1.024,1.13)+float3(.081,.083,.082);
 fill+=float3(.338,.318,.269)*sun;
 fill*=1.-shade*(.113+.089*smoothstep(1.56,3.17,abs(p.x)));
 if(k==122&&p.z>52.53&&p.y<-10.7){
  float z=p.z-(73.66+3.71*sin(p.x*.064+.17)+.051*p.x);
  float approach=abs(p.x+15.59-.12*z);
  float court=abs(p.x-16.2+.21*z);
  float worn=max((1.-smoothstep(1.44,2.36,min(approach,court)+low))*smoothstep(2.4,5.,z),
    (1.-smoothstep(1.35,2.61,abs(p.z-81.68)+low))*(1.-smoothstep(13.4,17.,abs(p.x))));
  base*=1.-worn*(.07+.164*n(p.xz*2.7));
  base*=.935+.139*n(p.xz*.143);
 }
 if(k==122 && p.z>52.5 && p.z<56 && p.y>-6.2 && p.y<-5.73 && up>.82){
  float z=p.z-54.42-.125*sin(p.x*.69);
  float tread=floor(p.x/.667);
  float2 q=float2((frac(p.x/.667)-.5)*.667,z-.123*(frac(tread*.5)*4.-1.));
  float impression=length(q*float2(6.61,12.3));
  float wear=1.-smoothstep(.189,.709,abs(z)+.314*low);
  base*=1.-wear*(.12+.174*n(p.xz*4.12))-.24*(1.-smoothstep(.41,1.22,impression+.67*low));
 }
 float3 col=base*fill;
 if(k==122&&abs(p.x)<4.36&&p.z<51.69)col*=.955+.039*n(p.xz*1.93);
 col+=float3(.86,.901,.945)*shine*pow(1.-saturate(dot(E,N)),3.)*(.46+.54*sh);
 // A little pool of light under No. 14 and the next few door hoods.
 float3 a=p-float3(3.343,2.13,4.29);
 float3 b=p-float3(-3.933,1.424,14.72);
 float r=min(dot(a,a),dot(b,b));
 col+=float3(.451,.197,.046)*exp(-r*1.49)*(.39+.61*base.r)*(dot(a,a)<dot(b,b)?LinePower(3.343,4.29):LinePower(-3.933,14.72));
 if(k==123){
  float curtain=.858+.17*n(float2(uv.x*12.,uv.y*.78));
  float frost=smoothstep(.49,.93,n(uv*19.2)+.41*low+.076*grain);
  col=base*curtain+float3(.046,.059,.073)*frost;
 }else if(k==130)col=base*1.22;
 // Ground fog submerges the footings while the crown and high vents
 // remain legible against the cloud deck.
 float basin=(1.-smoothstep(-11.,11.,p.y))*smoothstep(16.,75.,d);
 float fog=1.-exp(-d*(.00231+.00248*basin+.00119*smoothstep(113.,267.,d)));
 float3 air=lerp(float3(.683,.758,.817),float3(.846,.851,.858),smoothstep(98.,278.,d));
 air+=float3(.052,.035,.011)*smoothstep(.09,.77,-E.x);
 if(k==127)fog=.758+.17*smoothstep(120.,400.,d);
 col=lerp(col,air,fog);
 return float4(col,1.);
}
