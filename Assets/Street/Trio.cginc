float3 courtStone(float2 p,float low,float grain,float d,float mode){
 float2 q=p;
 float band=0;
 if(mode<1.5){
  float2 cobble=q*float2(5.1,6.1);
  cobble.y+=.238*sin(q.x*1.6)+.049*low;
  cobble.x+=.46*floor(cobble.y);
  float2 edge=abs(frac(cobble)-.5);
  float gap=saturate((length(pow(edge*2.,4.))-.668)*2.9)*saturate(1.-.083*d);
  float3 c=lerp(float3(.315,.294,.276),float3(.598,.552,.476),h(floor(cobble)));
  return lerp(c,float3(.478,.442,.39),smoothstep(8.,26.,d))*(1.-gap*.421+.208*low+.129*grain);
 }
 if(mode<2.5){
  float2 tile=mul(float2x2(.7071,.7071,-.7071,.7071),p)*1.182;
  float seam=max(gridLine(tile.x,.014),gridLine(tile.y,.014));
  float3 c=lerp(float3(.302,.273,.27),float3(.208,.218,.242),.35+.44*cos(3.14159*(floor(tile.x)+floor(tile.y))));
  if(p.y<52.&&abs(p.x)<4.){
   float x=abs(p.x);
   band=1.-smoothstep(.019,.034,min(abs(x-1.571),abs(x-1.691)));
   c=lerp(c,float3(.67,.513,.28),band);
  }
  return c*(1.+.212*low-.33*seam+.075*grain);
 }
 float2 board=q/float2(1.326,1.46);
 float joint=max(gridLine(board.x,.012),gridLine(board.y,.012));
 return float3(.719,.706,.659)*(1.+.082*(h(floor(board))-.5)-.289*joint+.123*low+.118*grain);
}
float4 trioLight(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float2 screen,float d,float low,float grain,float ground,float sh,int k){
 bool roma=_Trio<1.5,deco=!roma&&_Trio<2.5;
 float sky=saturate(N.y),face=saturate(dot(E,N)),nl=saturate(dot(N,L));
 float fresnel=pow(1.-face,3.);
 float3 reflected=reflect(-E,N);
 float lane=(1.-smoothstep(41.,52.,p.z))*(1.-smoothstep(4.86,9.,abs(p.x)));
 float enclosure=lane*(1.-smoothstep(.41,9.,ground));
 float ao=1.-.15*enclosure*(1.-smoothstep(.11,1.05,ground));
 float direct=nl*sh;
 float glint=pow(saturate(dot(L,reflected)),32.)*sh;
 if(_Trio>2.5 && (k==141||k==143||k==140||k==158)){
  float close=1.-smoothstep(4.,24.,d);
  float stipple=n(uv*float2(82.,95.))-.5;
  float sheen=n(uv*float2(8.12,45.14))-.5;
  float dust=n(uv*float2(42.,.87))-.5;
  float moss=(1.-smoothstep(.09,1.32,ground+.21*dust));
  base*=1.+close*(.084*stipple+.071*sheen+.05*dust)-.14*moss;
  if(k==143)base+=.03*stipple*close;
  if(k==141)base*=1.+.044*(n(uv*3.61)-.5);
 }
 if(k==1||(k==0&&ground<.045&&sky>.75&&p.z<52)){
  base=courtStone(p.xz,low,grain,d,_Trio);
  if(k==0)base=base*1.145+.041;
 }else if(k==156){
  if(deco)base=courtStone(uv,low,grain,d,2.)*1.17;
  else{
   float2 q=uv/(roma?float2(2.71,1.51):float2(1.73,1.68));
   base*=.961+.137*low+.056*grain+.041*h(floor(q))-.171*max(gridLine(q.x,.011),gridLine(q.y,.013));
   if(roma&&p.z>52){
    float radius=length(p.xz-float2(0,73.9));
    float inlay=1.-smoothstep(.158,.211,min(abs(radius-8.982),abs(radius-9.876)));
    base*=1.-.317*inlay;
   }
  }
 }else if(k==140||k==141||k==157||k==0||k==2){
  float drip=n(uv*float2(4.32,.58));
  base*=1.+(roma?.214:.123)*low+.108*grain+(roma?.119:.073)*(drip-.5);
  if(k==140&&roma){
   float2 q=uv/float2(1.314,.671);
   q.x+=.5*floor(q.y);
   base*=1.-.176*max(gridLine(q.x,.009),gridLine(q.y,.014))+.081*(h(floor(q))-.5);
  }
  if(k==2)base=roma?float3(.684,.483,.345):deco?float3(.196,.18,.204):float3(.812,.801,.731);
 }else if(k==158){
  float2 q=uv/float2(.278,.086);
  q.x+=floor(q.y)*.5;
  base*=.98+.25*(h(floor(q))-.5)+.149*low;
  base+=.16*max(gridLine(q.x,.033),gridLine(q.y,.077));
 }else if(k==142)base*=.948+.121*n(uv*float2(62.,1.58))+.137*low-.219*gridLine(uv.x/.137,.017);
 else if(k==152){
  float vein=n(uv*1.829+.47*n(uv*5.8))+.167*low;
  base=base*(1.+.213*low)+float3(.098,.082,.067)*(1.-smoothstep(.013,.045,abs(vein-.61)));
 }else if(k==148||k==153)base*=1.+.174*low+.09*grain;
 else if(k==151||k==155){
  base*=.917+.411*low+.17*n(uv*.685)+.144*grain;
  if(k==155)base*=1.-.064*smoothstep(-.1,.11,sin(uv.x*2.698));
 }
 float3 light;
 if(roma){
  light=float3(.665,.661,.723)+float3(.526,.451,.342)*direct+.138*N.y+.042*N.z;
  light*=1.-.093*enclosure;
 }else if(deco){
  light=float3(.464,.437,.573)+float3(.249,.142,.108)*direct+.147*N.y-.064*N.x;
  light+=float3(.087,.039,.014)*enclosure;
 }else light=float3(.636,.707,.807)+float3(.499,.442,.336)*direct+.105*N.y+.056*N.x;
 if(k==5)light=light*.74+.187+.284*abs(dot(N,L))*sh;
 float3 c=base*light*ao;
 if(k==144){
  float3 r=reflect(-E,N);
  float2 across=p.xy+float2(8.1,7.8)*r.xy;
  if(abs(N.x)>.61)across=p.zy+float2(7.8,8.9)*r.zy;
  float silhouette=.085*step(.29,frac(across.x/1.72))*step(.53,frac(across.y/3.23));
  float open=smoothstep(6.,9.3,across.y+2.*n(across*.19));
  if(deco)c+=float3(.18,.109,.092)*(.44+.5*fresnel+.27*open-silhouette*3.);
  else{
   float3 skyLight=roma?float3(.637,.719,.784):float3(.476,.732,.86);
   c=lerp(c,skyLight,.123+.281*fresnel+.221*open-silhouette);
  }
 }
 if(k==146||k==153||k==4){
  float lobe=.5+.5*cos(reflected.y*7.989+reflected.z*2.981);
  float strength=.398+.293*lobe+.367*sky;
  if(k==146)c=base*(strength+.225*nl+.205*fresnel)+float3(.57,.451,.207)*glint;
  else c+=.149*base*lobe+.226*glint;
  if(roma&&k==153&&((p.z>65.&&p.z<83.&&abs(p.x)<7.)||(p.z>1.8&&p.z<6.&&p.x< -2.1))){
   // Dark oxidation pools in the chased hollows. Projecting edges catch warm light.
   float2 bronzeUV=p.xz+float2(.32,.791)*p.y;
   float patina=n(bronzeUV*6.31)*.54+n(bronzeUV*25.4)*.29+n(bronzeUV*78.1)*.17;
   float wear=smoothstep(.516,.843,patina+.17*sky+.07*fresnel);
   c*=.596+patina*.51+.214*sky;
   c=lerp(c,float3(.561,.361,.186)*(.728+.13*nl+.31*lobe),.63*wear);
   c+=float3(.157,.159,.146)*fresnel+.25*glint;
  }
 }
 if(deco){
  // Point pools of light from alabaster sconces. Let the ground pick up the
  // rhythm of the warm windows without turning this into the rainy port.
  float phase=p.x>0?4.056:3.211;
  float door=abs(frac((p.z-phase)/11.77+.5)-.5)*11.77;
  float2 v=float2(abs(p.x)-3.11,ground-1.84);
  float lamp=exp(-.71*dot(v,v)-.71*pow(abs(door-1.578),2.));
  lamp+=.53*exp(-.339*(pow(max(0.,door-3.521),2.)+pow(abs(p.x)-3.59,2.)+.66*pow(ground-1.78,2.)));
  if(k!=145&&k!=154)c+=float3(1.,.542,.19)*lamp*(base*.464+.032)*lane;
  if(k==152||k==1||k==156)c+=float3(.159,.102,.071)*fresnel*(.328+.832*n(p.xz*float2(4.17,.433)));
 }
 if(k==144&&_Trio>2.5&&p.z>89.&&p.z<98.){
  float2 panel=frac(float2((p.x+29.)/1.332,(p.y+5.39)/3.169));
  float t=h(float2(floor((p.x+29.)/1.332),floor((p.y+5.39)/3.169)));
  c+=float3(.14,.162,.173)*smoothstep(.22,.267,panel.y)*step(.65,t);
  c*=.929+.113*t;
 }
 if(k==145||k==154){
  float fluting=.922+.119*n(uv*float2(7.897,.71));
  c=base*(k==154?1.264:fluting);
 }
 if(k==150&&roma)c=basinLight(p,screen,fresnel,base,low);
 if(k==150&&deco){
  float2 q=p.xz*float2(3.51,6.7);
  float wave=n(q+float2(_Time.y*.661,_Time.y*.341))+.54*n(q*.61-_Time.y*.35);
  float rim=sin(wave*9.7+p.z*3.7+_Time.y*.93);
  float2 ripple=float2(n(q*.5-_Time.y*.247),wave*.64)-.5;
  float2 st=clamp(screen+float2(.015,.048)*ripple,.001,.999);
  float3 mirror=tex2Dlod(_WaterImage,float4(st,0,.72+abs(ripple.y))).rgb;
  float motion=wave*.118+.24*smoothstep(.838,1.,rim);
  c=lerp(float3(.049,.112,.153),mirror,.644+.227*fresnel)+float3(.461,.281,.081)*motion*.574;
 }
 if(_Trio>2.5&&k==159){
  float x=abs(N.x)>.65?p.z:p.x;
  float2 cell=float2(x*.739,(p.y+8.561)*.443);
  float2 border=abs(frac(cell)-.5);
  float2 blur=.69*fwidth(cell)+.006;
  float2 frame=smoothstep(float2(.452,.447)-blur,float2(.452,.447)+blur,border);
  float id=h(floor(cell));
  c=base*(.649+.382*id+.492*direct)+float3(.058,.093,.125)*(.47+.68*fresnel+id*.62);
  c+=float3(.349,.181,.043)*smoothstep(.843,.99,id);
  c=lerp(c,float3(.18,.154,.133)*(.736+.61*direct),max(frame.x,frame.y)*.767);
 }
 if(_Trio>2.5&&k==160){
  float2 q=p.xz*float2(1.65,4.73);
  float v=n(q+_Time.y*float2(.289,.46))+.42*n(q*2.-_Time.y*.302);
  if(abs(N.y)>.67){
   float2 target=p.xy+reflected.xy*min(74.,(89.-p.z)/max(reflected.z,.21));
   target+=float2(.328,.65)*(v-.56);
   float2 panel=abs(frac((target+float2(3.2,6.7))/float2(1.411,4.065))-.5);
   float post=smoothstep(.38,.49,max(panel.x,panel.y));
   float3 pane=lerp(float3(.21,.37,.429),float3(.085,.203,.218),post);
   float3 glass=lerp(pane,float3(.612,.787,.829),smoothstep(5.,8.,target.y));
   c=lerp(float3(.059,.253,.237),glass,.553+.35*fresnel)+.091*v+.186*smoothstep(1.,1.318,v);
   c*=.763+.237*smoothstep(0.,.468,min(4.27-abs(p.x+8.362),4.36-abs(p.z-67.611)));
  }else c=float3(.72,.871,.843)*(.63+.49*n(float2(p.x*13.,p.y*2.+_Time.y*3.4)));
 }
 float fog=deco?1.-exp(-d*.00272):1.-exp(-d*(roma?.00355:.00281));
 float3 air=roma?float3(1.,.83,.644):deco?float3(.411,.309,.407):float3(.824,.899,.94);
 if(_Trio>2.5){
  fog=lerp(fog,.224+.68*smoothstep(64.,229.,d),smoothstep(55.,116.,d));
  air=lerp(air,float3(.88,.839,.723),.54*(1.-smoothstep(-3.,37.,p.y)));
 }
 if(deco&&(k==145||k==154||k==146))fog*=.45;
 return float4(lerp(c,air,fog),1.);
}
