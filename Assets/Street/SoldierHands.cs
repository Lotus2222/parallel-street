using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using A=StreetSidearm;

internal sealed partial class SoldierRig {
    const int Palm=6;
    static V PalmAt(int side)=>new V(Axis+side*.305f,.936f,-.001f);

    // The glove islands end just below the armpits. At the cut, wrist
    // armour, hoses and the pack can be less than a centimetre apart.
    // Relax along welded triangle edges only, never across that air gap.
    static float[] ArmWeights(V[] points,int[] triangles,bool[] gloves){
        int n=points.Length;
        var source=new float[n];var result=new float[n];var anchor=new float[n];
        var parent=new int[n];var degree=new int[n];var sum=new float[n];
        var weld=new System.Collections.Generic.Dictionary<V,int>();
        var band=new System.Collections.Generic.List<int>();
        for(int i=0;i<n;i++){
            V p=points[i];
            float x=Abs(p.x-Axis),y=p.y;
            parent[i]=i;
            result[i]=gloves[i]?1:0;
            if(y<=1.125f||y>=1.505f||x<=.12f)continue;
            if(weld.TryGetValue(p,out int first)){parent[i]=first;continue;}
            weld.Add(p,i);band.Add(i);
            if(y>=Cut-.005f)result[i]=Ramp(.147f,.236f,x)*Ramp(-.184f,-.123f,p.z)*(1-Ramp(1.405f,1.514f,y));
            source[i]=result[i];
            float steady=Ramp(.22f,.25f,x)*Ramp(-.141f,-.11f,p.z)
                +Ramp(.16f,.125f,x)+Ramp(-.165f,-.21f,p.z)+Ramp(1.15f,1.125f,y);
            anchor[i]=y>1.474f?.4f:.014f+.55f*Clamp01(steady);
        }
        var faces=new System.Collections.Generic.List<int>();
        for(int i=0;i<triangles.Length;i+=3){
            int a=parent[triangles[i]],b=parent[triangles[i+1]],c=parent[triangles[i+2]];
            if(anchor[a]+anchor[b]+anchor[c]==0)continue;
            faces.Add(a);faces.Add(b);faces.Add(c);
            degree[a]+=2;degree[b]+=2;degree[c]+=2;
        }
        for(int k=0;k<14;k++){
            System.Array.Clear(sum,0,n);
            for(int i=0;i<faces.Count;i+=3){
                int a=faces[i],b=faces[i+1],c=faces[i+2];
                sum[a]+=result[b]+result[c];sum[b]+=result[c]+result[a];sum[c]+=result[a]+result[b];
            }
            foreach(int p in band)if(degree[p]>0)result[p]=Lerp(sum[p]/degree[p],source[p],anchor[p]);
        }
        for(int i=0;i<n;i++){
            result[i]=result[parent[i]];
            // Bring the few triangles crossing the cut into the same blend.
            if(points[i].y<Cut&&result[i]>.0001f)gloves[i]=true;
        }
        return result;
    }

