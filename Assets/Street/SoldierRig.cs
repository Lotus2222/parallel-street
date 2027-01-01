using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Both EARTH-1 meshes are authored in the same metre-scale stance. All motion
// stays in mesh space so the import's handedness correction can live on root.
internal sealed partial class SoldierRig {
    const int Pelvis=0, Chest=1, Head=2;
    const int Thigh=0, Shin=1, Knee=2, Boot=3, Upper=4, Fore=5, PerSide=7;
    const float Axis=-.04f, ElbowY=1.17f, AnkleY=.15f;
    readonly Transform root;
    readonly Transform[] bones=new Transform[3+2*PerSide];
    readonly Vector3[] rest=new Vector3[3+2*PerSide];
    readonly Matrix4x4[] bind=new Matrix4x4[3+2*PerSide];
    Vector3 travel;
    float phase, breath, air, strideBlend;

    static int Side(int s)=>s<0?3:3+PerSide;
    public SoldierRig(Transform root){
        this.root=root;
        Joint(Pelvis,"Pelvis",-1,new Vector3(Axis,.94f,-.045f));
        Joint(Chest,"Spine",Pelvis,new Vector3(Axis,1.06f,-.045f));
        Joint(Head,"Helmet",Chest,new Vector3(Axis,1.535f,-.02f));
        for(int s=-1;s<=1;s+=2){
            int j=Side(s);
            string suffix=s<0?" L":" R";
            Joint(j+Thigh,"Thigh"+suffix,Pelvis,new Vector3(Axis+s*.104f,.936f,-.045f));
            var knee=new Vector3(Axis+s*.136f,.548f,-.043f-s*.013f);
            Joint(j+Shin,"Shin"+suffix,j+Thigh,knee);
            Joint(j+Knee,"Kneepad"+suffix,j+Thigh,knee);
            Joint(j+Boot,"Boot"+suffix,j+Shin,new Vector3(Axis+s*.171f,AnkleY,-.071f-s*.018f));
            Joint(j+Upper,"Arm"+suffix,Chest,new Vector3(Axis+s*.226f,1.419f,-.055f));
            Joint(j+Fore,"Forearm"+suffix,j+Upper,new Vector3(Axis+s*.278f,ElbowY,-.064f));
            Joint(j+Palm,"Palm"+suffix,j+Fore,PalmAt(s));
        }
        Reset();
    }
    void Joint(int n,string name,int parent,Vector3 at){
        var t=new GameObject(name).transform;
        t.SetParent(parent<0?root:bones[parent],false);
        t.localPosition=parent<0?at:at-rest[parent];
        bones[n]=t;rest[n]=at;
        bind[n]=Matrix4x4.Translate(-at);
    }
    public void Apply(SkinnedMeshRenderer skin){
        skin.bones=bones;
        skin.rootBone=root;
        skin.localBounds=new Bounds(new Vector3(0,.92f,0),new Vector3(1.85f,2.2f,2.25f));
        skin.quality=SkinQuality.Bone4;
        skin.updateWhenOffscreen=true;
    }
    static float Ramp(float lo,float hi,float n)=>SmoothStep(0,1,InverseLerp(lo,hi,n));

