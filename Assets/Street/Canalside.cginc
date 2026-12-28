// No sun contribution. The glazing, stone, water and foliage belong to the night.
float4 _CanalLights[7];
float porchLight(float3 p,float3 N,float3 src,float range){
 float3 a=src-p;
 float dist2=dot(a,a),cut=saturate(1.-dist2/(range*range));
 return Fixture(src)*cut*cut*(.067+.933*saturate(dot(a*rsqrt(dist2+.003),N)))/(1.+dist2*.139);
}
float gasLamp(float3 p,float3 N,float3 E,float3 src,float scale,inout float flare,inout float glint){
 float3 a=src-p;
 float d=dot(a,a),cut=saturate(1.-d/(scale*scale));
 float3 unit=a*rsqrt(d+.0004);
 float lit=saturate(dot(unit,N));
 float down=1.-smoothstep(-.41,1.7,p.y-src.y);
 float power=Fixture(src);
 float falloff=power*cut*cut/(1.+.285*d);
 float yf=dot(E,src-_WorldSpaceCameraPos);
 float3 off=src-_WorldSpaceCameraPos-yf*E;
 float extent=length(off);
 if(yf<0.&&dot(a,E)>-.08)
    flare+=power*(exp(-extent*3.89)*.293+.092*exp(-extent*1.019));
 glint+=falloff*pow(saturate(dot(reflect(-E,N),unit)),12.);
 return (lit+.124)*falloff*(1.17+down*3.67);
}
float3 midnightCanal(float3 p,float2 uv,float3 E){
 float2 q=p.xz*float2(1.84,6.41);
 float t=_Time.y;
 float a=n(q+float2(.28*t,.31*t))-.5;
 float b=n(q*.481-float2(t*.116,t*.163))-.5;
 float c=n(q*2.93+float2(-.46*t,.18*t))-.5;
 float2 wobble=float2(.014*a+.0041*c,.037*b+.018*a+.009*c);
 float2 st=saturate(uv+wobble);
 float3 view=tex2Dlod(_WaterImage,float4(st,0,.31+.74*abs(a))).rgb;
 float3 body=float3(.012,.032,.04)+.008*a;
 float2 slope=(p.xz-_WorldSpaceCameraPos.xz);
 float fresnel=pow(1.-saturate(abs(E.y)),2.);
 float3 water=lerp(body,view*float3(.844,.898,.91),.564+.374*fresnel);
 float4 source=p.x>13.?_CanalLights[5]:(p.x< -16.?_CanalLights[6]:_CanalLights[4]);
 float at=lerp(_WorldSpaceCameraPos.x,source.x,slope.y/max(.1,source.z-_WorldSpaceCameraPos.z));
 float sheen=abs(p.x-at+.49*a+.23*b);
 water+=Fixture(source.xyz)*float3(.711,.607,.348)*exp(-sheen*3.574)*smoothstep(.006,.429,.67*a+b+.44*c)
    *smoothstep(59.,73.,p.z)*(1.-smoothstep(79.,81.6,p.z));
 water*=.61+.39*smoothstep(.0,1.4,81.4-p.z);
 return water;
}
float4 canalNight(v2f i){
 float3 p=i.wp,N=normalize(i.n),delta=_WorldSpaceCameraPos-p;
 float d=length(delta);
 float3 E=delta/max(.001,d);
 int k=int(i.kind.x+.1);
 if(dot(E,N)<0.)N=-N;
 float3 base=i.col.rgb;
 float2 uv=abs(N.y)>.66?p.xz:float2(abs(N.x)>.7?p.z:p.x,p.y);
 float3 ivoryLight=float3(1.,.789,.462);
 float flare=0.,glint=0.;
 float lamps=0.;
 // Use the real height of the burners over each stretch of descending pavement.
 [unroll]for(int l=0;l<7;l++){
    float4 light=_CanalLights[l];
    lamps+=gasLamp(p,N,E,light.xyz,light.w,flare,glint);
 }
 float entry=porchLight(p,N,float3(3.379,2.314,4.57),4.2)*1.14+
     porchLight(p,N,float3(-5.68,2.869,8.29),4.6)*.77+
     porchLight(p,N,float3(-3.754,.496,31.93),3.46)*.62+
     porchLight(p,N,float3(.76,-5.768,87.296),3.927)*.854;
 float3 fire=ivoryLight*lamps+float3(.973,.649,.302)*entry;
 float3 ambient=float3(.123,.171,.215)+float3(.062,.074,.107)*N.y;
 ambient*=1.-.195*smoothstep(37.,96.,p.z);
 float rim=pow(saturate(1.-dot(E,N)),3.);
 float broad=n(uv*1.673)-.5,fine=n(uv*17.48)-.5;
 float grain=h(floor(uv*223.6))-.5;
 float close=1.-smoothstep(8.,46.,d);
 float ao=_HasBakes>.5&&_Survey<.5?saturate(1.-.63*obstruction(p,N)):1.;
 if(k==1){
    float2 q=p.xz/float2(.303,.191);
    q.x+=floor(q.y)*.5;
    float seed=h(floor(q));
    float2 st=abs(frac(q)-.5);
    float l=length(pow(st*2.,4.));
    float gutter=saturate(1.-smoothstep(.71,1.,l))*close;
    float cracks=saturate(1.-.71*max(gridLine(q.x,.024),gridLine(q.y,.034)));
    base=float3(.401,.426,.447)*(.892+.248*seed+.244*fine+.151*broad+.084*grain);
    base*=(.866+.167*gutter)*cracks;
    glint*=.57+.65*seed+.323*fine;
    ao*=1.-.27*smoothstep(1.81,2.07,abs(p.x));
 }else if(k==158||k==2){
    float2 q=uv/float2(.272,.089);
    q.x+=floor(q.y)*.5;
    base*=1.+(h(floor(q))-.5)*.247+.163*broad+.135*fine;
    base+=.079*max(gridLine(q.x,.035),gridLine(q.y,.069));
 }else if(k==0||k==140||k==141||k==156){
    float drip=n(uv*float2(6.71,.514))-.5;
    base*=1.+.17*broad+.147*fine+.124*grain*close+.122*drip;
    if(abs(N.y)>.91){
        float2 tile=uv/float2(.497,.689);
        tile.y+=floor(tile.x)*.5;
        base*=.918-.196*max(gridLine(tile.x,.015),gridLine(tile.y,.018))+.136*(h(floor(tile))-.5);
    }
 }else if(k==147){
    base*=.813+.36*n(uv*float2(19.13,7.14))-.188*gridLine(p.y/.184,.056);
 }else if(k==142){
    base*=.859+.266*n(uv*float2(18.,1.8))-.163*gridLine(uv.x/.135,.019);
 }
 float3 col=base*(ambient+fire)*ao;
 if(k==5||k==151||k==155){
    col=base*(float3(.121,.181,.169)*(.812+.42*N.y)+fire*.48)*ao;
    col+=float3(.005,.01,.009);
 }
 if(k==144||k==3){
    float3 ref=reflect(-E,N);
    float soft=smoothstep(-.036,.57,ref.y+n(floor(ref.xz*12))*.258);
    col=float3(.018,.03,.042)+float3(.071,.091,.125)*soft;
    col+=fire*.114+.035*rim+.56*glint*ivoryLight;
 }
 if(k==145||k==154){
    float net=n(uv*float2(18.42,.76))-.5;
    col=base*(.914+.23*net+.048*fine+.066*rim);
 }
 if(k==241)col=float3(1.,.963,.786)+.043*grain+.064*N.y;
 if(k==145||k==154||k==241)col*=Fixture(p);
 if(k==1||k==0||k==156)col+=ivoryLight*glint*.672+float3(.015,.017,.023)*rim;
 if(k==4||k==143||k==146||k==153||k==147)col+=ivoryLight*glint*.887+rim*float3(.048,.056,.071);
 // Keep the silhouette continuous. Distance fades toward the dark tree line.
 float farFog=1.-exp(-max(0.,d-28.)*.00391-max(0.,d-91.)*.0082);
 col=lerp(col,float3(.064,.098,.131),farFog*(k==145||k==241?.364:1.));
 col+=float3(1.,.784,.451)*flare*(1.-saturate(col));
 return float4(col,1.);
}
