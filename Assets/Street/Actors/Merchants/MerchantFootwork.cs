using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public sealed partial class StreetMerchant {
    // The lamppost at (-2.34,45.77) and the iron basement rail on the
    // other side of the door are outside this circuit, including on turns.
    static readonly V[] rounds={
        new V(-1.03f,0,47.44f), new V(.27f,0,45.84f),
        new V(1.53f,0,47.65f),new V(1.36f,0,50.35f),Rail
    };
    static readonly V pavementNormal=new V(0,1,.072f).normalized;
    readonly V[] planted=new V[2];
    readonly Q[] bootAngle=new Q[2];
    V start,end,land,raised;
    Q startHeading,endHeading,shoeFrom,shoeTo;
    int destination,swing;
    float stepAge,period,strideSway,linger=1.9f;
    Mesh partsShade;
    V[] patch;
    Color32[] shadeTint;

    void PrepareShade(){
        patch=footprint.vertices;
        shadeTint=footprint.colors32;
        const int row=45;
        var v=new V[row*row];var c=new Color32[v.Length];
        var tri=new int[(row-1)*(row-1)*6];
        int j=0;
        for(int i=0;i<v.Length;i++){
            float x=((i%row)-22)*.055f,z=(i/row-22)*.055f;
            v[i]=new V(x,.006f,z);
            float Pool(float cx,float cz,float w,float l){
                float u=(x-cx)/w,t=(z-cz)/l;
                return Exp(-2*(u*u+t*t));
            }
            float a=Pool(-.115f,.087f,.38f,.56f)+Pool(.032f,-.824f,.25f,.23f)
                  +Pool(.751f,.478f,.21f,.32f)+Pool(-.648f,-.477f,.24f,.36f)
                  +Pool(.657f,-.067f,.15f,.22f)+Pool(-.612f,.381f,.19f,.36f)
                  +Pool(.174f,.781f,.39f,.17f);
            c[i]=new Color(.045f,.028f,.025f,Clamp01(.74f*a));
            if(i%row==0||i<row)continue;
            tri[j++]=i-row-1;tri[j++]=i-1;tri[j++]=i;
            tri[j++]=i;tri[j++]=i-row;tri[j++]=i-row-1;
        }
        partsShade=new Mesh{name="Under the scrap",vertices=v,colors32=c,triangles=tri};
    }
    void BootShade(float height){
        contact.transform.rotation=Q.FromToRotation(V.up,pavementNormal)*transform.rotation;
        V a=contact.transform.InverseTransformPoint(planted[0]+bootAngle[0]*V.forward*.06f);
        V b=contact.transform.InverseTransformPoint(planted[1]+bootAngle[1]*V.forward*.06f);
        float dim=Clamp01(height*10);
        float l=swing==0?1-dim:1,r=swing==1?1-dim:1;
        for(int i=0;i<patch.Length;i++){
            float x=patch[i].x,z=patch[i].z;
            float Spot(V p){
                float u=x-p.x,t=z-p.z;
                return Exp(-100*u*u-58*t*t);
            }
            float strength=.61f*(l*Spot(a)+r*Spot(b))+.22f*Exp(-9*x*x-13*z*z);
            shadeTint[i].a=(byte)(Clamp01(strength)*255);
        }
        footprint.colors32=shadeTint;
    }

    static float GroundY(V p,bool street){
        if(street)return -.072f*p.z;
        float Ridge(float u){
            float rim=3.071f+.213f*Sin(u*1.561f)+.157f*Cos(u*3.291f);
            float h=.019f+.127f*Pow(Sin(.5f*u),2)+.103f*Pow(Cos(2.43f*u),2);
            return h*(1-Abs(Abs(p.x)-rim)/.9f)-.011f;
        }
        float r=Floor((p.z+16)/.519f)*.519f-16;
        return -.072f*p.z+Max(-.005f,Lerp(Ridge(r),Ridge(r+.519f),(p.z-r)/.519f));
    }
    V RestFoot(int side,V anchor,Q heading){
        V a=rest[11+side*3];
        V at=anchor+heading*a;
        at.y=GroundY(at,steam)+a.y+.002f;
        return at;
    }
    void Plant(){
        period=stepAge=strideSway=0;
        joint[0].localPosition=V.zero;
        joint[0].localRotation=Q.identity;
        for(int i=0;i<2;i++){
            V p=planted[i]=RestFoot(i,transform.position,transform.rotation);
            V normal=steam?pavementNormal:new V(
                GroundY(p-V.right*.07f,false)-GroundY(p+V.right*.07f,false),.14f,
                GroundY(p-V.forward*.07f,false)-GroundY(p+V.forward*.07f,false)).normalized;
            bootAngle[i]=Q.FromToRotation(V.up,normal)*transform.rotation;
            Leg(i);
        }
        if(steam)BootShade(0);
    }
    void Leg(int side){
        // Solve both metal links from the ankle fixed to the paving.
        // The piston takes the few millimetres left at full extension.
        int k=9+3*side;
        V upper=rest[k+1]-rest[k],lower=rest[k+2]-rest[k+1];
        V hip=joint[k].position,ankle=planted[side],d=ankle-hip;
        V axis=d.normalized;
        float along=(upper.sqrMagnitude-lower.sqrMagnitude+d.sqrMagnitude)/(2*Max(.01f,d.magnitude));
        V pole=transform.rotation*(upper.normalized+V.up*.85f);
        V bend=V.ProjectOnPlane(pole,axis).normalized;
        V knee=hip+axis*along+bend*Sqrt(Max(0,upper.sqrMagnitude-along*along));
        joint[k].rotation=Q.FromToRotation(transform.rotation*upper,knee-hip)*transform.rotation;
        joint[k+1].SetPositionAndRotation(knee,Q.FromToRotation(transform.rotation*lower,ankle-knee)*transform.rotation);
        joint[k+2].SetPositionAndRotation(ankle,bootAngle[side]);
    }
    void BeginStride(float dt){
        start=transform.position;startHeading=transform.rotation;
        V viewer=eye.position-start;viewer.y=0;
        float distance=viewer.magnitude;
        bool engaged=owner.MerchantAttention&&distance<4.9f&&V.Dot(eye.forward,-viewer.normalized)>.9f;
        bool stop=engaged||distance<1.02f||((Sentence is 1 or 2)&&Age<2.7f);
        V to=rounds[destination]-start;to.y=0;
        if(to.sqrMagnitude<.007f){
            linger=destination==4?2.9f:1.24f;
            destination=(destination+1)%rounds.Length;
            to=rounds[destination]-start;to.y=0;
        }
        if(!stop)linger=MoveTowards(linger,0,dt);
        V heading=stop?viewer:linger>0?transform.forward:to;
        float angle=V.SignedAngle(transform.forward,heading,V.up);
        float spin=Abs(angle)<(stop?22:1.5f)?0:Clamp(angle,-31,31);
        endHeading=Q.AngleAxis(spin,V.up)*startHeading;
        float travel=stop||linger>0||Abs(angle)>39?0:Min(.265f,to.magnitude);
        end=start+to.normalized*travel;
        // Never push a stationary viewer into a rail with the moving capsule.
        if((viewer-(end-start)).sqrMagnitude<.86f*.86f){end=start;travel=0;}
        end.y=GroundY(end,true);
        bool settle=travel==0&&spin==0;
        if(settle){
            float left=(planted[0]-RestFoot(0,end,endHeading)).sqrMagnitude;
            float right=(planted[1]-RestFoot(1,end,endHeading)).sqrMagnitude;
            if(Max(left,right)<.00025f)return;
            swing=left>right?0:1;
        }
        V lead=to.normalized*Min(.12f,Min(travel*.48f,Max(0,to.magnitude-travel)*.5f));
        raised=planted[swing];shoeFrom=bootAngle[swing];
        land=RestFoot(swing,end+lead,endHeading);
        shoeTo=Q.FromToRotation(V.up,pavementNormal)*endHeading;
        period=settle?.245f:travel>.05f?.405f:.317f;
        stepAge=0;
    }
    void Promenade(float dt){
        if(period<=0)BeginStride(dt);
        if(period<=0)return;
        stepAge+=dt;
        float u=Clamp01(stepAge/period);
        float load=Sin(PI*u),travel=Ease(.065f,.94f,u);
        transform.SetPositionAndRotation(V.Lerp(start,end,Lerp(u,SmoothStep(0,1,u),.32f)),
            Q.Slerp(startHeading,endHeading,SmoothStep(0,1,u)));
        float height=load*load*(period<.3f?.042f:.091f);
        planted[swing]=V.Lerp(raised,land,travel)+V.up*height;
        bootAngle[swing]=Q.Slerp(shoeFrom,shoeTo,travel)*Q.Euler(11*Sin(2*PI*u)*load,0,0);
        strideSway=load*(swing==0?1:-1);
        joint[0].localPosition=new V(.029f*strideSway,.014f*load*load,0);
        Leg(0);Leg(1);
        BootShade(height);
        if(u>=1){
            if((eye.position-transform.position).sqrMagnitude<46){
                Volume();
                speaker.PlayOneShot(voice.Heel(swing),period>.36f?.26f:.18f);
            }
            swing^=1;period=0;strideSway=0;
        }
    }
}
