using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// The hands share a mesh and a palette. Local rotations are blended before skinning
// so that finger lengths, the red switch and the screen stay registered in motion.
internal sealed partial class WristRig : IDisposable {
    struct Joint {
        public int parent;
        public Vector3 scale;
        public Matrix4x4 bind;
    }
    struct Pose {
        public Vector3 pos;
        public Quaternion rot;
        public static Pose Mix(Pose a,Pose b,float f){
            return new Pose {pos=Vector3.LerpUnclamped(a.pos,b.pos,f),rot=Quaternion.SlerpUnclamped(a.rot,b.rot,f)};
        }
    }
    readonly Joint[] nodes;
    readonly Pose[] poses,previous;
    readonly Pose[][] clips=new Pose[7][];
    readonly Matrix4x4[] world=new Matrix4x4[64],skin=new Matrix4x4[64];
    readonly int right,crown,rows;
    readonly Camera eye;
    readonly bool originalTarget;
    readonly Material material;
    readonly Mesh mesh;
    readonly CommandBuffer render;
    readonly Texture2D fabric,screen;
    const CameraEvent stage=CameraEvent.AfterImageEffects;
    bool active;
    float dial,goal,rate,walk,run,clock,read,selectWeight,pressWeight;
    int direction;
    double retrace=-999,swipe=-999,scroll=-999,readEnd=-999,flash=-999,shorted=-999;
    static Vector3 XYZ(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    public WristRig(Camera camera,int start,int count){
        eye=camera;originalTarget=eye.forceIntoRenderTexture;
        var data=Resources.Load<TextAsset>("WristRig");
        var shader=Resources.Load<Shader>("WristGlass");
        if(!data||!shader||!shader.isSupported)throw new InvalidDataException("Missing wrist model or shader");
        using(var r=new BinaryReader(new MemoryStream(data.bytes,false))){
            if(new string(r.ReadChars(4))!="WR03")throw new InvalidDataException("Wrist rig version");
            int n=r.ReadInt32();
            right=r.ReadInt32();crown=r.ReadInt32();r.ReadInt32();
            nodes=new Joint[n];poses=new Pose[n];previous=new Pose[n];
            for(int i=0;i<n;i++){
                nodes[i]=new Joint{parent=r.ReadInt32(),scale=XYZ(r),bind=Matrix4x4.Translate(-XYZ(r))};
            }
            // Keep the live receiver, world labels and motion clips in WR03.
            // The hand skin is a separate rebind to that same joint palette.
            int oldVertices=r.ReadInt32(),oldIndices=r.ReadInt32();
            r.BaseStream.Seek(oldVertices*40L+oldIndices*4L,SeekOrigin.Current);
            var skinData=Resources.Load<TextAsset>("FieldHands");
            if(!skinData)throw new InvalidDataException("Missing FieldHands");
            using var geometry=new BinaryReader(new MemoryStream(skinData.bytes,false));
            int nv=geometry.ReadInt32(),ni=geometry.ReadInt32();
            if(geometry.BaseStream.Length!=8L+nv*40L+ni*4L)
                throw new InvalidDataException("Invalid FieldHands vertex stream");
            mesh=new Mesh{name="Receiver · Meshy articulated gloves"};
            mesh.SetVertexBufferParams(nv,
                new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
                new VertexAttributeDescriptor(VertexAttribute.Normal,VertexAttributeFormat.Float32,3),
                new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord1,VertexAttributeFormat.UNorm8,4));
            mesh.SetVertexBufferData(geometry.ReadBytes(nv*40),0,0,nv*40,0,MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetIndexBufferParams(ni,IndexFormat.UInt32);
            mesh.SetIndexBufferData(geometry.ReadBytes(ni*4),0,0,ni*4,MeshUpdateFlags.DontRecalculateBounds);
            Resources.UnloadAsset(skinData);
            Debug.Log($"Field hands · {nv} vertices · {ni/3} triangles including sleeves and receiver");
            mesh.SetSubMesh(0,new SubMeshDescriptor(0,ni){vertexCount=nv},MeshUpdateFlags.DontRecalculateBounds);
            mesh.bounds=new Bounds(Vector3.zero,Vector3.one*240);
            PrepareRainCloth(mesh);SurveyGeometry(mesh);mesh.UploadMeshData(true);
            fabric=new Texture2D(512,512,TextureFormat.RGB24,true,true){anisoLevel=4};
            fabric.SetPixelData(r.ReadBytes(512*512*3),0);fabric.Apply(true,true);
            rows=r.ReadInt32();
            if(rows!=count)throw new InvalidDataException("Wrist destinations are out of date");
            screen=new Texture2D(256,48*rows,TextureFormat.R8,true,true){anisoLevel=8,filterMode=FilterMode.Trilinear};
            screen.SetPixelData(r.ReadBytes(256*48*rows),0);screen.Apply(true,true);
            for(int c=0;c<clips.Length;c++){
                var clip=clips[c]=new Pose[r.ReadInt32()*n];
                for(int i=0;i<clip.Length;i++){
                    clip[i]=new Pose{pos=XYZ(r),rot=new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle())};
                }
            }
        }
        Resources.UnloadAsset(data);
        PrepareFist();
        material=new Material(shader);
        StreetSidearm.ApplyFinish(material);
        material.SetTexture("_FieldGlove",Resources.Load<Texture2D>("FieldGlove"));
        material.SetTexture("_FieldSleeve",Resources.Load<Texture2D>("FieldSleeve"));
        material.SetVectorArray("_BoundsFit",shells);
        material.SetTexture("_Cloth",fabric);material.SetTexture("_Glyphs",screen);
        render=new CommandBuffer{name="First person · receiver"};
        for(int i=0;i<2;i++){
            echoes[i]=new MaterialPropertyBlock();
            echoes[i].SetFloat("_Branch",i==0?1:-1);
        }
        DrawPasses(false);
        Reset(start);
    }
    readonly MaterialPropertyBlock[] echoes=new MaterialPropertyBlock[2];
    internal float SplitAmount {get;private set;}
    internal float Dial=>dial;
    internal float GlassY=>world[nodes[crown].parent].inverse.MultiplyPoint3x4(
        skin[right+6].MultiplyPoint3x4(new Vector3(16.792f,-3.976f,-.453f))).y;
    float shakeX,shakeY,tilt;
    bool split;
    void DrawPasses(bool visible){
        split=visible;
        render.Clear();
        render.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
        render.ClearRenderTarget(true,false,Color.clear);
        render.DrawMesh(mesh,Matrix4x4.identity,material,0,0);
        DrawHardware();
        DrawSpray();
        if(visible)foreach(var instance in echoes)render.DrawMesh(mesh,Matrix4x4.identity,material,0,1,instance);
    }
    public void Passage(float t,float movement,float duration,bool flicker){
        // Opposite deviations of the same articulated hand. Keep a single legible screen.
        SplitAmount=Ease(.06f,.32f,t)*(1-Ease(.56f,.91f,t))*movement*duration;
        if(split!=(SplitAmount>.001f))DrawPasses(!split);
        float amount=SplitAmount*(flicker?1:.34f);
        float phase=t*duration*2*PI;
        float a=Sin(8.3f*phase),b=Sin(11.7f*phase+.47f);
        shakeX=(a*.056f+b*.027f)*amount;
        shakeY=(b*.042f-a*.018f)*amount;
        tilt=amount*.29f*Sin(phase*7.2f);
        material.SetVector("_Split",new Vector4(SplitAmount,.61f+.16f*Sin(phase*2.2f),
             .46f*Cos(phase*2.5f+.18f),.5f+.5f*Sin(phase*2.12f)));
    }
    public void Show(bool visible){
        if(active==visible)return;
        if(eye){
            // A swap chain may have no depth attachment after post-processing.
            // Keep an intermediate target until the fingers and watch have been drawn.
            eye.forceIntoRenderTexture=visible||originalTarget;
            if(visible)eye.AddCommandBuffer(stage,render);
            else eye.RemoveCommandBuffer(stage,render);
        }
        active=visible;
    }
    public void Dispose(){
        Show(false);ReleaseClimate();render.Release();
        UnityEngine.Object.Destroy(mesh);UnityEngine.Object.Destroy(material);
        UnityEngine.Object.Destroy(fabric);UnityEngine.Object.Destroy(screen);
    }
    public void Reset(int current){
        releaseAge=1;
        Show(false);
        dial=goal=Max(0,StreetIndex.Position(current)-1);rate=walk=run=read=selectWeight=pressWeight=0;
        retrace=swipe=scroll=readEnd=flash=shorted=-999;
    }
    public bool CanDial=>read>.93f;
    internal bool HandsFree=>read<.01f&&selectWeight<.01f&&pressWeight<.01f&&releaseAge>=.41f;
    public void Lower(int current){
        readEnd=-999;
        if(current<1)return;
        scroll=-999;
        goal+=Repeat(StreetIndex.Position(current)-1-goal+rows*.5f,rows)-rows*.5f;
    }
    public void Browse(double now,int sign){
        if(selectWeight>.18f){
            Array.Copy(poses,previous,poses.Length);
            retrace=now;
        }
        scroll=now+(selectWeight>.5f?.068:.224);
        swipe=now-(selectWeight>.5f?.178:0);
        goal+=sign;direction=sign;
    }
    public void Arrive(double now,int index,bool broken){
        flash=now;
        if(broken)shorted=now;
        else{
            goal+=Repeat(StreetIndex.Position(index)-1-goal+rows*.5f,rows)-rows*.5f;
            scroll=now;
        }
        readEnd=now+(broken?1.42:1.18);
    }
    public void Wake(double now){readEnd=now+1.24;}
    void Blend(int c,float f,float amount){
        if(amount<=0)return;
        var clip=clips[c];
        int n=nodes.Length;
        float frame=Clamp01(f)*(clip.Length/n-1);
        int a=Min(FloorToInt(frame),clip.Length/n-2);
        for(int i=0;i<n;i++){
            var target=Pose.Mix(clip[a*n+i],clip[(a+1)*n+i],frame-a);
            poses[i]=amount>=1?target:Pose.Mix(poses[i],target,amount);
        }
    }
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    public void Frame(double now,float dt,float stride,float sprint,float footPhase,PunchMotion punch,
                      float push,bool raised,bool browsing,bool broken,float falling,float comfort,bool flicker){
        clock+=dt;
        float gait=1-Exp(-dt*9);
        walk=Lerp(walk,stride,gait);run=Lerp(run,sprint,gait);
        if(now>=scroll)dial=SmoothDamp(dial,goal,ref rate,.075f,100,dt);
        float travel=(float)(now-swipe);
        bool hitting=push>=0&&push<.804f;
        float cycle=hitting?Ease(0,.187f,push)*(1-Ease(.417f,.804f,push)):0;
        // A new tap can interrupt the release. Keep the wrist raised until it is done.
        pressWeight=hitting?Max(cycle,MoveTowards(pressWeight,0,dt*4.4f)):0;
        read=MoveTowards(read,raised||now<readEnd?1:0,dt*(raised?4.8f:4));
        selectWeight=MoveTowards(selectWeight,browsing?1:0,dt*(browsing?4.2f:8.1f));
        SwingArms(footPhase,comfort);
        if(punch.guard>0){
            PoseFist(0,-1,punch);
            PoseFist(right,1,punch);
        }
        float present=SmoothStep(0,1,read);
        Blend(4,0,present);
        // A higher address scrolls the rows upward. Clip 5 moves bottom to top.
        Blend(direction>0?5:6,travel/.78f,SmoothStep(0,1,selectWeight));
        // Reverse a swipe through the previous fingertip position instead of
        // snapping directly to the start of the next sampled stroke.
        if(browsing&&now-retrace<.098){
            float mix=Ease(0,.098f,(float)(now-retrace));
            for(int i=right;i<nodes.Length;i++)poses[i]=Pose.Mix(previous[i],poses[i],mix);
        }
        if(hitting)Blend(3,push/.804f,pressWeight);
        float handling=Max(present,pressWeight);
        float aspect=eye.aspect;
        float spread=Clamp(aspect*15.7f-27.91f,-7,18)*(1-handling)*(1-punch.guard);
        releaseAge+=dt;
        SetGrip(footPhase,comfort,flicker);
        float sink=falling<0?0:Ease(.08f,.38f,falling)*(1-Ease(1.05f,1.51f,falling));
        for(int i=0;i<nodes.Length;i++){
            var sample=poses[i];var joint=nodes[i];
            if(i==crown)sample.rot*=Quaternion.AngleAxis(dial*36,Vector3.up);
            if(joint.parent<0){
                sample.pos.x+=i==right?spread:-spread;
                float focus=Max(selectWeight,pressWeight);
                sample.pos.y-=sink*20+handling*(8.8f-3.35f*focus);
                sample.pos.x-=handling*(1-focus)*2.1f;
                sample.pos.z-=handling*6.1f;
                if(SplitAmount>0){
                    sample.pos.x+=shakeX*(i==right?-.8f:1);
                    sample.pos.y+=shakeY;
                    sample.rot=Quaternion.AngleAxis(i==right?-tilt:tilt,Vector3.forward)*sample.rot;
                }
            }
            GripJoint(i,ref sample);
            var m=Matrix4x4.TRS(sample.pos,sample.rot,joint.scale);
            world[i]=joint.parent<0?m:world[joint.parent]*m;
            skin[i]=world[i]*joint.bind;
        }
        material.SetMatrixArray("_Joint",skin);
        material.SetVector("_View",new Vector4(aspect,94/15.7f*Min(1,aspect/1.24f),1,Mathf.Max(Shader.GetGlobalFloat("_FallMask"),Shader.GetGlobalFloat("_StreetBlink"))));
        material.SetVector("_Display",new Vector4(dial,rows,browsing?1:0,broken?1:0));
        material.SetVector("_Action",new Vector4(clock,broken?Min(1,(float)(now-shorted)):1,
            Clamp01(1-(float)(now-flash)*6)*(flicker?1:.24f),flicker?1:0));
        Show(true);
    }
}
