// Packed by WristRain.UploadRain. The tile only indexes candidates. A
// footprint is measured on the actual surface in rig centimetres.
Texture2D<float4> _RainMarks;
float4 rainData(int id){return _RainMarks.Load(int3(id&127,id>>7,0));}

struct Water {
 float3 slope;
 float coverage,film,crest;
};

// Tiny residual droplets sit in material space between the moving beads.
// A 3D field avoids projecting long streaks across edge-on faces. Centres
// leave a border in each cell so their caps never wrap across its edges.
void mistBeads(inout Water w,float3 p,float3 cm,float3 n,float amount,float pixel){
 float3 s=p*3.05;
 float3 k=frac(floor(s)*float3(.1031,.11369,.13787));
 k+=dot(k,k.yzx+33.33);
 float3 h=frac((k.xxy+k.yxx)*k.zyx);
 float3 d=(frac(s)-.5-(h-.5)*.42)/3.05;
 float r=.051+.038*frac(dot(h,float3(7,31,13)));
 float a=1-smoothstep(r-.47*pixel,r+.47*pixel,length(d));
 a*=smoothstep(.0,.23,amount-frac(dot(h,float3(19,5,11)))*.76);
 a*=.48*saturate(1.6*r/pixel);
 // Lift the local-space height gradient into the current tangent plane.
 float3 dx=ddx(cm),dy=ddy(cm);
 float3 tx=cross(dy,n),ty=cross(n,dx);
 float det=dot(dx,tx);
 float3 q=tx*dot(ddx(p),d)+ty*dot(ddy(p),d);
 q*=sign(det)/max(.000001,r*abs(det));
 w.slope=q*(a/max(1.,length(q)));
 w.coverage=a;
}

Water surfaceWater(float3 p,float3 n,float3 local,float amount,float fabric,float exposure){
 Water w=(Water)0;
 float pixel=max(.012,min(length(ddx(p)),length(ddy(p))));
 mistBeads(w,local,p,n,amount,pixel);
 if(_Emulsion.z<.5)return w;
 int2 tile=(int2)floor(p.xy*(94./max(1.,94.-p.z))+float2(40,24));
 if(any(tile<0)||any(tile>=int2(80,48)))return w;
 int cell=tile.x+80*tile.y;
 int4 ids=(int4)rainData(cell);
 [loop]for(int j=0;j<12;j++){
  if(j==4||j==8)ids=(int4)rainData(cell+(j==4?8192:12288));
  int id=ids[j&3];
  if(!id)break;
  float4 centre=rainData(id),normal=rainData(id+1);
  float3 d=p-centre.xyz;
  float height=dot(normal.xyz,d);
  if(abs(height)>.175||dot(n,normal.xyz)<.28)continue;
  float4 trail=rainData(id+2);
  float age=normal.w;
  float3 planar=d-height*normal.xyz;
  float dist=length(planar);
  float pulse=saturate(age/.084);
  float spread=sin(3.14159*pulse)*(1-pulse);
  float r=centre.w*(1+1.38*spread)*lerp(.5,1.,trail.w);
  float weight=(1-smoothstep(.066,.175,abs(height)))*trail.w;
  float3 slip=trail.xyz;
  float t=saturate(-dot(planar,slip)/max(.00001,dot(slip,slip)));
  float wick=length(planar+slip*t);
  if(id>=7424){
   // Surface film left by moving water narrows as the meniscus drains.
   float width=centre.w*lerp(.32,1.,trail.w);
   float ridge=(1-smoothstep(.3*width,width+pixel*.53,wick))*weight;
   w.film=max(w.film,ridge);
   if(ridge*.82>w.coverage){
    w.slope=(planar+slip*t)*ridge/max(.02,width);
    w.coverage=.82*ridge;
   }
   continue;
  }
  float damp=(1-smoothstep(r*.05,r*(1.35+fabric*1.23),wick))*(1-.85*t);
  w.film=max(w.film,damp*weight);
  float3 q=(planar+slip*min(t,.68))/r;
  float rho=length(q);
  float aa=min(.84,.58*pixel/r);
  float cap=(1-smoothstep(1-aa,1+aa,rho))*weight;
  if(cap>w.coverage){
   w.slope=q*cap;
   w.coverage=cap;
  }
  // A short, broken rim accompanies the initial flattening. Only the
  // impact needs direct rain. Runoff and damp spots survive cover.
  float rim=1-smoothstep(.007,.043,abs(dist-(.07+.27*pulse)));
  w.crest=max(w.crest,weight*rim*spread*exposure*(1-.67*fabric));
 }
 return w;
}

float3 waterLight(Water w,float3 n,float3 view,float3 light,float3 sky,float3 key,float flash){
 if(w.coverage+w.crest<.001)return 0;
 float3 slope=w.slope/max(.25,w.coverage);
 float3 cap=normalize(n+1.25*slope);
 float3 reflected=reflect(-view,cap);
 float3 ray=normalize(mul((float3x3)_HandWorld,reflected));
 float3 street=tex2Dlod(_StreetLight,float4(.5+.46*reflected.xy,0,.65)).rgb;
 float rim=pow(1-saturate(abs(dot(cap,view))),4);
 float3 tint=lerp(street*.52,sky*.58+.44*street,smoothstep(-.12,.65,ray.y));
 float spec=pow(saturate(dot(ray,light)),23.);
 float skylight=smoothstep(.65,.99,ray.y);
 // The street probe is a low-pass image. Resolve a bright reflection of
 // the sky opening and the opposite, focused crescent on millimetre caps.
 float3 lamp=normalize(mul(light+float3(-.48,1.47,.14),(float3x3)_HandWorld));
 float3 up=normalize(lamp-n*dot(lamp,n)+float3(.0001,0,0));
 float tilt=dot(up,slope);
 float3 offset=slope-.43*up;
 float spot=exp2(-18.*dot(offset,offset));
 float crescent=smoothstep(.45,.78,length(slope))*saturate(-tilt*1.35);
 float3 white=.35+.51*sky+.28*street+.21*key;
 float3 glint=(.16+.42*rim)*tint+(.24*skylight+.49*spec)*key;
 glint+=white*(.92*spot+.46*crescent+.13*rim);
 glint+=float3(.32,.41,.56)*flash;
 return glint*w.coverage+w.crest*(.23*sky+.29*key);
}
