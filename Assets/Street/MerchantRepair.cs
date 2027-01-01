using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public sealed partial class StreetMerchant {
    Transform bay,drift;
    internal Transform Port=>bay;
    Mesh fitting,sand;
    Material hardware;
    internal V SocketPoint=>bay.position;
    internal V SocketNormal=>bay.forward;
    internal void Thank(){
        if(steam||!Alive)return;
        near=true;invitation=false;lookTime=focus=0;
        attention=watch=1;
        Speak(4);
    }
    internal void ApplyStory(bool dead,float power){
        if(steam){
            if(ruined==dead)return;
            ruined=dead;
            Quiet();near=invitation=false;
            wreck.enabled=dead;
            skin.enabled=solid.enabled=!dead;
            transform.SetPositionAndRotation(Rail,dead?Q.identity:Q.Euler(0,151,0));
            contact.GetComponent<MeshFilter>().sharedMesh=dead?partsShade:footprint;
            contact.transform.rotation=Q.FromToRotation(V.up,pavementNormal)*transform.rotation;
            if(dead){
                enamel.SetVector("_Pulse",new Vector4(0,-1,0,0));
                enamel.SetVector("_Weather",new Vector4(.19f,1,0,0));
            }else{
                enamel.SetVector("_Weather",Vector4.zero);
                destination=swing=0;linger=1.9f;
                Plant();Pose(0);
            }
            return;
        }
        if(power==charge)return;
        charge=power;
        // The same keyed curves can be sampled on arrival or while fitting
        // the core. No per-frame accumulation while the street is inactive.
        float u=Clamp01(power);
        float spark=Hold(u,.04f,.075f,.089f,.12f)+Hold(u,.153f,.167f,.193f,.216f);
        float light=Ease(.22f,.51f,u),arms=Ease(.34f,.79f,u);
        float rise=.38f*Ease(.45f,.61f,u)+.62f*Ease(.64f,.929f,u);
        float nod=Hold(u,.31f,.48f,.51f,.6f);
        float strain=Sin(u*58)*Hold(u,.24f,.42f,.74f,.93f);
        float glow=light+.65f*spark+.13f*strain;
        enamel.SetVector("_Weather",new Vector4(.83f*(1-rise),1-light-.52f*spark,0,0));
        hardware.SetVector("_Weather",new Vector4(0,0,1,glow));
        drift.localPosition=V.down*(.31f*Ease(.51f,.95f,u));
        drift.gameObject.SetActive(u<.94f);
        contact.enabled=u>.74f;
        if(power>=1){
            Plant();Pose(0);
            return;
        }
        if(Sentence>=0)Quiet();
        near=invitation=false;
        float sag=1-rise;
        var lean=Q.Euler(-10*sag+strain,6*sag,-13*sag);
        V pivot=new V(0,.78f,-.06f);
        joint[0].localRotation=lean;
        joint[0].localPosition=new V(.05f*sag,-.563f*sag+.006f*strain,-.064f*sag)+pivot-lean*pivot;
        joint[1].localRotation=Q.Euler(5*sag+8*nod,2*strain,4*nod);
        float droop=1-Ease(.25f,.53f,u);
        joint[2].localRotation=Q.Euler(21*droop-15*nod+2*strain,-15*droop+5*strain,-18*droop+3*nod);
        joint[3].localRotation=Q.Euler(53*(1-arms)+3*strain,43*(1-arms),18*(1-arms));
        joint[4].localRotation=Q.Euler(17*(1-arms),0,15*(1-arms)-12*nod);
        joint[5].localRotation=Q.Euler(38*(1-arms),-19*(1-arms),-18*(1-arms));
        joint[6].localRotation=Q.Euler(40*(1-arms),-12*(1-arms),-6*strain);
        enamel.SetVector("_Pulse",new Vector4(.31f*glow,-.11f+1.08f*glow,0,0));
    }

    void BuildRepair(){
        // Port origin is the mouth of the socket. The recessed contact
        // plate sits 34 mm behind it, clear of the curved original shell.
        bay=new GameObject("Empty dynamo socket").transform;
        bay.SetParent(joint[1],false);
        bay.localPosition=new V(-.061f,.94f,.21f)-rest[1];
        bay.localRotation=Q.Euler(-19,-5,0);
        var verts=new List<V>();
        var colors=new List<Color32>();
        var indices=new List<int>();
        void Sleeve(V axis,int count,float r0,float z0,float r1,float z1,Color32 tint){
            int first=verts.Count;
            for(int i=0;i<=count;i++){
                float a=2*PI*i/count;
                V ray=new V(Cos(a),Sin(a),0);
                verts.Add(axis+ray*r0+V.forward*z0);
                verts.Add(axis+ray*r1+V.forward*z1);
                colors.Add(tint);colors.Add(tint);
                if(i==0)continue;
                int v=first+2*i;
                indices.Add(v-2);indices.Add(v);indices.Add(v-1);
                indices.Add(v-1);indices.Add(v);indices.Add(v+1);
            }
        }
        var brass=new Color32(188,129,62,255);
        var rust=new Color32(105,67,43,255);
        var coal=new Color32(28,23,20,255);
        var black=new Color32(9,7,6,255);
        var blue=new Color32(69,155,148,120);
        Sleeve(V.zero,32,.098f,-.119f,.109f,-.019f,coal);
        Sleeve(V.zero,32,.109f,-.019f,.105f,-.004f,rust);
        Sleeve(V.zero,32,.105f,-.004f,.099f,0,brass);
        Sleeve(V.zero,32,.099f,0,.084f,0,rust);
        Sleeve(V.zero,32,.084f,0,.08f,-.003f,brass);
        Sleeve(V.zero,32,.08f,-.003f,.08f,-.026f,coal);
        Sleeve(V.zero,32,.08f,-.026f,.067f,-.034f,rust);
        Sleeve(V.zero,32,.067f,-.034f,0,-.034f,black);
        Sleeve(V.zero,16,.024f,-.034f,.022f,-.026f,rust);
        Sleeve(V.zero,16,.022f,-.026f,.016f,-.026f,brass);
        Sleeve(V.zero,16,.016f,-.026f,.016f,-.034f,coal);
        for(int i=0;i<10;i++){
            V axis=Q.Euler(0,0,36*i)*V.up;
            Sleeve(axis*.091f,6,.007f,-.002f,.006f,.003f,coal);
            Sleeve(axis*.091f,6,.006f,.003f,.003f,.004f,i%2==0?brass:blue);
            Sleeve(axis*.091f,6,.003f,.004f,0,.004f,coal);
            if(i%2==0){
                Sleeve(axis*.05f,8,.008f,-.034f,.006f,-.023f,rust);
                Sleeve(axis*.05f,8,.006f,-.023f,0,-.023f,brass);
            }
        }
        fitting=new Mesh{name="Recessed contacts"};
        fitting.SetVertices(verts);fitting.SetColors(colors);fitting.SetTriangles(indices,0);fitting.RecalculateNormals();
        bay.gameObject.AddComponent<MeshFilter>().sharedMesh=fitting;
        hardware=new Material(enamel.shader);
        hardware.SetVector("_Weather",new Vector4(0,0,1,0));
        bay.gameObject.AddComponent<MeshRenderer>().sharedMaterial=hardware;
        Drift();
    }
    void Drift(){
        // Retain the Bastion sand material, texture scale and ground grade.
        drift=new GameObject("Windblown sand").transform;
        drift.SetParent(transform,false);
        const int row=33;
        var v=new V[row*row];var uv=new Vector2[v.Length];
        var tri=new int[(row-1)*(row-1)*6];int j=0;
        for(int i=0;i<v.Length;i++){
            float x=(i%row-16)*.053f,z=(i/row-16)*.049f;
            float ridge=Exp(-5*x*x-6*Pow(z+.04f,2));
            float irregular=.95f+.11f*Sin(13*x+7*z)+.046f*Sin(37*x-19*z);
            V p=transform.TransformPoint(x,0,z);
            p.y=GroundY(p,false)+.231f*ridge*irregular-.024f;
            v[i]=transform.InverseTransformPoint(p);uv[i]=new Vector2(951,0);
            if(i%row==0||i<row)continue;
            tri[j++]=i-row-1;tri[j++]=i-1;tri[j++]=i;
            tri[j++]=i;tri[j++]=i-row;tri[j++]=i-row-1;
        }
        sand=new Mesh{name="Sand apron",vertices=v,uv=uv,triangles=tri};
        sand.RecalculateNormals();
        drift.gameObject.AddComponent<MeshFilter>().sharedMesh=sand;
        drift.gameObject.AddComponent<MeshRenderer>().sharedMaterial=owner.bastionSkin;
        drift.gameObject.SetActive(false);
    }
    void DisposeRepair(){
        if(hardware)Destroy(hardware);
        if(fitting)Destroy(fitting);
        if(sand)Destroy(sand);
    }
}