    // The dangling fingers overlap the thigh armour in front view. Cut just
    // below the upper arms and trace the two glove islands across UV seams.
    const float Cut=1.18f;
    static bool[] GloveIslands(Vector3[] points,int[] triangles){
        var islands=new int[points.Length];
        var welded=new Dictionary<Vector3,int>(points.Length/2);
        int Find(int i){
            while(i!=islands[i]){islands[i]=islands[islands[i]];i=islands[i];}
            return i;
        }
        for(int i=0;i<points.Length;i++){
            var p=points[i];
            if(p.y>=Cut||p.y<.715f||Abs(p.x-Axis)<.13f){islands[i]=-1;continue;}
            if(!welded.TryGetValue(p,out int first))welded[p]=first=i;
            islands[i]=first;
        }
        for(int i=0;i<triangles.Length;i+=3){
            int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
            if(islands[a]<0||islands[b]<0||islands[c]<0)continue;
            int k=Find(a);
            islands[Find(b)]=k;islands[Find(c)]=k;
        }
        var glove=new bool[points.Length];
        for(int i=0;i<points.Length;i++)
            if(islands[i]>=0&&Abs(points[i].x-Axis)>.27f&&points[i].y>.84f)
                glove[Find(i)]=true;
        for(int i=0;i<points.Length;i++)
            if(islands[i]>=0)glove[i]=glove[Find(i)];
        return glove;
    }
    // Emit largest influence first, including on platforms using two weights.
    static BoneWeight Blend(int a,int b,float t,int c=0,float third=0){
        float x=(1-t)*(1-third),y=t*(1-third),z=third;
        if(x<y){(a,b)=(b,a);(x,y)=(y,x);}
        if(y<z){(b,c)=(c,b);(y,z)=(z,y);}
        if(x<y){(a,b)=(b,a);(x,y)=(y,x);}
        return new BoneWeight {boneIndex0=a,weight0=x,boneIndex1=b,weight1=y,boneIndex2=c,weight2=z};
    }
    public void Bind(Mesh mesh){
        var points=mesh.vertices;
        var tris=mesh.triangles;
        var gloves=GloveIslands(points,tris);
        var arms=ArmWeights(points,tris,gloves);
        var weights=new BoneWeight[points.Length];
        for(int i=0;i<points.Length;i++){
            var v=points[i];
            float y=v.y,x=Abs(v.x-Axis);
            int j=Side(v.x<Axis?-1:1);
            if(gloves[i]&&y<.97f){
                weights[i]=Blend(j+Palm,j+Fore,Ramp(.934f,.966f,y));
            }else if(y>=1.51f){
                float head=Ramp(1.516f,1.588f,y)*(1-Ramp(.108f,.15f,x))*Ramp(-.165f,-.108f,v.z);
                weights[i]=Blend(Chest,Head,head);
            }else if(y>=Cut||gloves[i]){
                float arm=arms[i];
                weights[i]=Blend(j+Fore,j+Upper,Ramp(ElbowY-.064f,ElbowY+.073f,y),Chest,1-arm);
            }else if(y>=.95f){
                weights[i]=Blend(Pelvis,Chest,Ramp(.951f,1.177f,y));
            }else if(y>=.667f){
                float split=Ramp(.755f,.864f,y)*(1-Ramp(.004f,.057f,x));
                weights[i]=Blend(j+Thigh,Pelvis,Max(split,Ramp(.785f,.949f,y)));
            }else if(y>=.32f){
                float pad=(1-Ramp(.024f,.112f,Abs(y-.552f)))*Ramp(-.12f,-.008f,v.z);
                weights[i]=Blend(j+Shin,j+Thigh,Ramp(.475f,.617f,y),j+Knee,pad);
            }else weights[i]=Blend(j+Boot,j+Shin,Ramp(.127f,.228f,y));
        }
        mesh.bindposes=bind;
        mesh.boneWeights=weights;
    }

    // The exhibition pose is driven by bones, with the boots kept planted.
    // Lift the ribcage first, then let the shoulders and helmet follow.
    public void Portrait(float time){
        float t=time*1.72f;
        float inhale=Sin(t)*.5f+.5f,follow=Sin(t-.43f);
        bones[Chest].localPosition=rest[Chest]-rest[Pelvis]+new Vector3(.0016f*follow,.011f*inhale,.005f*inhale);
        bones[Chest].localRotation=Quaternion.Euler(-1.2f*inhale,.65f*follow,-.38f*follow);
        bones[Head].localRotation=Quaternion.Euler(1.3f+.38f*follow,1.1f*Sin(t*.5f),.31f*follow);
        for(int side=-1;side<=1;side+=2){
            int j=Side(side);
            bones[j+Upper].localRotation=Quaternion.Euler(4+follow*.9f,side*7,side*(2+inhale*1.1f));
            bones[j+Fore].localRotation=Quaternion.Euler(-10-follow*.85f,0,0);
        }
    }

