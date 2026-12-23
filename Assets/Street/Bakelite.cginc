float _Orbit;
float3 enamelEnv(float3 R){
    float3 sky=lerp(float3(1.,.864,.639),float3(.21,.724,.811),smoothstep(.01,.58,R.y));
    float band=n(R.xz*float2(9,7)+R.y*4.);
    sky+=smoothstep(.52,.74,band)*.285;
    float3 earth=lerp(float3(.642,.5,.385),float3(.223,.325,.302),smoothstep(-.778,-.085,R.y));
    return lerp(earth,sky,smoothstep(-.034,.074,R.y));
}
float speckles(float2 p,float d){
    float2 q=p*85.;
    float a=h(floor(q));
    float2 delta=frac(q)-.5;
    float chip=1.-smoothstep(.21,.46,length(delta));
    return ((a-.5)*.106+chip*(a>.812?.341:a<.185?-.398:0.))*saturate(1.-d*.102);
}
float3 azurePanes(float3 p,float3 R,float3 E,float3 N,float3 base,float d,float sh){
    float3 sky=enamelEnv(R);
    float fres=pow(1.-saturate(dot(E,N)),3.);
    // Opposite balconies, roof ribbons and the sky reflected in coloured acrylic.
    float2 facade=float2(atan2(R.z,R.x)*3.321,R.y*4.526);
    float top=h(floor(facade.xx)+.08*floor(p.xz*.075))*.408;
    float glass=smoothstep(top+.016,top+.044,R.y);
    float stripes=1.-smoothstep(.091,.217,abs(frac(facade.y)-.5));
    float3 buildings=lerp(float3(.445,.471,.392),float3(.124,.265,.296),stripes);
    float3 world=lerp(buildings,sky,glass);
    float3 c=base*(.516+.228*sh)+world*(.273+.288*fres);
    c+=float3(.015,.073,.096)*smoothstep(-.46,.419,R.y);
    return c;
}
float4 tomorrow(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float d,float low,float grain,float ground,float sh,int k){
    float up=saturate(N.y),under=saturate(-N.y);
    float exposure=saturate(dot(N,L));
    float3 R=reflect(-E,N);
    float fres=1.-saturate(dot(E,N));
    float onStreet=(1.-smoothstep(48.,56.,p.z))*(1.-smoothstep(8.,19.,abs(p.x)));
    float verge=smoothstep(2.22,4.29,abs(p.x))*onStreet;
    float foot=(1.-smoothstep(.015,.646,abs(ground)))*verge;
    if(k==1){
        // Prefabricated brushed concrete between continuous drainage channels.
        float2 joint=p.xz/float2(2.014,2.83);
        float seam=max(gridLine(joint.x,.0026),gridLine(joint.y,.0026));
        float grainLine=(n(uv*float2(1.76,103.))-.5)*saturate(1.-d*.1);
        base=float3(.692,.659,.579)*(1.+.147*low+.077*grain+.061*grainLine-.29*seam+.046*(h(floor(joint))-.5));
        base*=1.-.143*smoothstep(1.891,2.,abs(p.x));
        base+=speckles(uv,d)*.376;
    }
    if(k==0&&up>.844&&onStreet>.5&&abs(ground)<.029&&abs(p.x)>2.34){
        base=float3(.82,.737,.583)*(1.-.225*gridLine(p.z/.925,.009)+speckles(uv,d));
    }
    if(k==0||k==2||k==75){
        base*=1.+.089*grain+.092*low;
        if(k==75)base*=1.+speckles(uv,d);
    }
    if(k==76){
        float2 st=uv/float2(.094,.094);
        float grout=max(gridLine(st.x,.047),gridLine(st.y,.047));
        base*=1.+.134*(h(floor(st))-.5)+.083*low;
        base=lerp(base,float3(.868,.806,.671),grout*.54);
    }
    if(k==77){
        float wood=n(uv*float2(68.,1.95)+low*.372);
        base*=1.+.167*(wood-.5)+.126*low-.214*gridLine(uv.x/.136,.042);
    }
    if(k==78){
        float seam=max(gridLine(uv.x/1.263,.009),gridLine(uv.y/.874,.011));
        base*=1.+.116*low-.114*seam+.052*(h(floor(uv/float2(1.263,.874)))-.5);
    }
    if(k==79){
        base*=1.+.191*low+.156*(n(p.xz*.47)-.5)+.138*grain;
    }
    if(k==83){
        float2 cell=floor(p.xz/.264);
        base=lerp(base,float3(.957,.891,.769),frac((cell.x+cell.y)*.5)*2.);
    }
    if(k==80){
        float2 size=uv/float2(.314,.061);
        size.x+=frac(.5*floor(size.y));
        base*=1.+.076*grain+.081*low+.168*(h(floor(size))-.5);
        base=lerp(base,float3(.476,.333,.204),.344*max(gridLine(size.x,.028),gridLine(size.y,.112)));
    }
    float3 amb=float3(.538,.665,.743)+up*float3(.112,.114,.099)-.164*under;
    amb+=float3(.099,.044,.004)*verge*(1.-up);
    amb*=1.-.113*verge*smoothstep(3.88,6.5,abs(p.x));
    float3 sun=float3(.848,.692,.464)*pow(exposure,.891)*sh;
    float garden=smoothstep(52.,65.,p.z)*(1.-smoothstep(-11.,-6.,p.y));
    sun*=1.-garden*.23;
    amb*=1.-garden*.09;
    if(k==5||k==82){
        float back=saturate(dot(-E,L));
        sun=float3(.624,.567,.287)*(.217+.759*exposure)*sh;
        amb=float3(.579,.657,.743)+.133*N.y;
        base+=float3(.183,.096,.007)*back*back*sh;
        if(k==82)amb+=.147;
    }
    float3 c=base*(amb+sun);
    if(k==8)c*=1.+sin(uv.x*47.+p.y*2.312)*.075;
    if(k==70||k==71||k==72||k==73||k==4||k==76){
        // Coloured thermoset panels, chrome trim, tinted glazing and pearl opal.
        float3 spec=enamelEnv(R);
        float shine=pow(saturate(dot(R,L)),k==70?61.:136.)*sh;
        if(k==70||k==76){
            c*=1.+.046*low+.036*grain;
            c+=spec*(.039+.184*pow(fres,3.))+.514*shine;
            c+=.044*up;
        }
        if(k==71||k==4)c=lerp(c,spec*(.658+.348*sh),k==4?.24:.719)+.691*shine;
        if(k==72)c=azurePanes(p,R,E,N,base,d,sh)+.426*shine;
        if(k==73)c=base*(.972+.126*exposure+.149*N.y);
    }
    if(k==74)c=base*(.937+.059*N.y);
    if(p.x< -2.87&&p.x> -6.57&&p.z> -.4&&p.z<5.71&&p.y<2.388){
        float3 v=p-float3(-4.013,2.155,2.29);
        float glow=saturate(1.-length(v*float3(.762,.654,.695)));
        c+=glow*glow*float3(.614,.305,.123);
    }
    if(k==81){
        float3 sky=float3(.476,.579,.682)+.094*up-.094*under;
        c=base*(sky+float3(.775,.617,.441)*exposure+.064*low);
    }
    c*=1.-.201*foot;
    float glare=pow(saturate(dot(-E,L)),6.);
    float3 atmosphere=lerp(float3(.534,.779,.806),float3(.987,.912,.741),smoothstep(-18.,23.,p.y)*.68+glare*.32);
    float haze=1.-exp(-max(0.,d-6.)*.00338-max(0.,d-97.)*.00414);
    c=lerp(c,atmosphere,haze);
    c+=float3(.127,.074,.011)*glare;
    c=lerp(c,dot(c,float3(.3,.583,.117)).xxx,-.051);
    c=min(c,.911)+.089*(1.-exp(-10.65*max(0,c-.911)));
    return float4(c,1.);
}
