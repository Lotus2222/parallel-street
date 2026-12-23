// Cut out a single grainy monochrome eye against an overexposed summer sky.
// q is in units of half an eye width in the tangent plane of the view.
float _Noon,_StreetBlink;
float3 pastedEye(float2 q,float3 sky){
    q.y+=.024*q.x;
    float2 grainID=floor(q*162.);
    float grit=h(grainID)-.5;
    float rough=.014*(n(q*68.)-.5)+.005*grit;
    float x=q.x;
    float ax=abs(x);
    float rim=pow(saturate(1.-x*x),.69);
    float bottom=-.268*rim-.016*sin(3.*x)+.013+.037*x;
    float top=.359*rim+.019*sin(4.*x)+.025*x;
    float time=frac((_Noon+2.5)/13.5)*13.5;
    float blink=smoothstep(9.04,9.22,time)*(1.-smoothstep(9.29,9.61,time));
    blink=max(blink,smoothstep(0.,.36,_StreetBlink));
    top=lerp(top,bottom+.003,blink);
    float y=q.y, delta=top-y, shelf=y-bottom;
    float mask=min(min(delta+.088,shelf+.085),1.-ax);
    float lashes=0.;
    if(ax<.98&&delta<.016){
        float u=42.*(x+1.34*(delta+.02)*x+.52*delta*delta)+.48*n(23.*x+.7);
        float fall=.063+.187*h(floor(u)+.589);
        lashes=saturate(1.-4.8*abs(frac(u)-.5))*(1.-smoothstep(.018,fall,-delta))*rim;
    }
    if(mask+rough<-.015&&lashes<.21)return sky;
    float shade=.078*n(q*31.)+.13*n(q*81.)+.081*n(q*7.)-.113;
    float crease=1.-smoothstep(.003,.021,abs(delta+.104+.014*sin(5.*x)+rough));
    float skin=.56+.22*smoothstep(0.,.181,abs(delta))-.39*crease-.16*exp(-26.*abs(shelf+.025));
    float3 tint=skin+shade-.12*ax;
    if(delta>0&&shelf>0&&ax<1.){
        float sclera=.995-.42*pow(ax,2.6)-.16*exp(-15.*shelf);
        float vessel=n(float2(x*9.,y*156.+4.*n(q*18.)));
        sclera-=(.15*smoothstep(.69,.96,vessel)+.28*exp(-15.*(x+.826)*(x+.826)))*smoothstep(.46,1.,ax);
        float2 p=q-float2(.054*sin(_Noon*.36)-.112*(smoothstep(12.,12.24,time)-smoothstep(12.69,12.89,time)),.039-.031*blink);
        float r=length(p), a=atan2(p.y,p.x);
        float rays=n(float2(a*61.,r*16.))*.41+n(float2(a*24.,r*9.))*.39+.2*n(float2(a*132.,r*5.));
        float iris=.19+.56*(rays-.36)+.124*sin(71.*r+rays*7.)+.38*max(0.,-p.y);
        iris*=1.-.87*smoothstep(.266,.331,r+.012*rays);
        iris=lerp(.015,iris,smoothstep(.154,.169,r+.021*rays));
        float val=lerp(iris,sclera,smoothstep(.331,.355,r+rough));
        val*=.33+.67*smoothstep(.012,.159,delta);
        val+=.151*exp(-9.*length(p-float2(-.146,.134)));
        float2 glint=abs(p-float2(-.134,.091));
        val+=.983*(1.-smoothstep(.035,.042,max(glint.x*.87,glint.y*1.26)));
        val+=.902*(1.-smoothstep(.012,.021,length(p-float2(-.047,.079))));
        val+=.54*(1.-smoothstep(.003,.015,abs(shelf-.018)))*smoothstep(.25,.58,n(q*41.));
        tint=val+shade*.5;
    }
    float liner=1.-smoothstep(.018,.064,abs(delta+.012+.28*rough));
    tint=lerp(tint,.012,liner*.98);
    float edge=1.-smoothstep(.004,.011,abs(shelf+rough));
    float paper=smoothstep(-.018,-.008,mask+rough)-smoothstep(-.007,.003,mask+rough);
    tint=lerp(tint,.06,.71*edge);
    tint=tint*float3(.994,.986,.948)+.154*grit+.025*step(.5,frac(q.y*111.));
    tint=lerp(tint,float3(.946,.959,.91),paper);
    float3 result=lerp(sky,tint,smoothstep(-.019,-.011,mask+rough));
    return lerp(result,.021,saturate(lashes*1.61));
}
float3 overhead(float3 v,float up){
    float3 sky=lerp(float3(.706,.878,.998),float3(.063,.427,.989),1.-exp(-5.3*up));
    sky=lerp(sky,float3(.023,.137,.665),smoothstep(.11,.89,up));
    float2 q=v.xz/(.15+up)*float2(1.71,2.362)+float2(10.74-_Noon*.0062,67.11);
    float f=cloud(q),g=cloud(q+.073);
    float c=smoothstep(.486,.578,f-.022*up);
    float3 puffs=lerp(float3(.699,.772,.915),float3(1.115,1.089,1.046),saturate(.59+2.9*(f-g)+.5*(f-.5)));
    sky=lerp(sky,puffs,c*smoothstep(.002,.088,up));
    if(v.z>.68){
        float2 uv=v.xy/v.z;
        float2 eyeCoord=(uv-float2(.006,.382))/.222;
        if(abs(eyeCoord.x)<1.07&&abs(eyeCoord.y)<.699)sky=pastedEye(eyeCoord,sky);
    }
    return sky;
}
