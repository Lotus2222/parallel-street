// Clear Lombard morning. Sunlit, raked cloud backs above the contrasting warm inversion.
float4 _Front303,_Clock303;
float3 alba(float3 v){
 float y=max(0.,v.y);
 float3 l=normalize(float3(-.455,1,-.853));
 float mu=saturate(dot(l,v));
 float3 base=lerp(float3(1.,.856,.664),float3(.096,.397,.614),1.-exp(-y*3.86));
 base+=float3(.085,.098,.063)*exp(-65.*(y-.207)*(y-.207));
 float2 u=v.xz/(.088+y);
 u=mul(float2x2(.82,-.57,.57,.82),u);
 float2 uv=u*float2(1.12,1.69)+float2(-.0062*_Clock303.y-2.45,6.63-.002*_Clock303.y);
 float f=cloud(uv);
 float g=cloud(uv+float2(.053,.027));
 float veil=cloud(uv*float2(.51,3.1)-17.4);
 float t=smoothstep(.539,.664,f+.049*veil)*(1.-smoothstep(.32,.91,y)*.61)*smoothstep(.024,.198,y);
 float3 vapour=lerp(float3(.685,.76,.764),float3(1.,.98,.833),saturate(.47+(f-g)*4.1+.36*f));
 float3 c=lerp(base,vapour,t);
 c+=float3(.141,.126,.097)*smoothstep(.532,.83,veil);
 c+=float3(.29,.23,.124)*pow(mu,6.)+.35*pow(mu,98.)+(1.-smoothstep(.043,.047,length(v-l)));
 // Streaks above the front move with the same eastward wind as the smoke.
 float shadow=_Front303.x,dust=_Front303.w;
 float2 flow=v.xz/(.156+y)-_Clock303.y*float2(.081,.029);
 float2 strip=float2(flow.x*.32+flow.y*.12,flow.y*2.13-flow.x*.714);
 float race=cloud(strip+2.33);
 float ribs=cloud(strip*float2(1.16,2.41)-13.2);
 float sheet=smoothstep(.425,.683,race+.096*ribs);
 float rim=smoothstep(.57,.7,race+.132*ribs);
 float3 upper=lerp(float3(.347,.516,.651),float3(.056,.253,.477),smoothstep(.012,.64,y));
 float3 broken=lerp(upper,float3(.614,.721,.764),sheet);
 broken+=rim*float3(.438,.228,.058);
 float air=saturate(.61*dust+.38*shadow)*exp(-2.84*y);
 c=lerp(c,broken,shadow*.88*smoothstep(0.,.18,y));
 c=lerp(c,float3(1.,.738,.414),air);
 c+=float3(.29,.171,.067)*(shadow+.59*dust)*pow(mu,9.);
 c+=float3(.22,.103,.029)*dust*exp(-5.*y);
 c+=shadow*(1.-smoothstep(.042,.047,length(v-l)));
 return c;
}
