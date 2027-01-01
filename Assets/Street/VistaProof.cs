using System.Collections;
using UnityEngine;

public partial class Walk {
    IEnumerator MemoryProof(string path){
        DirectTravel(13);
        yield return null;
        void Shoot(string label,float x,float z,float yaw,float pitch,float lens){
            Place(new Vector3(x,-z*.072f+.025f,z),yaw,pitch);
            eye.fieldOfView=lens;
            Snap(path,label,1920);
        }
        Shoot("Alley",0,2.51f,0,-5.5f,37);
        Shoot("Roof",0,51.47f,30,5,36);
        Shoot("Trees",0,8,0,-5,34);
        Shoot("Lane",0,12,0,-4,51);
        Shoot("Branch",-1.15f,15,34,-32,62);
        Shoot("Corner",.84f,21,-36,-35,70);
        Shoot("Walk",0,34,0,-12,61);
        Shoot("Return",.6f,47,-178,-13,57);
        Shoot("Court",0,51.47f,28.5f,14,38);
        Shoot("Ground",0,51.47f,30,10.5f,43);
        Shoot("Hoop",-1.8f,51.47f,44,21,32);
        Shoot("Net",1.8f,51.47f,18,8,24);
        Shoot("Full",1.8f,51.47f,32,22,66);
        Debug.Log("MEMORY PHOTOS");
        Application.Quit();
    }
    IEnumerator VistaProof(string path){
        for(int j=1;j<=Worlds+1;j++){
            if(j>Worlds){ResetTravel();for(int t=0;t<10;t++)TapTab(100+t*.18);TickFall(2);}
            else DirectTravel(j);
            yield return null;
            if(!hillWall||hillWall.enabled!=(j<=12||j>Worlds)){
                Debug.LogError("Wrong uphill wall in "+j);
                Application.Quit(3);yield break;
            }
            void Shoot(string label,float x,float z,float yaw,float pitch,float lens=55,int w=1216){
                Place(new Vector3(x,-z*.072f+.025f,z),yaw,pitch);
                eye.fieldOfView=lens;
                Snap(path,"Day"+j+label,w);
            }
            Shoot("Zoom",0,51.47f,0,j==StreetIndex.Rail?-12:j==StreetIndex.Orchard?-14:-9,36,1664);
            Shoot("West",-1.96f,51.47f,-63,0,61);
            Shoot("East",1.96f,51.47f,68,3,61);
            if(j>12&&j<=Worlds){
                Shoot("Eaves",-1.55f,9.61f,43,-53,75);
                Shoot("Eaves2",1.63f,46.91f,-128,-41,73);
                Shoot("End",0,51.47f,0,2,55,1600);
                Shoot("Door",-.57f,9.79f,81,1,73);
                Shoot("Up",.9f,-6.54f,-179,-23,74);
                Shoot("Gate",0,-10.41f,180,-7,62);
            }
            Debug.Log("VISTAS "+j);
        }
        Application.Quit();
    }

    IEnumerator KerbProof(){
        int failures=0,probes=0,transfers=0;
        for(int w=5;w<=Worlds;w++){
            if(w>5&&w<StreetIndex.FirstExtra)continue;
            DirectTravel(w);
            yield return null;
            var street=Street(w).transform;
            int restricted=0;
            for(int s=-1;s<=1;s+=2)for(int k=0;k<172;k++){
                float z=-13.03f+k*.375f;
                Place(new Vector3(0,-.072f*z+.04f,z),0,0);
                Physics.SyncTransforms();
                bool blocked=Blocked(transform.position,street);
                for(int j=0;j<9;j++)body.Move(Vector3.right*(s*.369f));
                var p=transform.position;
                if(Mathf.Abs(p.x)<2.76f)restricted++;
                foreach(float h in new[]{height,height+.652f}){
                    int n=Physics.OverlapSphereNonAlloc(p+Vector3.up*h,.113f,overlaps);
                    for(int j=0;j<n;j++)if(overlaps[j].transform.IsChildOf(street))blocked=true;
                    probes++;
                }
                if(blocked||Mathf.Abs(p.x)>(w==StreetIndex.Moor?3.46f:2.88f)||s*p.x<1.18f){
                    if(failures<8)Debug.LogError("Clearance "+w+" "+p.ToString("F3"));
                    failures++;
                }
                if(k%23==0){
                    int other=w==Worlds?13:w+1;
                    Switch(other);
                    if(Blocked(transform.position,Street(other).transform))failures++;
                    Switch(w);
                    if(Blocked(transform.position,street))failures++;
                    transfers+=2;
                }
            }
            Debug.Log($"KERB {w} restricted={restricted} errors={failures}");
        }
        Debug.Log($"KERBS CHECK probes={probes} transfers={transfers} errors={failures}");
        Application.Quit(failures==0?0:3);
    }

    IEnumerator MotionProof(string path){
        bool ok=true;
        bool film=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetReel")>=0;
        if(film)Time.captureFramerate=30;
        foreach(int w in new[]{StreetIndex.Rail,StreetIndex.Orchard}){
            DirectTravel(w);
            yield return null;
            Place(new Vector3(0,-3.681f,51.47f),0,w==StreetIndex.Rail?4:-14);
            eye.fieldOfView=w==StreetIndex.Rail?51:37;
            var root=Street(w);
            var trains=root.GetComponentsInChildren<SpineLocal>();
            var blades=root.GetComponentsInChildren<OrchardRotor>();
            ok&=w==StreetIndex.Rail?trains.Length==2:blades.Length==5;
            float t0=Time.time;
            var prevPos=System.Array.ConvertAll(trains,a=>a.transform.position);
            var prevRot=System.Array.ConvertAll(blades,a=>a.transform.rotation);
            int count=film?(w==StreetIndex.Rail?343:151):32;
            for(int frame=0;frame<count;frame++){
                if(!film)while(Time.time<t0+frame*.2f)yield return null;
                for(int j=0;j<trains.Length;j++){
                    var p=trains[j].transform.position;
                    if(frame>0)ok&=Mathf.Abs(prevPos[j].x-p.x)>.01f&&p.z==prevPos[j].z&&p.y==prevPos[j].y;
                    prevPos[j]=p;
                }
                for(int j=0;j<blades.Length;j++){
                    var pivot=blades[j].transform;
                    var tip=pivot.parent.InverseTransformPoint(pivot.position);
                    if(frame>0)ok&=Quaternion.Angle(prevRot[j],pivot.rotation)>.1f;
                    prevRot[j]=pivot.rotation;
                    ok&=Mathf.Abs(tip.x)<.002f&&Mathf.Abs(tip.z+1.76f)<.002f&&
                        Vector3.Dot(pivot.forward,pivot.parent.forward)>.9999f;
                }
                Snap(path,"Day"+w+"F"+frame.ToString("D3"),1280);
                yield return null;
            }
            Debug.Log($"MOTION CHECK world={w} trains={trains.Length} rotors={blades.Length} pass={ok}");
        }
        Application.Quit(ok?0:1);
    }
}
