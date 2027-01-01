using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

// A skinned, world-scale puppet. Bind position is in metres, with +Z facing
// out of the mask. The imported and procedural skins share one skeleton.
public sealed partial class HollowBody {
    public readonly Transform root;
    public readonly Material skin;
    public readonly Mesh mesh;
    public readonly SkinnedMeshRenderer surface;
    readonly List<Transform> joints=new List<Transform>();
    readonly List<V> rest=new List<V>();
    readonly List<V> vertices=new List<V>();
    readonly List<Color32> ink=new List<Color32>();
    readonly List<int> index=new List<int>();
    readonly List<BoneWeight> weights=new List<BoneWeight>();
    readonly int[] hip=new int[2],knee=new int[2],ankle=new int[2],arm=new int[2],elbow=new int[2],wrist=new int[2],flap=new int[2];
    readonly int[,] fingers=new int[2,5];
    int pelvis,spine,ribs,neck,skull,jaw;
    const int soot=0x201e20,boot=0x393237,flint=0x545052,hide=0x80776c,ivory=0xddd4b9,
       flesh=0x8a6553,rust=0x744531,brass=0xb28758,wire=0x47372f,tar=0x100c0e,lip=0x532822,tooth=0xd3b585;
    public V Face=>joints[skull].TransformPoint(0,.012f,.139f);
    public V Crown=>joints[skull].TransformPoint(0,.034f,.023f);
    public V Chest=>joints[ribs].position;
    public V Hand(int side)=>joints[wrist[side]].position;
    public int Bones=>joints.Count;
    static V P(float x,float y,float z)=>new V(x,y,z);
    static V X(float x)=>new V(x,0,0);
    static V Y(float y)=>new V(0,y,0);
    static V Z(float z)=>new V(0,0,z);
    static readonly V H=P(0,1.954f,.165f);
    int Bone(string name,V p,int parent=-1){
        var t=new GameObject(name).transform;
        t.SetParent(parent<0?root:joints[parent],false);
        t.localPosition=parent<0?p:p-rest[parent];
        rest.Add(p);joints.Add(t);return joints.Count-1;
    }
    static BoneWeight Bind(int i,int j=-1,float f=0){
        return new BoneWeight{boneIndex0=i,boneIndex1=j<0?i:j,weight0=1-f,weight1=f};
    }
    static Color32 Paint(int hex,float l=1){
        byte Byte(int shift)=>(byte)Clamp(((hex>>shift)&255)*l,0,255);
        byte spec=(byte)(hex==brass||hex==rust?230:hex==ivory||hex==tooth?149:hex==lip?186:hex==soot||hex==boot?26:68);
        return new Color32(Byte(16),Byte(8),Byte(0),spec);
    }
    // Ring winding is around the tangent. Vary the section, relief and skin
    // weights independently so a bent elbow has a continuous outer contour.
    void Point(V p,BoneWeight b,int c,float shade){
        vertices.Add(p);weights.Add(b);ink.Add(Paint(c,shade));
    }
    void Join(int n){
        int a=vertices.Count-2*n;
        for(int i=0;i<n;i++){
            int u=a+i,v=a+(i+1)%n;
            index.Add(u);index.Add(v);index.Add(u+n);
            index.Add(v);index.Add(v+n);index.Add(u+n);
        }
    }
    const float tau=PI*2;
    void Cord(int bone,int c,float r,V[] path,float end=1,int n=8,int boneB=-1){
        V axis=V.right;
        for(int j=0;j<path.Length;j++){
            float f=j/(float)(path.Length-1);
            V d=(path[Min(j+1,path.Length-1)]-path[Max(0,j-1)]).normalized;
            if(Abs(V.Dot(axis,d))>.97f)axis=Abs(d.z)<.9f?V.forward:V.up;
            axis=V.ProjectOnPlane(axis,d).normalized;
            V v=V.Cross(d,axis);
            for(int i=0;i<n;i++){
                float a=tau*i/n;
                Point(path[j]+(axis*Cos(a)+v*Sin(a))*(r*Lerp(1,end,f)),Bind(bone,boneB,boneB<0?0:f),c,.95f+.05f*Cos(a));
            }
            if(j>0)Join(n);
        }
    }
    void Link(int b,int c,V a,V z,float r,float end=1,int n=8)=>Cord(b,c,r,new[]{a,z},end,n);
    void Egg(int b,int c,V p,float x,float y,float z,int n=12,float tilt=0){
        Q q=Q.Euler(0,0,tilt);
        for(int j=0;j<=n/2;j++){
            float v=PI*(2f*j/n-.5f);
            for(int i=0;i<n;i++){
                float a=tau*i/n;
                Point(p+q*P(x*Sin(a)*Cos(v),y*Sin(v),z*Cos(a)*Cos(v)),Bind(b),c,.91f+.09f*Sin(v));
            }
            if(j>0)Join(n);
        }
    }
    // Sections are y, x radius, z radius, shift along the dorsal axis.
    void Loft(int b,int c,Vector4[] loops,int n=28,float pleat=0,int b2=-1){
        for(int j=0;j<loops.Length;j++){
            var h=loops[j];float t=j/(float)(loops.Length-1);
            var bind=Bind(b,b2,b2<0?0:SmoothStep(0,1,InverseLerp(.14f,.86f,t)));
            for(int i=0;i<n;i++){
                float a=tau*i/n;
                float fold=.53f*Cos(13*a+t)+.24f*Cos(21*a-t*1.6f)+.23f*Sin(a*7+2*t);
                float r=1+pleat*fold;
                Point(P(h.y*Sin(a)*r,h.x,h.w+h.z*Cos(a)*r),bind,c,.93f+fold*pleat*1.83f);
            }
            if(j>0)Join(n);
        }
    }
    static Vector4 Ring(float y,float w,float z,float center=0)=>new Vector4(y,w,z,center);
    void Barrel(int b,int b2,V start,V end,int c,float thick,float[] profile,float aspect=1){
        V d=(end-start).normalized,u=V.ProjectOnPlane(V.right,d).normalized,v=V.Cross(d,u);
        int n=16;
        for(int j=0;j<profile.Length;j++){
            float t=j/(float)(profile.Length-1);
            float f=b2<0?0:.48f*SmoothStep(0,1,InverseLerp(.78f,1,t));
            var bind=Bind(b,b2,f);
            for(int i=0;i<n;i++){
                float a=tau*i/n;
                float m=.055f*Cos(5*a+2*t)+.029f*Cos(9*a-2*t);
                V off=(u*Cos(a)+v*(aspect*Sin(a)))*(profile[j]*thick*(1+m));
                Point(V.Lerp(start,end,t)+off,bind,c,.93f+m+.04f*Cos(t*PI));
            }
            if(j>0)Join(n);
        }
    }
    public HollowBody(Material material){
        skin=material;
        root=new GameObject("Anchor • the Bellows").transform;
        root.gameObject.SetActive(false);
        pelvis=Bone("Sacrum",Y(1.045f));spine=Bone("Spine",Y(1.224f),pelvis);
        ribs=Bone("Thorax",Y(1.486f),spine);neck=Bone("Bellows",P(0,1.762f,.051f),ribs);
        skull=Bone("Blind carapace",H,neck);jaw=Bone("Lower plate",H+P(0,-.026f,-.043f),skull);
        var sculpt=Resources.Load<Mesh>("Earth1/Bellows");
        var bindings=Resources.Load<TextAsset>("Earth1/BellowsWeights");
        bool packaged=sculpt&&bindings&&bindings.bytes.Length==4*sculpt.vertexCount;
        if(!packaged){Core();Mantle();Shell();}
        for(int a=0;a<2;a++)Side(a,2*a-1,packaged);
        var bind=new Matrix4x4[joints.Count];
        for(int j=0;j<bind.Length;j++)bind[j]=joints[j].worldToLocalMatrix*root.localToWorldMatrix;
        if(packaged)mesh=EarthOneSkin(sculpt,bindings);
        else{
            Debug.LogWarning("Bellows package missing or mismatched. Using the procedural skin.");
            mesh=new Mesh{name="Bellows • stitched shell and tendons",indexFormat=IndexFormat.UInt32};
            mesh.SetVertices(vertices);mesh.SetColors(ink);mesh.SetUVs(1,vertices);
            mesh.SetTriangles(index,0);mesh.boneWeights=weights.ToArray();
            mesh.RecalculateNormals();mesh.RecalculateBounds();
        }
        mesh.bindposes=bind;
        surface=root.gameObject.AddComponent<SkinnedMeshRenderer>();surface.sharedMaterial=skin;
        surface.sharedMesh=mesh;surface.bones=joints.ToArray();surface.rootBone=root;
        surface.quality=SkinQuality.Bone2;surface.allowOcclusionWhenDynamic=false;
        surface.localBounds=new Bounds(Y(1.24f),P(4.4f,4.8f,4.7f));
        surface.shadowCastingMode=ShadowCastingMode.On;surface.receiveShadows=true;surface.updateWhenOffscreen=true;
        surface.motionVectorGenerationMode=MotionVectorGenerationMode.Object;
        vertices.Clear();weights.Clear();index.Clear();ink.Clear();
        MakeArms();PrepareContact();
    }
    void Core(){
        // A long pinched flank below a convex shoulder mantle.
        Loft(pelvis,boot,new[]{Ring(.91f,.02f,.026f),Ring(.94f,.127f,.094f),Ring(1,.185f,.135f,-.014f),
            Ring(1.07f,.178f,.127f),Ring(1.17f,.119f,.09f),Ring(1.27f,.107f,.091f),Ring(1.396f,.14f,.131f)},40,.063f,spine);
        Loft(spine,soot,new[]{Ring(1.19f,.101f,.089f),Ring(1.285f,.139f,.123f,-.023f),Ring(1.355f,.168f,.142f,-.024f),
            Ring(1.44f,.203f,.169f,-.031f),Ring(1.54f,.222f,.174f,-.032f),Ring(1.65f,.244f,.179f,-.042f),
            Ring(1.73f,.265f,.168f,-.03f),Ring(1.805f,.201f,.141f,-.035f),Ring(1.869f,.127f,.115f,-.042f),
            Ring(1.896f,.043f,.068f,-.029f),Ring(1.902f,.001f,.002f)},60,.065f,ribs);
        Barrel(neck,skull,rest[neck]-Y(.064f),H,wire,.096f,new[]{1,1.18f,1,.96f,.86f,.86f,1,1});
        for(int j=0;j<8;j++){
            V p=V.Lerp(rest[neck],H,.065f+j*.115f);
            Egg(neck,j%2==0?boot:rust,p,.105f-j*.003f,.026f,.118f-j*.0021f,16);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<7;j++){
                float y=1.674f-j*.052f,r=1-.037f*j;
                Cord(ribs,j==1?wire:flint,.0145f,new[]{P(.017f*s,y-.04f,.142f*r),P(.11f*s*r,y-.009f,.118f*r),
                    P(.20f*s*r,y+.03f,.072f*r),P(.24f*s*r,y+.055f,-.031f),P(.18f*s*r,y+.085f,-.155f),P(.04f*s,y+.06f,-.2f*r)},.65f,10);
            }
            Cord(ribs,wire,.035f,new[]{P(.02f*s,1.43f,.11f),P(.078f*s,1.608f,.146f),P(.149f*s,1.73f,.137f),
                P(.216f*s,1.802f,.067f),P(.196f*s,1.808f,-.089f),P(.123f*s,1.713f,-.201f)},.86f,12);
            for(int j=0;j<5;j++){
                V p=P(s*(.058f+.016f*j),1.566f+.034f*j,.151f-.005f*j);
                Egg(ribs,brass,p,.009f,.009f,.009f,8);
            }
            // Corrugated inlet plumbing sunk into the humped back.
            for(int k=0;k<3;k++){
                var pts=new V[19];
                for(int j=0;j<pts.Length;j++){
                    float t=j/18f;
                    pts[j]=P(s*(.12f+.028f*k+.078f*Sin(t*PI)),1.945f-.34f*t+.067f*Sin(t*tau),.129f-.37f*t-.014f*k);
                }
                Cord(skull,k==1?rust:soot,.023f-k*.0035f,pts,1,10,ribs);
                for(int j=1;j<8;j++)Egg(skull,k==1?wire:boot,pts[j],.025f-k*.003f,.023f-k*.002f,.015f,8);
            }
        }
        for(int j=0;j<12;j++){
            float y=1.845f-j*.048f;
            Egg(j<9?ribs:spine,j%3==0?rust:flint,P(0,y,-.215f+.095f*Pow((j-4)/8f,2)),.043f,.033f,.036f,12);
        }
        // The copper larynx has a protective cage and a split seam.
        Link(ribs,brass,P(0,1.39f,.123f),P(0,1.699f,.153f),.013f);
        for(int j=0;j<7;j++){
            V p=P(0,1.41f+j*.045f,.13f+.0045f*j);
            Link(ribs,wire,p-X(.028f),p+X(.028f),.008f);
        }
    }
    // Paired overlapping lamellae grow around the ribs and join at the
    // breastbone. Keep the lower edge free, with a darker folded return.
    void Mantle(){
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<6;j++){
                float size=1-j*.048f;
                float y=1.68f-j*.054f+.007f*s;
                for(int part=0;part<=23;part++){
                    float t=part/23f;
                    float angle=.079f+2.83f*t;
                    float width=Pow(Max(0,Sin(t*PI)),.54f);
                    float notch=.006f*Sin(angle*14+j*1.62f);
                    V normal=P(s*Sin(angle),0,Cos(angle));
                    V point=P(s*(.244f*size*Sin(angle)+.008f),y-.068f+.108f*t+.022f*Sin(PI*t),
                              (.182f-.0058f*j)*Cos(angle)-.025f);
                    for(int k=0;k<10;k++){
                        float a=tau*k/10;
                        V here=point+Y((.028f*width+.0025f)*Cos(a)+notch)
                            +normal*(width*(.017f*Sin(a)-.013f*Cos(a))+.005f);
                        Point(here,Bind(ribs,spine,j<4?0:.29f*(j-3)),
                            k==3?hide:k<5?(j%2==0?flint:wire):boot,.83f+.19f*Sin(a)+.065f*Sin(7*angle));
                    }
                    if(part>0)Join(10);
                }
            }
            // Tendons run behind the girdle, following both pelvis and chest.
            for(int j=0;j<6;j++){
                float d=(j+.5f)/6f;
                V[] line=new V[10];
                for(int k=0;k<line.Length;k++){
                    float t=k/9f;
                    float theta=.22f+d*2.68f+.32f*Sin(PI*t);
                    float w=.181f-.069f*Sin(t*PI)+.01f*t;
                    line[k]=P(s*w*Sin(theta),1.056f+.355f*t,(w*.87f)*Cos(theta)-.011f*t);
                }
                Cord(pelvis,j==2?flesh:j%2==0?flint:wire,.017f,line,.71f,9,spine);
            }
            Cord(ribs,flint,.028f,new[]{P(.046f*s,1.819f,-.172f),P(.164f*s,1.76f,-.18f),
                P(.215f*s,1.708f,-.135f),P(.177f*s,1.612f,-.187f),P(.074f*s,1.464f,-.214f)},.34f,12);
            for(int j=0;j<6;j++){
                float f=j/5f;
                Egg(ribs,j%2==0?wire:flint,P(.048f*s,1.78f-.292f*f,-.207f-.016f*Sin(PI*f)),
                    .057f,.021f,.034f,12,s*(22-9*f));
            }
            Cord(pelvis,boot,.019f,new[]{P(.012f*s,1.018f,.161f),P(.134f*s,1.092f,.125f),
                P(.186f*s,1.123f,.003f),P(.152f*s,1.106f,-.132f),P(0,1.075f,-.161f)},.74f,12);
        }
    }
    void Shell(){
        Egg(skull,tar,H-Z(.036f),.143f,.18f,.128f,32);
        // The forehead has no eyes. The bone is swelled at the crown,
        // shallowly depressed at the temples, scored down one side.
        V Plate(float t,float a){
            float w=.157f*Pow(Max(0,1-Pow(t,2.42f)),.51f)*(.865f+.208f*Sin(t*PI));
            float x=Sin(a),z=Cos(a);
            float dip=.022f*Exp(-95*(t-.25f)*(t-.25f)-22*Pow(Abs(x)-.63f,2))*Max(0,z);
            float seam=.003f*Cos(18*x+t*5)*Max(0,z)*Pow(1-t,3);
            return H+P(w*x,-.047f+.251f*t-.012f*z*(1-t)+.009f*Cos(5*a)*(1-t)*(1-t),
                w*z*(z>0?1.065f:.99f)+.012f+.021f*(1-t)-dip+seam);
        }
        const int shellN=72;
        for(int j=0;j<=30;j++){
            float t=Sin(.5f*PI*j/30f);
            for(int i=0;i<shellN;i++){
                float a=i*tau/shellN;
                Point(Plate(t,a),Bind(skull),ivory,.83f+.12f*t+.06f*Cos(a)-.19f*Pow(1-t,6));
            }
            if(j>0)Join(shellN);
        }
        for(int s=-1;s<=1;s+=2){
            for(int k=0;k<3;k++){
                var points=new V[21];
                for(int j=0;j<points.Length;j++){
                    float t=j/20f*(.71f-.135f*k);
                    float a=s*(1.02f+.21f*k+.14f*t+.016f*Sin(j*1.1f));
                    points[j]=Plate(t,a)+P(Sin(a)*.0009f,0,Cos(a)*.0009f);
                }
                Cord(skull,k==1?brass:wire,k==1?.0039f:.0021f,points,.32f,6);
                if(k==0)for(int j=2;j<15;j+=3){
                    V p=points[j];
                    Egg(skull,rust,p,.008f,.008f,.008f,10);
                    Egg(skull,brass,p+X(s*.004f)+Z(.003f),.0056f,.0056f,.0056f,8);
                }
            }
            V hub=H+P(.149f*s,-.018f,-.021f);
            Link(skull,wire,hub-X(s*.049f),hub+X(s*.025f),.058f,1,24);
            Egg(skull,brass,hub+X(s*.024f),.013f,.049f,.049f,16);
            Egg(skull,soot,hub+X(s*.035f),.008f,.031f,.031f,16);
            Egg(skull,rust,hub+X(s*.041f),.009f,.019f,.019f,12);
            for(int j=0;j<4;j++){
                float x=s*(.086f+j*.014f);
                Cord(skull,lip,.011f,new[]{H+P(x,-.043f,.104f-.016f*j),H+P(x,-.084f,.095f-.016f*j),
                    H+P(x,-.12f,.074f-.016f*j)},.7f,8,jaw);
            }
        }
        // Broken, repaired ridge running obliquely across the smooth mask.
        var fracture=new V[28];
        for(int j=0;j<28;j++){
            float a=-.29f+.019f*j+.017f*Sin(2.49f*j);
            fracture[j]=Plate(.019f+j*.031f,a)+P(.0002f,0,.0007f);
            if(j%5==2){
                V p=fracture[j]+Z(.0018f);
                Link(skull,brass,p-P(.008f,-.002f,0),p+P(.008f,-.002f,0),.0017f);
            }
        }
        Cord(skull,wire,.0017f,fracture,.53f,6);
        Egg(skull,tar,H+P(0,-.068f,.064f),.121f,.043f,.065f,24);
        Egg(jaw,tar,H+P(0,-.096f,.058f),.121f,.028f,.086f,24);
        Egg(jaw,lip,H+P(0,-.078f,.091f),.069f,.019f,.052f,18);
        // Fluted gums and a second, flexible membrane. The lower row follows
        // the hinge, stretching the stringers when the warning call starts.
        for(int i=-13;i<=13;i++){
            float a=i*.098f;
            V p=H+P(.121f*Sin(a),-.057f+.006f*Cos(5*a),.043f+.099f*Cos(a));
            V q=H+P(.12f*Sin(a),-.088f,.044f+.104f*Cos(a));
            Egg(skull,lip,p,.014f,.017f,.02f,10);
            Egg(jaw,lip,q,.014f,.014f,.016f,10);
            if(Abs(i)>8||i==-3||i==5){
                Cord(skull,Abs(i)>8?lip:hide,Abs(i)>8?.006f:.0014f,
                    new[]{p,p-Z(.013f)-Y(.014f),q-Z(.012f)+Y(.01f),q},.83f,7,jaw);
            }
        }
        float y=H.y,z=H.z;
        Loft(jaw,hide,new[]{Ring(y-.199f,.005f,.005f,z+.066f),Ring(y-.193f,.061f,.058f,z+.067f),
            Ring(y-.166f,.094f,.087f,z+.07f),Ring(y-.122f,.119f,.112f,z+.057f),
            Ring(y-.083f,.128f,.116f,z+.051f),Ring(y-.078f,.111f,.099f,z+.048f)},42,.039f);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<14;j++){
                float a=s*(.062f+.092f*j),swing=.042f+.01f*Sin(j*7.1f+s)+.008f*Cos(j*3.54f);
                V p=H+P(.128f*Sin(a),-.057f+.005f*Cos(5*a),.052f+.112f*Cos(a));
                Cord(skull,tooth,.0065f,new[]{p,p+P(-.002f*s,-.016f,.003f),p+P(-.005f*s,-swing,-.006f)},.04f,8);
                V q=p+P(-.006f*s,-.036f,.002f);
                Cord(jaw,ivory,.0059f,new[]{q,q+P(.001f*s,.018f,.003f),q+P(-.001f*s,.046f-.36f*swing,-.003f)},.03f,8);
            }
            Cord(jaw,wire,.009f,new[]{H+P(.139f*s,-.026f,-.024f),H+P(.12f*s,-.125f,.078f),
                H+P(.061f*s,-.181f,.121f),H+P(.012f*s,-.191f,.102f)},1,9);
        }
    }
}
