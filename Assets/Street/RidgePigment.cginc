// All wear follows the object or the grade. None of the soiling is screen space.
float printHash(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.11369,.13787));
    q+=dot(q,q.yzx+19.19);
    return frac((q.x+q.y)*q.z);
}
float dyeNoise(float2 p){
    float2 g=floor(p),a=frac(p);
    a*=a*(3.-2.*a);
    return lerp(lerp(printHash(g),printHash(g+float2(1,0)),a.x),
                lerp(printHash(g+float2(0,1)),printHash(g+1),a.x),a.y);
}
float cloudShade(float3 p){
    float2 q=p.xz+p.y*float2(.721,1.407)-_Time.y*float2(.614,.249);
    float n=dyeNoise(q*.062+5.1)+.39*dyeNoise(q*.154+7.61);
    return .29+.71*smoothstep(.38,.934,n);
}
float3 limewash(float3 base,float2 uv,float rise,float grain,float3 p,float3 N){
    float2 wall=uv*float2(1.,.83);
    float3 rough=MAP(_FellMasonry,wall*.363);
    float erosion=MAP(_FellCrag,wall*1.79).r;
    float coarse=dyeNoise(wall*1.12+14.3);
    float flake=.81*grain+.465*(erosion-.43)+.339*(rough.g-.451);
    float drip=dyeNoise(wall*float2(19.,1.98)+coarse*.432);
    float stripe=dyeNoise(wall*float2(5.1,.641)+.21*flake);
    float capillary=saturate((.574+.79*coarse+.3*stripe-rise)*1.254);
    float localHeight=mul(unity_WorldToObject,float4(p,1.)).y;
    float cornice=min(abs(localHeight-3.),abs(localHeight-5.71));
    float soot=(1.-smoothstep(.08,1.42,cornice))*(.426*drip+.71*stripe);
    float grime=saturate(.119+capillary*.574+.608*soot+.227*drip+.192*stripe-.301*coarse-flake*.861);
    float broken=smoothstep(.661,.817,grime+.335*grain+.11*coarse);
    float patch=1.-smoothstep(.49,.513,abs(.561+flake*1.6)-grime*.2);
    base*=float3(.97,.925,.861)*(.943+.61*flake+.157*coarse);
    base=lerp(base,base*float3(.517,.458,.41),grime);
    float3 render=float3(.341,.279,.218)*(.383+1.31*rough.g+.621*erosion);
    base=lerp(base,render,broken*saturate(.794+.133*patch));
    base*=1.-.172*capillary;
    return base;
}
float3 wornLacquer(float3 base,float2 st,int k,float grit,float height){
    float3 wood=MAP(_HFTimber,st*float2(.881,.438));
    float fibre=MAP(_FellBark,st*float2(2.087,.57)).g;
    float dirt=dyeNoise(st*float2(3.73,1.94));
    float crack=MAP(_FellCrag,st*2.815).r;
    float rub=smoothstep(.69,.788,crack*.55+.26*dirt+fibre*.397+grit*.48);
    float3 exposed=wood*float3(.882,.673,.513);
    float shadow=1.-.239*(1.-smoothstep(.289,1.37,height));
    base*=.908+(fibre-.35)*.396+.685*grit+.293*(wood.r-.36);
    if(k==607)base*=.937+.063*cos(st.y*143.);
    return lerp(base,exposed,rub*.821)*shadow;
}
float3 temperMetal(float3 base,float2 st,float rough,int k){
    float t=dyeNoise(st*float2(6.,2.7))+.281*dyeNoise(st*23.);
    float oxide=smoothstep(.757,1.097,t+rough*.844);
    float3 verdigris=float3(.164,.291,.245);
    float scale=k==637?.97:k==606?.606:k==631?.619:k==628?.193:.241;
    return lerp(base*(.929+.237*rough-.132*t),verdigris,oxide*scale);
}
// Dark walls and two light sources inside the shrine. A warm window
// grazing one cheek, then the broad, moving reflection of the lamp bank.
float3 chasedGold(float3 p,float3 N,float3 V,float3 base,int k){
    float3 q=p-float3(6.746,1.655,23.6);
    float2 st=p.zy+.234*p.x;
    float age=.59*MAP(_FellCrag,st*4.21).r+.41*MAP(_FellBark,st*3.73).r-.409;
    float3 L=normalize(float3(-.571,.41,-.748));
    float3 B=normalize(float3(5.171,.026,23.615)-p);
    float a=saturate(dot(N,L)*.857+.143);
    float b=saturate(.16+.873*dot(N,B));
    float flame=.921+.043*sin(4.613*_Time.y+p.x*2.)+.039*sin(8.7*_Time.y+p.z*4.);
    float flash=1.-smoothstep(.173,.746,abs(q.z+.246+q.y*.492+.311*q.x));
    float warm=flame*(.642+.289*saturate(-q.y));
    float facing=saturate(dot(V,N));
    float3 mid=float3(.123,.092,.071)+a*(.449+.389*flash)*float3(1.,.824,.63)+b*warm*float3(.457,.278,.117);
    float3 R=reflect(-V,N);
    float spec=pow(saturate(dot(R,L)),18.)*(.484+.467*flash);
    float bounce=pow(saturate(dot(R,B)),12.)*warm;
    float rim=pow(1.-facing,3.)*(.416+.538*a);
    float3 gleam=float3(1.,.877,.56);
    float3 sky=float3(.212,.328,.418)*pow(saturate(dot(R,normalize(float3(-.142,.438,.884)))),5.);
    if(k==632)return base*(.339+1.41*a)+.14*sky+gleam*(.327*spec+.081*bounce);
    if(k==634)return base*(.387+.667*a+.352*b)*(.863+age*.39);
    if(k==630)return base*(mid+.097)*(.895+age*.697)+gleam*(.176*spec+.066*bounce+.09*rim);
    float flaw=smoothstep(.541,.821,age+.474*dyeNoise(st*14.2)+.261*dyeNoise(st*45.));
    float clean=k==629?.866:1.264;
    float3 c=base*mid*(1.+age*.451*clean)+gleam*(.692*spec+.277*bounce+.169*rim)+.443*sky;
    c*=1.-flaw*clean*.277;
    return c;
}
