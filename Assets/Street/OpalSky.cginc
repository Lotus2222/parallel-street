// A broad rim of morning light on the limb, with a second, much nearer moon.
// Tangent coordinates keep the circles round at any field of view.
float3 opalSky(float3 v){
    float alt=v.y;
    float3 pink=float3(1.,.799,.738);
    float3 c=lerp(float3(.992,.879,.752),pink,smoothstep(-.04,.107,alt));
    c=lerp(c,float3(.706,.764,.914),smoothstep(.058,.34,alt));
    c=lerp(c,float3(.326,.659,.852),smoothstep(.235,.65,alt));
    c=lerp(c,float3(.189,.459,.712),smoothstep(.57,1.,alt));
    float3 axis=normalize(float3(.343,.366,1.));
    float3 east=normalize(cross(float3(0,1,0),axis));
    float3 north=cross(axis,east);
    float2 p=float2(dot(v,east),dot(v,north))/.153;
    float r=length(p);
    if(dot(axis,v)>.8){
        float z=sqrt(saturate(1.-r*r));
        float3 q=float3(.858*p.x-.514*p.y,.514*p.x+.858*p.y,z);
        float t=q.y+.125*z;
        float band=n(float2(t*12.,q.x*.83))*.4+n(float2(t*48.,q.x*1.61))*.12;
        float3 violet=lerp(float3(.681,.681,.878),float3(.964,.781,.791),band+.18);
        float d=dot(q,float3(.456,.759,.29));
        float3 lit=lerp(float3(1.,.841,.69),float3(1.,.968,.825),band+.36);
        float3 body=lerp(violet,lit,smoothstep(.012,.27,d));
        body+=float3(.029,.017,.012)*smoothstep(.51,.62,n(float2(t*19.+band,.63*z)));
        body-=float3(.041,.053,.042)*(1.-smoothstep(.006,.023,abs(t+.23)));
        body+=.11*pow(saturate(r),8.);
        body=lerp(body,float3(1.,.941,.813),.86*smoothstep(.974,.997,r));
        c=lerp(c,body,1.-smoothstep(.995,1.008,r));
        c+=.05*exp(-22.*abs(r-1.));
    }
    float m=length(v-normalize(float3(.577,.226,1.)));
    c=lerp(c,float3(1.,.972,.808),1.-smoothstep(.024,.026,m));
    // Stretched lithographic cloud banks, in three values, separated by open sky.
    float2 w=v.xz*float2(3.27,2.09)+float2(3.59,10.3)*alt+float2(_Time.y*.00094,0.);
    float lift=n(w*.49);
    float cover=.71*lift+.229*n(w*1.4)+.066*n(w*3.3)+.031*n(w*7.7);
    float a=smoothstep(.033,.108,alt)*(1.-smoothstep(.36,.74,alt));
    float3 silver=lerp(float3(1.,.884,.804),float3(1.,.974,.885),smoothstep(.64,.71,cover));
    c=lerp(c,silver,.68*a*smoothstep(.606,.625,cover));
    float streak=n(v.xz*6.2+float2(-34,61)*alt);
    c=lerp(c,float3(.99,.924,.859),.45*a*smoothstep(.85,.908,streak));
    return c;
}
