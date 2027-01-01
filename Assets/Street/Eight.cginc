float3 _Haze,_FillDay,_SunDay,_RoadDay;
float _AirDay;
float4 seasonLight(float3 p,float3 N,float3 E,float3 L,float3 base,float2 uv,float2 screen,float d,float low,float grain,float ground,float sh,int k){
 int s=(int)(_Season+.2);
 float sky=saturate(N.y),nl=saturate(dot(N,L)),rim=pow(1.-saturate(dot(N,E)),3.);
 float3 r=reflect(-E,N);
 float gloss=pow(saturate(dot(r,L)),26.)*sh;
 float lane=(1.-smoothstep(46.,52.,p.z))*(1.-smoothstep(4.,7.,abs(p.x)));
 float ao=1.-.17*lane*(1.-smoothstep(.04,.74,ground))*smoothstep(1.48,3.46,abs(p.x));
 if(k==1||(k==0&&ground<.05&&sky>.7&&p.z<52)){
    float2 foot=p.xz;
    float4 gr=tex2Dlod(_Aggregate,float4(foot*.38,0,max(0.,log2(.22*d+.01))));
    float edge=smoothstep(1.46,2.06,abs(p.x)+.19*low+.041*(gr.z-.5));
    float track=n(foot*float2(2.8,.41)+float2(low,.13));
    base=_RoadDay*(k==0?1.08:1.);
    base*=1.+.143*(gr.z-.5)+.139*(track-.5)-edge*.137;
    if(s==9){
      // Staggered courses of granite setts, rain-polished by wheels.
      float2 q=foot/float2(k==1?.239:.81,k==1?.158:.53)+.034*(gr.xy-.5);
      q.x+=.5*floor(q.y)+.16*h(float2(floor(q.y),3));
      float2 gap=abs(frac(q)-.5);float aa=min(.4,fwidth(q).y);
      float u=length(max(0.,gap-.34));
      float high=1.-smoothstep(.077-aa*.6,.165+aa*.53,u);
      float wear=.52+.44*smoothstep(.0,.46,abs(abs(p.x)-.86));
      float slope=(frac(q.y)-.5)*.14;
      float fleck=h(floor(q));
      float sett=lerp(.96,.635+.366*high+.273*(fleck-.5)+slope*high,1.-smoothstep(10.,39.,d));
      base*=k==1?sett*(.937+.234*(gr.x-.5)+.27*grain):1.06-.13*(1.-high);
      if(k==1)base+=rim*(.073+.21*(1.-wear))*(.44+.81*high)*(.47+sh*.53);
    }else if(s==1||s==4){
      base*=1.+.32*low+.21*grain-.18*gridLine(uv.y*.288+.008*low,.004);
      if(s==4)base+=.155*(1.-smoothstep(.029,.046,abs(abs(p.x)-1.77)))*smoothstep(.18,.38,gr.a+.44*low);
      if(s==1){
          float2 patches=foot/float2(1.84,2.58);
          float2 cell=floor(patches);
          float2 f=abs(frac(patches)-.5);
          float repair=(1.-smoothstep(.31,.34,max(f.x,f.y)+.063*low))*smoothstep(.75,.95,h(cell));
          base*=1.-.225*repair;
          float fracture=abs(n(foot*.75+.089*(gr.z-.5))-.52)+.041*abs(low);
          base*=1.-.26*(1.-smoothstep(.003,.016,fracture))*smoothstep(.44,.62,track);
      }
    }else if(s==8){
      float g=smoothstep(.7,1.63,abs(p.x)+low*1.32);
      base=lerp(base,float3(.304,.359,.143),g)*(.88+.53*low+.36*grain+.18*n(uv*9.));
    }else{
      float2 q=uv*(s==2?3.15:2.21);
      if(s==7)q.x+=.5*floor(q.y);
      if(s==2)base*=.85+.16*cos(3.141593*(floor(q.x)+floor(q.y)));
      base*=1.+.114*low+.071*grain-.235*max(gridLine(q.x,.022),gridLine(q.y,.022))+.104*(h(floor(q))-.5);
      base+=.077*pow(1.-saturate(dot(N,E)),4.);
      if(s==2&&abs(abs(p.x)-1.746)<.156)base*=float3(.61,.818,.942);
    }
 }else if(k==158||k==140||k==148||k==156){
    float2 q=uv/(k==158?float2(.285,.098):k==148?float2(.163,.163):float2(1.19,.56));
    if(k!=148)q.x+=.5*floor(q.y);
    float joint=max(gridLine(q.x,.029),gridLine(q.y,k==158?.081:.023));
    base*=1.+.17*low+.091*grain+.12*(h(floor(q))-.5)-.24*joint;
    if(k==158)base+=.136*joint;
 }else if(k==142)base*=.873+.23*n(uv*float2(53.,1.76))+.17*low-.21*gridLine(uv.x/.17,.019);
 else if(k==151||k==155)base*=.94+.64*low+.21*grain+.15*n(uv*.7);
 else if(k==141||k==157||k==0)base*=1.+.21*low+.097*grain+(s==1||s==4?.259:.087)*(n(uv*float2(4.52,.42))-.5);
 if(k==141||k==140||k==158||k==142){
    float lift=1.-smoothstep(5.,31.,d);
    float streaks=n(uv*float2(11.,1.2))*.54+n(uv*float2(36.,2.8))*.46;
    float damp=(1.-smoothstep(.04,.87,ground+.34*low+.27*(streaks-.5)))*lane;
    base*=1.-.27*damp-.119*smoothstep(.52,.77,streaks)*lift;
    if(k==141&&s==4){
        float2 seam=uv/float2(1.44,1.471);
        base*=1.-.105*max(gridLine(seam.x,.008),gridLine(seam.y,.007));
    }
    if(k==142&&s==8)base*=.96+.22*(h(float2(floor(uv.x*5.88),2))-.5)+.18*(streaks-.38);
 }
 if(s==9){
    float streak=n(uv*float2(6.,.415));
    if(k==141||k==140||k==203){
      float dirt=.39*low+.125*grain+.154*(streak-.45);
      base*=1.+dirt-.245*lane*(1.-smoothstep(.16,.83,ground+low));
      if(k==203){
        float2 seam=uv/float2(.9,.369);
        seam.x+=.5*floor(seam.y);
        base*=1.+.075*(h(floor(seam))-.5)-.133*max(gridLine(seam.x,.011),gridLine(seam.y,.025));
      }
    }
    if(k==201)base*=.88+.21*streak+.16*low+.51*rim;
    if(k==200)base*=.983+.097*low+.04*grain;
 }
 float3 illumination=_FillDay+.145*N.y+.05*N.x+nl*sh*_SunDay;
 if(k==5)illumination=.72*illumination+.2+.23*abs(dot(N,L))*sh;
 float3 c=base*illumination*ao;
 if(s==7){
    // Thin leaves transmit amber light, but green glazing keeps the cool sky.
    if(k==5||k==151){
       float backLeaf=pow(saturate(dot(-E,L)),4.);
       c*=float3(.952,1.,.987)+sh*float3(.206,.103,.021);
       c+=float3(.283,.202,.031)*sh*backLeaf;
    }
    if(k==233){
       float2 cell=p.xz*float2(4.73,5.27);
       float joints=max(gridLine(cell.x,.036),gridLine(cell.y,.034));
       float bars=gridLine(cell.x*3.,.022);
       float gleam=(.133*rim+.19*gloss);
       c=base*(.69+.141*sky+.16*sh)+float3(.063,.135,.152)*rim+gleam;
       c+=float3(.55,.51,.39)*(.491*joints+.173*bars);
    }
    if(k==234){
       float arc=smoothstep(-.17,.42,r.y+.06*low);
       c=lerp(c,lerp(float3(.083,.247,.244),float3(.694,.901,.96),arc),.41+rim*.35)+.293*gloss;
    }
    if(k==235){
       float ripple=n(float2(p.x*19.,p.y*3.7+_Time.y*5.3));
       c=base*(.721+.303*ripple)+.17*smoothstep(.51,.89,ripple);
    }
 }
 if(k==144){
    float2 reflected=uv+(abs(N.x)>.65?r.zy:r.xy)*6.;
    c=lerp(c,_Haze,.1+.36*rim+.19*smoothstep(3.,8.,reflected.y+1.8*n(reflected*.35)));
    c+=.13*gloss;
 }
 if((k==145||k==144)&&s==4&&abs(N.y)<.3){
    float blind=smoothstep(.74,.843,frac(uv.y*9.21));
    c*=1.-.071*blind*(1.-smoothstep(7.,22.,d));
 }
 if(k==4||k==143||k==146||k==153)c+=gloss*.33+base*(.16*cos(8.*r.y)+.21*rim);
 if(k==145||k==154)c=base*(.986+.16*low+.06*grain);
 if(k==180){
    float2 q=p.xz*float2(1.24,2.81);
    float wave=n(q+_Time.y*.42)+.51*n(2.*q-_Time.y*.23);
    c=lerp(base,_Haze,.17+.51*rim+.12*wave)+.125*smoothstep(.86,1.,sin(wave*12.6));
    if(_CourtLevel<-.5&&abs(p.y-_CourtLevel)<.023&&N.y>.85&&_BelowStreet<.5){
        float2 distortion=float2(.009,.018)*float2(wave-.74,n(q*1.61-_Time.y*.32)-.5);
        float3 mirrored=tex2Dlod(_WaterImage,float4(clamp(screen+distortion,.002,.998),0,1.19)).rgb;
        c=lerp(c,mirrored,(s==2?.24:.34)+.41*rim)+.034*(wave-.5);
    }
 }
 if(s==2){
    // Soft vinyl, pearl enamel and the shallow bevel of the bath tiles.
    float close=1.-smoothstep(10.,33.,d);
    float laneTile=(k==1||(k==0&&ground<.05&&sky>.7&&p.z<52))?1.:0.;
    if(laneTile>.5||k==148){
        float2 q=uv*(laneTile>.5?3.15:1./.163);
        float2 cell=frac(q);
        float rimX=gridLine(q.x-.031,.034)-gridLine(q.x+.031,.034);
        float rimY=gridLine(q.y-.031,.034)-gridLine(q.y+.031,.034);
        float joint=max(gridLine(q.x,.031),gridLine(q.y,.031));
        float glaze=(1.-joint)*close;
        c+=.062*(rimX-rimY)*close;
        if(laneTile>.5){
            float3 reflected=streetReflection(p,r,3.4+.21*low);
            c=lerp(c,reflected*float3(.96,1.,1.08),glaze*(.055+.24*rim));
            // A double course of inlaid lane markers. The diamonds face downhill.
            float2 band=float2((abs(p.x)-1.746)*3.15,cell.y-.5);
            float diamond=abs(band.x)+abs(band.y);
            float edge=max(.005,fwidth(diamond));
            float mark=1.-smoothstep(.27-edge,.27+edge,diamond);
            float core=1.-smoothstep(.131-edge,.131+edge,diamond);
            c=lerp(c,lerp(float3(.36,.55,.73),float3(1.,.861,.73),core),.81*mark*glaze);
        }
        c+=float3(.116,.155,.191)*glaze*(.45*rim+gloss);
    }
    if(k==181){
        float joint=1.-smoothstep(.005,.009+fwidth(N.y),abs(N.y));
        float3 candy=lerp(base*float3(.81,.623,.83),base*1.08,smoothstep(-.84,.75,N.y));
        candy+=float3(.21,.235,.32)*rim+.27*pow(saturate(dot(r,L)),38.);
        c=lerp(c,candy*(1.-.11*joint),.75);
    }
    if(k==144){
        float shine=abs(r.y+.38*r.z-.148);
        c+=float3(.124,.172,.182)*(1.-smoothstep(.021,.048,shine)) * close;
        c+=float3(.038,.057,.084)*smoothstep(.0,.8,r.y);
    }
    if(k==141||k==148||k==180){
        // Slow reflected pool light anchored to the walls, not to the camera.
        float2 q=uv*float2(4.4,6.2);
        float t=_Time.y*.52;
        float a=sin(q.x+.86*sin(q.y*.92+t))+cos(q.y+sin(q.x*1.31-t));
        float b=cos(1.18*q.y+.58*sin(q.x+t))+sin(1.24*q.x+.56*t);
        float caustic=1.-smoothstep(.013,.137+fwidth(a-b),abs(a-b));
        float bounce=k==180?.16:.105*lane*(1.-smoothstep(.32,2.64,ground))*(1.-sky);
        c+=float3(.63,.95,1.)*caustic*bounce*(1.-smoothstep(12.,42.,d));
    }
    c=c*.9+float3(.107,.061,.082)+.06*rim;
 }
 if(s==4&&k==1)c+=.12*rim*n(uv*1.54);
 if(s==8)c+=float3(.071,.081,.012)*smoothstep(.56,.64,n(p.xz*.64+1.4*low))*sh;
 if(s==1)c=lerp(c,float3(.97,.74,.52),.044)+.018*grain;
 if(s==9){
    if(k==201)c+=.19*gloss+.04*sky;
    if(k==200)c+=.042*sky;
    c+=.045*lane*saturate(1.-ground*.136)*base;
 }
 float fog=1.-exp(-_AirDay*max(0.,d-2.));
 return float4(lerp(c,_Haze,fog),1.);
}
