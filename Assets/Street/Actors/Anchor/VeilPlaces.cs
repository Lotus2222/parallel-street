using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Walk {
    struct Site {
        public V foot,normal;
        public float height,weight,span,rise;
        public int pose;
        public bool window,bright,overhead,flip,corner;
        public string place;
        public V Look {
            get {
                float head=window?(pose==6?.27f:.78f):overhead?(pose==20?.24f:.73f):pose==14?.64f:pose==9?.7f:.876f;
                return foot+V.up*(height*head);
            }
        }
    }
    List<Site>[] haunts;
    static float VeilGround(float z)=>-.072f*z+.015f;
    static Site Figure(V foot,int pose,string place,float weight){
        float h=pose==14?.84f:pose==15?1.29f:pose==9?1.08f:pose==13?1.47f:pose>=19?1.22f:pose==8?1.79f:2.015f;
        if(pose==11||pose==12)pose=pose==11?2:10;
        if(pose>=19)foot.y-=h;
        return new Site{foot=foot,pose=pose,place=place,weight=weight,height=h,overhead=pose>=19,
                        flip=(foot.x>0)^(pose==8||pose==9)};
    }
#if UNITY_EDITOR
    public V[] CourtMarks(int w){
        if(haunts==null)LoadSites();
        var points=new List<V>();
        foreach(var s in haunts[w])if(!s.window&&s.foot.z>52)points.Add(s.foot);
        return points.ToArray();
    }
#endif
    // Each world owns its window order. Keep the earlier gestures and handedness
    // when a different world gains or loses glass. The patterns repeat every
    // lcm(2,3,5) panes, so only the old phase of each world matters.
    static readonly byte[] glassPhase={0,0,14,24,4,15,12,25,20,1,9,13,13,15,27,5,25,11,21,13,19,16,18,0,5,4,15,9,13,19,15};
    void LoadSites(){
        haunts=new List<Site>[Worlds+1];
        for(int w=1;w<=Worlds;w++)haunts[w]=new List<Site>();
        var table=Resources.Load<TextAsset>("WindowVeil/Glass");
        var paneIndex=new int[Worlds+1];
        foreach(string row in table.text.Split('\n')){
            if(row.Length<5)continue;
            var c=row.Split(' ');
            float Num(int index)=>float.Parse(c[index],CultureInfo.InvariantCulture);
            int w=int.Parse(c[0]),tag=int.Parse(c[8]);
            float width=Num(6),h=Num(7);
            if(w>Worlds||Refuge(w)||h>3.32f||width>4.2f||width<.744f||h<.93f||w==21&&tag!=215)continue;
            V normal=new V(Num(4),0,Num(5)),foot=new V(Num(1),Num(2),Num(3));
            // These glass panels belong to moving rolling stock.
            if((w==15&&foot.z>61&&foot.z<73)||(w==3&&foot.z>74&&foot.z<83)||(w==4&&foot.z>90&&foot.z<98))continue;
            bool bright=tag==16||tag==19||tag==63||tag==123||tag==145||tag==219||tag==408;
            bool canal=w==20&&Mathf.Abs(foot.x)<7&&foot.z>85&&bright;
            int pane=++paneIndex[w]+(w<glassPhase.Length?glassPhase[w]:0);
            bool right=pane%2==0;
            normal.Normalize();
            haunts[w].Add(new Site{foot=foot,span=width,rise=h,normal=normal,flip=right,
                height=Mathf.Min(1.19f,Mathf.Min(h*.86f,width*1.15f)),pose=!canal&&pane%5==0?6:pane%3==0?5:4,
                window=true,bright=bright,weight=canal?10f:bright?4.2f:3.65f,place=canal?"canal":"pane"});
        }
        void Road(int w,float x,float z,int pose,string kind,float weight=3.6f){
            float y=w==StreetIndex.Moor?FellGround.Feet(x,z):VeilGround(z);
            haunts[w].Add(Figure(new V(x,y,z),pose,kind,weight));
        }
        void Posts(int w,string kind,params float[] xz){
            for(int j=0;j<xz.Length;j+=2){
                float x=xz[j],z=xz[j+1];
                Road(w,x-Mathf.Sign(x)*.38f,z+.18f,j%6==0?7:j%6==2?8:1,kind);
            }
        }
        Posts(1,"garden", -3.67f,-6,3.95f,5.9f,-4.07f,11.94f,3.85f,17.4f,-3.7f,30.8f,4.29f,37.8f,-4.92f,47.2f);
        Posts(StreetIndex.Spore,"fern",3.05f,12.65f,-3.03f,18.45f,2.92f,37.86f,-3.05f,47.68f);
        Road(StreetIndex.Spore,-2.51f,9.92f,9,"mycelium");
        Posts(3,"streetlamp",2.77f,10.65f,-2.77f,35.19f,2.77f,46.58f);
        Road(3,-2.81f,3.14f,9,"bench");Road(3,2.79f,9,10,"bench");
        Road(3,-2.94f,33.55f,2,"bench");Road(3,3.74f,49.78f,10,"bench");
        // The bench, illuminated lintel and stop sign rotate with the road.
        // The trolley itself stays independent. Its depth hides this passenger.
        foreach(Transform t in dusk.GetComponentsInChildren<Transform>(true)){
            if(t.name!="Stop for the evening show")continue;
            haunts[3].Add(Figure(t.TransformPoint(1.07f,.012f,-.42f),10,"shelter",12));
            haunts[3].Add(Figure(t.TransformPoint(-2.44f,.012f,-.29f),2,"shelter",11));
            haunts[3].Add(Figure(t.TransformPoint(-4.18f,.012f,-.53f),7,"stop sign",10));
            break;
        }
        Road(4,-2.98f,5.75f,10,"ice shop");Road(4,2.73f,14.8f,13,"laundry");
        Road(4,-2.86f,28.4f,2,"shutter");Road(4,2.99f,39.81f,15,"neon");
        Posts(5,"jacaranda",-2.76f,8.56f,2.718f,30.49f);
        Road(5,2.89f,16.83f,9,"patio");Road(5,-2.91f,40.13f,10,"patio");
        Posts(6,"gaslight",-2.34f,8.25f,2.37f,15.61f,-2.34f,25.48f,2.37f,34.28f,-2.34f,45.77f);
        Posts(7,"clock",-2.86f,8.04f,2.86f,18.83f,-2.86f,32.26f,2.86f,43.91f);
        Posts(8,"spring",-2.58f,9.53f,2.652f,17.69f,-2.61f,32.33f,2.64f,42.24f);
        Road(8,-2.74f,4.45f,9,"aquarium");Road(8,2.71f,29.43f,8,"birch");
        Posts(9,"snow",-3.32f,8.75f,4.16f,24.3f,-3.65f,41.3f);
        Road(9,-2.57f,17.43f,14,"pipes");Road(9,2.42f,32.31f,15,"pipes");
        Posts(10,"lime",-3.16f,10.52f,3.71f,22.91f,-3.87f,33.78f);
        haunts[10].Add(Figure(new V(-4.81f,PiazzaFloor+.015f,FountainZ-.4f),2,"fountain",6));
        Posts(12,"linden",3.479f,9.46f,-3.63f,17.322f,3.29f,34.442f,-3.813f,43.67f);
        foreach(int w in new[]{13,16,17}){
            int count=w==17?8:w==16?5:4;
            for(int j=0;j<count;j++){
                int s=j%2==0?-1:1;
                float z=4.57f+11.83f*(w==17?j/2:j*4/count)+(s<0?-.92f:0)+s*(s>0&&j<2?2.22f:2.63f);
                if(w==13)z-=s*.67f;
                Road(w,s*(w==13?2.34f:w==16?2.28f:2.48f),z+.16f,w==17&&s<0?9:j%3==0?1:j%3==1?7:8,
                     w==13?"old tree":w==16?"orchard":"hollow");
            }
        }
        Road(14,-1.82f,9.37f,11,"vine trellis");Road(14,1.93f,20.21f,12,"scriptorium");
        Road(14,-1.82f,31.05f,11,"dyer's arch");Road(14,1.93f,41.89f,12,"cross-stone");
        Road(15,2.85f,7.18f,13,"hatch");Road(15,-2.8f,18.53f,15,"hatch");
        Road(15,2.81f,30.23f,10,"hatch");Road(15,-2.64f,41.9f,13,"hatch");
        haunts[15].Add(Figure(new V(-5.14f,-8.8f+1.42f,61.81f),2,"viaduct",6));
        Road(18,-2.29f,5.94f,10,"cafe");Road(18,2.57f,14.57f,2,"cinema");
        Road(18,-2.71f,37.7f,13,"awning");Road(18,2.78f,45.58f,10,"shop");
        for(int j=0;j<3;j++){
            float z=7+11*j;
            haunts[19].Add(Figure(new V(j%2==0?-1.74f:1.53f,VeilGround(z)+4.68f,z-.47f),19+j,"catwalk",4.6f));
        }
        Road(19,-2.51f,15.18f,15,"valve");Road(19,2.62f,37.11f,14,"valve");
        for(int j=0;j<4;j++)Posts(20,"lantern",CanalLights[j].x,CanalLights[j].z);
        foreach(float z in new[]{10.49f,26.49f,39.68f}){
            Road(21,MarshTrack.Axis(z)+1.17f,z,14,"sleeper");
            Road(21,-2.41f,z+3.29f,8,"fence");
        }
        void Arcade(float x,float first,int count,float span){
            for(int j=0;j<count;j++){
                float z=first+(j+.5f)*span+(j%2==0?1:-1)*span*.26f;
                Road(22,x-Mathf.Sign(x)*.24f,z,j%4==0?10:j%4==1?8:j%4==2?1:2,"arcade");
            }
        }
        Arcade(-3.55f,-14,9,4.52f);Arcade(-4.33f,29.8f,5,3.38f);Arcade(4.66f,23.42f,4,5.22f);
        Road(22,4.35f,12.19f,9,"cart");Road(22,5.84f,17.58f,7,"pillar");
        Posts(StreetIndex.Haifeng,"parked scooters", -2.34f,2.53f,2.42f,9.84f,-2.42f,17.08f,
              2.48f,23.46f,-2.42f,31.34f,2.42f,37.01f,-2.36f,43.53f);
        Road(StreetIndex.Haifeng,-2.22f,49.7f,10,"post office corner",5.1f);
        Road(StreetIndex.Haifeng,2.04f,35.27f,8,"shop awning",4.7f);
        Posts(StreetIndex.Moor,"gas lamp",-2.69f,3.11f,2.92f,9.69f,-3.22f,21.6f,3.16f,32.76f,-2.91f,41.56f);
        Road(StreetIndex.Moor,2.6f,26.75f,2,"church gate",5.7f);
        Road(StreetIndex.Moor,-2.46f,32.83f,8,"abbey path",5.4f);
        Road(StreetIndex.Moor,-1.43f,46.62f,10,"broken span",5.9f);
        Road(StreetIndex.Moor,10.3f,26.71f,8,"burial ground",5.4f);
        Road(StreetIndex.Moor,18.5f,26.77f,2,"churchyard gravel",5.8f);
        Road(StreetIndex.Moor,25.1f,26.65f,10,"graveyard bend",5.6f);
        Road(StreetIndex.Moor,-9.8f,32.89f,2,"abbey approach",5.6f);
        Posts(StreetIndex.Futuro,"sounding rod",-3.45f,-5.61f,3.45f,10.82f,-3.45f,21.56f,3.45f,31.72f,-3.45f,39.42f,3.45f,45.84f);
        Road(StreetIndex.Futuro,2.68f,7.42f,8,"ceramic shelter",5.5f);
        Road(StreetIndex.Futuro,-2.73f,29.34f,2,"sand skiff",5.7f);
        Road(StreetIndex.Futuro,-2.24f,50.64f,10,"sounding plate",5.3f);
        if(Worlds>=StreetIndex.Shambhala){
            Road(StreetIndex.Shambhala,-1.96f,6.52f,7,"juniper",4.1f);
            Road(StreetIndex.Shambhala,2.04f,12.33f,8,"copper wheels",4.4f);
            Road(StreetIndex.Shambhala,-2.05f,19.07f,2,"white gate",4.5f);
            Road(StreetIndex.Shambhala,2.06f,27.83f,10,"hall",4.8f);
            Road(StreetIndex.Shambhala,-1.98f,38.75f,1,"lotus terrace",4.9f);
            Road(StreetIndex.Shambhala,2.02f,47.17f,8,"high pass",4.4f);
        }
        if(Worlds>=StreetIndex.Matera){
            const int w=StreetIndex.Matera;
            Road(w,-2.52f,6.15f,8,"stairs",4.4f);
            Road(w,2.51f,15.3f,2,"lantern",4.7f);
            Road(w,3.94f,22.5f,15,"parapet",8.6f);
            Road(w,-2.54f,24,7,"arcade",4.6f);
            Road(w,2.54f,32.4f,10,"shutter",4.3f);
            Road(w,-2.56f,38,1,"stairs",4.8f);
            Road(w,-3.94f,44,15,"parapet",8.6f);
            Road(w,2.28f,47.8f,8,"terrace",5.2f);
        }
        if(Worlds>=StreetIndex.Arles){
            const int w=StreetIndex.Arles;
            Road(w,-1.86f,6.7f,8,"terrace",4.5f);
            Road(w,1.91f,14.85f,2,"shutters",4.4f);
            Road(w,-1.88f,22.72f,7,"lamp",4.7f);
            Road(w,1.94f,30.18f,10,"balcony",4.8f);
            Road(w,-1.91f,38.65f,1,"cypress",4.7f);
            Road(w,1.87f,48.54f,8,"quay",5.3f);
        }
        if(Worlds>=StreetIndex.Gorge){
            const int w=StreetIndex.Gorge;
            Road(w,-1.88f,6.41f,8,"inn",4.5f);
            Road(w,1.94f,14.83f,2,"footbridge",4.4f);
            Road(w,-1.95f,22.68f,7,"stairs",4.7f);
            Road(w,1.96f,30.24f,10,"tea-house",4.8f);
            Road(w,-1.93f,39.2f,1,"demolition",4.7f);
            Road(w,1.85f,48.6f,8,"flood-line",5.3f);
        }
        if(Worlds>=StreetIndex.Expressionism){
            const int w=StreetIndex.Expressionism;
            Road(w,-1.98f,6.72f,8,"lantern",4.5f);
            Road(w,2.02f,14.82f,2,"stepped gable",4.4f);
            Road(w,-1.92f,22.61f,7,"arch",4.7f);
            Road(w,2.03f,30.16f,10,"balcony",4.8f);
            Road(w,-1.96f,38.46f,1,"tree",4.7f);
            Road(w,1.88f,48.6f,8,"railing",5.3f);
        }
        if(Worlds>=StreetIndex.Sunshower){
            Road(StreetIndex.Sunshower,-2.016f,6.73f,8,"shoji",4.1f);
            Road(StreetIndex.Sunshower,1.94f,14.92f,7,"first torii",4.3f);
            Road(StreetIndex.Sunshower,-2.08f,20.51f,1,"bamboo fence",4.1f);
            Road(StreetIndex.Sunshower,2.06f,32.96f,10,"shrine steps",5.1f);
            Road(StreetIndex.Sunshower,-1.92f,38.31f,2,"stone lantern",4.5f);
            Road(StreetIndex.Sunshower,1.98f,47.22f,8,"sacred cedar",4.6f);
        }
        if(Worlds>=StreetIndex.Sunrise){
            Road(StreetIndex.Sunrise,-2.14f,7.67f,7,"quay gate",4.1f);
            Road(StreetIndex.Sunrise,2.12f,16.61f,8,"fish market",4.7f);
            Road(StreetIndex.Sunrise,-1.92f,22.23f,2,"dock steps",5.1f);
            Road(StreetIndex.Sunrise,2.07f,28.87f,10,"inn door",4.9f);
            Road(StreetIndex.Sunrise,-2.02f,41.35f,2,"stone wall",4.1f);
            Road(StreetIndex.Sunrise,1.81f,49.51f,7,"mooring",5.3f);
        }
        foreach(Transform t in Street(22).GetComponentsInChildren<Transform>(true)){
            if(t.name=="MF   Galleria west"||t.name=="MF   Galleria east"){
                bool west=t.name.EndsWith("west");
                for(int j=-1;j<=1;j++)
                    haunts[22].Add(Figure(t.TransformPoint((j+(west?.5f:0))*(west?5.84f:6.37f),.013f,.65f),j==0?2:10,"piazza",6));
            }
        }
        // Beyond the playable railing, every lower court has its own grade.
        // Only the watching phase may use these ledges, landings and bridges.
        void Beyond(int w,float x,float y,float z,int pose,string landmark){
            haunts[w].Add(Figure(new V(x,y,z),pose,landmark,6.4f));
        }
        Beyond(1,9.87f,-13.43f,69.6f,10,"lower orchard");
        Beyond(1,-9.25f,-13.43f,69.6f,2,"lower orchard");
        Beyond(1,2.32f,-13.43f,69.65f,2,"lower orchard");
        Beyond(1,-4.8f,-13.43f,69.42f,10,"lower orchard");
        Beyond(1,-11.9f,-13.43f,69.2f,2,"lower orchard");
        Beyond(StreetIndex.Spore,-9.52f,-6.94f,59.65f,1,"orchid");
        Beyond(StreetIndex.Spore,8.73f,-6.94f,60.4f,2,"garland");
        Beyond(3,17.9f,-15.54f,87.1f,2,"cinema steps");
        Beyond(4,-3.67f,-8.19f,89.52f,7,"wharf lamp");
        Beyond(4,4.91f,-8.29f,58.61f,1,"crates");
        Beyond(5,5.32f,-9.92f,76.92f,10,"cedar bench");
        Beyond(5,-7.13f,-9.22f,67.21f,8,"purple canopy");
        Beyond(6,-9.29f,-9.4f,71.04f,10,"derrick");
        Beyond(6,4.68f,-9.4f,70.86f,7,"bollard");
        Beyond(7,-4.65f,-12.35f,72.44f,2,"terrace walk");
        Beyond(7,4.98f,-12.33f,69.51f,10,"garden stair");
        Beyond(8,8.43f,-8.85f,73.84f,10,"pier end");
        Beyond(8,7.52f,-8.85f,64.87f,13,"pier steps");
        Beyond(9,2.91f,-11.84f,82.93f,2,"substation");
        Beyond(9,-6.5f,-11.84f,72.1f,14,"snow road");
        Beyond(10,3.88f,PiazzaFloor+.014f,71.32f,10,"fountain");
        Beyond(10,-7.6f,PiazzaFloor+.019f,74.28f,1,"fountain steps");
        Beyond(10,8.58f,PiazzaFloor+.019f,74.63f,2,"fountain steps");
        Beyond(12,-8.25f,-8.486f,60.96f,8,"reflecting pool");
        Beyond(12,3.82f,-8.42f,84.42f,2,"print studio");
        Beyond(13,10.72f,-8.65f,77.7f,2,"hoop");
        Beyond(13,-7.49f,-8.62f,65.31f,9,"school parking");
        Beyond(14,3.75f,-8.35f,73.48f,11,"cloister steps");
        Beyond(14,-5.91f,-8.35f,60.32f,12,"wine court");
        Beyond(15,2.4f,-7.37f,61.97f,13,"tracks");
        haunts[15].Add(new Site{foot=new V(2.774f,-5.01f,92.79f),normal=V.back,
            height=1.19f,span=1.04f,rise=1.38f,pose=5,window=true,place="control room",weight=8});
        Beyond(15,.37f,-8.66f,87.16f,7,"rail yard");
        Beyond(16,2.85f,-8.68f,75.44f,10,"allotments");
        Beyond(16,-2.4f,-8.68f,61.88f,2,"greenhouse");
        Beyond(17,-.49f,-6.78f,69.08f,2,"creek bridge");
        Beyond(17,3.04f,-7.76f,81.14f,11,"creek");
        Beyond(18,12.65f,-8.62f,67.19f,8,"boulevard");
        Beyond(18,-11.37f,-8.62f,66.28f,10,"zebra crossing");
        Beyond(19,-15.44f,-12.31f,61.9f,2,"pressure crossing");
        Beyond(19,7.42f,-12.31f,61.88f,13,"pressure crossing");
        Beyond(19,3.95f,2.22f,77.98f,7,"upper ring");
        Beyond(19,8.98f,2.22f,77.53f,10,"upper ring");
        Beyond(19,12.91f,2.22f,78.33f,2,"upper ring");
        Beyond(19,2.82f,-5.78f,80.21f,2,"lower ring");
        Beyond(19,5.96f,-5.78f,78.42f,1,"lower ring");
        Beyond(20,-2.27f,-8.31f,82.61f,1,"canal lamp");
        Beyond(21,-5.01f,-3.73f,86.48f,10,"sluice gate");
        Beyond(21,1.5f,-3.73f,87.9f,2,"sluice gate");
        Beyond(22,7.68f,-10.13f,77.45f,10,"piazza");
    }
}
