// Material codes match Jacaranda.cs. Colours are stored in the mesh in gamma space.
float _Jacaranda;
float paving(float2 uv,float low,float grain,float d){
    float2 stone=uv+(.011*low+.002*(n(uv*42.)-.5))*saturate(1.-d*.063);
    stone/=float2(.495,.291);
    stone.x+=.5*frac(floor(stone.y)*.5)*2.;
    float seam=max(gridLine(stone.x,.014),gridLine(stone.y,.024));
    float rim=max(gridLine(stone.x,.029),gridLine(stone.y,.043));
    float slab=h(floor(stone));
    return 1.+.203*low+.138*grain+.132*(slab-.5)+.071*rim-.235*seam;
}
// The dark wall is split fieldstone. Warp the joints and roughen each cut individually.
float basalt(float2 uv,float low,float grain,float d){
    float2 q=uv+float2(low,n(uv*9.1)-.5)*.048;
    q*=float2(2.38,3.62);
    float2 i=floor(q),f=frac(q);
    float nearest=9.,next=9.,tone=0.;
    [unroll]for(int x=-1;x<=1;x++)[unroll]for(int y=-1;y<=1;y++){
        float2 j=float2(x,y);
        float a=h(i+j);
        float2 centre=j+.15+.7*float2(a,h(i+j+4.36));
        float2 delta=abs(centre-f);
        float dist=dot(delta,delta)+.16*max(delta.x,delta.y);
        if(dist<nearest){next=nearest;nearest=dist;tone=a;}else next=min(next,dist);
    }
    float edge=next-nearest;
    float chip=n(uv*59.)-.5;
    float fade=saturate(1.-d*.041);
    float pits=smoothstep(.69,.81,n(uv*117.))*.43;
    return .63+.41*tone+.48*low+(.31*grain+.42*chip-pits)*fade+.18*smoothstep(.02,.19,edge)-.41*(1.-smoothstep(.029,.084,edge));
}
float3 poolSurface(float3 p,float3 E,float2 screen,float sh,float d){
    float t=_Time.y;
    float2 offset=p.xz-float2(-3.91,38);
    float rad=length(offset);
    float crest=sin(rad*33.-t*8.4+n(offset*7.)*2.1)*exp(-rad*1.52);
    float2 drift=float2(n(p.xz*float2(3,13)+float2(t*.7,-t*.41)),n(p.xz*float2(12,4)+float2(-t*.38,t*.48)))-.5;
    float2 ripple=.016*drift+.041*crest*offset/(.03+rad);
    float2 st=clamp(screen+ripple/float2(1.5,1),.001,.999);
    float3 reflected=tex2Dlod(_WaterImage,float4(st,0,.2+length(drift)*1.58)).rgb;
    reflected=lerp(reflected,float3(.39,.69,.83),smoothstep(11.,15.,d));
    float spec=.196+.59*pow(1.-saturate(E.y),3);
    float3 c=lerp(float3(.062,.478,.487)*(.51+.57*sh+.19*drift.y),reflected,spec);
    float foam=1-smoothstep(.026,.207,rad+.097*drift.x);
    float2 uv=(p.xz+.038*drift)/.154;
    float joint=max(gridLine(uv.x,.021),gridLine(uv.y,.021));
    float glaze=h(floor(uv));
    float arc=sin(uv.x*.638+drift.y+t*.39)+cos(uv.y*.971+drift.x-t*.68);
    float light=1.-smoothstep(.018,.114+fwidth(arc),abs(arc));
    c+=float3(.029,.088,.071)*(glaze-.51-joint+.91*light)*(1.-spec)*saturate(1.-d*.081);
    c+=.73*foam+.142*crest+.108*drift.x;
    return c;
}
float4 highland(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float2 screen,float d,float low,float grain,float ground,float sh,int k){
    if(_BelowStreet>2.5)clip(p.y+2.243);
    float up=saturate(N.y),down=saturate(-N.y);
    float side=abs(N.x);
    float atGrade=1.-smoothstep(.014,.7,abs(ground));
    float nearWall=smoothstep(1.7,3.25,abs(p.x))*(1.-smoothstep(51.,54.,p.z));
    float ao=1.;
    if(k==1){
        // Warm grey pavers in the traffic strip with a narrow, lengthwise gutter.
        float gutter=smoothstep(1.777,1.82,abs(p.x));
        base=lerp(float3(.659,.597,.531),float3(.422,.39,.365),gutter);
        base*=paving(p.xz,low,grain,d);
        base*=1.+.064*(n(p.xz*float2(2.6,.53))-.5);
    }
    if(k==0||k==2){
        if(abs(ground)<.032&&up>.85){
            float slab=gridLine(uv.y/.843,.009);
            base=lerp(base,float3(.764,.636,.501),step(2.34,abs(p.x)))*(.998-.181*slab+.155*low+.118*grain);
        }else base*=1.+.082*low+.067*grain;
    }
    if(k==44||k==47){
        // Pigmented lime render, subtle variations in trowel work and a dusty toe.
        float speck=(n(uv*94.)-.5)*saturate(1.-d*.069);
        float streak=n(uv*float2(9.,.82))-.5;
        float coat=.124*low+.068*grain+.113*speck+.029*streak;
        float faded=atGrade*(.159-.1*low-.093*streak);
        base*=1.+coat-faded*side;
        if(k==47){
            float2 q=uv/.154;
            float joint=max(gridLine(q.x,.021),gridLine(q.y,.021));
            float glaze=h(floor(q));
            base*=1.+.112*(glaze-.5)-.19*joint;
            base+=float3(.061,.087,.101)*pow(1.-saturate(dot(N,E)),2)*(1.-joint);
        }
        ao*=1.-.085*down;
    }
    [branch]if(k==45)base*=basalt(uv,low,grain,d);
    if(k==55){
        float moss=.51*n(uv*3.21)+.37*n(uv*.987)+.12*n(uv*35.);
        base=lerp(float3(.321,.231,.153),float3(.423,.457,.142),smoothstep(.291,.638,moss));
        base*=1.+.357*grain+.294*low+.248*(n(uv*117.)-.5);
    }
    if(k==46){
        float grainLine=n(uv*float2(74,2)+low*.46)-.5;
        base*=1.+.208*grainLine+.133*low+.077*grain;
    }
    if(k==53)base*=paving(uv*.51,low,grain,d);
    if(k==54){
        float2 q=uv/float2(.266,.079);
        q.x+=frac(floor(q.y)*.5);
        float joint=max(gridLine(q.x,.038),gridLine(q.y,.118));
        base*=1.+.226*(h(floor(q))-.5)+.097*grain+.136*low;
        base=lerp(base,float3(.704,.606,.501),joint*.46);
    }
    ao*=1.-.146*atGrade*nearWall;
    float light=saturate(dot(N,L));
    float3 sky=float3(.504,.592,.752)+float3(.098,.116,.136)*up-.137*down;
    // Indirect colour in the recesses opposite the warm and rose walls.
    float reveal=nearWall*(1.-up);
    sky+=float3(.115,.058,.004)*reveal;
    sky+=float3(.127,.052,.039)*(1.-smoothstep(2.,7.,abs(p.z-5)))*saturate(-N.x);
    sky+=float3(.088,.077,.018)*exp(-abs(p.z-4.3)*.39)*nearWall*saturate(1.-ground*.34);
    sky*=1.-.184*reveal*smoothstep(3.65,6.92,abs(p.x));
    float3 beam=float3(.932,.76,.541)*pow(light,.814)*sh;
    if(k==5||k==52){
        float back=saturate(dot(-E,L));
        sky=float3(.57,.651,.713)+.137*N.y;
        beam=float3(.572,.536,.352)*(.269+.783*light)*sh;
        if(k==52){
            // Warmer tips at the edge of each jacaranda spray.
            float light=saturate(.43+.52*N.y+.26*sh);
            sky+=float3(.179,.144,.202);
            beam*=.71;
            base=lerp(base,float3(.849,.64,.994),.27*light*light*smoothstep(.26,.61,base.b-base.g+.2));
        }
        base+=float3(.163,.115,.018)*back*back*sh;
    }
    float3 c=base*(sky+beam)*ao;
    if(k==3){
        float3 r=reflect(-E,N);
        float sheen=smoothstep(.023,.445,r.y+n(r.xz*8.)*.225);
        float fres=1.-saturate(dot(E,N));
        c=base*(.68+.25*sh)+lerp(float3(.035,.047,.061),float3(.351,.614,.792),sheen)*(.392+.36*fres);
        c+=.079*n(r.xz*5.)+.41*pow(saturate(dot(r,L)),79)*sh;
    }
    if(k==4)c+=.247*pow(saturate(dot(normalize(E+L),N)),19)*sh;
    if(k==8)c*=1.+sin(uv.x*34+p.y*3)*.056;
    if(k==48)c=poolSurface(p,E,screen,sh,d);
    if(k==49){
        float f=n(float2(p.z*144,p.y*7.+_Time.y*18.));
        c=lerp(float3(.264,.611,.63),float3(.976,1.,.973),f*.88+.29*smoothstep(-2.12,-2.26,p.y));
    }
    if(k==51){
        float variation=.95+.092*n(uv*float2(.71,.29))+.035*n(uv*3.1);
        c=base*(float3(.61,.65,.738)+float3(.847,.663,.478)*light+.08*up)*variation;
        c*=.8+.2*smoothstep(-22.,-3.,p.y);
    }
    float haze=1.-exp(-max(0,d-6)*.00335-max(0,d-169)*.00137);
    float3 air=lerp(float3(.766,.77,.833),float3(.941,.856,.759),saturate(.38+dot(-E,L)*.56));
    if(k==50){
        // The far ridges and the radial faces of the stratovolcano.
        float ice=smoothstep(62.,69.,p.y+low*6.+n(p.xz*.133)*10.+N.y*4.);
        c=lerp(base*(.59+.56*light),float3(.974,.964,.983)*(.762+.37*light),ice);
        air=float3(.751,.803,.893);
        haze=lerp(.425,.79,saturate((d-250.)/302.))-.19*ice;
    }
    c=lerp(c,air,haze);
    c=lerp(c,dot(c,float3(.295,.59,.115)).xxx,-.061);
    c=min(c,.898)+.102*(1.-exp(-9.52*max(0,c-.898)));
    return float4(c,1.);
}
