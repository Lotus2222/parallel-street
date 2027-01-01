#ifndef STREET_FOOT_WATER
#define STREET_FOOT_WATER

// Only evaluated on a street's own water film. Coordinates are metres,
// so a fading wave stays on its original stone while the eye moves.
float _TreadWorld,_TreadLive;
float4 _TreadHits[4],_TreadSteps[4];

// Intersect the incoming eye ray with two brief ballistic sheets of drops
// above the sloping film. The spray shares the pavement's wet/dry clipping.
float treadSpray(float3 p,float2 delta,float grade,float age,float force,float seed){
    float3 ray=_WorldSpaceCameraPos-p;
    float2 parallax=ray.xz/max(.35,ray.y+grade*ray.z);
    float beads=0.;
    [unroll]for(int band=0;band<2;band++){
        float lift=(.78+.43*band)*(.68+.36*force);
        float h=age*(lift-4.905*age);
        float2 q=delta+parallax*max(h,0.);
        float radius=length(q);
        float sector=atan2(q.y,q.x+.00001)*2.864789+seed+5.73*band; // 18 sectors
        float3 noise=frac((floor(sector)+seed)*float3(.517,.1031,.38197));
        float along=(frac(sector)-.21-.58*noise.x)*radius*.349066;
        float outward=radius-(.043+.054*noise.y+age*(.26+.59*noise.z)*force);
        float2 uv=float2(along,outward*.72)/(.0026+.0036*noise.y);
        beads+=exp2(-dot(uv,uv))*smoothstep(.0,.013,h);
    }
    return beads;
}

// xy refracts the street's own reflected colour, z is a signed glint,
// w catches the small highlights on droplets still in the air.
float4 treadWater(float3 p,float film,float street){
    float4 total=0.;
    [branch] if(_TreadLive>.5&&_TreadWorld==street&&film>=.01){
        [loop]for(int j=0;j<4;j++){
            float4 hit=_TreadHits[j],stepData=_TreadSteps[j];
            float3 offset=p-hit.xyz;
            float age=stepData.w;
            float reach=.21+.84*age;
            if(hit.w==0.||dot(offset.xz,offset.xz)>reach*reach||
               abs(offset.y+stepData.z*offset.z)>.145)continue;
            float2 q=offset.xz;
            q.y*=1.+.5*stepData.z*stepData.z;
            // An elongated sole starts an oval which rounds off as it travels.
            q-=stepData.xy*dot(q,stepData.xy)*(.39/(1.+age*8.));
            float r=length(q);
            float2 radial=q/max(.002,r);
            float seed=frac(dot(hit.xz,float2(1.283,3.725)))*9.;
            float rippleNoise=sin(dot(q,float2(27.,18.))+seed)*sin(dot(q,float2(-11.,34.))-seed);
            float front=.082+age*(.89-.19*age);
            float phase=r-front+.010*rippleNoise;
            float envelope=smoothstep(-.19,-.035,phase)*(1.-smoothstep(-.01,.046,phase));
            float power=hit.w*(1.-smoothstep(.06,.92,age))*(.87+.13*rippleNoise);
            float lobe=power*envelope*(sin(69.*phase)+.33*sin(118.*phase+.6));
            float3 slope=float3(radial.x,0.,radial.y);
            float2 bend=mul((float3x3)UNITY_MATRIX_V,slope).xy;
            bend.y*=_ProjectionParams.x;
            total.xy+=bend*float2(.009,.016)*lobe;
            total.z+=lobe*(.032+.086*dot(radial,float2(.58,.81)))+.034*abs(lobe);
            [branch] if(age<.28&&r<.44)
                total.w+=hit.w*treadSpray(p,offset.xz,stepData.z,age,hit.w,seed);
        }
    }
    return total*saturate(film);
}
float3 treadSheen(float3 colour,float4 impact){
    float3 tint=float3(.68,.82,.91);
    colour+=tint*clamp(impact.z,-.052,.083);
    return lerp(colour,tint,.43*saturate(impact.w));
}
#endif