    // WR03 frames the resting hands at the bottom edge of the lens. The
    // world-space rest pose instead starts at the shoulder. The wrist swing
    // is driven by the same side and phase as the close-up hand.
    internal V RestingWrist(int side,float wave,float sprint,float low,V trim){
        int j=Side(side);
        V shoulder=bones[Chest].TransformPoint(rest[j+Upper]-rest[Chest]);
        float reach=.341f+side*.016f+wave*(.087f+.034f*sprint);
        float drop=.224f-side*.015f-.089f*sprint-.035f*wave;
        float spread=-.002f-.039f*sprint-.024f*wave;
        var swing=new V(side*spread,-drop,reach);
        var brace=new V(side*.058f,-.149f+.03f*wave,.29f+.059f*wave);
        var relaxed=V.Lerp(swing,brace,Max(low,.58f*air));
        return shoulder+root.TransformVector(relaxed+trim);
    }
    // The first person lens has no physical reach limit. Keep both hands on
    // their actual contacts by correcting the group before solving elbows.
    internal V ArmLimit(int side,V worldPoint){
        int j=Side(side);
        V start=bones[Chest].TransformPoint(rest[j+Upper]-rest[Chest]);
        V ray=worldPoint-start;
        float reach=(rest[j+Fore]-rest[j+Upper]).magnitude+
                    (rest[j+Palm]-rest[j+Fore]).magnitude+.056f;
        return V.ClampMagnitude(ray,reach)-ray;
    }
    internal V ReachPalm(int side,V worldPoint,V sleeve,V back,float free){
        int j=Side(side);
        var torso=bones[Chest];
        var shoulder=bones[j+Upper];
        var elbow=bones[j+Fore];
        var palm=bones[j+Palm];
        V home=rest[j+Upper]-rest[Chest];
        V sideAxis=new V(side,0,0);
        V target=root.InverseTransformPoint(worldPoint);
        V origin=root.InverseTransformPoint(torso.TransformPoint(home));
        V upper=rest[j+Fore]-rest[j+Upper];
        V lower=rest[j+Palm]-rest[j+Fore];
        V ray=target-origin;
        V axis=ray.sqrMagnitude<.0001f?V.forward:ray.normalized;
        // Protract the clavicle last, as in the end of a jab. The hand
        // remains a rigid continuation of the wrist even at full extension.
        float d=Clamp(ray.magnitude,.115f,upper.magnitude+lower.magnitude-.006f);
        V shift=axis*(ray.magnitude-d);
        Q chest=bones[Pelvis].localRotation*torso.localRotation;
        shoulder.localPosition=home+Q.Inverse(chest)*shift;
        V towardElbow=root.InverseTransformVector(sleeve).normalized;
        V hint=V.Lerp(V.down+sideAxis*.40f+V.back*.21f+towardElbow*.62f,
                      V.down*.75f+sideAxis*.35f+V.back,free);
        V pole=V.ProjectOnPlane(hint,axis);
        if(pole.sqrMagnitude<.005f)pole=V.ProjectOnPlane(sideAxis,axis);
        float along=(d*d+upper.sqrMagnitude-lower.sqrMagnitude)/(2*d);
        V a=axis*along+pole.normalized*Sqrt(Max(0,upper.sqrMagnitude-along*along));
        V b=axis*d-a;
        Q lift=Q.FromToRotation(upper,a);
        Q fore=Q.FromToRotation(lower,b);
        // Roll the cuff towards the glove's dorsal surface. Limit the twist
        // of the hard wrist computer independently of finger articulation.
        V dorsal=V.ProjectOnPlane(V.Lerp(root.InverseTransformVector(back).normalized,sideAxis,free),b);
        V cuff=V.ProjectOnPlane(fore*V.forward,b);
        if(dorsal.sqrMagnitude>.0001f){
            float twist=Clamp(V.SignedAngle(cuff,dorsal,b),-65,65);
            fore=Q.AngleAxis(twist,b)*fore;
        }
        shoulder.localRotation=Q.Inverse(chest)*lift;
        elbow.localRotation=Q.Inverse(lift)*fore;
        // Only the field skeleton tucks the old rigid fingers into the cuff.
        // The portrait skeleton still uses the entire original uniform.
        palm.localScale=V.one*.016f;
        return root.TransformVector(b);
    }
}

internal sealed partial class WristRig {
    internal Matrix4x4[] FieldJoints=>skin;
    internal int RightRoot=>right;
    internal bool FieldActive=>active;
    internal bool FieldLoose(int id)=>(looseVisible&(1<<id))!=0;
    internal bool FieldLeft(int id)=>arm.offhand==id||arm.mask.left&&arm.mask.moving==id;
    internal int FieldParts=>visibleParts;
    internal int MainParts=>primaryParts;
    internal float FieldDepth=>.32f+.031f*grab+.084f*arm.aim-.014f*read;
    internal float LowCarry=>1-Max(Max(read,pressWeight),Max(arm.aim,arm.joined&&grab>0?.73f:0));
    internal float FreePalm(bool main,float guard){
        float busy=main?Max(Max(grab,arm.maskRaise),1-Ease(.20f,.41f,releaseAge)):Max(Max(support,read),arm.offRaise);
        return 1-SmoothStep(0,1,Max(Max(busy,guard),Max(selectWeight,pressWeight)));
    }
    internal V RestPoint(SoldierRig rig,bool main,float low){
        V heel=Heel(main);
        float wave=Clamp((3.25f+1.46f*run-heel.z)/(1+7.63f*run),-1,1)*walk;
        float drift=Clamp((heel.y+(main?17.4f:14.15f))*.007f,-.022f,.022f);
        return rig.RestingWrist(main?-1:1,wave,run,low,new V(0,drift,0));
    }
    internal bool Together=>read>.01f||selectWeight>.01f||pressWeight>.01f||
        (support>.01f&&(arm.offhand<0||arm.action==Manipulation.Join));
    internal V Heel(bool main)=>world[main?right:0].GetColumn(3);
    internal V Sleeve(bool main)=>world[main?right:0].MultiplyVector(V.left);
    internal V Dorsal(bool main)=>world[(main?right:0)+3].MultiplyVector(V.forward);

