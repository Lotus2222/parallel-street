// Sign dimensions and a stable per-face seed are stored in the RGB channels
// of the print mesh. In every layout a.y=0 is the sheltered top edge.
Texture2D _HFOrange;
float3 paintedFrame(float3 tint,float2 p,float grit,float age){
    float pattern=n(p*float2(7.6,2.4))*.49+n(p*float2(24.,13.4))*.26+.25*n(p*76.);
    float rust=smoothstep(.584,.716,pattern+.14*grit+.081*age);
    float3 oxide=lerp(float3(.209,.137,.087),float3(.519,.266,.125),saturate(.37+grit+age));
    tint=lerp(tint,float3(.51,.448,.345),.14+.109*age);
    tint*=.724+.28*pattern+.095*grit;
    return lerp(tint,oxide,rust*.92);
}
float3 bottleSleeve(float2 a){
    // Label corners in the original 1024 x 1536 photograph. Use the dyes
    // of a fresh label on the shelf, while the outdoor print loses density.
    float2 px=float2(268.,872.)+(a.x-.5)*float2(266.,-52.)+(a.y-.5)*float2(68.,372.);
    float2 uv=px/float2(1024.,1536.);
    uv.y=1.-uv.y;
    float3 ink=_HFOrange.SampleGrad(sampler_HFPrint,uv,ddx(uv),ddy(uv)).rgb;
    return saturate(1.-(1.-ink)*float3(1.86,1.48,1.97));
}
float3 orangePrint(float2 a,float2 size,float seed,float3 p,float3 N,float3 E,float grit){
    float2 st=float2(a.x,1.-a.y);
    float3 photo=_HFOrange.SampleGrad(sampler_HFPrint,st,ddx(st)*.84,ddy(st)*.84).rgb;
    // Clear coated stock. Leave the top band under the lintel darker.
    float exposure=smoothstep(.1,.83,a.y+.12*a.x+.09*n(3.*a+seed));
    float shelter=1.-smoothstep(.009,.012,a.y);
    float fade=.046+.19*exposure-.21*shelter;
    photo=lerp(photo,float3(.968,.975,.989),fade);
    float2 edge=min(a,1.-a)*size;
    float rim=1.-smoothstep(.0005,.007,min(edge.x,edge.y));
    photo*=1.-.095*rim+.019*grit;
    float3 sky=streetReflection(p,reflect(-E,N),2.62);
    return lerp(photo,sky,.019+.135*pow(1.-saturate(dot(E,N)),3.));
}
float signYears(int id,float seed){
    float age=.49+.31*seed;
    if(id==8||id==17||id==15||id==36)age=.94;          // hand-painted trade signs
    if(id==22||id==10||id==5||id==9||id==45)age=.789;
    if(id==3||id==4||id==42)age=.757;                   // street and door enamel
    if(id==7||id==18||id==44||id==62)age=.393;
    if(id==0)age=.611;
    if(id==1||id==2||id==31)age=.395;                   // sheltered post office
    if(id==32||id==33||id==40||id==88||id==89||id==95)age=.28;
    return saturate(age*(.861+.267*seed));
}
void agedSign(inout float3 ink, inout float3 indirect, int id, float2 a, float2 size, float seed, float grit, float3 world){
    bool paper=id==32||id==33||id==34||id==35||id==37||id==40||id==63||id==88||id==89||id==94||id==95;
    bool street=id==3||id==4||id==42;
    bool box=id>=16&&id<=31;
    bool fabric=id==5||id==6||id==7||id==11||id==12||id==36||id==44||id==62;
    bool office=id<=2;
    float age=signYears(id,seed);
    float2 q=a*size;
    float2 edge=min(a,1.-a)*size;
    float leftRight=edge.x, top=q.y, bottom=size.y-q.y;
    float edgeDist=min(leftRight,edge.y);
    float2 offset=float2(seed*31.51+id,9.87*seed-id);
    float2 surface=q+offset;
    float2 pattern=surface*.393;
    float3 wall=_HFLime.SampleGrad(sampler_HFCement,pattern,ddx(pattern),ddy(pattern)).rgb;
    float2 scuffs=tex2Dgrad(_Aggregate,surface*.631,ddx(q)*.631,ddy(q)*.631).ba-.5;
    float flaky=clamp((wall.r-.453)*3.73,-.56,.56);
    float broad=n(surface*float2(1.73,1.27))-.5;
    float patches=n(surface*float2(5.74,7.61))-.5;
    float fine=n(surface*51.79)-.5;
    float swale=flaky*.47+patches*.31+grit*.29+.27*scuffs.x+.153*fine;
    float wetStripe=n(surface*float2(22.,1.4))*.62+n(surface*float2(47.,2.23))*.38;
    float water=pow(saturate(wetStripe+.128*grit),3.);
    float margin=1.-smoothstep(.003,.078,edgeDist);
    float runoff=exp(-top*(3.2+4.*(1.-wetStripe)))*water;
    float tide=exp(-bottom*(12.1-8.49*water));
    float sideShadow=exp(-leftRight*18.);
    float sheltered=1.-smoothstep(.006,.027,edgeDist);
    float wear=age*(.66+.26*a.y+.33*broad+.18*patches+swale*.439+.093*seed);
    float lum=dot(ink,float3(.281,.583,.136));
    // Sun-exposed red vinyl loses yellow and magenta. Light panels gather
    // tobacco-coloured deposits, with only a narrow protected strip at the rim.
    float3 chalk=lerp(float3(.812,.766,.653),float3(.795,.808,.758),seed);
    float wash=wear*(fabric?.488:.35)*(1.-.515*sheltered);
    if(box)wash*=.877;
    if(paper)wash*=.455;
    float3 pigment=lerp(ink,ink*.58+lum*.42,wear*.46);
    ink=lerp(pigment,chalk,saturate(wash));
    ink*=1.-age*float3(.017,.065,.131)*smoothstep(.51,.914,lum);
    ink*=1.+age*(.242*swale+.092*broad+.047*patches);
    ink*=1.-age*(.12*margin+.154*tide+.18*runoff+.072*water+.116*sideShadow);
    if(paper){
        ink*=1.-.067*margin;
        return;
    }
    if(box){
        // Fluorescent tube in the centre, dirty end caps, water in the sill.
        float lamp=(.79+.21*sin(a.x*3.14159))*(.697+.303*smoothstep(.003,.16,edge.y));
        float end=(id==22||id==17)?smoothstep(.57,1.,a.y):smoothstep(.73,1.,1.-a.y)*.41;
        indirect*=lamp*(1.-.243*age*end);
        float sillMark=bottom+.006*patches+.005*scuffs.x;
        ink*=1.-.192*age*(1.-smoothstep(.018,.031,sillMark));
    }
    // Oxides form around the actual screw pattern, then drain down the panel.
    float pitch=clamp(min(size.x,size.y)*.066,.019,.052);
    float parts=size.x>3.4?floor(size.x/1.32+.5):1.;
    float span=(size.x-2.*pitch)/parts;
    float u=(q.x-pitch)/span;
    float railX=abs(frac(u+.5)-.5)*span;
    float localSeed=h(float2(floor(u+.5),seed*83.9+step(.5,a.y)));
    float2 screw=float2(railX,abs(edge.y-pitch));
    float corner=1.-smoothstep(.018,.169,length(edge));
    float metal=fabric?.38:box?.61:1.;
    float pit=length(screw)+.016*swale+.004*fine;
    float spot=1.-smoothstep(.008,.019+(.016+.031*localSeed)*age,pit);
    float dy=max(0.,top-pitch);
    float trickle=exp(-railX*(49.-11.*wetStripe))*exp(-dy*(3.05+12.*(1.-localSeed)));
    trickle*=smoothstep(.0,.012,dy)*(.48+.92*wetStripe+.42*fine);
    float oxide=saturate((spot+trickle*.94)*age*(.64+.63*localSeed));
    float edgeNoise=.47*swale+.186*patches+.158*scuffs.y+.18*fine;
    float roughEdge=edgeDist+.049*edgeNoise+.0027*grit;
    float scale=age*(.006+.032*corner+.015*water+.006*tide);
    float worn=(1.-smoothstep(scale-.004,scale+.004,roughEdge))*metal;
    float chipped=smoothstep(.332,.429,swale+.142*broad+.11*scuffs.y+.103*age);
    chipped*=age*age*(.47+margin*.65)*metal;
    float3 bare=lerp(float3(.287,.251,.196),float3(.716,.669,.572),saturate(.59+flaky+fine));
    float3 rust=lerp(float3(.272,.149,.089),float3(.617,.352,.164),saturate(.49+swale+grit));
    ink=lerp(ink,bare,saturate(chipped+worn*.57));
    ink=lerp(ink,rust,saturate(oxide*.776+worn*(.51+.4*wetStripe)+.237*age*runoff));
    ink*=1.-.44*(1.-smoothstep(.004,.014,pit));
    if(fabric){
        // Tension marks radiate from each eyelet. No UV warping of the type.
        float tension=exp(-length(screw)*5.4)*sin(115.*railX+56.*screw.y+patches*2.2);
        float wrinkle=sin(52.*q.x+.93*q.y+patches*4.);
        ink*=1.+.108*tension+.028*wrinkle*saturate(1.-55.*fwidth(q.x));
        ink=lerp(ink,float3(.878,.832,.719),.31*age*smoothstep(.27,.417,swale+.12*water));
    }else if(parts>1.){
        // Slightly mismatched paint on adjacent lengths of folded metal.
        float width=max(.0005,fwidth(q.x));
        float joint=(1.-smoothstep(.0012,.0025+width,railX))*saturate(.0035/width);
        float sheet=clamp(floor(u),0.,parts-1.);
        ink*=1.+age*.084*(h(float2(sheet,seed*21.))-.5)-.437*joint;
        ink*=1.-.088*age*exp(-railX*28.)*(.37+wetStripe);
    }
    // Fine pale scratches and old tape shadows on the exposed outer edge.
    if(id==22||id==10||id==17||id==8||id==21){
        float2 remnant=(q-float2(size.x*.923,size.y*(.53+.27*seed)));
        remnant.x+=.134*remnant.y;
        float r=max(abs(remnant.x)-.051,abs(remnant.y)-.022)+.006*swale;
        ink=lerp(ink,float3(.741,.632,.455),.389*(1.-smoothstep(.0,.005,r)));
    }
}
