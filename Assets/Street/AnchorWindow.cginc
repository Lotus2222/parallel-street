// The building and its shadow are never cut open. Only shaded fragments
// of the occupant can write into the narrow depth interval at this pane.
#ifndef ANCHOR_WINDOW
#define ANCHOR_WINDOW
float4 _RevealBase, _RevealPlane;
float PaneDepth(float3 world){
    float3 a=_WorldSpaceCameraPos-_RevealBase.xyz;
    float3 ray=world-_WorldSpaceCameraPos;
    float front=dot(a.xz,_RevealPlane.xy);
    float along=-dot(ray.xz,_RevealPlane.xy);
    if(front<.23 || along<.001)discard;
    float3 at=a+ray*(front/along);
    float edge=dot(at.xz,float2(_RevealPlane.y,-_RevealPlane.x));
    if(abs(edge)>=_RevealBase.w || at.y<=0. || at.y>=_RevealPlane.z)discard;

    // Preserve perspective, pose and self-occlusion. Keep sash bars, posts,
    // intervening buildings and real foreground traffic in front of the face.
    float behind=clamp(along-front,-.25,1.45);
    float3 onGlass=_WorldSpaceCameraPos+ray*((front-.022+.010*behind)/along);
    float4 clipPos=UnityWorldToClipPos(onGlass);
    return clipPos.z/clipPos.w;
}
#endif
