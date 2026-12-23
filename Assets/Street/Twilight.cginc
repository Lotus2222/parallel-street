// Dusk is a separate lighting model. All positions here are world metres.
float _LaneDusk;
float lampPool(float3 p,float3 N,float3 bulb,float width){
    float3 r=bulb-p;
    float rr=dot(r,r);
    float cut=saturate(1-rr/(width*width));
    float front=saturate(dot(r*rsqrt(rr+.002),N));
    return cut*cut*(.203+.797*front)/(1.+rr*.048);
}
float4 eveningLight(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,
    float d,float low,float grain,float ground,float ao,float sh,int k){
    float3 twilight=float3(.474,.506,.744)+float3(.127,.145,.133)*N.y;
    twilight+=float3(.118,.031,.023)*saturate(N.z+.3*N.x);
    float daylight=saturate(dot(L,N))*sh;
    float3 last=float3(.538,.229,.143)*daylight;
    float3 amber=float3(1.,.552,.205);
    // Street lanterns, the illuminated porch and the lit ground-floor kitchens.
    float orange=lampPool(p,N,float3(1.95,3.95,10.65),8.8)*1.44+
        lampPool(p,N,float3(-1.68,2.361,35.19),8.3)*1.44+
        lampPool(p,N,float3(2.17,1.068,46.58),7.41)*1.38;
    float entry=lampPool(p,N,float3(3.09,2.016,6.6),4.2)*1.25*(1-smoothstep(2.,2.23,p.y))+
        lampPool(p,N,float3(-2.72,.183,31.38),4.3)*1.08*(1-smoothstep(.19,.45,p.y))+
        lampPool(p,N,float3(3.12,.59,25.35),4.96)*(1-smoothstep(.56,.796,p.y));
    float3 bounce=amber*orange+float3(1,.766,.48)*entry;
    if(p.z>67 && p.y< -8.5 && p.z<132){
        // Light reaches across the kerb. The two lower globes light the
        // cross paths and the broad front of the cinema lights its own stair.
        float district=lampPool(p,N,float3(-33,-10.83,81.35),9.)+
            lampPool(p,N,float3(-14,-10.83,76.38),9.4)+
            lampPool(p,N,float3(6,-10.83,82.11),9.3)+
            lampPool(p,N,float3(30,-10.83,81.61),9.)+
            lampPool(p,N,float3(47,-10.83,82.78),9.2);
        district+=lampPool(p,N,float3(-9,-12.03,102.8),7.3)+
            lampPool(p,N,float3(-27,-12.03,115.9),7.9);
        float2 delta=p.xz-float2(24.8,117);
        float3 local=float3(dot(delta,float2(.992546,-.121869)),p.y-.5,
            dot(delta,float2(.121869,.992546)));
        float3 front=float3(clamp(local.x,-6.,6.),-10.17,-14.61);
        float hall=lampPool(local,N,front,9.42);
        local.x=abs(local.x);
        hall+=lampPool(local,N,float3(9.25,-9.19,-15.37),6.23)*1.31;
        hall+=lampPool(local,N,float3(21.74,-13.31,-21.11),6.54)*1.51;
        hall+=lampPool(p,N,float3(-29.96,-13.28,125.2),5.24)*1.52;
        hall+=lampPool(p,N,float3(-9.67,-13.28,122.59),5.64)*1.71;
        hall+=lampPool(p,N,float3(-39.56,-13.28,91.78),5.45)*1.46;
        bounce+=float3(1.,.528,.179)*district*3.16+float3(1.,.549,.196)*hall*1.16;
        if(k==27 && local.x<25.23 && local.z> -26.46 && local.z< -13.3){
            float foot=max(0.,max(local.x-9.52,-local.z-25.72));
            float bed=max(abs(local.x-16.31)-5.79,abs(local.z+17.41)-2.49);
            ao*=1.-.28*(1.-smoothstep(0.,1.45,min(foot,bed)))*(1.-smoothstep(-15.48,-15.36,p.y));
        }
    }
    if(k==14){
        float cast=gridLine(uv.x/3.11,.005);
        float run=n(uv*float2(8.,.65));
        base*=1.+.206*low+.106*grain-.041*cast-.21*smoothstep(.6,.868,run);
        ao*=.65+.35*smoothstep(.01,.88,ground+low*.09);
    }
    if(k==22){
        float pits=n(uv*float2(35.,66.))*.46+n(uv*9.13)*.31+n(uv*2.21)*.23;
        float exposure=1.-smoothstep(.1,1.43,ground);
        float joint=1.-smoothstep(0.,.077,abs(frac(uv.x*.664+.5)-.5));
        float wear=smoothstep(.716,.823,pits+grain*.164+.066*exposure+.052*joint);
        base=lerp(base*(1.+low*.195+grain*.14),float3(.376,.207,.148),wear*.83);
    }
    if(k==24){
        base*=.76+.256*n(uv*float2(2.,11.))-.54*smoothstep(.649,.77,n(uv*float2(5.,46.)));
    }
    if(k==25){
        float2 track=float2((abs(p.x+6.13)-.743)*2.6,(p.z-11.74)*.61);
        float wear=1.-smoothstep(.53,1.24,length(track)+low*.45);
        base*=1.+.34*low+.21*grain-.34*wear;
    }
    if(k==5){
        twilight*=float3(.731,.802,.802);
        last*=.63;
    }
    float3 c=base*(twilight+last+bounce)*ao;
    if(abs(p.x)>2.4 && d<40. && ground<.145 && p.z<52.)c*=.84+.125*low;
    if(k==1){
        float lampLine=orange*pow(saturate(1.-abs(abs(p.x)-1.48)*.629),3.);
        c+=amber*(.118*lampLine+.035*entry)*(.85+grain+.42*low);
        c+=float3(.045,.026,.078)*saturate(E.y*-.98+1.);
        c+=.06*low+.016*grain;
    }
    if(k==3||k==15){
        float3 r=reflect(-E,N);
        float high=smoothstep(-.13,.61,r.y);
        float horizon=smoothstep(.047,.235,r.y+(n(floor(r.xz*15))-.5)*.29);
        float3 glass=lerp(float3(.937,.493,.294),float3(.311,.359,.67),high);
        c=base*float3(.53,.579,.756)+.076*float3(.5,.6,.97)+glass*horizon*(.366+.18*saturate(r.z));
        c+=.084*bounce;
    }
    if(k==16||k==21){
        float folds=n(uv*float2(15,.29))-.5;
        float3 light=base*(.93+.111*folds+.12*low);
        float turnOn=smoothstep(.0,.25,_Time.y-(p.z<8.?2.43:9.52));
        c=k==21?lerp(float3(.155,.172,.258),light,turnOn):light;
    }
    if(k==17)c=base*1.28;
    if(k==4||k==22)c+=.046*bounce+.055*saturate(dot(N,E));
    if(k==18||k==19){
        float3 west=float3(.85,.441,.29)*saturate(dot(N,normalize(float3(.96,.14,.236))));
        c=base*(float3(.408,.443,.687)+west+.18*N.y)*(.93+.12*low+.028*grain);
        if(k==19)c=base;
    }
    if(k==6)c=base*float3(.579,.505,.83)*(.9+.15*N.y);
    float3 haze=lerp(float3(.368,.308,.53),float3(.943,.515,.458),smoothstep(-22.,32.,p.y));
    if(k==6)haze=lerp(float3(.446,.329,.526),float3(.852,.423,.466),smoothstep(3.,78.,p.y));
    float a=1-exp(-max(0.,d-8.)*.00306-max(0.,d-194.)*.00226);
    c=lerp(c,haze,a*(k==19?.48:1.));
    if(k==20)c=lerp(float3(.324,.171,.23),float3(1.,.174,.106),smoothstep(.48,.56,sin(_Time.y*2.36)));
    if(k==23)c=base;
    c+=.017*float3(.94,.58,.67);
    return float4(c,1);
}