    // FieldHands ends in two contiguous glove charts. The WR03 sleeve,
    // terminal and effects have their own full-size counterparts on the suit.
    // Share the live joint palette but submit only the glove triangles.
    internal static Mesh GlovePair(){
        var source=Resources.Load<TextAsset>("FieldHands");
        var bytes=source.GetData<byte>();
        var words=bytes.Reinterpret<int>(1);
        int count=words[0],n=words[1],first=count,last=0;
        for(int i=0;i<count;i++){
            int p=2+i*10;
            float tile=System.BitConverter.Int32BitsToSingle(words[p+7]);
            if(tile<9.99f||tile>11.01f||bytes[(p+9)*4+3]!=1)continue;
            first=Min(first,i);last=i+1;
        }
        int vertices=last-first;
        if(vertices<=0||vertices>65535)throw new System.IO.InvalidDataException("FieldHands glove charts");
        var ids=new System.Collections.Generic.List<int>(vertices*6);
        int start=2+count*10;
        for(int i=start;i<start+n;i+=3){
            int a=words[i]-first,b=words[i+1]-first,c=words[i+2]-first;
            if(a<0||b<0||c<0||a>=vertices||b>=vertices||c>=vertices)continue;
            ids.Add(a);ids.Add(b);ids.Add(c);
        }
        var pair=new Mesh{name="EARTH-1 • articulated glove pair"};
        pair.SetVertexBufferParams(vertices,
            new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
            new VertexAttributeDescriptor(VertexAttribute.Normal,VertexAttributeFormat.Float32,3),
            new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1,VertexAttributeFormat.UNorm8,4));
        pair.SetVertexBufferData(bytes,8+first*40,0,vertices*40,0,MeshUpdateFlags.DontRecalculateBounds);
        pair.SetTriangles(ids,0,false);
        pair.bounds=new Bounds(V.zero,V.one*205);
        pair.UploadMeshData(true);
        Resources.UnloadAsset(source);
        return pair;
    }
}

public partial class Walk {
    Transform fieldHands;
    Mesh fieldGloves;
    Material fieldLeather;
    readonly Matrix4x4[] fieldPalette=new Matrix4x4[64];
    readonly Transform[] fieldSlots=new Transform[A.Flash+ItemCount-FilterSlot];

