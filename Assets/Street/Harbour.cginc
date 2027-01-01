// Colour on a wet evening. The tiled facades and the road share the same
// lamp centres. Heights in the lane are relative to the sloping kerb.
#include "StreetFootWater.cginc"
float _Rainport,_BelowStreet;
sampler2D _WetImage,_WaterImage;
float2 ringlets(float2 st,float speed){
    float2 cell=floor(st);
    float seed=h(cell);
    float epoch=_Time.y*speed+seed*21.;
    float t=frac(epoch);
    float2 r=frac(st)-.22-.56*float2(h(cell+floor(epoch)),h(cell.yx+floor(epoch)+13.));
    float l=length(r)+.0001;
    float crest=l-.31*t;
    float w=(1.-smoothstep(.003,.033,abs(crest)))-.61*(1.-smoothstep(.0,.029,abs(crest+.053)));
    return (r/l)*w*(1.-t)*step(.37,seed);
}
float3 flooded(float3 p,float3 E,float3 base,float2 screen,float grain,float low,float d){
    float2 q=p.xz;
    float2 off=float2(n(q*float2(16,43)),n(q*float2(11,35)+13))-.5;
    float2 ridges=float2(n(q*4.1),n(q*7.6+15))-.5;
    float wet=smoothstep(.447,.6,n(q*.84)*.58+n(q*2.49)*.42+low*.17);
    float edge=smoothstep(1.57,2.,abs(p.x)+.11*low);
    wet=max(wet,edge*.74);
    float2 ripple=ringlets(q*2.8,1.49)+ringlets(q*1.76+13.2,1.23);
    ripple*=1.-smoothstep(5.,17.,d);
    // Near pools retain actual reflected edges. Broken, drier asphalt
    // and distant streaks still scatter the same scene more strongly.
    float nearPool=1.-smoothstep(4.,13.,d);
    float2 dist=(ridges*.011+off*float2(.016,.068))*(1.-.86*wet)*(1.-.67*nearPool);
    float4 tread=treadWater(p,.41+.59*wet,4.);
    float2 mirrorUV=clamp(screen+dist+ripple*float2(.024,.067)+tread.xy,.002,.998);
    float mip=lerp(2.07-.81*nearPool,.29,wet)+smoothstep(12.,36.,d);
    float3 reflected=tex2Dlod(_WetImage,float4(mirrorUV,0,mip)).rgb;
    float grazing=pow(saturate(1.-dot(E,normalize(float3(0,1,.072)))),3.);
    float gloss=.241+.475*wet+.337*grazing+nearPool*(.15-.082*wet);
    float2 joint=abs(float2(q.x+1.23+.052*ridges.y,q.y-16.04));
    float repair=1.-smoothstep(.009,.04,max(joint.x-.242,joint.y-2.93));
    float track=smoothstep(.005,.049,abs(frac(q.y*.119+low*.009)-.5));
    float3 tar=base*(.702+.51*low+grain*.36+.31*off.x)*(.81+.19*track)*(1.-repair*.31);
    // A shallow film of moving water between the drain and the worn centre.
    float runoff=smoothstep(.36,.89,n(float2(q.x*18.,q.y*1.7+_Time.y*.36)));
    float streak=saturate(1.-abs(abs(q.x)-1.64)*4.1);
    float3 bleed=tex2Dlod(_WetImage,float4(screen,0,3.6)).rgb;
    reflected+=bleed*(.079+.154*streak*runoff);
    return treadSheen(tar*(1.-.34*wet)+reflected*gloss+float3(.024,.042,.053)*abs(ripple.x+ripple.y),tread);
}
float3 tide(float3 p,float3 E,float2 screen){
    float t=_Time.y;
    float2 uv=p.xz*float2(.56,5.);
    float r=n(uv+float2(.26*t,.77*t))*.52+n(uv*2.8-float2(.47*t,1.2*t))*.33+n(uv*8.3)*.15;
    float3 c=lerp(float3(.013,.068,.092),float3(.103,.26,.269),r*r);
    float2 offset=float2(n(uv*float2(1.4,.74)+float2(0,-t))-.5,r-.5);
    float2 coord=clamp(screen+offset*float2(.044,.219),.003,.997);
    float3 reflected=tex2Dlod(_WaterImage,float4(coord,0,.35+abs(offset.y)*2.)).rgb;
    c=c*.74+reflected*.78;
    float x=p.x+(89.6-p.z)*E.x/min(-.05,E.z)+offset.x*3.;
    float shaft=abs(frac((x+4)/16.+.5)-.5)*16.;
    float3 lamps=lerp(float3(.38,.92,.83),float3(.94,.55,.271),step(.5,frac((x+12.)/32.)));
    c+=lamps*(.36*saturate(1.-shaft/1.93)+.116*saturate(1.-shaft/3.3))*smoothstep(.46,.77,r);
    return c+float3(.109,.155,.155)*smoothstep(.61,.83,r);
}
float3 tintPort(float3 p,float3 N){
    return float3(.99,.562,.214)*lampPool(p,N,float3(-4.71,-5.24,61.17),9.22)*1.58+
        float3(.301,.77,.739)*lampPool(p,N,float3(5.29,-5.83,58.55),8.47)*1.56;
}
float4 harbour(float3 p,float3 N,float3 E,float3 base,float2 uv,float2 screen,float d,
    float low,float grain,float ground,int k){
    if(_BelowStreet>.5)clip(_BelowStreet>1.5?p.y+12.223:ground-.037);
    float up=saturate(N.y);
    float3 c;
    if(k==39){
        c=tide(p,E,screen);
    }else if(k==231){
        // Light boxes retain the ink in the darks, even where the enamel is wet.
        float lampWear=.953+.035*cos(uv.y*5.8)+.045*low;
        c=base*lampWear*(p.z>150.?float3(1.52,1.17,.91):float3(.957,.911,.852));
    }else if(k==36||k==43){
        c=base*(k==36?1.25:1.07);
    }else if(k==38){
        c=base*(.83+.192*n(uv*float2(1.8,.212)));
    }else if(k==37){
        float face=.654+.28*N.x+.21*N.z+.43*up;
        float3 wash=float3(.194,.372,.424)*face;
        wash+=float3(.063,.089,.092)*saturate(-N.x);
        float panels=.94+.08*n(uv*.34)+.17*low-.093*gridLine(uv.x/1.61,.024);
        c=base*wash*panels;
        c+=float3(.024,.054,.066)*saturate(1.-abs(p.y+2.)/12.);
    }else{
        float3 local=float3(p.x,ground,p.z);
        float3 cold=float3(.42,1.,.957),tungsten=float3(1.,.624,.277);
        float3 ruby=float3(1.,.151,.089);
        float3 lamps=ruby*(lampPool(local,N,float3(-2.16,4.62,7.45),6.97)*1.76+
            lampPool(local,N,float3(2.05,3.47,32.29),5.53)*1.49);
        lamps+=cold*(lampPool(local,N,float3(2.12,4.01,15.0),7.06)*1.44+
            lampPool(local,N,float3(-2.87,2.7,24.23),5.99)*1.39+
            lampPool(local,N,float3(-1.85,4.59,44.42),8.34)*1.69+
            lampPool(local,N,float3(2.61,2.64,1.97),5.94)*1.12+
            lampPool(local,N,float3(-2.13,3.37,-8.72),6.92)*1.05);
        lamps+=tungsten*(lampPool(local,N,float3(-2.9,2.29,4.01),5.6)*1.03+
            lampPool(local,N,float3(2.93,2.55,19.75),5.1)*1.43+
            lampPool(local,N,float3(-2.41,3.9,34.73),6.3)*1.64+
            lampPool(local,N,float3(3.08,2.64,47.77),6.5)*.9);
        lamps+=float3(.357,.704,1.)*lampPool(local,N,float3(-1.73,5.05,11.34),7.27)*1.49;
        lamps+=tungsten*lampPool(local,N,float3(3.026,2.083,4.014),2.26)*.42;
        lamps+=float3(.98,.468,.156)*lampPool(local,N,float3(-2.24,4.42,20.64),5.42)*1.21;
        float open=saturate((ground+1.5)*.066)+up*.35;
        float3 ambient=lerp(float3(.119,.195,.221),float3(.245,.345,.471),saturate(open));
        ambient*=.92+.18*dot(N,float3(-.64,.62,.458));
        ambient+=float3(.025,.043,.039)*smoothstep(39.,52.,p.z);
        float ao=.72+.28*smoothstep(.015,.66,ground);
        float3 sun=ambient+.738*lamps;
        // Water trails catch narrow glints of the tube fixtures.
        float3 g=reflect(-E,N);
        float glint=pow(saturate(g.y*.81+.53*abs(g.z)),16.);
        sun+=lamps*(.133+.28*glint)*smoothstep(.38,.765,n(uv*float2(26.,1.7)));
        float3 r=reflect(-E,N);
        float3 outside=lerp(float3(.058,.121,.168),float3(.179,.375,.42),smoothstep(-.23,.6,r.y));
        if(k==30||k==31||k==0||k==2){
            float stain=.475*n(uv*float2(3.3,.347))+.525*n(uv*float2(14.,.637));
            float drip=smoothstep(.536,.82,stain+.113*low);
            base*=1.+.248*low+.083*grain-.28*drip;
            if(k==30){
                float2 tiles=uv*float2(7.4,11.5);
                float g=max(gridLine(tiles.x,.054),gridLine(tiles.y,.059));
                base*=1.-.294*g+.167*(h(floor(tiles))-.5);
                sun+=lamps*pow(saturate(dot(E,N)),9.)*.077;
            }
            if(k==31)base*=1.-.13*gridLine(uv.x/2.39,.022)-.09*gridLine(uv.y/1.39,.017);
        }
        if(k==32){
            float rib=frac(uv.y*11.82);
            base*=.899+.201*smoothstep(.16,.71,rib)-.34*gridLine(uv.y*11.82,.203)+.124*low;
            sun+=float3(.135,.187,.192)*smoothstep(.75,.88,rib)*(.55+low);
        }
        if(k==41)base*=.764+.263*sin(uv.y*61.)+.1*low;
        if(k==33||k==4){
            sun+=.19*outside+.089*lamps+.167*pow(1.-saturate(dot(N,E)),3.);
            base*=1.+.16*low+.064*grain;
        }
        c=base*sun*ao;
        if(ground<1.3 && k==4 && abs(p.x-2.45)<.4 && abs(p.z-4.57)<.99){
            float spec=pow(saturate(dot(r,normalize(float3(-.42,1.,-.22)))),6.);
            c+=float3(.159,.254,.25)*(.274*up+spec*.89+.183);
        }
        if(k==34||k==3){
            float mullion=smoothstep(.23,.81,n(float2(floor(r.z*17.),floor(r.y*29.))));
            c=base*ambient*.64+outside*(.36+.28*mullion)+.084*lamps;
            c*=1.-.076*smoothstep(.44,.73,n(uv*float2(51,2.1)));
        }
        if(k==35){
            float folds=n(uv*float2(11.,.68));
            float gauze=n(uv*float2(2.21,.87));
            c=base*(.665+.27*folds+.163*gauze+.082*low);
        }
        if(k==40){
            float stripe=.92+.08*sin(p.y*164.);
            c=base*stripe*(.96+.044*sin(_Time.y*2.3+p.z));
        }
        if(k==5)c*=.81;
        if(k==42)c=base*lerp(.18,1.,smoothstep(.2,.93,sin(_Time.y*2.81+p.x*.22)));
        [branch]if(_BelowStreet<.5 && p.z<=52.01 && abs(ground)<.035 && up>.93 && abs(p.x)<5.51){
            float3 road=flooded(p,E,c,screen,grain,low,d);
            c=lerp(c,road,k==1?1.:.39);
            float2 tyre=float2(p.x-2.453,abs(p.z-4.57)-.565);
            c*=.57+.43*smoothstep(.03,.37,length(tyre*float2(1.,.69)));
        }
    }
    if(p.z>52.4&&p.y<1.25&&k!=39){
        float x=abs(frac((p.x+4)/16.+.5)-.5)*16.;
        float3 lamps=lerp(float3(.36,.91,.817),float3(1.,.62,.31),step(.5,frac((p.x+12.)/32.)));
        c+=base*lamps*lampPool(float3(x,p.y,p.z),N,float3(0,-4.88,88.23),10.4)*1.33;
        c+=base*tintPort(p,N);
    }
    float skyline=smoothstep(-12.,54.,p.y);
    float3 air=lerp(float3(.069,.218,.231),float3(.237,.306,.381),skyline);
    air+=float3(.089,.049,.015)*smoothstep(.36,.95,-E.x);
    float haze=1.-exp(-max(0.,d-2.)*(.00296+.00185*smoothstep(24.,102.,d))-.0024*max(0.,p.y-39.));
    float backlight=exp(-length((p.y-5.)*.057))*smoothstep(12.,67.,p.z);
    float vapour=n(float2(p.x*.089+_Time.y*.028,p.y*.135+p.z*.043));
    air+=float3(.034,.169,.159)*backlight*(.67+.69*vapour);
    float lift=.059*backlight*(.65+vapour);
    haze+=lift*(1.-haze);
    c=lerp(c,air,haze*(k==38?.74:k==231?.43:k==36?.4:1.));
    return float4(c+.006*float3(.47,.84,1.),1);
}
