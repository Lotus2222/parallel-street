// Foggy first light in the cut between the clockmaker and the pumping station.
float _Clockhaven;
float gasSpill(float3 p,float x,float z,float y){
    float3 q=p-float3(x,y-.072*z,z);
    return LinePower(x,z)/(1.+dot(q,q)*1.24);
}
float3 gasGlow(float3 p,float3 N,float ground){
    float lamp=gasSpill(p,2.322,4.37,2.711)+gasSpill(p,-2.34,8.25,3.44)
          +gasSpill(p,2.37,15.61,3.44)+gasSpill(p,-2.34,25.48,3.44)
          +gasSpill(p,2.37,34.28,3.44)+gasSpill(p,-2.34,45.77,3.44);
    float3 win=(p-float3(-2.956,1.393,3.715))*float3(.61,.68,.297);
    float3 glass=(p-float3(3.45,.35,23.14))*float3(.652,.765,.28);
    float panes=.58*LinePower(-2.956,3.715)/(.826+dot(win,win))+.52*LinePower(3.45,23.14)/(.915+dot(glass,glass));
    return float3(1.,.517,.193)*(lamp*2.01+panes*.714)*(.774+.174*saturate(N.y));
}
float3 granite(float3 p,float low,float grain,float d,float3 E,float3 lights){
    float2 setts=p.xz+float2(n(p.xz*5.),n(p.xz*8.))*.013*saturate(1.-d*.061);
    setts/=float2(.259,.152);
    setts.x+=frac(floor(setts.y)*.5)+.17*(h(floor(setts.yy))-.5);
    float2 fw=fwidth(setts);
    float2 v=frac(setts)-.5;
    float2 lip=abs(v)-float2(.396,.348);
    float s=length(max(lip,0.))+min(0.,max(lip.x,lip.y))-.064;
    float footprint=max(fw.x,fw.y);
    float fade=(1.-smoothstep(.118,.654,footprint))*(1.-smoothstep(9.,21.,d));
    float aa=.035+min(footprint,.36)*.423;
    float joint=lerp(.182,smoothstep(-aa,aa,s),fade);
    float colour=(h(floor(setts))-.5)*fade;
    float2 bump=sign(v)*smoothstep(-.078,.096,lip);
    float3 normal=normalize(float3(.24*bump.x*fade+low*.07,1.,.072+.274*bump.y*fade+grain*.12));
    float sheen=pow(1.-saturate(dot(normal,E)),4.)*(1.-joint);
    float smoothness=.24+.63*n(p.xz*float2(2.,.78))+.34*low;
    float3 stone=float3(.372,.354,.333)*(1.+.209*low+.186*grain+.287*colour-.436*joint);
    stone*=.88+.12*smoothstep(.058,.84,2.-abs(p.x));
    stone+=fade*float3(.131,.135,.127)*bump.y*.6;
    stone+=float3(.401,.501,.577)*sheen*smoothness;
    stone+=lights*sheen*.325;
    return stone;
}
float3 lockWater(float3 p,float3 E,float2 screen,float d){
    float2 q=p.xz*float2(.924,4.296);
    float2 move=_Time.y*float2(.354,.274);
    float2 wave=float2(n(q+move),n(q*1.539-move*1.34))-.5;
    float2 chop=wave+float2(n(q*3.6-move*2.8),n(q*5.8+move*1.825))*.43-.215;
    float2 st=clamp(screen+chop*float2(.015,.069),.001,.999);
    float3 mirror=tex2Dlod(_WaterImage,float4(st,0,.26+1.54*abs(chop.y))).rgb;
    float glint=.265*smoothstep(.383,.626,chop.y);
    return float3(.021,.09,.122)+mirror*(.76-.25*E.y)+glint*float3(.86,.717,.452);
}
float4 coal(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float2 screen,float d,float low,float grain,float ground,float sh,int k){
    if(_BelowStreet>3.5)clip(p.y+10.592);
    float up=saturate(N.y),under=saturate(-N.y);
    float direct=pow(saturate(dot(N,L)),.87)*sh;
    float alley=(1.-smoothstep(7.,13.,abs(p.x)))*(1.-smoothstep(50.,61.,p.z));
    float height=smoothstep(-.25,8.96,ground);
    float3 lamps=0.;
    [branch]if(alley>.01)lamps=gasGlow(p,N,ground)*alley;
    float3 ambient=lerp(float3(.328,.442,.574),float3(.491,.596,.697),height)+up*.111-.166*under;
    float3 light=ambient+float3(.811,.544,.267)*direct+lamps;
    if(k==1)base=granite(p,low,grain,d,E,lamps);
    if(k==0||k==2||k==57){
        if(k==0&&ground<.051&&up>.764)base*=.632;
        float2 st=uv/float2(.76,.518);
        st.x+=frac(.5*floor(st.y));
        float joint=max(gridLine(st.x,.023),gridLine(st.y,.024));
        base*=.968+.213*low+.102*grain+.108*(h(floor(st))-.5)-.2*joint;
    }
    if(k==56||k==67){
        float2 brick=uv/float2(.246,.092);
        brick.x+=frac(.5*floor(brick.y));
        float2 gap=abs(frac(brick)-.5);
        float mortar=max(gridLine(brick.x,.034),gridLine(brick.y,.089));
        float course=step(.85,h(floor(brick.yy*.125)));
        float colour=h(floor(brick))-.5;
        float soot=n(uv*float2(5.27,.62));
        base*=1.+.258*colour+.105*grain+.213*low-.139*course-.107*soot;
        base=lerp(base,float3(.552,.47,.389),mortar*.52);
        base*=.834+.165*smoothstep(.051,1.036,ground+low*.37);
    }
    if(k==58||k==59||k==60||k==4){
        float stains=.51*n(uv*2.79)+.32*n(uv*12.37)+.17*n(uv*48.);
        if(k==59)base=lerp(base,float3(.177,.351,.312),smoothstep(.531,.729,stains+.208*low+.118*grain)*.768);
        base*=.947+.132*grain+.268*low+.188*(stains-.5);
    }
    if(k==61){
        float2 slate=uv/float2(.337,.204);
        slate.x+=frac(.5*floor(slate.y));
        base*=1.+.251*(h(floor(slate))-.5)+.151*low-.245*max(gridLine(slate.x,.026),gridLine(slate.y,.042));
    }
    if(k==62)base*=1.+.261*(n(uv*float2(69,2.3)+low*.431)-.5)+.139*low;
    if(k==5)light=ambient+.85*lamps+float3(.73,.564,.164)*(.146+direct);
    if(k==8)base*=.854+.15*sin(uv.x*36.+p.y*2.);
    float3 c=base*light;
    float3 r=reflect(-E,N);
    float fres=1.-saturate(dot(E,N));
    if(k==58||k==59||k==60||k==4){
        float edge=smoothstep(-.31,.67,r.y);
        float highlight=pow(saturate(dot(r,L)),26.)*sh;
        float3 hue=(k==59||k==60)?float3(.93,.642,.281):float3(.467,.578,.701);
        c+=hue*(edge*.157+.43*highlight+.143*fres*fres)+lamps*(.054+.149*edge*edge);
        c+=.084*pow(saturate(1.-abs(r.y-.068)),7.);
    }
    if(k==3){
        float sky=smoothstep(.015,.37,r.y+.166*(n(r.xz*12.3)-.5));
        c=base*.58+lerp(float3(.011,.027,.037),float3(.328,.524,.625),sky)*(.34+.44*fres);
        c+=.096*lamps+.242*pow(saturate(dot(r,L)),32)*sh;
    }
    if(k==63||k==64){
        float flicker=.989+.018*sin(6.71*_Time.y+p.z)+.013*sin(4.37*_Time.y+p.x);
        c=base*flicker;
        if(k==63){
            float pane=.94+.123*low+.038*grain;
            if(abs(N.x)>.932){
                float phase=n(float2(uv.x*2.25,uv.y*.663));
                pane*=.676+.267*phase+.098*sin(uv.x*4.17+uv.y);
                c+=float3(.022,.056,.097)*saturate(r.y*1.4+.12)*fres;
            }
            c*=pane;
        }
    }
    if(k==65)c=lockWater(p,E,screen,d);
    if(k==66||k==67){
        float lit=saturate(dot(N,L));
        c=base*(float3(.546,.632,.731)+float3(.867,.562,.259)*lit+.085*up);
        c*=.873+.181*smoothstep(-9,19,p.y)+.087*low;
    }
    if(k==68){
        float edge=pow(1.-abs(dot(E,N)),3.);
        c=base*(float3(.537,.58,.6)+.19*N.y+float3(.895,.57,.263)*saturate(dot(N,L))+.119*low);
        c+=edge*float3(.435,.259,.105);
    }
    float depth=max(d-2.,0.);
    float veil=1.-exp(-depth*.0061-max(0.,depth-58.)*.00184);
    float mist=saturate(1.-smoothstep(-10.,14.,p.y));
    float3 air=lerp(float3(.258,.381,.462),float3(.823,.638,.47),smoothstep(-9.,32.,p.y));
    float counter=pow(saturate(dot(-E,normalize(float3(-.18,.145,1.)))),12.);
    air+=float3(.074,.047,.018)*counter;
    if(k==68)veil*=.322;
    else if(k==63||k==64)veil*=.54;
    else if(p.z>57.)veil+=.091*mist*(1.-veil);
    c=lerp(c,air,veil);
    c=min(c,.932)+.068*(1.-exp(-14.5*max(0,c-.932)));
    return float4(c,1.);
}
