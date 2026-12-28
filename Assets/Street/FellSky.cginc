// The gap in the bank of clouds is low over the promontory. View direction
// is unwrapped on three separate decks with their own wind and perspective.
float4 _FellWeather;
float3 fellSky(float3 v){
    float s=_FellWeather.y,tm=_FellWeather.x,flash=_FellWeather.z;
    float t=tm*(.017+.079*s);
    float y=max(v.y,0.);
    float az=atan2(v.x,v.z);
    float horizon=saturate(dot(v,normalize(float3(-.19,.19,1.))));
    float gleam=pow(horizon,13.);
    float2 wind=float2(t,-t*.29);
    float2 a=v.xz/(.171+y);
    float2 b=v.xz/(.064+y);
    float filaments=cloud(float2(az*2.05+wind.x*.38,y*15.2+wind.y));
    float cirrus=cloud(a*2.6+wind*.42+filaments*.74);
    float2 flow=a*1.31+wind;
    float drift=cloud(flow*.73+cirrus*.784);
    float great=cloud(flow*1.627+drift*2.66);
    float m=great*.561+drift*.37+cirrus*.172;
    float bank=smoothstep(.014,.336,y-.026*gleam+.178*(m-.52));
    float3 zenith=lerp(float3(.394,.493,.582),float3(.183,.243,.323),s);
    float3 mist=lerp(float3(.662,.716,.747),float3(.811,.717,.573),horizon*horizon);
    float3 c=lerp(mist,zenith,smoothstep(.016,.946,y));
    float opening=exp(-8.1*abs(y-.149))*gleam;
    c+=float3(.437,.297,.151)*opening;
    c+=float3(.248,.192,.089)*opening*(filaments-.4);
    float3 base=lerp(float3(.62,.653,.704),float3(.096,.143,.193),saturate(m*1.47-.128+.22*s));
    float3 face=base+float3(.257,.218,.152)*pow(horizon,3.)*(1.-bank*.79);
    float opaque=smoothstep(.246,.76,m+bank*.266-.106*gleam+.095*s);
    c=lerp(c,face,opaque*bank*(.66+.338*s));
    float rim=pow(saturate(1.-abs(.495-m)*5.),2);
    c+=rim*opening*float3(.137,.109,.056);
    float2 under=b*.65+wind*1.964;
    float wisps=cloud(under*1.571+.68*cloud(under*.733));
    float skirt=smoothstep(.469,.733,wisps-.109*gleam+.054*y);
    float3 cinder=float3(.162,.213,.273)+.091*(1.-y)+.097*(1.-great);
    c=lerp(c,cinder,skirt*(.21+.68*s)*smoothstep(.049,.254,y));
    c+=float3(.193,.199,.223)*(cirrus-.43)*bank;
    float angle=az-_FellWeather.w;
    float stormlight=exp(-abs(angle)*3.73)*flash;
    c+=stormlight*float3(.643,.732,.967)*(.54+great*.81);
    if(abs(angle)<.28&&flash>.063){
        float split=y*.21+(.023*n(float2(y*41,58))+.012*n(float2(y*94,75))+.006*n(float2(y*212,13))-.02);
        float d=abs(angle-split);
        float lineGlow=.77*exp(-d*1120.)+.327*exp(-d*168.);
        c+=float3(.81,.91,1.)*lineGlow*sqrt(flash)*(1.-smoothstep(.33,.47,y));
    }
    return lerp(mist,c,smoothstep(-.062,.09,v.y));
}