    Transform FieldPart(Mesh mesh,Material surface){
        var t=new GameObject(mesh.name).transform;
        t.SetParent(fieldHands,false);
        void Skin(int layer,ShadowCastingMode mode){
            var g=new GameObject(mode==ShadowCastingMode.Off?"Water":"Light"){layer=layer};
            g.transform.SetParent(t,false);
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=g.AddComponent<MeshRenderer>();
            r.sharedMaterial=surface;
            r.receiveShadows=false;
            r.shadowCastingMode=mode;
            r.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
        }
        Skin(SoldierLayer,ShadowCastingMode.Off);
        Skin(0,ShadowCastingMode.ShadowsOnly);
        return t;
    }
    void PrepareHandLinks(){
        fieldGloves=WristRig.GlovePair();
        fieldLeather=new Material(Resources.Load<Shader>("StreetReflection"));
        fieldLeather.mainTexture=Resources.Load<Texture2D>("FieldGlove");
        fieldLeather.SetFloat("_RightRoot",wrist.RightRoot);
        fieldHands=new GameObject("EARTH-1 • grip space").transform;
        fieldHands.SetParent(transform,false);
        fieldHands.localScale=new V(.01f,.01f,-.01f);
        FieldPart(fieldGloves,fieldLeather);
    }
    void FollowHands(){
        if(!soldierRoot||wrist==null||!wrist.FieldActive){
            if(fieldHands)fieldHands.gameObject.SetActive(false);
            return;
        }
        if(!fieldHands)PrepareHandLinks();
        if(!fieldHands.gameObject.activeSelf)fieldHands.gameObject.SetActive(true);
        // WR03 stores centimetres with +Z pointing back to the eye. Its
        // projection is independent of game FOV. Preserve physical sizes
        // and ease the grip away from the breastplate when looking down.
        float down=SmoothStep(0,1,InverseLerp(10,74,pitch));
        float lowCarry=wrist.LowCarry*(1-punch.guard);
        float look=Clamp(pitch,-52,44)+10*lowCarry;
        Q view=Q.Euler(0,yaw,0);
        Q aim=view*Q.Euler(look,0,0);
        // The camera sits in front of the neck. Refer the reach to the suit
        // rather than giving the arm that extra distance to span.
        V anchor=soldierRoot.position;
        anchor.y=eye.transform.position.y;
        V offset=view*V.forward*(.19f*down)+aim*V.forward*wrist.FieldDepth;
        offset.y-=.108f*lowCarry*(1-.55f*down);
        fieldHands.SetPositionAndRotation(anchor+offset,aim);
        V left=fieldHands.TransformPoint(wrist.Heel(false));
        V right=fieldHands.TransformPoint(wrist.Heel(true));
        float low=onStool?1:Clamp01(stanceDrop/CrouchDepth);
        float freeLeft=wrist.FreePalm(false,punch.guard),freeRight=wrist.FreePalm(true,punch.guard);
        V l=(wrist.RestPoint(soldierRig,false,low)-left)*freeLeft;
        V r=(wrist.RestPoint(soldierRig,true,low)-right)*freeRight;
        l+=soldierRig.ArmLimit(1,left+l);
        r+=soldierRig.ArmLimit(-1,right+r);
        if(wrist.Together){
            // Keep the operating finger on the switch and both palms on
            // the pistol through the entire stroke, including recoil.
            V common=V.zero;
            for(int i=0;i<3;i++){
                common+=soldierRig.ArmLimit(1,left+common);
                common+=soldierRig.ArmLimit(-1,right+common);
            }
            float linked=1-Max(freeLeft,freeRight);
            l=V.Lerp(l,common,linked);r=V.Lerp(r,common,linked);
        }
        // Pivot a loose glove as one unit around its wrist. The whole finger
        // chain retains its live curl. A contacting hand uses WR03 unchanged.
        Matrix4x4 Retarget(bool main,V point,float free){
            int side=main?-1:1;
            V shaft=soldierRig.ReachPalm(side,point,fieldHands.TransformVector(wrist.Sleeve(main)),
                fieldHands.TransformVector(wrist.Dorsal(main)),free);
            if(free<=0)return Matrix4x4.identity;
            V axis=fieldHands.InverseTransformVector(shaft).normalized;
            Q follow=Q.FromToRotation(-wrist.Sleeve(main),axis);
            V outward=fieldHands.InverseTransformVector(view*new V(-side,0,.22f));
            V a=V.ProjectOnPlane(follow*wrist.Dorsal(main),axis);
            V b=V.ProjectOnPlane(outward,axis);
            float pronation=Clamp(V.SignedAngle(a,b,axis),-68,68);
            Q turn=Q.Slerp(Q.identity,Q.AngleAxis(pronation*.53f,axis)*follow,.43f*free);
            V pivot=wrist.Heel(main);
            var delta=Matrix4x4.TRS(pivot-turn*pivot,turn,V.one);
            int begin=main?wrist.RightRoot:0;
            for(int i=begin;i<=begin+18;i++)fieldPalette[i]=delta*fieldPalette[i];
            return delta;
        }
        System.Array.Copy(wrist.FieldJoints,fieldPalette,fieldPalette.Length);
        var leftPivot=Retarget(false,left+l,freeLeft);
        var rightPivot=Retarget(true,right+r,freeRight);
        l=fieldHands.InverseTransformVector(l);r=fieldHands.InverseTransformVector(r);
        fieldLeather.SetMatrixArray("_Joint",fieldPalette);
        fieldLeather.SetVector("_LeftShift",l);
        fieldLeather.SetVector("_RightShift",r);
        for(int i=0;i<fieldSlots.Length;i++){
            bool mask=i>=A.Flash;
            int id=FilterSlot+i-A.Flash;
            var prop=mask?Loose(id):null;
            bool visible=mask?wrist.FieldLoose(id)&&prop!=null:sidearm!=null&&(wrist.FieldParts&(1<<i))!=0;
            var slot=fieldSlots[i];
            if(!visible){
                if(slot&&slot.gameObject.activeSelf)slot.gameObject.SetActive(false);
                continue;
            }
            if(!slot)slot=fieldSlots[i]=mask?FieldPart(prop.mesh,prop.finish):
                                                FieldPart(sidearm.parts[i],droppedMetal);
            if(!slot.gameObject.activeSelf)slot.gameObject.SetActive(true);
            var m=mask?prop.grip:wrist.FieldJoints[A.Slot+i];
            if(mask)slot.localScale=V.one*(prop.scale*100);
            bool onLeft=mask?wrist.FieldLeft(id):(wrist.MainParts&(1<<i))==0;
            m=(onLeft?leftPivot:rightPivot)*m;
            slot.localPosition=(V)m.GetColumn(3)+(onLeft?l:r);
            slot.localRotation=m.rotation;
        }
    }
    void ReleaseHandLinks(){
        if(fieldHands)Destroy(fieldHands.gameObject);
        if(fieldGloves)Destroy(fieldGloves);
        if(fieldLeather)Destroy(fieldLeather);
    }
}
