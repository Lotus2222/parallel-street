// Finish in part-local coordinates. Graining runs with the slide,
 // independent of the rain screen, view direction and recoil.
// The two UV tiles share all three views: the street, the pack and the hands.
// Procedural moving details retain their local centimetres and vertex colours.
sampler2D _FieldPistol, _FieldMagazine;
float steelNoise(float2 p){
 float2 i=floor(p),s=frac(p);
 s=s*s*(3-2*s);
 float4 d=frac(52.982*frac(dot(i,float2(.06711,.005837))+float4(0,.06711,.005837,.072947)));
 return lerp(lerp(d.x,d.y,s.x),lerp(d.z,d.w,s.x),s.y);
}
float3 stockFinish(float3 color,float3 local,float metal){
 float2 xy=float2(local.z-.201*local.y,local.y+local.x*.337);
 float grain=steelNoise(xy*float2(2.1,69.));
 if(metal<.22 && color.r>color.b*1.4){
  float2 g=xy+float2(.051*sin(xy.y*2.8),.008*sin(xy.x*7));
  float wood=steelNoise(g*float2(8.4,.95));
  float2 groove=float2(xy.x+xy.y,xy.x-xy.y)*4.8;
  float2 cell=abs(frac(groove)-.5);
  float cut=smoothstep(.26,.5,max(cell.x,cell.y));
  return color*(.98+.28*wood-.31*cut)+float3(.043,.022,.012)*(1-cut);
 }
 float shade=steelNoise(xy*float2(1.0,2.5));
 return color*(.883+.123*grain+.089*shade);
}
// Project the travel suit's original E1-0427 mark onto both curved flanks.
float issueStamp(float3 local) {
 float2 q=float2(-sign(local.x)*(local.z+8.94),local.y-.62);
 float aa=clamp(.55*length(fwidth(q)),.009,.061);
 float ink=0;
 if(abs(local.x)>1.23 && abs(q.x)<1.55 && abs(q.y)<.34) {
  int digit=(int)floor(q.x/.435+3.5);
  int glyph=digit==0?121:digit==1?6:digit==2?64:digit==3?63:digit==4?102:digit==5?91:7;
  float x=q.x-(digit-3)*.435;
  int vertical=x<0?(q.y>0?32:16):(q.y>0?2:4);
  int horizontal=abs(q.y)<.114?64:(q.y>0?1:8);
  float2 side=abs(float2(abs(x)-.112,abs(q.y)-.114)) - float2(.030,.112);
  float2 bar=abs(float2(x,abs(q.y)<.114?q.y:abs(q.y)-.228))-float2(.119,.03);
  float d=min((glyph & horizontal)?max(bar.x,bar.y):1.,(glyph & vertical)?max(side.x,side.y):1.);
  ink=1.-smoothstep(-aa,aa,d);
 }
 return ink;
}
float3 fieldFinish(float3 tint, float2 uv, float3 local, float metal) {
 float3 base=tint;
 if(uv.x<7.5) {
  base=stockFinish(tint,local,metal);
 } else {
  if(uv.x<9.5) {
   base=tex2D(_FieldPistol,uv-float2(8,0)).rgb;
   base*=1.-.8*issueStamp(local);
  } else {
   base=tex2D(_FieldMagazine,uv-float2(10,0)).rgb;
  }
  base*=.961+.078*steelNoise(float2(local.z+local.x*.21,local.y)*float2(3,54));
 }
 return base;
}
float3 burnish(float3 col,float3 base,float3 l,float3 w,float3 refl,float3 sky,float3 light,float3 around,float m,float wet){
 float bluing=step(.46,m)*saturate(1.6-(base.r-base.b)*7.);
 float2 brushUV=float2(l.z+l.x*.21,l.y-.64*l.x);
 float edge=1-smoothstep(.025,.20,min(abs(abs(l.x)-1.456),abs(l.y-1.43)));
 float scratch=steelNoise(brushUV*float2(3.7,41));
 float rub=steelNoise(brushUV*float2(1.21,7));
 float polish=saturate(.14+.49*wet+.32*edge*step(.46,rub));
 float band=smoothstep(-.23,.14,refl.y);
 float3 env=lerp(.17*around+.02,.56*sky+.11*around,band);
 float3 finish=col*float3(.61,.679,.753)+env*(.12+.15*polish);
 float rim=smoothstep(.65,.85,scratch)*edge*(.2+.8*rub);
 float3 cool=float3(.77,.86,1.);
 finish+=cool*(.095*rim+.075*edge*max(0,w.y));
 finish+=light*(.11+.21*polish)*pow(saturate(dot(refl,normalize(float3(-.48,.53,.71)))),16);
 return lerp(col,finish,bluing);
}
