float3 _RidgeSun;
float3 ridgeSky(float3 v){
    float y=max(0.,v.y);
    float s=saturate(dot(v,_RidgeSun));
    float3 sky=lerp(float3(.882,.768,.702),float3(.159,.453,.546),smoothstep(.027,.537,y));
    sky=lerp(sky,float3(.074,.194,.323),smoothstep(.397,.939,y));
    float2 q=v.xz/(y+.134)*float2(2.14,3.67)-_Time.y*float2(.0084,.00365);
    float billow=cloud(q+.18*cloud(q*1.56));
    float cirrus=cloud(q*float2(.746,1.42)+11.72);
    float mass=smoothstep(.547,.743,billow+.046*cirrus);
    float3 white=lerp(float3(.638,.566,.586),float3(1.,.841,.631),smoothstep(.553,.681,billow));
    sky=lerp(sky,white,saturate(mass+.335*smoothstep(.531,.771,cirrus)));
    sky+=float3(1.,.85,.623)*(.273*pow(s,11.)+.63*pow(s,193.)+1.4*smoothstep(.99976,.99994,s));
    return sky;
}
