// The two surfaces meet under the first line of the crossing.
#include "StreetFootWater.cginc"
float _BelowStreet;
float4 _HFViews;
Texture2D _WetImage, _WaterImage;
SamplerState sampler_WetImage, sampler_WaterImage;

float2 eaveRings(float2 p,float time){
    // Intermittent drops left in the trees and awnings. At most one
    // impact per patch at a time, with the little return wave behind it.
    float2 a=p*1.14;
    float2 cell=floor(a);
    float seed=h(cell+41.76);
    float t=time*(.22+.26*seed)+17.33*seed;
    float age=frac(t)*3.35;
    float2 delta=frac(a)-.23-.54*float2(h(cell+floor(t)*2.3),h(cell.yx+floor(t)+14.));
    float radius=max(.001,length(delta));
    float wave=radius-.239*age;
    float crest=exp(-2930.*wave*wave)-.56*exp(-2300.*(wave+.048)*(wave+.048));
    return delta/radius*crest*saturate(1.-age)*step(.33,seed);
}
float3 wetAsphalt(float3 c,float3 p,float3 E,float2 screen,float wet,float dist,float grit,float grain,float rough,int k){
    float2 st=p.xz;
    float crossing=step(52.,p.z);
    float3 nrm=normalize(float3(0,1,.072*(1.-crossing)));
    float graze=pow(1.-saturate(dot(nrm,E)),2.84);
    float2 detail=float2(n(st*float2(11.,27.)),n(st*float2(14.,34.)+11.))-.5;
    float2 ripple=eaveRings(st,_Time.y)*(1.-smoothstep(4.,16.,dist));
    float edge=smoothstep(1.65,1.99,abs(p.x))*(1.-crossing);
    float flow=(n(st*float2(21.2,2.61)+float2(.4,-_Time.y*.42))-.5)*edge;
    float2 jog=(detail*float2(.015,.045)+float2(grain,grit)*float2(.007,.014))
              *(1.-.794*wet)+float2(.003,.008)*flow;
    jog+=ripple*float2(.015,.039);
    jog*=1.-.53*smoothstep(9.,32.,dist);
    float4 tread=treadWater(p,smoothstep(.12,.85,wet),23.);
    float2 uv=clamp(screen+jog+tread.xy,.002,.998);
    float mip=2.44-2.16*wet+.67*rough+smoothstep(9.,48.,dist);
    float3 mirror;
    if(crossing>.5&&_HFViews.y>.5){
        mirror=_WaterImage.SampleLevel(sampler_WaterImage,uv,mip).rgb;
    }else if(crossing<.5&&_HFViews.x>.5){
        mirror=_WetImage.SampleLevel(sampler_WetImage,uv,mip).rgb;
    }else{
        mirror=streetReflection(p,reflect(-E,nrm),2.6);
    }
    float glaze=(.067+.133*graze)+wet*(.182+.392*graze);
    float stripe=(k==214?smoothstep(.248,.519,c.r):0.);
    float shore=1.-smoothstep(.941,.999,max(abs(screen.x-.5),abs(screen.y-.5))*2.);
    glaze*=lerp(.595,1.,shore)*(1.-.51*stripe);
    c=lerp(c,mirror*float3(.952,.98,1.017),glaze);
    c+=.092*abs(ripple.x+ripple.y)*wet;
    return treadSheen(c,tread);
}
// Soft local spill from the fluorescent tubes and street lamps.
// Coordinates follow the same facade pitch and grade as HFStreet.cs.
float3 eveningSpill(float3 p,float level,float3 N,int k){
    float ax=abs(p.x);
    float3 spill=0.;
    if(p.z<49.5&&level<5.33&&ax<6.5){
        float bay=(p.z+10.66-step(0.,p.x)*.27)/6.91;
        float lot=floor(bay+.5);
        float centre=(bay-lot)*6.91;
        float open=step(.5,abs(lot-(p.x<0.?1.:5.)))*step(.5,abs(lot-7.));
        float2 arch=float2((ax-3.875)*.702,centre*.39);
        float spillY=exp(-.382*pow(abs(level-1.481),2.));
        float3 lamp=lerp(float3(.307,.224,.132),float3(.169,.26,.233),step(.44,h(float2(lot,sign(p.x)))));
        spill+=LinePower(p.x,p.z-centre)*lamp*(.31+.69*open)*exp(-dot(arch,arch))*spillY;
        float z=abs(p.z-6.615);
        z=min(z,min(abs(p.z+7.205),min(abs(p.z-20.435),min(abs(p.z-34.255),abs(p.z-45.788)))));
        float2 delta=float2(p.x+1.097,z);
        spill+=LinePower(-1.097,p.z)*float3(.214,.135,.049)*exp(-.097*dot(delta,delta))*(.67+.33*saturate(N.y));
    }
    if(p.z>=48.&&level<5.47){
        float2 bulb=float2(abs(ax-4.431),p.z-62.077);
        spill+=LinePower(p.x,62.077)*float3(.356,.194,.071)*exp(-dot(bulb,bulb)*.093);
        float3 delta=float3((p.x-1.55)*.156,(p.z-64.19)*.42,(level-1.87)*.45);
        spill+=LinePower(1.55,64.19)*float3(.243,.278,.224)*exp(-dot(delta,delta));
    }
    return spill;
}
