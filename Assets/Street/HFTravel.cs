using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public partial class Walk {
    [HideInInspector] public float[] hfLeft,hfRight;
    public bool InHaifeng=>World==StreetIndex.Haifeng;
    public static readonly string[] SummerMaps={
        "HFRoad.jpg","HFRoadN.jpg","HFRoadARM.jpg","HFLime.jpg","HFLimeN.jpg",
        "HFCement.jpg","HFCementN.jpg","HFTimber.jpg","HFLabels.png","HFOrange.png"
    };
    [HideInInspector]public Texture2D[] hfSurfaces;
    [HideInInspector]public Texture2D hfContact;
    void BindHaifeng(){
        Shader.SetGlobalTexture("_HFPrint",hfPrint);
        Shader.SetGlobalTexture("_HFContact",hfContact);
        if(hfSurfaces!=null)foreach(var tex in hfSurfaces)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
    }
    float HaifengEdge(float x,float z){
        var line=x<0?hfLeft:hfRight;
        if(line==null||line.Length<2)return 2.75f;
        float u=Clamp((z+14f)/.1875f,0,line.Length-1);
        int k=Min(line.Length-2,FloorToInt(u));
        // Include the controller radius even when the contact is on a bend.
        return Lerp(line[k],line[k+1],u-k)-.277f;
    }
    V SlideHF(V p,V d,V wish,float dt){
        // At high refresh rates, an initial acceleration step can be smaller
        // than the movement absorbed by the controller's skin on the slope.
        // Only boost the first few centimetres when input points away.
        float side=Sign(p.x);
        if(wish.x*side<0&&Abs(p.x)>HaifengEdge(p.x,p.z)-.067f){
            float away=Min(.74f,Abs(wish.x));
            velocity.x=-side*Max(-side*velocity.x,away);
            d.x=velocity.x*dt;
        }
        float z=p.z+d.z;
        float dst=p.x+d.x;
        float limit=HaifengEdge(dst,z);
        if(Abs(dst)>limit){
            d.x=Sign(dst)*limit-p.x;
            // Remove the part of the velocity still pushing into the wall.
            // Opposite input should start moving away on the next frame.
            if(velocity.x*dst>0)velocity.x=0;
        }
        return d;
    }
    bool CheckSideTravel(){
        bool ok=true;
        int passes=0,steps=0,fail=0;
        foreach(int hz in new[]{20,60,120})foreach(int side in new[]{-1,1})
        foreach(bool sprint in new[]{false,true})foreach(int direction in new[]{-1,1})foreach(float angleAlong in new[]{0f,.55f,1f}){
            float z=direction==1?-13.22f:51.23f;
            float x=side*(HaifengEdge(side,z)-.05f);
            Place(new V(x,-.072f*z+.025f,z),0,0);
            float dt=1f/hz;
            for(int j=0;j<8;j++)Advance(V.zero,false,false,dt);
            float last=z;int stop=0;
            for(int frame=0;frame<hz*(sprint?29:51);frame++){
                Advance(new V(side*angleAlong,0,direction),sprint,frame==hz*9,dt);
                V p=transform.position;
                steps++;
                if(direction*(p.z-last)<.005f*dt)stop++;else stop=0;
                if(stop>hz/2||Abs(p.x)>HaifengEdge(p.x,p.z)+.063f){
                    Debug.LogError($"Haifeng snag hz={hz} side={side} z={p.z} x={p.x} dir={direction} angle={angleAlong}");
                    ok=false;fail++;break;
                }
                if(direction>0?p.z>51.27f:p.z< -13.3f){passes++;break;}
                last=p.z;
            }
        }
        int release=0;
        foreach(float z in new[]{-9f,-3f,2.53f,9.84f,14.6f,19.1f,31.34f,36.67f,43.53f,49.082f,50.546f})
        foreach(int hz in new[]{20,60,120})foreach(int side in new[]{-1,1}){
            float dt=1f/hz;
            Place(new V(0,-.072f*z+.027f,z),0,0);
            for(int i=0;i<hz*2;i++)Advance(V.right*side,true,false,dt);
            float prev=transform.position.x,margin=HaifengEdge(side,transform.position.z)-Abs(prev),vx=velocity.x;
            Advance(V.left*side,true,false,dt);
            if((prev-transform.position.x)*side>.00015f)release++;
            else Debug.LogError($"Haifeng reversal hz={hz} z={z} side={side} margin={margin} v={vx} delta={transform.position.x-prev}");
        }
        Debug.Log($"SLIDE TEST passes={passes}/72 steps={steps} snags={fail} releases={release}/66");
        Place(start,angle.y,angle.x);
        return ok&&passes==72&&release==66;
    }
}
