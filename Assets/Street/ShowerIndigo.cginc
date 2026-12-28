#ifndef SHOWER_INDIGO
#define SHOWER_INDIGO
// Dye-resist wave border. Move the pattern with the individual cloth strips.
float3 ssNoren(float2 tag,float3 p,float3 N,float3 V,float3 dye){
    float2 uv=float2(frac(tag.x)*4.,tag.y);
    float2 q=(uv-float2(.5,.435))*float2(1.,1.35);
    float r=length(q);
    float sun=1.-smoothstep(.173,.184,length(q+float2(0,.052)));
    float outline=1.-smoothstep(.007,.021,abs(r-.303));
    float rim=1.-smoothstep(.004,.013,abs(r-.271));
    float stream=saturate((.24-length(q))/.013)*smoothstep(.033,.068,q.y);
    float water=sin(119.*q.y+1.13*sin(17.*q.x+9.*q.y));
    sun=lerp(sun,smoothstep(.0,.42,water),stream);
    float symbol=abs(p.z-3.36)<.192?max(max(rim,outline),sun):0.;
    float2 f=uv*float2(3.,5.);
    float2 cell=frac(f+float2(.5*floor(f.y),0.))-float2(.5,1.);
    float d=length(cell);
    float wave=smoothstep(.79,.83,uv.y)*(1.-smoothstep(.57,.60,d))*smoothstep(.54,.83,cos(41.*d));
    float hem=min(min(uv.x,1.-uv.x)*.745,min(uv.y,1.-uv.y));
    float seam=1.-smoothstep(.001,.005,abs(hem-.019));
    float cloth=ssNoise(uv*float2(103.,251.))*.233+ssNoise(uv*float2(342.,47.))*.121;
    float3 col=lerp(dye,float3(.971,.873,.631),max(symbol,max(wave*.391,seam*.34)));
    float bend=.66+.32*abs(dot(N,V))+.177*N.y+.23*N.z;
    return col*bend*(.752+cloth+.093*ssNoise(uv*5.));
}
float3 ssPaperLight(float3 p,float grade,float3 n){
    float3 at=p.x>0?float3(3.18,2.056,4.45):
        (p.z<0?float3(-5.08,2.773,-7.69):p.z<13?float3(-4.68,1.808,5.71):
            p.z<25?float3(-4.06,.757,20.31):float3(-5.36,-.013,31.01));
    float z=p.z<0?-11.5:p.z<15.?11.74:p.z<24.?18.2:p.z<34.?29.64:p.z<42.?38.7:p.z<49.?46.82:50.86;
    float3 stone=float3(sign(p.x)*2.795,(z<30.?.99:1.235)-.072*z,z);
    float3 v=at-p,u=stone-p;
    float fire=(.277+.723*saturate(dot(n,v)*.876))/ (1.+4.5*dot(v,v));
    fire+=.61*(.341+.659*saturate(dot(n,u)))/(1.+9.*dot(u,u));
    fire+=.046*exp(-abs(abs(p.x)-4.06)*2.1-abs(grade-1.56));
    return float3(1.,.52,.169)*fire;
}
#endif

