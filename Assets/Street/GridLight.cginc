#ifndef STREET_FEED
#define STREET_FEED
// One short stretch, two independent branches. Evaluate at the source,
// not the camera or the receiving pixel, so a lamp and its pool go out
// together. Preserve diffuse daylight, sky and background reflections.
float4 _StreetFeed;  // z centre, core half-width, left and right loss
float LinePower(float x,float z){
    float drop=lerp(_StreetFeed.z,_StreetFeed.w,smoothstep(-.58,.58,x));
    float zone=1.-smoothstep(_StreetFeed.y,_StreetFeed.y+6.,abs(z-_StreetFeed.x));
    return 1.-zone*drop;
}
float Fixture(float3 p){return LinePower(p.x,p.z);}
#endif
