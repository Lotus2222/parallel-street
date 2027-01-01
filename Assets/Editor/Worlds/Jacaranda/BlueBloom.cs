using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void Petals(V p,V radius,int color,int count,float size){
        for(int j=0;j<count;j++){
            V local=Random.insideUnitSphere;
            V centre=p+V.Scale(local,radius);
            V sideways=Random.onUnitSphere*(size*R(.031f,.064f));
            V outwards=Random.onUnitSphere;
            V across=V.Cross(sideways,outwards);
            int tint=Tone(color,R(.81f,1.174f)*(.99f+local.y*.165f));
            V normal=(outwards+V.up*.8f+local).normalized;
            V tip=centre+V.up*.021f*size;
            Quad(centre-sideways,tip-across,centre+sideways,tip+across,tint,flower,normal,.82f);
            Quad(centre-sideways*.86f,centre-V.up*.056f*size,tip+sideways*.66f,tip+V.up*.032f*size,tint,flower,normal,.84f);
        }
    }
    static void Jacaranda(V pos,float s,float lean,int id,bool close){
        Begin("MX jacaranda "+id,pos.x,pos.y,pos.z);
        int bark=0x554636;
        V crotch=new V(lean*.19f,(id==0?2.67f:2.13f)*s,.176f);
        V knee=new V(-lean*.015f,1.19f*s,-.073f);
        Tube(V.down*.26f,knee,.213f*s,bark,cedar,11,.144f*s);
        Tube(knee-V.up*.06f,crotch,.159f*s,bark,cedar,10,.131f*s);
        V last=crotch;
        // Irregular lateral forks with broad, flattened clusters above them.
        for(int j=0;j<9;j++){
            float a=2.4f*j+id*.51f;
            V ray=new V(Mathf.Cos(a),0,Mathf.Sin(a));
            float level=4.73f+.267f*j+R(-.41f,.48f);
            V high=new V(lean*.62f,s*level,0)+ray*R(2.56f,3.37f)*s*(1-j*.073f);
            if(id==0){
                high.x=Mathf.Max(-2.59f,high.x*.857f+.105f);
                high.y+=.75f+.35f*Mathf.Max(0,high.x);
            }
            if(id==1)high.x=Mathf.Min(-.67f,high.x);
            V split=last+V.up*.326f*s+new V(lean*.09f,0,0)+ray*.145f*s;
            Tube(last-V.up*.072f,split,s*(.128f-.01f*j),bark,cedar,9,s*(.118f-.01f*j));
            V elbow=V.Lerp(last,high,.45f)+new V(R(-.27f,.27f),R(-.32f,.397f),R(-.43f,.34f))*s;
            if(id==0)elbow+=new V(-.32f,.56f,.25f);
            if(id==1)elbow.x=Mathf.Min(-.328f,elbow.x);
            V wrist=V.Lerp(elbow,high,.63f)+R(-.48f,.253f)*s*ray;
            Tube(last,elbow,s*(.086f-j*.005f),bark,cedar,8,.047f*s);
            Tube(elbow,wrist,.05f*s,bark,cedar,7,.032f*s);
            for(int k=0;k<7;k++){
                V bud=high+new V(R(-1.13f,1.17f),R(-.6f,.52f),R(-1.2f,1.15f))*s;
                if(id==1)bud.x=Mathf.Min(-.622f,bud.x);
                if(id==0)bud.x=Mathf.Max(.616f,bud.x);
                V twig=V.Lerp(k%3==0?elbow:wrist,bud,.49f)+V.up*R(-.325f,.08f)*s;
                Tube(k%3==0?elbow:wrist,twig,.028f*s,bark,0,6,.017f*s);
                Tube(twig,bud,.018f*s,bark,0,5,.005f*s);
                V radius=new V(R(.71f,1.19f),R(.31f,.627f),R(.59f,1.076f))*s;
                int tint=Pick(0x8c70cb,0x7664bd,0x9379d9,0x9274cb,0x8461c3);
                Bush(bud-V.up*.164f*s,radius*.927f,Pick(0x486b38,0x547744,0x899434,0x496547),close?68:28,.71f*s);
                if(k==0||R()<.14f)continue;
                Bush(bud,radius*.87f,Tone(tint,.91f),close?91:44,.959f*s);
                for(int g=0;g<6;g++){
                    V panicle=bud+V.Scale(radius,Random.onUnitSphere)*.8f;
                    Petals(panicle,new V(.43f,.383f,.496f)*s,tint,close?48:11,s*(close?1.192f:1.78f));
                }
            }
            last=split;
        }
        if(close){
            Hit(0,1.2f,0,.49f,3,.49f);
            RootGrate();
        }
        Finish();
    }
    static void RootGrate(){
        V along=new V(0,-.072f,1);
        V origin=V.up*.024f;
        for(int i=0;i<24;i++){
            V Ray(int j)=>V.right*Mathf.Cos(j*Mathf.PI/12)+along*Mathf.Sin(j*Mathf.PI/12);
            V a=Ray(i),b=Ray(i+1);
            Face(origin,origin+.39f*b,origin+.39f*a,0x493424,0);
            Edge(origin+a*.231f+V.up*.009f,origin+a*.389f+V.up*.009f,.019f,0x53473a);
        }
        for(int i=0;i<4;i++){
            float r=.23f+i*.055f;
            Loop(origin+V.up*.012f,V.right*r,along*r,.012f,0x4a4138);
        }
    }
    static void EntryShade(){
        // A green crown behind the starting viewpoint casts a patch of
        // moving shade onto the first few metres of volcanic paving.
        Begin("MX entry shade",2.72f,G(-3.56f),-3.56f);
        V fork=new V(-.422f,2.749f,-.135f);
        Tube(V.down*.108f,fork,.174f,0x554030,cedar,10,.115f);
        for(int j=0;j<9;j++){
            V b=fork+new V(-R(.04f,1.459f),R(.52f,1.224f),R(-.772f,.974f));
            Tube(fork,b,.074f,0x493b25,cedar,7,.042f);
            for(int i=0;i<4;i++){
                V top=b+new V(R(-.575f,.675f),R(1.028f,2.055f),R(-1.47f,1.71f));
                Tube(b,top,.035f,0x544432,cedar,6,.014f);
                Bush(top,new V(.85f,.593f,.837f),Pick(0x62843a,0x375d39,0x59772b),115,1.095f);
            }
        }
        RootGrate();
        Hit(0,1,0,.45f,2.68f,.44f);
        Finish();
    }
    static void FlowerDrift(){
        Begin("MX fallen blossom");
        foreach(float z in new[]{9,30.4f}){
            int side=z<15?-1:1;
            for(int j=0;j<680;j++){
                float v=R(-1,1);
                float x=side*(j%3==0?R(1.78f,2.78f):R(-1.8f,2.64f));
                float depth=z+v*v*v*5.93f+R(-1.57f,1.67f);
                V p=P(x,depth,Mathf.Abs(x)>1.977f?.025f:.009f);
                float a=R(0,6.28f);
                V span=new V(Mathf.Sin(a),0,Mathf.Cos(a))*R(.011f,.038f);
                V w=V.Cross(span,V.up)*.66f;
                Quad(p-span,p+w+V.up*.005f,p+span,p-w,Pick(0x77559e,0x966fc9,0xb894dc,0x946db1),flower,V.up);
            }
            // Each airborne floret has an independent wind phase in UV.y.
            for(int i=0;i<39;i++){
                V q=P(R(-2.3f,2.36f),z+R(-2.5f,2.5f),0);
                Quad(q-V.right*.022f,q-V.up*.018f,q+V.right*.022f,q+V.up*.018f,0xa989dc,flower,V.up,R(2.01f,7.93f));
            }
        }
        Finish(false);
        var mesh=group.GetComponent<MeshFilter>().sharedMesh;
        mesh.bounds=new Bounds(new V(0,1,19),new V(9,16,38));
        UnityEditor.EditorUtility.SetDirty(mesh);
    }
}
