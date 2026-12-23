sampler2D _LastDoor;

float3 unlistedSky(float2 uv,float3 E,int k){
    float3 ink=lerp(float3(.014,.005,.053),float3(.089,.156,.509),saturate(.5-E.y));
    float2 star=uv*(k==173?3.81:11.2)+.154*E.x;
    float sparkle=(1.-smoothstep(.007,.025+fwidth(star.x)*.53,length(frac(star)-.5)));
    ink+=.757*sparkle*step(.849,h(floor(star)));
    if(k==173){
        float2 off=uv-float2(1.217,7.71);
        float r=length(off);
        float moon=1.-smoothstep(.571,.618,r);
        ink+=float3(.18,.218,.32)*exp(-1.64*r)+moon*float3(.987,.932,.759);
    }
    return ink;
}

float3 broadcast(float3 p,float3 E){
    float2 tex=.5+float2(dot(p.xz-float2(-2.78,3.),float2(.5,.866025))/1.27,(p.y-1.001)/.9525);
    float2 v=tex-.5;
    tex+=v*dot(v,v)*.083;
    float scan=sin(tex.y*838.);
    float hum=frac(.073*_Time.y);
    tex.x+=.00134*(h(float2(floor(245.*tex.y),floor(18.*_Time.y)))-.5);
    float3 col=tex2D(_LastDoor,tex).rgb;
    float gray=dot(col,float3(.27,.61,.12));
    col=lerp(gray,col,.599)*float3(.859,1.,1.071);
    col*=1.27+.108*scan-.868*dot(v,v);
    col+=float3(.031,.067,.087)+.103*(h(floor(tex*float2(440,340))+floor(_Time.y*14.))-.5);
    col+=.061*exp(-17.*abs(hum-tex.y));
    col+=.119*smoothstep(.42,.53,tex.y+.287*tex.x+.21*E.x)*smoothstep(.59,.96,tex.y);
    return col;
}

float4 unlistedLight(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float d,float low,float grain,float ground,float sh,int k){
    float3 c=base;
    float3 sun=float3(.583,.543,.434);
    float3 ambient=float3(.582,.642,.741)+.131*N.y;
    float spec=0.;
    float3 R=reflect(-E,N);
    float l=saturate(dot(R,L));
    float shade=saturate(dot(N,L))*sh;
    float a=abs(p.x);
    bool floorTile=(k==1||k==0)&&abs(ground)<.033&&p.z<52.03;
    if(k==169)c=broadcast(p,E);
    else if(k==164)c*=1.12;
    else if(k==165||k==173)c=unlistedSky(uv,E,k);
    else{
        if((floorTile&&a<2.01)||k==171){
            float2 tile=uv/.66+float2(0,.333);
            float2 index=floor(tile);
            float check=frac((index.x+index.y)*.5)*2.;
            float weight=1.-smoothstep(.18,.77,max(fwidth(tile.x),fwidth(tile.y)));
            c=lerp(float3(.149,.173,.162),float3(.917,.894,.759),lerp(.5,check,weight));
            c*=1.+.19*low+.095*grain+.113*(h(index)-.5);
            c*=1.-.43*max(gridLine(tile.x,.021),gridLine(tile.y,.021));
            c+=.041*saturate(R.y+.33);
            spec=.33*pow(l,43.)*sh;
        }else if(k==166||(floorTile&&a>2.337)){
            float spot=.29*n(uv*.26)+.58*n(uv*.29+12.)+.13*n(uv*8.);
            c=lerp(float3(.088,.339,.066),float3(.645,.812,.127),spot);
            c*=1.+.186*low+.21*grain+.096*(n(uv*98.)-.5)*saturate(1.-d*.069);
            if(p.z>51.)shade=shade*.51+.393;
            if(p.z>52.){
                float2 spread=(p.xz-float2(-6.55,65.39))/float2(3.36,1.94);
                c*=1.-.22*exp(-dot(spread,spread));
            }
        }else if(k==174){
            c*=.67+.308*saturate(N.y)+.12*low;
        }else if(k==163){
            float2 t=uv*float2(5.,5.);
            c*=1.-.327*max(gridLine(t.x,.043),gridLine(t.y,.044))+.124*(h(floor(t))-.5);
            spec=.18*pow(l,28.)*sh;
            c+=.051*saturate(R.y+.11);
        }else if(k==160||k==172){
            c*=1.+.23*low+.139*grain;
            float stain=n(float2(.92*uv.x,.134*uv.y));
            c*=1.-.329*smoothstep(.57,.948,stain+low*.26);
            if(k==172){
                float2 t=(uv+.17)*float2(3.2,3.3);
                t.x+=floor(t.y)*.5;
                float2 f=frac(t)-.5;
                float angle=atan2(f.y,f.x);
                float flower=(1.-smoothstep(.136,.149,length(f)+.058*cos(angle*6.)))*(1.-smoothstep(5.,21.,d));
                c=lerp(c,float3(.739,.335,.206),.59*flower);
            }
        }else if(k==167){
            c*=.825+.122*cos(41.*uv.x+sin(uv.y*2.81+n(uv)*1.3))+.066*low+.072*grain;
        }else if(k==162){
            c*=.964+.082*low+.1*n(float2(uv.x*41.,uv.y*1.7))+.102*grain;
            spec=.219*pow(l,34.)*sh;
        }else if(k==168){
            c*=.962+.287*N.y;
            spec=.779*pow(saturate(dot(R,normalize(float3(.45,.72,-.6)))),31.)+.46*pow(1.-saturate(dot(E,N)),3.);
            c+=.116*pow(1.-saturate(dot(E,N)),1.46);
        }else if(k==170||k==161||k==4){
            c*=.92+.12*low+.111*grain;
            c+=float3(.069,.127,.213)*smoothstep(-.14,.28,R.y);
            spec=.54*pow(l,32.)*sh;
        }
        float ao=lerp(.73,1.,smoothstep(.0,.49,ground));
        if(ground<-.12||p.z>52.)ao=1.;
        if(ground<.04&&p.z<52.&&p.z>-14.)ao=1.-.269*smoothstep(1.76,4.,a);
        c=c*(ambient+sun*shade)*ao+spec;
    }
    float fog=1.-exp(-.00278*max(0.,d-9.));
    fog+=.57*smoothstep(86.,198.,d);
    return float4(lerp(c,float3(.724,.871,1.),saturate(fog)),1.);
}
