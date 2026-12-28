// The tunnel has no solar illumination. Each light pool is anchored to a
// fixture in PumpStreet; radii, spacing and offsets here are in metres.
sampler2D _ShaftPrint;
float3 pumpBulb(float3 surface,float3 toLamp,float3 N,float3 E,float3 tint,float hardness,float radius){
    float d2=dot(toLamp,toLamp)+.027;
    float3 ray=toLamp*rsqrt(d2);
    float diffuse=saturate(.14+.86*dot(ray,N));
    float spec=pow(saturate(dot(N,normalize(E+ray))),24.);
    return Fixture(surface+toLamp)*tint*(.126+diffuse+spec*hardness)/(1.+radius*d2);
}
float4 inShaft(v2f i){
    float3 p=i.wp,normal=normalize(i.n);
    float3 E=_WorldSpaceCameraPos-p;
    float dist=max(.001,length(E)); E/=dist;
    float3 N=dot(normal,E)<0?-normal:normal;
    int k=(int)(i.kind.x+.2);
    float y=p.y+.072*p.z;
    float upwards=saturate(N.y);
    float a=abs(p.x);
    float street=(1.-smoothstep(39.,46.,p.z))*(1.-smoothstep(4.7,8.3,a));
    float edge=1.-saturate(dot(N,E));edge*=edge;
    float2 uv=abs(N.y)>.69?p.xz:float2(abs(N.x)>.69?p.z:p.x,p.y);
    float3 albedo=i.col.rgb;
    float2 tc=float2((i.kind.x-220.)/.75,i.kind.y);
    float4 grain=tex2D(_Aggregate,uv*.57);
    float pits=tex2D(_Aggregate,uv*2.12).a;
    float3 freckle=tex2D(_Aggregate,(uv.yx+4.)*.156).rgb;
    float run=n(uv*float2(7.6,.51)+.52*grain.z);
    float stains=n(uv*float2(1.85,.91)+freckle.bb*.21);
    float coat=stains*.42+run*.16+.27*grain.b+.15*freckle.y;
    float chip=smoothstep(.56,.633,coat+.056*(pits-.5));
    float rough=(grain.b-.5)*.44+(pits-.5)*.31+(stains-.5)*.40;
    bool floorPanel=(k==0||k==1)&&upwards>.65&&abs(y)<.069;
    bool stoneWall=k==214;
    bool grime=k==212||k==213||k==215||k==216||k==4||k==190||k==191;
    if(k==220){
        albedo=tex2D(_ShaftPrint,tc).rgb*(.83+.24*freckle.x+rough*.53);
        albedo=lerp(albedo,float3(.22,.14,.083),chip*.29);
    }else if(floorPanel){
        float metal=saturate(step(38.5,p.z)+step(1.655,a));
        float2 st=float2(p.x/(metal>.5?.835:1.67),p.z/1.375);
        float2 seam=abs(frac(st+.5)-.5);
        float aa=smoothstep(.0,.055,min(seam.x,seam.y));
        float holes=length((seam-.065)*float2(1.,1.45));
        float bolt=1.-smoothstep(.014,.023,holes);
        albedo=lerp(float3(.389,.39,.363),float3(.242,.256,.251),metal);
        albedo*=.78+rough+.156*aa+.048*h(floor(st));
        albedo*=1.-.4*max(gridLine(st.x,.009),gridLine(st.y,.013))+.32*bolt;
        albedo*=1.-.28*smoothstep(1.41,2.97,a)-.18*chip;
        if(abs(a-1.825)<.11||metal>.5&&p.z>38.5&&a<1.38){
            float2 grid=p.xz*float2(26.,8.1);
            albedo*=.28+.85*max(gridLine(grid.x,.137),gridLine(grid.y,.116));
        }
        if(abs(a-1.51)<.043&&stains+.37*grain.r>.55)albedo=lerp(albedo,float3(.69,.465,.152),.73);
        if(p.z>38.49&&p.z<38.93&&a<1.64)albedo=lerp(albedo,float3(.777,.508,.121),step(.5,frac(2.1*p.x+1.7*p.z))*.68);
        float damp=smoothstep(.51,.637,stains*.78+.22*grain.r);
        albedo*=1.-.28*damp;
        N=normalize(N+float3(grain.g-.5,0,grain.r-.5)*.145);
    }else if(stoneWall){
        float2 joint=uv/float2(2.4,1.69);
        float line0=max(gridLine(joint.x,.004),gridLine(joint.y,.006));
        albedo*=.884+rough+.15*freckle.z+.179*(run-.45)-.246*line0;
        float seep=stains*.46+run*.26+freckle.x*.28;
        float tide=saturate(1.49-y+1.91*(seep-.5))*street;
        albedo*=lerp(float3(.969,1.,.957),float3(.50,.544,.467),saturate(tide*.72+.57*chip));
        albedo+=float3(.066,.073,.062)*smoothstep(.525,.625,seep)*(1.-tide);
    }else if(grime){
        float r0=smoothstep(.38,.73,coat+(k==213?.11:k==215?.021:-.068));
        float3 rust=lerp(float3(.111,.093,.075),float3(.453,.284,.185),saturate(grain.z*1.28+rough));
        albedo=lerp(albedo,dot(albedo,float3(.303,.59,.107)).xxx,k==215?.18:.31);
        albedo=lerp(albedo,rust,(k==215?chip:r0)*.72);
        albedo*=.994+rough*.87;
        N=normalize(N+.093*(grain.rgb-.5));
    }else if(k!=218&&k!=219)albedo*=1.+rough*.51;
    float shine=(grime||k==144||k==219?1.8:floorPanel?.69:.15)+.48*edge;
    // The gallery has pools of green-white light. Domestic bulbs barely reach the kerb.
    float headroom=smoothstep(3.,37.,p.y);
    float basin=1.-street;
    float depth=smoothstep(1.,44.,-p.y);
    float roofDark=street*smoothstep(3.05,6.1,y);
    float3 light=float3(.193,.227,.217)*(.76+.38*upwards+.065*N.x)*(1.-.71*roofDark);
    float3 key=normalize(float3(-.38,.88,-.29));
    light+=basin*(.245+.755*saturate(dot(N,key)))*float3(.414,.488,.502)*(.71+.78*headroom);
    light+=edge*float3(.113,.161,.167)*(.36+.64*basin);
    if(p.z<54.&&a<9.){
        float z=clamp(round((p.z-4.)/11.)*11.+4.,-7.,37.);
        float3 ray0=float3(0,4.47-.072*z,z)-p;
        float cone=1.-smoothstep(1.0,3.41,length(ray0.xz)-max(0.,ray0.y)*.19);
        float down=1.-smoothstep(-.15,1.,-ray0.y);
        float level=z>24.&&z<30.?.24:z>10.&&z<18.?.76:1.;
        light+=pumpBulb(p,ray0,N,E,float3(1.94,2.21,2.005),shine,.145)*down*level*(.15+.85*cone);
        float zL=clamp(round((p.z-.9)/11.)*11.+.9,-10.1,33.9);
        float zR=clamp(round((p.z-3.45)/11.)*11.+3.45,-7.55,36.45);
        float3 fromL=float3(-3.17,2.61-.072*zL,zL)-p;
        float3 fromR=float3(3.17,2.61-.072*zR,zR)-p;
        float leftOn=abs(zL-11.9)<1.||zL<-4.?.065:1.;
        float rightOn=abs(zR-25.45)<1.||abs(zR-14.45)<1.?.083:1.;
        float3 lampL=abs(zL-22.9)<1.?float3(1.105,1.31,1.23):float3(1.636,1.123,.656);
        float3 lampR=zR>30.?float3(.981,1.19,1.11):float3(1.889,1.29,.73);
        light+=pumpBulb(p,fromL,N,E,lampL,shine,.994)*leftOn*(1.-smoothstep(.25,1.21,-fromL.y));
        light+=pumpBulb(p,fromR,N,E,lampR,shine,.914)*rightOn*(1.-smoothstep(.25,1.21,-fromR.y));
        float v=clamp(round((p.z-9.)/22.)*22.+9.,-13.,31.);
        light+=pumpBulb(p,float3(-1.652,5.65-.072*v,v)-p,N,E,float3(.94,1.318,1.25),shine,.173);
        light+=pumpBulb(p,float3(0,6.,-14.)-p,N,E,float3(.576,.649,.619),shine,.143);
        light+=pumpBulb(p,float3(p.x>0?3.1:-3.1,-1.72,50.65)-p,N,E,float3(.923,1.057,1.04),shine,.421);
        light+=float3(.394,.51,.55)*saturate(.38+N.z*.62)*smoothstep(28.,46.,p.z);
    }
    float dy=abs(round((p.y-2.)/8.)*8.+2.-p.y);
    light+=basin*exp(-.8*dy)*float3(.235,.187,.127)*smoothstep(52.,69.,p.z);
    light+=pumpBulb(p,float3(5,11,74)-p,N,E,float3(1.25,1.161,.869),shine,.048);
    float occ=_HasBakes>.5?obstruction(p,N):0.;
    float3 c=albedo*light*(1.-occ*.944);
    c+=edge*shine*float3(.033,.045,.055);
    c*=1.-.291*street*(1.-smoothstep(.0,.76,y))*smoothstep(2.314,3.5,a);
    if(floorPanel){
        float2 b=p.xz-float2(2.453,4.57);
        c*=1.-.38*exp(-dot(b*float2(3.,1.29),b*float2(3.,1.29)));
        c+=.103*edge*light*smoothstep(.395,.66,stains);
    }
    if(k==218){
        bool ceiling=a<.6&&y>3.95&&p.z<38.;
        bool doorway=abs(a-3.17)<.27&&p.z<38.&&abs(y-2.61)<.4;
        bool leftSide=p.x<0.;
        bool off=leftSide?(p.z< -4.||abs(p.z-11.9)<1.):(abs(p.z-14.45)<1.||abs(p.z-25.45)<1.);
        bool pale=leftSide?abs(p.z-22.9)<1.:p.z>30.;
        c=lerp(i.col.rgb,dot(i.col.rgb,float3(.3,.59,.11)).xxx,.28)*(1.07+.064*run);
        if(ceiling)c=float3(.901,1.,.912)*(abs(p.z-26.)<1.?.31:1.06);
        if(doorway)c=off?float3(.112,.126,.108):pale?float3(.786,.934,.879):float3(1.04,.815,.533);
        if(abs(p.z-50.65)<.5&&a<3.6)c=float3(.796,.928,.919);
    }
    if(k==145||k==194)c=i.col.rgb*.9;
    if(k==219){
        float3 tint=lerp(albedo,dot(albedo,float3(.3,.59,.11)).xxx,.37);
        c=tint*(.75+.24*stains+.12*run)+.073*edge;
        c*=1.-.45*roofDark;
        if(street>.5&&y<2.42&&a>3.1)c*=.68;
    }
    if(k==218||k==219||k==145)c*=Fixture(p);
    if(k==221)c=albedo*(.74+.37*upwards);
    c*=1.-depth*(k==218?.58:k==219?.85:.97);
    float3 air=lerp(float3(.208,.264,.276),float3(.648,.687,.674),smoothstep(9.,85.,p.y));
    air=lerp(air,float3(.017,.025,.029),depth);
    float fog=1.-exp(-(.0097+.006*depth)*max(0.,dist-3.)-.004*max(dist-40.,0.));
    fog*=k==218?.62:1.;
    c=lerp(c,lerp(float3(.102,.133,.124),air,smoothstep(31.,62.,p.z)),fog);
    return float4(c,1);
}
