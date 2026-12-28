// An inclined ring plane and a shaded sphere share a tangent frame on the sky.
// Test the depth of the disc before shading the rings crossing the planet.
float3 orbitSky(float3 v,float up){
    float3 blue=lerp(float3(1.,.898,.737),float3(.198,.531,.749),1.-exp(-5.23*up));
    blue=lerp(blue,float3(.076,.219,.444),smoothstep(.238,.95,up));
    float back=pow(saturate(dot(v,normalize(float3(-.495,1.,-.725)))),5.);
    blue+=back*float3(.46,.246,.093);
    // High-altitude vapour trails beyond the fair (angular width in sky space).
    float3 sky=blue;
    float2 jet=v.xy/max(v.z,.001);
    float wake=jet.y-.299*jet.x-.415;
    float fade=step(.01,v.z)*smoothstep(-1.11,-.19,jet.x)*(1.-smoothstep(.62,.92,jet.x));
    sky+=float3(.23,.197,.167)*fade*(1.-smoothstep(.0006,.0031+.002*saturate(.2-jet.x),abs(wake)));
    sky+=float3(.135,.119,.099)*fade*(1.-smoothstep(.0006,.0032,abs(wake-.006)));
    float3 axis=normalize(float3(.129,.475,1));
    float3 right=normalize(cross(float3(0,1,0),axis));
    if(dot(v,axis)>.91){
        float2 q=float2(dot(v,right),dot(v,cross(axis,right)))/(.056*dot(v,axis));
        q=mul(float2x2(.937,.349,-.349,.937),q);
        float r=length(q);
        float z=sqrt(saturate(1.-r*r));
        float3 N=float3(q,z);
        float3 sun=normalize(float3(-.66,.63,.33));
        float side=smoothstep(-.54,.57,dot(N,sun));
        float latitude=dot(N,float3(0,.962,.272));
        float clouds=.52*n(float2(latitude*15.3,q.x*.817))+.31*n(float2(latitude*42.1,q.x*.679))+.17*n(float2(latitude*82.,q.x*2.7));
        float3 dusk=lerp(float3(.718,.278,.237),float3(.992,.749,.44),clouds);
        float3 planet=lerp(float3(.323,.419,.561),dusk,side);
        planet+=.17*float3(1.,.856,.596)*smoothstep(.46,.934,side);
        planet+=float3(.258,.246,.116)*pow(1.-z,2.)*side;
        planet=lerp(planet,blue,.209+.368*(1.-side));
        sky=lerp(sky,planet,1.-smoothstep(.985,1.012,r));
        float2 disc=float2(q.x,q.y/.253);
        float ringR=length(disc);
        float ringZ=-.967*disc.y;
        float stripe=smoothstep(1.138,1.331,ringR)*(1.-smoothstep(1.797,1.865,ringR));
        stripe*=.49+.24*smoothstep(1.33,1.413,ringR)+.13*cos(54.*ringR);
        stripe+=.726*smoothstep(1.88,1.919,ringR)*(1.-smoothstep(1.961,1.997,ringR));
        stripe+=.42*smoothstep(2.02,2.035,ringR)*(1.-smoothstep(2.045,2.066,ringR));
        float3 toRing=float3(q,ringZ);
        float shade=smoothstep(.918,1.074,length(toRing+sun*max(0.,-dot(toRing,sun))));
        float3 ring=lerp(float3(.654,.516,.433),float3(1.,.917,.678),shade);
        sky=lerp(sky,ring,saturate(stripe)*(r>1.||ringZ>z?1.:0.));
    }
    float2 u=v.xz/(up+.162)*float2(1.59,2.694)+float2(5.36-.0027*_Time.y,19.975);
    float c=cloud(u),f=cloud(u*2.343+c*.45);
    float detail=c*.817+.183*f;
    float base=.426+.234*smoothstep(.146,.517,up)+.216*smoothstep(.913,.994,dot(axis,v));
    float mask=smoothstep(base-.028,base+.067,detail)*smoothstep(.004,.09,up);
    float light=saturate(.67+3.862*(c-cloud(u+float2(-.113,.092)))+.65*(up-.091));
    float3 cloudColor=lerp(float3(.697,.806,.791),float3(1.04,1.002,.852),light);
    return lerp(sky,cloudColor,mask*.973);
}
