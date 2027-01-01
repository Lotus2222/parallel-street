#ifndef LANE_MATERA_STONE
#define LANE_MATERA_STONE

// Supplied by Walk.fellMaps. Coordinates and chip widths are in metres.
Texture2D _FellMasonryN, _FellCourses, _FellCoursesN, _FellSlabsARM;

void SassiSurface(float3 p, float2 q, int k, bool road, float dist, float2 glance,
                  inout float3 hue, inout float2 bump)
{
    // Use the footprint of the unwarped surface. In particular, a crossed
    // gutter or a chipped corner must not push a whole pixel quad up a mip.
    float2 dx=ddx(q), dy=ddy(q);
    float2 aa=abs(dx)+abs(dy);
    float closeUp=1.-smoothstep(7.,32.,dist);
    float2 bed=q*float2(.159,.214);
    float coarseLod=.5*log2(max(2048.,dot(aa,aa)*174000.));
    float tide=_FellCrag.SampleLevel(sampler_FellCrag,bed,coarseLod).r-.38;
    float salt=_FellCrag.SampleLevel(sampler_FellCrag,bed.yx+.37,coarseLod+.7).r-.38;
    float grain=STONE(_FellCrag,q*.812).r-.38;
    float pore=STONE(_FellCrag,q*3.13).r-.38;
    float2 relief=STONE(_FellCragN,q*.812).rg-.5;
    float2 warp=float2(tide,salt)*.39+float2(grain,pore)*.019;
    float pits=smoothstep(.052,.151,-pore-.18*grain)*closeUp;
    float luma=1.+.79*grain+.76*pore+.87*tide-.18*pits;
    // Grain finer than the blocks: a fresh area of the scan, turned away
    // from the bed lines. Fade by screen footprint to avoid crawling dots.
    float polish=closeUp*(1.-smoothstep(.0016,.008,max(aa.x,aa.y)));
    float dust=0;
    [branch] if(polish>.001){
        float2 fine=float2(.8*q.x+.6*q.y,.8*q.y-.6*q.x)*1.767;
        float3 fleck=_FellCrag.SampleGrad(sampler_FellCrag,fine+.28,dx*1.767,dy*1.767).rgb;
        dust=(fleck.g-.306)*polish;
        luma+=.875*dust-.093*smoothstep(.09,.169,-dust-.33*pore);
    }
    const float3 weights=float3(.27,.59,.14);

    [branch] if (road || k==903) {
        // Broken, tightly fitted fieldstone between larger stones. The old
        // rain channels and occasional cross courses use paler dressed setts.
        float rim=abs(p.x);
        float2 broken=float2(.127,.146);
        float2 uv=(q+warp)*broken;
        float3 field=_FellMasonry.SampleGrad(sampler_FellCrag,uv,dx*broken,dy*broken).rgb;
        float2 fieldN=_FellMasonryN.SampleGrad(sampler_FellCrag,uv,dx*broken,dy*broken).rg;
        // This particular atlas encodes a flat tangent at about 187/255.
        fieldN=(fieldN*fieldN-float2(.526,.537))*2.43;
        float chips=.053*grain+.037*pore;
        float gutter=.123-abs(rim-1.72+chips);
        float stepLine=.129-abs(frac((p.z+.29+.45*salt)/3.67)-.5)*3.67+chips;
        float edge=max(gutter,stepLine);
        float blend=.003+.57*(gutter>stepLine?aa.x:aa.y);
        float dressed=road?smoothstep(-blend,blend,edge):1.;
        float joint=road?(1.-smoothstep(.004,.015+blend,abs(edge)))*saturate(1.-4.*blend):0.;
        float2 scale=road?float2(.258,.34):float2(.282,.229);
        float2 st=(q+warp*.52)*scale;
        float3 setts=_FellSlabs.SampleGrad(sampler_FellCrag,st,dx*scale,dy*scale).rgb;
        float2 settN=_FellSlabsN.SampleGrad(sampler_FellCrag,st,dx*scale,dy*scale).rg-.518;
        float2 arm=_FellSlabsARM.SampleGrad(sampler_FellCrag,st,dx*scale,dy*scale).rg;
        float depth=lerp(1.-smoothstep(.143,.273,field.g),smoothstep(.585,.811,arm.g+.76-arm.r),dressed);
        float wear=road?1.-smoothstep(.13,.45,abs(rim-.91+.91*tide)):0.;
        float seam=saturate(depth+joint);
        float bedLevel=lerp((dot(field,weights)-.325)*2.02,(dot(setts,weights)-.544)*1.63+.113,dressed);
        float3 mineral=lerp(field,setts,dressed);
        float3 tint=mineral-dot(mineral,weights);
        float3 stone=road?float3(.658,.595,.521):lerp(float3(.733,.676,.605),hue,.32);
        float verge=smoothstep(1.5,2.98,rim);
        float moss=saturate(.23+verge*.66-3.43*tide+1.98*grain-wear*.29);
        hue=(stone+tint*.77)*clamp(luma+bedLevel+.075*wear-.239*joint-.104*seam,.32,1.44);
        hue*=lerp(float3(1.,1.,1.),float3(.505,.79,.372),moss*seam);
        bump=lerp(fieldN,settN*2.24,dressed)+relief*.68;
        bump*=.64+.36*closeUp;
        return;
    }

    // Low-contrast mortar, irregular bed heights and streaks of mineral salts.
    // The scanned stone face supplies both its veins and the matching normal.
    float2 scale=float2(.204,.229);
    float2 st=(q+warp*float2(.57,.36))*scale;
    // Shallow parallax on exposed stone. A grazing view along the street
    // reveals the lip of a block without shifting the whole wall.
    [branch] if(k==900 && dist<15.){
        float3 face=_FellCourses.SampleGrad(sampler_FellCrag,st,dx*scale,dy*scale).rgb;
        float profile=clamp((dot(face,weights)-.49)*.047,-.008,.006);
        st+=glance*scale*(profile*(1.-smoothstep(4.,15.,dist)));
    }
    float3 blocks=_FellCourses.SampleGrad(sampler_FellCrag,st,dx*scale,dy*scale).rgb;
    float courseValue=dot(blocks,weights)-.491;
    if(k==914){
        // The skyline already carries a light solution in its vertex colours.
        hue*=clamp(luma+courseValue*.793+.59*salt,.59,1.34);
        return;
    }

    float2 blockN=_FellCoursesN.SampleGrad(sampler_FellCrag,st,dx*scale,dy*scale).rg-.5;
    float streak=STONE(_FellCrag,q*float2(1.13,.147)).r-.38;
    float level=p.y+.072*p.z;
    float base=p.z<52.4?1.-smoothstep(.054,1.19,level+tide*2.43+grain*.74):0.;
    float erosion=smoothstep(.031,.123,-tide+.68*grain-.55*streak+.037*base);
    float exposed=k==900?.986-.176*erosion:k==902?.022+.61*erosion:0.;
    float raw=k==901?1.:0.;
    float rough=raw+erosion*(1.-raw);
    float scab=smoothstep(.081,.196,-grain-.57*pore-.63*tide)*rough;
    float fissure=smoothstep(.059,.21,-courseValue)*exposed;
    float green=base*saturate(.18-3.1*streak-3.8*tide+.56*fissure+.163*scab);
    float density=luma+.55*streak+salt+1.11*exposed*courseValue-.137*fissure;
    density+=rough*(.68*grain+.76*pore+.91*tide)-scab*.18;
    hue*=clamp(density,.427,1.48)*(1.-.327*base);
    hue*=1.+(blocks-dot(blocks,weights))*exposed*.627;
    float chip=smoothstep(.033,.142,-dust+.37*grain-.31*pore);
    hue*=1.+polish*(.31*dust-.119*chip);
    hue*=1.+float3(.021,-.009,-.048)*smoothstep(.156,.296,scab+fissure+chip*.46);
    hue*=lerp(float3(1.,1.,1.),float3(1.05,.896,.758),erosion);
    hue*=lerp(float3(1.,1.,1.),float3(.533,.72,.419),green);
    bump=blockN*(2.25*exposed)+relief*(.93+1.69*rough);
    bump*=.55+.45*closeUp;
}

#endif