    public void Reset(){
        phase=breath=air=strideBlend=0;travel=Vector3.zero;
        planted[0]=planted[1]=true;
        wasGrounded=true;
        Pose(Vector3.zero,0,true,0,0);
    }
    public void Pose(Vector3 localVelocity,float crouch01,bool grounded,float pitchDegrees,float dt,float footPhase=0,float vertical=0){
        float low=Clamp01(crouch01);
        localVelocity.y=0;
        travel=Vector3.Lerp(travel,Vector3.ClampMagnitude(localVelocity,5),1-Exp(-23*dt));
        float speed=travel.magnitude;
        strideBlend=MoveTowards(strideBlend,Ramp(.045f,.82f,speed),dt*(speed<.65f?6.5f:7.6f));
        float move=SmoothStep(0,1,strideBlend);
        float run=Ramp(2.06f,3.85f,speed)*(1-low);
        var dir=travel.normalized;
        // Extend before landing. The feet stay airborne until the controller
        // actually hits the floor, even when descending a steep grade.
        air=grounded?0:MoveTowards(air,Ramp(-4.7f,-1.85f,vertical),dt*10);
        breath=Repeat(breath+dt*2.25f,2*PI);
        // Hands, footsteps and boots use one travel clock. Sound advances
        // by pi at heel strike and preserves its fraction on pace changes.
        float stride=Lerp(Lerp(.785f,1.055f,run),.586f,low);
        phase=Repeat(footPhase/(2*PI),1);
        float cycle=phase*2*PI, swing=Sin(cycle)*move, support=Cos(cycle)*move;
        float bob=-Cos(2*cycle)*move*(1-air);
        float lean=4*move+8*run+21*low+6*air;
        float side=dir.x*move;
        var pelvis=Quaternion.Euler(3*move+9*low,8*swing*dir.z+side*13,-2*support);
        bones[Pelvis].localRotation=pelvis;
        bones[Pelvis].localPosition=new Vector3(.025f*support,.917f-(.071f+.013f*run)*move
            -.397f*low+.017f*bob+.004f*Sin(breath)*(1-move)-.047f*air,-.207f*low-.021f*move);
        var spine=Quaternion.Euler(lean+Sin(breath)*.75f+pitchDegrees*.16f,
            -6*swing*dir.z+side*4,-side*5+1.6f*support);
        bones[Chest].localRotation=Quaternion.Inverse(pelvis)*spine;
        bones[Head].localRotation=Quaternion.Inverse(spine)*Quaternion.Euler(
            Clamp(pitchDegrees*.76f,-40,63)+lean*.34f,0,-side*2);
        for(int s=-1;s<=1;s+=2){
            int j=Side(s);
            float arm=-swing*s*dir.z;
            bones[j+Upper].localRotation=Quaternion.Euler(4+arm*(22+9*run)-lean*.25f,
                s*(7+12*run+10*low),s*(3+run*6+low*5)+6*swing*dir.x*s);
            bones[j+Fore].localRotation=Quaternion.Euler(-10-17*move-27*run-24*low+arm*9-20*air,0,0);
            Step(j,s,dir,pelvis,move,run,low,stride,grounded,dt);
        }
        wasGrounded=grounded;
    }
    void Step(int j,int s,Vector3 dir,Quaternion pelvis,float move,float run,float low,float stride,bool grounded,float dt){
        // Signed phase around the middle of the planted interval. The return
        // curve joins the straight stance path at matching position and speed.
        int foot=s>0?0:1;
        float clock=Repeat(phase+(s>0?.5f:0),1);
        float sideways=Abs(dir.x)*move;
        float contact=.222f-.068f*run+.013f*low-.03f*sideways;
        float t=Repeat(clock-contact+.5f,1)-.5f;
        float u=Clamp01((Abs(t)-contact)/(.5f-contact));
        float arc=Sin(u*PI*.5f);
        float offset=(-t+Sign(t)*.5f*u*u*(2-u))*move*2*stride;
        float lift=move*arc*arc*(.081f+.106f*run-.043f*low);
        float toe=move*arc*(11+17*run)*Sign(t)*(1-u)*dir.z;
        // Roll from the heel onto the sole, then push away from the toe.
        float heel=1-Ramp(0,.096f,clock)+Ramp(.79f,1,clock);
        float push=Ramp(2*contact-.087f,2*contact+.052f,clock)*(1-Ramp(.60f,.94f,clock));
        toe+=move*dir.z*((10+8*run)*push-6*heel)*(1-.57f*low);
        float lateral=s*(.159f+.034f*low+.045f*sideways)+offset*dir.x*.69f;
        var goal=new Vector3(s*Max(.081f,s*lateral),AnkleY+lift,
            -.029f+offset*dir.z+s*(.043f+.041f*sideways+.021f*low));
        if(!grounded)goal=Vector3.Lerp(goal,new Vector3(.173f*s,.255f+s*.046f,-.066f+.17f*s),air);
        toe=Lerp(toe,16-10*s,air);
        bool down=grounded&&(clock<=contact*2||move<.02f||!wasGrounded);
        bool hit=dt>0&&down&&(!wasGrounded||(!planted[foot]&&move>.08f));
        EaseStride(ref goal,foot,move,down,dt,grounded);
        var slope=GroundBoot(ref goal,foot,grounded,dt);
        var footRotation=slope*Quaternion.Euler(toe,(s>0?-12:2)+s*low*7+dir.x*move*8,0);
        // The footprint rotates with the boot. Roll around whichever pad
        // is touching instead of rotating around a suspended ankle.
        if(grounded){
            Vector3 normal=grounds[foot].normalized;
            float sole=Min(Vector3.Dot(normal,footRotation*HeelPad(foot)),
                           Vector3.Dot(normal,footRotation*ToePad(foot)));
            float floor=heights[foot]-sole/Max(.62f,normal.y)+.001f;
            goal.y=down?floor:floor+Max(0,goal.y-heights[foot]-AnkleY);
        }
        strike[foot]=hit;
        planted[foot]=down;
        // Analytic two-link solve. The knee points forward even when backing
        // up; a half-rotation bone keeps the hard kneecap from collapsing.
        var hip=bones[Pelvis].localPosition+pelvis*(rest[j+Thigh]-rest[Pelvis]);
        var thigh=rest[j+Shin]-rest[j+Thigh];
        var shin=rest[j+Boot]-rest[j+Shin];
        // On a downhill extension the horizontally requested stride can
        // exceed leg reach. Shorten the stride there, preserving floor Y.
        if(grounded){
            float reach=thigh.magnitude+shin.magnitude-.0015f;
            float h=goal.y-hip.y;
            float radius=Sqrt(Max(0,reach*reach-h*h));
            Vector3 delta=Vector3.ClampMagnitude(new Vector3(goal.x-hip.x,0,goal.z-hip.z),radius);
            goal.x=hip.x+delta.x;goal.z=hip.z+delta.z;
        }
        var axis=(goal-hip).normalized;
        float d=Clamp((goal-hip).magnitude,.08f,thigh.magnitude+shin.magnitude-.0001f);
        float along=(d*d+thigh.sqrMagnitude-shin.sqrMagnitude)/(2*d);
        var pole=Vector3.ProjectOnPlane(new Vector3(s*(.142f+.19f*low),0,1),axis).normalized;
        var upper=axis*along+pole*Sqrt(Max(0,thigh.sqrMagnitude-along*along));
        var a=Quaternion.FromToRotation(thigh,upper);
        var b=Quaternion.FromToRotation(shin,axis*d-upper);
        bones[j+Thigh].localRotation=Quaternion.Inverse(pelvis)*a;
        bones[j+Shin].localRotation=Quaternion.Inverse(a)*b;
        bones[j+Knee].localRotation=Quaternion.Slerp(Quaternion.identity,bones[j+Shin].localRotation,.5f);
        bones[j+Boot].localRotation=Quaternion.Inverse(b)*footRotation;
        ViewLeg(j,s,low,move,hip,hip+upper,hip+axis*d,footRotation);
    }
}
