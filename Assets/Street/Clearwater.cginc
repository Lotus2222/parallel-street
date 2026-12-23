float _Aero;
float3 dayGlass(float3 r){
    float3 sky=lerp(float3(.949,1.,1.),float3(.033,.455,.996),smoothstep(-.048,.68,r.y));
    sky+=.44*smoothstep(.534,.77,n(r.zx*15.+r.y*7.));
    float3 land=lerp(float3(.46,.722,.101),float3(.217,.497,.583),smoothstep(.0,.494,-r.y));
    return lerp(land,sky,smoothstep(-.017,.013,r.y));
}
float3 inlet(float3 p,float3 E,float2 screen,float d){
    float2 q=p.xz*float2(.617,3.548);
    float2 shift=_Time.y*float2(.219,.456);
    float2 w=float2(n(q+shift),n(q*1.677-shift*1.263))-.5;
    w+=.39*float2(n(q*3.79-shift*2.72),n(q*5.44+shift*1.72))-.195;
    float2 uv=clamp(screen+float2(.013,.049)*w,.002,.998);
    float3 scene=tex2Dlod(_WaterImage,float4(uv,0,.0+.84*abs(w.y))).rgb;
    float light=smoothstep(.42,.603,w.x+.236*w.y);
    float3 depth=lerp(float3(.027,.404,.796),float3(.016,.872,.881),smoothstep(.05,.439,E.y));
    float3 col=lerp(depth,scene*float3(.764,.961,1.061),.284+.39*pow(saturate(1.-E.y),4.));
    float2 bed=p.xz*.732;
    float ripple=n(bed+shift*.32+n(bed*2.+_Time.y*.152));
    col+=float3(.143,.192,.116)*pow(saturate(1.-abs(ripple-.564)*6.1),3.)*smoothstep(.18,.78,E.y);
    col+=.074*w.x+float3(.709,.701,.604)*light*(.32+.769*saturate(E.x+.29));
    return col;
}
float4 clearwater(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float d,float low,float grain,float ground,float sh,int k){
    float direct=pow(saturate(dot(N,L)),.91)*sh;
    float up=saturate(N.y),down=saturate(-N.y);
    float3 R=reflect(-E,N);
    float fres=pow(1.-saturate(dot(E,N)),3.);
    float onLane=(1.-smoothstep(51.4,54.,p.z))*(1.-smoothstep(7.,13.,abs(p.x)));
    float edge=smoothstep(1.69,3.84,abs(p.x))*onLane;
    float curb=(1.-smoothstep(.021,.718,abs(ground)))*edge;
    float3 amb=float3(.475,.601,.691)+.138*up-.173*down;
    amb+=float3(.068,.085,.012)*edge*(1.-up);
    float3 light=amb+float3(.778,.674,.504)*direct;
    if(k==1){
        float2 cell=p.xz/float2(1.009,1.298);
        cell.y+=.5*frac(floor(cell.x)*.5)*2.;
        float seams=max(gridLine(cell.x,.008),gridLine(cell.y,.007));
        float lane=smoothstep(1.638,1.66,abs(p.x));
        base=lerp(float3(.728,.756,.711),float3(.598,.727,.692),lane);
        base*=1.-.287*seams+.097*(h(floor(cell))-.5)+.113*low+.116*grain;
        base+=.134*gridLine(abs(p.x)-.715,.014)*lane;
    }
    if(k==0&&up>.89&&onLane>.8&&abs(ground)<.03&&abs(p.x)>2.335)
        base=float3(.727,.815,.741)*(1.-.31*gridLine(p.z/.568,.014));
    if(k==0||k==2||k==90)base*=1.+.12*low+.108*grain;
    if(k==93){
        float2 st=uv*10.44;
        float seams=max(gridLine(st.x,.054),gridLine(st.y,.054));
        base=lerp(base*(1.+.24*(h(floor(st))-.5)+.077*low),float3(.779,.929,.955),.699*seams);
    }
    if(k==94){
        float2 st=uv*float2(1.293,1.81);
        base*=1.-.229*max(gridLine(st.x,.019),gridLine(st.y,.026))+.103*grain+.063*low;
    }
    if(k==101){
        float2 st=abs(N.y)>.67?p.zx:p.yx;
        base*=1.+.281*(n(st*float2(63.,1.19))-.5)+.149*low-.161*gridLine(st.x/.173,.036);
    }
    float3 col=base*light;
    if(k==70||k==4||k==91||k==92||k==93||k==98||k==105){
        float spec=pow(saturate(dot(R,L)),k==70?63.:155.)*sh;
        float3 env=dayGlass(R);
        if(k==70||k==93)col+=env*(.068+.206*fres)+.633*spec;
        if(k==4)col=lerp(col,env*(.62+.281*sh),.049+.45*smoothstep(.402,.695,base.r))+.547*spec;
        if(k==91||k==105){
            float2 view=float2(atan2(R.z,R.x)*2.88,R.y*4.11);
            float roof=h(floor(view.xx)+33.)*.302;
            float stripe=1.-smoothstep(.114,.296,abs(frac(view.y)-.476));
            float3 shade=lerp(float3(.667,.832,.819),float3(.177,.407,.583),stripe);
            float3 refl=lerp(shade,env,smoothstep(roof,roof+.037,R.y));
            col=base*(.45+.29*sh)+refl*(.294+.353*fres)+float3(.016,.187,.213)*smoothstep(-.253,.513,R.y);
            col+=.39*spec;
            if(k==105)col=base*.526+env*.362+.172*saturate(N.y)+.037*low;
        }
        if(k==92||k==98){
            float v=saturate(N.y*.73+.5);
            float glow=pow(saturate(dot(R,normalize(float3(-.43,.74,.98)))),26.);
            col=base*(.681+.435*smoothstep(.413,.99,-N.y+.29)+.262*sh);
            col+=float3(.09,.26,.163)*(1.-v)+env*(.077+.262*fres);
            col=lerp(col,float3(.901,1.,1.),(.22+.452*v)*smoothstep(.606,.655,v));
            col+=glow*.309+spec*.71;
            if(k==98)col+=float3(.034,.151,.067);
        }
    }
    if(k==95||k==102){
        float2 g=p.xz;
        float tufts=n(g*2.24)+n(g*7.17)*.43-.715;
        float variation=n(g*.047)+.54*n(g*.14)+.28*n(g*.392)-.91;
        float wind=n(g*float2(.112,.36)+float2(_Time.y*.187,0));
        float3 tint=base*(1.+.12*variation+.157*low+.143*tufts+.134*(wind-.5));
        tint+=float3(.138,.092,.0)*variation;
        float shadow=1.-.249*smoothstep(.48,.772,n(g*.022+float2(44.45,-.007*_Time.y))+.164*variation);
        float hill=smoothstep(72.,87.,p.z);
        float2 shade=(g-float2(-10.5,137.5))/float2(5.1,4.1);
        shadow*=1.-.464*(1.-smoothstep(.45,1.32+tufts*.28,length(shade)));
        col=tint*(float3(.427,.591,.954)+float3(.834,.574,.578)*direct)*shadow;
        col=lerp(col,col*float3(.878,.941,1.)+float3(.015,.036,.063),hill);
        col+=hill*float3(.034,.028,.015)*(n(g*float2(12.49,4.13))-.5);
        if(k==102)col*=.886+.241*up;
        col*=1.-.33*(1.-smoothstep(-9.36,-8.84,p.y));
        if(k==95&&p.z>77.){
            float sand=1.-smoothstep(.058,.275+.122*tufts,p.y+9.36);
            col=lerp(col,float3(.756,.769,.426)+.15*tufts,.71*sand);
        }
    }
    if(k==5||k==97){
        float scatter=pow(saturate(dot(-E,L)),3.);
        col=base*(float3(.419,.587,.756)+.133*up+float3(.883,.66,.315)*sh*(.219+.804*saturate(dot(N,L))));
        col+=float3(.317,.368,.039)*scatter*sh;
        if(k==97)col=base*(.692+.373*up+.242*sh);
    }
    if(k==99||k==103){
        float2 uvw=p.zy*float2(3.17,8.44)+float2(_Time.y*.097,-_Time.y*.231);
        float caustic=n(uvw+n(uvw*1.79+_Time.y*.151));
        float bright=pow(saturate(1.-abs(caustic-.535)*5.1),4.);
        if(k==103)col=base*(.809+.291*N.y+.178*sh)+bright*.133;
        else {
            col=lerp(float3(.006,.082,.245),base,saturate(ground-1.024));
            col+=float3(.082,.488,.558)*bright*.571;
            col+=float3(.048,.267,.269)*smoothstep(.211,.637,caustic)*.447;
            col*=.973+.027*cos(ground*299.);
        }
    }
    if(k==100)col=base;
    col*=1.-.15*curb;
    float haze=1.-exp(-max(0.,d-8.)*.00134-max(0.,d-102.)*.00641);
    float3 air=lerp(float3(.729,.919,.999),float3(.594,.831,1.),smoothstep(-8.,25.,p.y));
    col=lerp(col,air,haze);
    col+=pow(saturate(dot(-E,normalize(float3(-.464,.47,1.)))),7.)*float3(.078,.092,.099);
    col=min(col,.913)+.087*(1.-exp(-11.5*max(0.,col-.913)));
    return float4(col,1.);
}
