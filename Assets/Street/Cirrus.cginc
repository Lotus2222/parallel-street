float _Aero;
// The flat bases sit at a common altitude. Overlapping turrets rise above
// that line. Use the same field from either side of the water plane.
float tuft(float2 q,float x,float y,float r){
    float2 v=q-float2(x,y);
    return (r-length(v))*1.6;
}
float3 bank(float3 sky,float2 a,float cloudScale,float shift,float aspect,float seed,float opacity){
    float2 q=a*cloudScale;
    q.x=q.x*aspect+shift;
    float x=floor(q.x*.5+.5);
    q.x-=x*2.;
    float variation=h(float2(x,seed));
    q.y-=.051*variation;
    q.x+=.19*(variation-.5);
    float2 at=q+float2(x*3.717,seed);
    float field=cloud(at*12.5);
    float grain=cloud(at*31.447);
    float2 c=q*float2(1.+.35*variation,.93+.55*h(float2(36.19,x+seed)));
    c+=float2(field-.5,grain-.5)*.053;
    float body=tuft(c,-.158,.097,.171);
    body=max(body,tuft(c,-.039,.149,.172+.073*variation));
    body=max(body,tuft(c,.146,.089,.154));
    body=max(body,tuft(c,-.335,.047,.109));
    body=max(body,tuft(c,.269,.03,.09));
    body=max(body,tuft(c,.413,.012,.052));
    body=max(body,tuft(c,-.531,.027,.061));
    body=max(body,tuft(c,.562,.023,.039));
    float base=c.y+.022-.062*c.x*c.x;
    body=min(body,base*1.33);
    float alpha=smoothstep(-.031,.027,body+.165*(field-.503)+.069*(grain-.495));
    float brightness=saturate(.19+2.51*c.y+1.37*(field-.43)+.33*(grain-.5)+.21*c.x);
    float edge=1.-smoothstep(.006,.032,body);
    float3 white=lerp(float3(.651,.774,.936),float3(1.014,1.005,1.),brightness);
    white+=.058*edge;
    return lerp(sky,white,alpha*opacity);
}
float3 morning(float3 v,float up){
    float3 sky=lerp(float3(.931,.994,.999),float3(.122,.667,.994),1.-exp(-7.76*up));
    sky=lerp(sky,float3(.023,.235,.798),1.-exp(-3.427*max(0.,up-.125)));
    float2 angle=float2(atan2(v.x,v.z),asin(min(.9999,up)));
    float t=_Time.y;
    if(up<.76){
        float3 clearSky=sky;
        sky=bank(sky,angle-float2(.04,.037),4.37,.00186*t,.671,23.41,.68);
        sky=bank(sky,angle-float2(-.04,.09),2.84,.00217*t+.552,.718,83.995,.85);
        sky=bank(sky,angle-float2(.05,.214),1.595,.00145*t-.679,.864,1.872,.993);
        sky=bank(sky,angle-float2(.03,.253),2.072,.0013*t+.258,.969,45.718,.956);
        // Cover the discontinuity of atan2 on the uphill side with a second
        // projection. Its own wrap is always outside this blend.
        if(v.z<-.414){
            float2 back=float2(atan2(-v.x,-v.z),angle.y);
            float3 rear=bank(clearSky,back-float2(.06,.046),3.17,-.0017*t,.883,16.781,.89);
            rear=bank(rear,back-float2(.08,.163),1.838,-.00162*t-.234,.937,8.681,.937);
            sky=lerp(sky,rear,smoothstep(.418,.748,-v.z));
        }
    }
    float2 w=v.xz/(up+.135)*float2(1.364,4.76);
    float wisps=cloud(w+float2(-t*.003,8.147));
    sky=lerp(sky,float3(.978,1.,1.),.327*smoothstep(.524,.814,wisps)*smoothstep(.08,.29,up));
    float r=length(v-normalize(float3(-.464,.47,1.)));
    float2 dif=angle-float2(-.4345,.403);
    float ray=atan2(dif.y,dif.x);
    float halo=exp(-6.9*r)*.477+1.29*exp(-28.*r);
    halo+=.086*exp(-6.*r)*pow(abs(cos(ray*8.)),8.);
    halo+=.59*(1.-smoothstep(.029,.034,r));
    sky+=float3(1.08,.986,.696)*halo;
    return sky;
}
