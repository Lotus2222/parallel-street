using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class SummerSound {
    // Each street has its own banks of sounds, in order from uphill to downhill.
    enum Hit {Stamp,Pressure,Piston,Exhaust,Chime,Cluster,Copper,Rap,Latch,Hinge,Slam,
              Flange,Axle,Brakes,Chain,Pulley,Gulp,Hull,Gust,Branch,Leaves,Slats,Duct,
              Rattle,Scrape,Pipe,Wire,RidgeBell,SunFurin,SunRunoff,FellThunder}
    readonly struct Emitter {
        public readonly V p;
        public readonly Hit[] bank;
        public Emitter(float x,float z,float h,params Hit[] sounds){
            p=new V(x,h-.072f*z,z);bank=sounds;
        }
    }
    class VoiceAt {
        public AudioSource source;
        public float remaining,gain;
        public int index=-1;
    }
    readonly Emitter[][] venues=new Emitter[StreetIndex.Total+2][];
    readonly VoiceAt[] room=new VoiceAt[4];
    AudioClip[] sounds;
    float answerAt,runBreak;
    int lastSeat=-1,penultimate=-1,chainLeft,events;
    Hit previousHit;
    float previousZ,passRest,stillFor;
    bool onStreet;
    int passed=-1,incoming=-1,increment;
    void StageSounds(){
        var names=System.Enum.GetNames(typeof(Hit));
        sounds=new AudioClip[names.Length];
        for(int i=0;i<names.Length;i++)sounds[i]=i<(int)Hit.RidgeBell?Music(names[i]):Sample(names[i]);
        for(int i=0;i<room.Length;i++){
            var node=new GameObject("Street source "+i);
            node.transform.SetParent(transform,false);
            var a=node.AddComponent<AudioSource>();
            a.playOnAwake=false;a.dopplerLevel=0;a.spatialBlend=1;a.volume=0;
            a.rolloffMode=AudioRolloffMode.Linear;a.minDistance=3;a.maxDistance=39;
            room[i]=new VoiceAt{source=a};
        }
        void Set(int slot,params Emitter[] markers)=>venues[slot]=markers;
        Emitter Door(float x,float z)=>new Emitter(x,z,1.39f,Hit.Latch,Hit.Rap,Hit.Hinge,Hit.Slam);
        Emitter Tree(float x,float z)=>new Emitter(x,z,4.28f,Hit.Branch,Hit.Gust,Hit.Leaves);
        Emitter Loft(float x,float z)=>new Emitter(x,z,5.12f,Hit.Slats,Hit.Hinge,Hit.Scrape,Hit.Rap);
        Emitter Iron(float x,float z)=>new Emitter(x,z,2.27f,Hit.Rattle,Hit.Chain,Hit.Pulley);
        Emitter Pier(float x,float z)=>new Emitter(x,z,-.38f,Hit.Hull,Hit.Chain,Hit.Gulp);
        Emitter Drain(float x,float z)=>new Emitter(x,z,.19f,Hit.Gulp,Hit.Pipe,Hit.Duct);
        Emitter Rail(float x,float z)=>new Emitter(x,z,1.92f,Hit.Flange,Hit.Axle,Hit.Brakes);
        Emitter Vent(float x,float z)=>new Emitter(x,z,3.26f,Hit.Duct,Hit.Pipe,Hit.Exhaust);
        Emitter Motor(float x,float z)=>new Emitter(x,z,2.48f,Hit.Piston,Hit.Stamp,Hit.Pressure);
        Emitter Neon(float x,float z)=>new Emitter(x,z,3.25f,Hit.Wire,Hit.Rattle,Hit.Slats);
        Emitter Bell(float x,float z,float y)=>new Emitter(x,z,y,Hit.Chime,Hit.Copper,Hit.Cluster);
        Set(1,Tree(-3.7f,-6),Door(3.72f,4),Loft(-4,12),Door(3.6f,23),Tree(4.3f,38),Tree(-4.9f,47));
        Set(StreetIndex.Spore,Tree(4,-6),Tree(-2.8f,10),Door(4,17),Tree(-3,29),Tree(4,41),Tree(-5,49));
        Set(3,Loft(4,-9),Neon(-3,3),Iron(3,9),Loft(-4.8f,25),Iron(-3,33.5f),Rail(6,54));
        Set(4,Drain(3,-8),Door(-3,5.75f),Loft(3,14.8f),Door(-3,28.4f),Neon(3,39.8f),Pier(-3,55));
        Set(5,Door(-4,-4),Tree(3.7f,8),Loft(4.1f,16.8f),Tree(-3.6f,25),Door(-4,40.1f),Drain(3,48));
        Set(6,Iron(3,-8),new Emitter(-1.71f,3.72f,3.44f,Hit.Pulley,Hit.Stamp),Motor(.6f,11.81f),
            Vent(2.75f,26.16f),Motor(-3.5f,31),Vent(3,40),Iron(-2,51),Motor(3.56f,74.6f));
        Set(7,Loft(-4,-7),Neon(-3.36f,3.8f),Vent(4,14),Neon(-3.6f,24.5f),Door(4,34),Vent(-4,43),Rail(4,61));
        Set(8,Tree(3,-6),Drain(-3.5f,5),Loft(4,16),Tree(2.8f,29),Vent(-4,35),Tree(3,48));
        Set(9,Vent(-4,-8),Drain(3,4),Iron(-2.6f,17.4f),Vent(2.5f,32.3f),Iron(-3,41),Drain(4,50));
        Set(10,Loft(-4,-5),Bell(5,8,7),Tree(3.7f,22.9f),Loft(-5,30),Door(4,41),Drain(-3,50));
        Set(12,Loft(4,-7),Door(3.9f,4),Iron(-4,15),Motor(-4,23),Loft(4,33),Iron(-4,43),Tree(4,50));
        Set(13,Door(3,-7),Loft(-4,4),Iron(3,17),Loft(-4,28),Door(4,36),Bell(-5,49,7));
        Set(14,Loft(-4,-8),Drain(3,6),Hatch(-3,14),Loft(4,26),Iron(-3,39),Drain(4,51));
        Set(15,Iron(-3,-6),Rail(3,7.2f),Hatch(-3,18.5f),Rail(3,30.2f),Hatch(-3,42),Rail(2,56));
        Set(16,Tree(4,-8),Iron(-3,4),Tree(3,15),Loft(-4,24),Tree(3,35),Tree(-4,47),Drain(3,54));
        Set(17,Tree(-4,-9),Tree(3,6),Drain(-3,16),Tree(3,26),Tree(-4,37),Tree(3,48),Drain(-2,54));
        Set(18,Loft(4,-6),Iron(-3,6),Door(3,14.6f),Loft(-4,28),Iron(-3,37.7f),Door(3,45.6f));
        Set(19,Motor(3,-8),Vent(-3,4),Iron(-2.55f,15.2f),Motor(4,26),Vent(2.7f,37),Motor(-4,49));
        Set(20,Door(-4,-4),Loft(4,8),Tree(-3,16),Loft(4,26),Door(-4,39),Tree(4,46),Pier(-3,53));
        Set(21,Iron(-2.5f,-7),Rail(1.6f,6),Iron(-2.6f,19),Rail(1.4f,30),Iron(-2.4f,43),Drain(2,52));
        Set(22,Loft(5,-6),Iron(4.35f,12.2f),Rail(-7,21),Loft(4,29),Iron(-4,40),Rail(6,53));
        Set(23,Iron(-3,-8),Door(3,5),Loft(-4,13),Neon(3,24),Iron(3,35.3f),Door(-3,49.7f),Pier(4,55));
        Set(24,Tree(4,-8),Loft(-4,6),Door(3,16),Iron(2.6f,26.75f),Bell(-11,32.8f,6),Tree(21,26.7f),Tree(-22,32.8f),
            Iron(-1.5f,46.6f),new Emitter(6,55,8,Hit.FellThunder,Hit.Gust));
        Set(StreetIndex.Futuro,
            new Emitter(-3.45f,-5.61f,2.78f,Hit.Gust,Hit.Wire),
            new Emitter(4.43f,7.2f,2.63f,Hit.Rap,Hit.Gust,Hit.Chime),
            new Emitter(-6.8f,13.4f,2.28f,Hit.Leaves,Hit.Gust),
            new Emitter(-3.45f,21.56f,2.51f,Hit.Chime,Hit.Wire),
            new Emitter(6.7f,32.15f,3.72f,Hit.Leaves,Hit.Gust),
            new Emitter(-5.61f,34.3f,4.2f,Hit.Hull,Hit.Wire),
            new Emitter(3.45f,45.84f,2.47f,Hit.Gust,Hit.Chime));
        Set(26,Door(4,-6),Iron(-2.1f,7.7f),Door(3,16.6f),Pier(-3,22.2f),Loft(3.5f,29),Iron(-2.4f,41),Pier(2,50),Pier(-5,56));
        Set(27,Tree(3,-8),Door(-3,6.7f),new Emitter(2,14.92f,3.5f,Hit.SunFurin,Hit.Copper),Tree(-3,20),
            new Emitter(3,33,1,Hit.SunRunoff,Hit.Gulp),Bell(-3,38,2),Tree(2.3f,47));
        Set(28,Bell(-3,-7,5),Bell(3.37f,4.72f,3.05f),new Emitter(2.04f,12.33f,1.6f,Hit.Copper,Hit.Pulley,Hit.Cluster),
            Bell(-3,19,4.4f),new Emitter(3.87f,22.4f,3.3f,Hit.RidgeBell,Hit.Cluster,Hit.Chime),
            Bell(4,27.8f,4.8f),Bell(-4.39f,36.76f,3.46f),Bell(3,47,4.1f));
        Set(29,Door(-3,-6),Iron(-2.1f,6.7f),Loft(3,14.8f),Door(-3,22.6f),Loft(4,30),Tree(-3,38),Iron(2,48));
        Set(30,Door(-5,-9),Door(4.41f,3.5f),Loft(-4.8f,10.2f),Bell(3.4f,22.68f,4.3f),Loft(-5,30.5f),Tree(-3,39),Drain(2,48.6f),Pier(-4,55));
        Set(StreetIndex.Arles,Loft(-4,-8),Door(4.3f,3.6f),Iron(-3.65f,10.8f),Loft(4,18.9f),
            Door(-4,28.4f),Tree(4,36.8f),Loft(-4.3f,44.8f),Pier(4,54));
        Set(StreetIndex.Matera,Loft(-4,-7),Door(3.6f,4.57f),Loft(-3.8f,11.2f),Iron(3.1f,15.3f),
            Drain(-2.67f,24),Door(3.55f,32.4f),Loft(-4,38),new Emitter(-3.94f,44,2.1f,Hit.Gust,Hit.Scrape),
            Bell(-8,63,8));
        Emitter Hatch(float x,float z)=>new Emitter(x,z,.25f,Hit.Stamp,Hit.Latch,Hit.Rattle);
    }

    void StopStreet(){
        if(room[0]==null)return;
        foreach(var v in room){
            Silence(v.source);v.index=-1;v.remaining=0;
        }
        lastSeat=penultimate=-1;answerAt=Between(1.7f,5.9f);
        chainLeft=0;runBreak=0;
        passed=incoming=-1;onStreet=false;stillFor=passRest=0;
    }
    bool Busy(int id){
        foreach(var v in room)if(v.index==id)return true;
        return false;
    }
    void Passing(Emitter[] set,float dt,float heat){
        float z=ears.position.z,dz=z-previousZ;
        float old=previousZ;previousZ=z;
        passRest-=dt;
        if(!onStreet||Abs(dz)>.82f){
            onStreet=true;stillFor=0;passed=incoming=-1;return;
        }
        stillFor=Abs(dz)<dt*.14f?stillFor+dt:0;
        if(heat<.34f||passRest>0||chainLeft>0||Abs(dz)<.54f*dt)return;
        for(int i=0;i<set.Length;i++){
            V p=set[i].p;
            if((old<p.z)==(z<p.z)||Abs(ears.position.x-p.x)>7.2f||i==lastSeat||Busy(i))continue;
            if(Between(0,1)>.47f*heat)continue;
            // Something just passed moves once behind the listener. Never
            // relocate it to their back when they turn, or answer every pass.
            passed=i;passRest=Between(9,18);
            answerAt=Between(.48f,1.28f);runBreak=0;return;
        }
    }
    // Occasionally three different fixtures sound in order down one side
    // of the listener's position. Abort the pattern if the listener moves.
    int FirstDistant(Emitter[] set){
        V at=ears.position;
        int first=-1,candidates=0;
        for(int i=0;i<set.Length;i++){
            int dir=set[i].p.z>at.z?-1:1,end=i+dir*2;
            if(end<0||end>=set.Length||i==lastSeat||Busy(i)||Busy(i+dir)||Busy(end))continue;
            float a=V.Distance(at,set[i].p),b=V.Distance(at,set[i+dir].p),c=V.Distance(at,set[end].p);
            if(a>33||a-b<3||b-c<3||c>12)continue;
            if(scoreRandom.Next(++candidates)!=0)continue;
            first=i;increment=dir;
        }
        return first;
    }
    void StreetVoices(float dt,bool hold){
        var set=venues[world];
        if(set==null)return;
        float heat=Ramp(.15f,.95f,unease);
        if(heat==0){if(onStreet||lastSeat>=0)StopStreet();return;}
        // A short answer from a second fixed position, occasionally escalating
        // into a volley. Keep listening to the street even during a pursuit.
        bool riot=world==28||world==6||world==19;
        bool empty=world==22||world==20||world==24||world==StreetIndex.Futuro;
        float level=Air*Air*(empty?.61f:1)*Lerp(.42f,1,heat);
        VoiceAt free=null;
        foreach(var v in room){
            if(v.index<0){free=v;continue;}
            v.remaining-=dt;
            if(v.remaining<=0){
                v.source.Stop();v.source.volume=0;v.index=-1;free=v;continue;
            }
            v.source.transform.position=set[v.index].p;
            v.source.volume=hold?0:v.gain*level;
        }
        if(hold||Muted||Air<=0){onStreet=false;passed=incoming=-1;return;}
        if(dt<=0)return;
        Passing(set,dt,heat);
        runBreak-=dt;answerAt-=dt;
        if(free==null||answerAt>0||runBreak>0)return;
        int next=passed;passed=-1;
        bool single=next>=0;
        if(incoming>=0){
            if(stillFor>1.5f)next=incoming;
            incoming=-1;
        }else if(!single&&chainLeft==0&&heat>.5f&&stillFor>2&&Between(0,1)<heat*.34f){
            next=FirstDistant(set);
            if(next>=0)chainLeft=3;
        }
        bool approach=next>=0&&!single;
        if(next<0)next=Nearby(set);
        if(next<0){answerAt=.29f;return;}
        SoundAt(set,next,free,level,heat);
        if(single)chainLeft=0;
        else if(chainLeft<=0){
            chainLeft=heat<.12f?0:scoreRandom.Next(1,2+RoundToInt(heat*(riot?8:4)));
            if(heat<.38f&&Between(0,1)>.42f)chainLeft=0;
        }else chainLeft--;
        if(chainLeft>0){
            if(approach){
                incoming=next+increment;
                answerAt=Between(.57f,1.17f)*(chainLeft==2?1.25f:.8f);
            }else answerAt=Between(.67f,1.48f)*Lerp(2.47f,riot?.36f:.65f,heat);
        }else{
            runBreak=Between(.71f,1.46f)*Lerp(22,riot?2.7f:empty?8.2f:4.5f,heat);
            if(Between(0,1)<.16f)runBreak+=Between(3,9);
        }
    }
    int Nearby(Emitter[] set){
        int next=-1;float best=0;
        for(int i=0;i<set.Length;i++){
            float distance=V.Distance(ears.position,set[i].p);
            if(distance>35)continue;
            if(Busy(i))continue;
            float weight=1/(1+.0041f*distance*distance);
            if(i==lastSeat)weight*=.07f;
            if(i==penultimate)weight*=.55f;
            if(lastSeat>=0&&Sign(set[i].p.x)!=Sign(set[lastSeat].p.x))weight*=1.36f;
            float pick=weight/Max(.023f,-Log(Between(.001f,.999f)));
            if(pick>best){best=pick;next=i;}
        }
        return next;
    }
    void SoundAt(Emitter[] set,int next,VoiceAt free,float level,float heat){
        var bank=set[next].bank;
        int at=scoreRandom.Next(bank.Length);
        Hit hit=bank[at];
        if(hit==previousHit&&bank.Length>1)hit=bank[(at+1)%bank.Length];
        previousHit=hit;
        penultimate=lastSeat;lastSeat=next;
        free.index=next;
        var src=free.source;
        src.transform.position=set[next].p;
        src.clip=sounds[(int)hit];
        src.pitch=world==28?Between(.68f,1.51f):
            world==6||world==19?Between(.66f,1.04f)+heat*.14f:Between(.72f,1.065f);
        float scale=hit==Hit.FellThunder?.34f:hit==Hit.RidgeBell?.91f:hit==Hit.Wire?.53f:1;
        if(hit==Hit.Wire||hit==Hit.SunRunoff||hit==Hit.FellThunder)src.time=Between(0,src.clip.length*.37f);
        free.gain=Between(.084f,.163f)*scale;
        free.remaining=(src.clip.length-src.time)/src.pitch;
        src.volume=free.gain*level;src.Play();events++;
    }
}
