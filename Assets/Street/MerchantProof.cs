using System.Collections;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Walk {
    // -streetProof <folder> -streetMerchants [-merchantFilm]
    IEnumerator MerchantProof(string path){
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        // Isolate the original two dialogue tests from story progression.
        brassTrader.ApplyStory(false,1);
        dustTrader.ApplyStory(false,1);
        bool movie=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-merchantFilm")>=0;
        const int fps=24,frames=240;
        const float dt=1f/fps;
        int errors=0;
        void Check(bool ok,string note){
            Debug.Log("TRADERS "+(ok?"PASS ":"FAIL ")+note);
            if(!ok)errors++;
        }
        if(movie)Time.captureFramerate=fps;
        // At fixed-step capture the audio device follows wall time. Export
        // speech from the actual played clips at the onset frame instead.
        var track=new float[2*frames*1000*2];
        void Record(StreetMerchant npc,int frame){
            var clip=npc.CurrentClip;
            var pcm=new float[clip.samples];clip.GetData(pcm,0);
            for(int i=0;i<pcm.Length;i++){
                int j=(frame*1000+i)*2;
                if(j>=track.Length)break;
                float sample=pcm[i]*npc.Gain;
                track[j]+=sample*(1-Max(0,npc.Pan));
                track[j+1]+=sample*(1+Min(0,npc.Pan));
            }
        }
        for(int k=0;k<2;k++){
            bool brass=k==1;
            string name=brass?"Brass":"Dust";
            DirectTravel(brass?6:StreetIndex.Bastion);ClearPassage();
            var npc=LocalMerchant;
            var other=brass?dustTrader:brassTrader;
            Check(npc&&npc.isActiveAndEnabled&&!other.isActiveAndEnabled,name+" street isolation");
            V anchor=npc.transform.position;
            void View(float x,float z,float yaw,float pitch,float fov){
                Place(new V(x,-.072f*z+.022f,z),yaw,pitch);
                eye.fieldOfView=fov;
            }
            if(brass)View(.61f,46.89f,-33.4f,18.2f,55);
            else View(-.78f,1.62f,-61.8f,1.3f,57);
            Physics.SyncTransforms();
            // The viewer has already walked from No. 14. Run out the
            // seven-second arrival tip before taking the location plate.
            for(int n=0;n<180;n++)WristFrame(2+n*dt,dt);
            yield return null;
            if(!movie)Snap(path,name+"Mark",1920);
            Check(!AddressMerchant(),name+" outside talking range");
            int mask=0,phrases=0;
            for(int i=0;i<frames;i++){
                float time=i*dt;
                float approach=SmoothStep(0,1,time/2.5f);
                float close=SmoothStep(0,1,(time-2.45f)/2.6f);
                float easeOut=SmoothStep(0,1,(time-8.16f)/1.8f);
                float radius=Lerp(4.42f,2.35f,approach)-.38f*close+1.43f*easeOut;
                float yaw=(brass?-35:-50)+(brass?10:-13)*SmoothStep(0,1,time/8);
                V pos=anchor-Quaternion.Euler(0,yaw,0)*V.forward*radius;
                View(pos.x,pos.z,yaw+1.5f+close*1.7f,
                    Lerp(13.2f,brass?12:10.1f,approach)-close*2.1f+easeOut*3,54-10*approach-2*close+8*easeOut);
                int frame=frames*k+i;
                bool ask=i==62||i==143;
                int prev=npc.Sentence;
                HandleCargoKeys(dt,ask,false,false,false);
                WristFrame(10+frame*dt,dt);npc.Step(dt);
                if(npc.Sentence!=prev&&npc.Sentence>=0){
                    Record(npc,frame);phrases|=1<<npc.Sentence;
                    Debug.Log($"TRADERS {name} phrase={npc.Sentence} frame={frame} distance={V.Distance(npc.Face,eye.transform.position)}");
                }
                if(ask)Check(npc.Sentence==(i==62?1:2),name+" E responds");
                if(i==64)Check(AddressMerchant()&&npc.Sentence==1&&npc.Age>dt,name+" no restart on double press");
                if(npc.Cell>=0)mask|=1<<npc.Cell;
                if(i==18&&npc.Sentence!=0){
                    foreach(var hit in Physics.RaycastAll(eye.transform.position,(npc.Face-eye.transform.position).normalized,radius))
                        Debug.Log("TRADERS sight "+hit.transform.name+" "+hit.collider.gameObject.layer);
                }
                if(movie)Snap(path,"Trade"+frame.ToString("D4"),1440);
                else if(i==21||i==86||i==119||i==169||i==203||i==237)
                    Snap(path,name+i,1600);
                if(movie||i%16==0)yield return null;
            }
            Check(phrases==7&&mask==65535,name+" hello and both eight-frame answers "+phrases+" "+mask);
            float road=anchor.z-6.95f;
            View(0,road,0,4,55);npc.Step(dt);
            Check(npc.Sentence==3,name+" goodbye");
            DirectTravel(1);ClearPassage();
            Check(!npc.gameObject.activeInHierarchy&&!npc.GetComponent<AudioSource>().isPlaying,name+" silence on departure");
            if(!movie){
                DirectTravel(brass?6:StreetIndex.Bastion);ClearPassage();
                float side=brass?-62:-41;
                V closeUp=anchor-Quaternion.Euler(0,side,0)*V.forward*(brass?1.41f:1.76f);
                View(closeUp.x,closeUp.z,side+4,10,56);
                Physics.SyncTransforms();
                for(int j=0;j<92;j++){
                    WristFrame(28+j*dt,dt);npc.Step(dt);
                }
                Check(npc.Sentence==1&&npc.Cell>=0&&maskHint==null,name+" sustained look and clear drawing");
                Snap(path,name+"Detail",1600);
                sound.ToggleMute();npc.Step(dt);
                Check(npc.GetComponent<AudioSource>().mute,name+" mute");
                sound.ToggleMute();npc.Step(dt);
                Check(!npc.GetComponent<AudioSource>().mute,name+" unmute");
                View(closeUp.x,closeUp.z,side+180,0,56);npc.Step(dt);
                Check(npc.Cell<0&&!AddressMerchant(),name+" turn away");
                DirectTravel(1);ClearPassage();
            }
        }
        using(var stream=new BinaryWriter(File.Create(Path.Combine(path,"Voices.f32"))))
            foreach(var v in track)stream.Write(v);
        Debug.Log("TRADERS CHECK errors="+errors);Application.Quit(errors==0?0:2);
    }
}
