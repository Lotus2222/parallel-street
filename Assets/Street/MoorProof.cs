using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
public partial class Walk {
    IEnumerator MoorProof(string path){
        int w=StreetIndex.Moor;DirectTravel(w);Physics.SyncTransforms();yield return null;
        bool ok=World==w&&StreetIndex.Recording(w)==33&&TravelSlot(11,true)==w&&KeyName(w)=="Ctrl + ="&&sound.Audible(w);
        foreach(var map in fellMaps)ok&=map&&map.width==2048&&Shader.GetGlobalTexture("_"+map.name)==map;
        ok&=!streetPaving.enabled&&moorSkin&&moorSkin.shader.isSupported;
        foreach(var c in pavingColliders)ok&=!c.enabled;
        var stops=hillWall.GetComponentsInChildren<BoxCollider>(true);
        ok&=stops.Length==2;
        foreach(var stop in stops)ok&=stop.enabled&&stop.gameObject.activeInHierarchy;
        bool bike=false;
        foreach(var item in sharedStreet)if(item.name=="Bicycle")bike|=item.enabled&&item.sharedMaterial==moorSkin;
        ok&=bike;
        Debug.Log($"FELL START {ok} maps={fellMaps.Length} bicycle={bike} menu={Worlds}");
        void View(string name,float x,float z,float yaw0,float pitch0,float f=58,int px=1920){
            Place(new V(x,FellGround.Feet(x,z)+.027f,z),yaw0,pitch0);
            eye.fieldOfView=f;ShowFellWeather();Snap(path,name,px);
        }
        frontTime=7.34f;
        View("Entrance",start.x,start.z,angle.y,angle.x,61,1440);
        View("Street",-.66f,-1.37f,3,-9,69);
        View("MoorRoad",-.56f,-1.14f,1.34f,-7.5f,61,2304);
        View("Number",.938f,2.72f,94,-6,56);
        View("Bicycle",-.346f,2.37f,49,3,62);
        View("Door",1.221f,2.934f,103,-6,36);
        View("Smoke",.74f,6.26f,-1,-11,65);
        View("Lamp",-.452f,-3.57f,-8,-9,54);
        View("Rain",-.642f,3,-5,19,63);
        View("Oak",.037f,9.47f,-7,-12,65);
        View("Vicarage",.13f,11.5f,12,-11,62);
        View("Turn",-.3f,16,6,-13,64);
        View("Spire",-.86f,18,24,-21,66);
        View("Wold",-.43f,20.389f,-7,-8,66);
        View("Gate",.31f,23.17f,53,-12,67);
        View("Lych",-.576f,26.91f,76,-10,59);
        View("Parish",4.934f,26.71f,40,-22,69);
        View("Graves",22.1f,26.6f,-77,-5,57);
        View("Clock",.442f,28.81f,58,-26,61);
        View("West",1.29f,26.43f,-53,-9,61);
        View("Arch",-3.91f,25.27f,-52,-15,64);
        View("Abbey",-16.484f,20.864f,-7,-15,62);
        View("Window",-16.71f,26.19f,-4,-38,59);
        View("Oaks",-20.48f,23.18f,20,-18,68);
        View("Reverse",-21.55f,41.166f,158,-16,68);
        View("Churchyard",-7.32f,32.49f,80,-17,61);
        View("Approach",.37f,30.24f,-3,-6,66);
        View("Bridge",.236f,40.414f,-8,-3,61);
        View("Riverbank",-13.6f,40.91f,50,5,57);
        View("Glen",-10.83f,41.221f,48,7,58);
        View("Over",.169f,49.61f,-4,10,69);
        View("Break",-.36f,49.84f,-5,10.5f,74,2304);
        View("Reach",-1.51f,49.82f,10,9,70);
        View("Pier",-.43f,51.519f,1,32,64);
        View("Bank",9.44f,43.09f,-47,6,67);
        View("Span",-10.12f,40.49f,46,6,62);
        View("BankWide",-19.14f,39.04f,55,-2,56);
        View("Shingle",1.29f,51.34f,15,21,72);
        View("Upstream",-1.768f,51.516f,-80,9,63);
        View("Foam",-1.831f,51.516f,-53,38,67);
        View("Downstream",1.63f,51.52f,79,10,60);
        View("LookBack",0,51.513f,182,-10,69);
        View("Keep",-.36f,51.518f,-9,-9,45);
        View("Crag",-.68f,51.516f,-10,-12,33);
        View("Orchard",-7.17f,40.28f,42,10,66);
        View("Path",4.84f,26.43f,93,-3,65);
        View("Cemetery",5.184f,26.935f,122,-7,61);
        View("Headstone",4.901f,25.753f,152,-4,66);
        View("Vault",.36f,20.85f,4,-14,67);
        View("Wood",2.25f,26.47f,-50,-8.5f,59);
        View("Tarn",-.736f,51.52f,-3,24,68);
        View("Backlit",1.03f,33.62f,-9,-5,53);
        View("King",-.427f,23.63f,-3,-7,57);
        View("FarBell",-1.43f,49.86f,155,-16,57);
        View("Cloister",-16.39f,27.611f,2,-19,72);
        View("Manor",1.21f,20.47f,-14,-9,53);
        View("Deep",.537f,51.516f,8,57,69);
        View("Moors",.314f,44.215f,-11,-15,69);
        View("Crossing",1.62f,49.883f,-26,9,70);
        View("Stream",12.73f,43.12f,-57,10,55);
        View("AbbeyBank",-15.65f,39.79f,176,-18,65);
        View("Town",.597f,50.79f,178,-10,68);
        View("Heath",.518f,49.833f,-13,-7,61);
        View("Heights",-1.48f,51.517f,4,6,70);
        View("Basin",1.231f,50.73f,-9,29,70);
        View("North",-.51f,50.772f,-4,4,73);
        View("RainWall",-8.31f,39.762f,49,7,60);
        View("Dusk",1.62f,51.514f,188,-7,56);
        View("Passage",.027f,36.07f,178,-7,58);
        elapsed=.036f;boltYaw=-.04f;
        View("Lightning",.24f,33.4f,-1,-11,66);
        View("Flash",-1.33f,50.23f,-8,4,65);
        elapsed=15;frontTime=15.7f;
        View("Gust",-.43f,20.389f,-7,-8,66);
        Squall=0;
        View("Calm",-.43f,20.389f,-7,-8,66);
        View("Still",-3.91f,25.27f,-52,-15,64);
        View("Evening",-.36f,51.518f,-9,-9,45);
        View("CalmBridge",.169f,49.61f,-4,10,69);
        View("Ford",-.51f,50.772f,-4,4,73);
        View("LowWater",-.736f,51.52f,-3,24,68);
        Squall=1;ShowFellWeather();
        yield return null;
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();yield return null;Snap(path,"Menu",1920);
        ok&=PickZone(Zone(w).center)==w;
        Press(StreetIndex.Haifeng);Press(goButton);
        ok&=World==StreetIndex.Haifeng&&streetPaving.enabled&&sharedStreet[0].sharedMaterial==hfSkin;
        OpenSettings();Press(w);Press(goButton);
        ok&=InMoor&&sound.Audible(w)&&sharedStreet[0].sharedMaterial==moorSkin;
        yield return null;
        Debug.Log($"FELL MENU {ok}");
        bool WalkRoute(float x,float z,float yaw0,float length){
            Place(new V(x,FellGround.Feet(x,z)+.056f,z),yaw0,0);
            for(int i=0;i<21;i++)Advance(V.zero,false,false,1f/60);
            V origin=transform.position;
            for(int i=0;i<Mathf.RoundToInt((length+.853f)*60f/(speed*1.88f));i++)Advance(V.forward,true,false,1f/60);
            for(int i=0;i<22;i++)Advance(V.zero,false,false,1f/60);
            float reach=V.Dot(transform.position-origin,Quaternion.Euler(0,yaw0,0)*V.forward);
            bool pass=reach>length-.37f&&body.isGrounded;
            Debug.Log($"FELL WALK {pass} z={z} yaw={yaw0} travelled={reach} goal={length} end={transform.position}");
            return pass;
        }
        ok&=WalkRoute(start.x,start.z,0,52.65f);
        ok&=WalkRoute(.47f,51.52f,180,65);
        ok&=WalkRoute(0,26.77f,90,18);
        ok&=WalkRoute(18,26.77f,-90,18);
        ok&=WalkRoute(0,32.89f,-90,9.4f);
        ok&=WalkRoute(0,-13.51f,0,65);
        // Compare actual stopping stations, using the real character controller.
        float Stop(int id,float x,bool end,int fps,bool leap){
            Switch(id);
            float z=end?45.1f:-7.1f;
            Place(new V(x,-.072f*z+.042f,z),end?0:180,0);
            Physics.SyncTransforms();
            for(int k=0;k<fps/3;k++)Advance(V.zero,false,false,1f/fps);
            float furthest=end?-100:100;
            for(int i=0;i<fps*3;i++){
                Advance(V.forward,true,leap&&i==Mathf.RoundToInt(fps*1.524f),1f/fps);
                furthest=end?Mathf.Max(furthest,transform.position.z):Mathf.Min(furthest,transform.position.z);
            }
            bool settled=body.isGrounded&&!jumping&&Mathf.Abs(furthest-transform.position.z)<.009f;
            if(!settled)Debug.LogError($"FELL SETTLE {id} {x} {fps} {furthest:F4} {transform.position} grounded={body.isGrounded}");
            ok&=settled;
            return transform.position.z;
        }
        float last=Stop(1,-.56f,true,60,false),first=Stop(1,-.56f,false,60,false);
        float clearance=body.radius+body.skinWidth;
        float near=Mathf.Min(stops[0].bounds.max.z,stops[1].bounds.max.z)+clearance;
        float far=Mathf.Max(stops[0].bounds.min.z,stops[1].bounds.min.z)-clearance;
        bool aligned=Mathf.Abs(last-far)<.005f&&Mathf.Abs(first-near)<.005f;
        ok&=aligned;
        Debug.Log($"FELL STOPS {aligned} rear={near:F4} front={far:F4} radius+skin={clearance:F4}");
        foreach(int slot in new[]{1,StreetIndex.Portico,StreetIndex.Futuro,StreetIndex.Haifeng,w}){
            float a=Stop(slot,-.56f,false,60,false),b=Stop(slot,-.56f,true,60,false);
            bool exact=Mathf.Abs(b-last)<.01f&&Mathf.Abs(a-first)<.01f;
            ok&=exact;
            Debug.Log($"FELL LENGTH {exact} slot={slot} first={a:F4} last={b:F4} total={b-a:F4}");
        }
        int attempts=0;
        foreach(float x in new[]{-1.88f,-.6f,0,.78f,1.88f})foreach(int fps in new[]{20,30,60,120}){
            float z=Stop(w,x,true,fps,true);
            bool landed=Mathf.Abs(z-last)<.013f&&Mathf.Abs(transform.position.x-x)<.045f;
            if(!landed)Debug.LogError($"FELL JUMP offset x={x} fps={fps} actual={transform.position}");
            ok&=landed;
            Switch(StreetIndex.Haifeng);
            ok&=Mathf.Abs(transform.position.z-z)<.001f;
            Switch(w);
            ok&=Mathf.Abs(transform.position.z-z)<.001f;
            attempts++;
        }
        bool gap=true;
        for(int x=-2;x<=2;x++)for(int z=53;z<=58;z++){
            if(Physics.Raycast(new V(x,0,z),V.down,6f,~0,QueryTriggerInteraction.Ignore))gap=false;
        }
        ok&=gap;
        Debug.Log($"FELL BREAK {ok} jumps={attempts} clearGap={gap}");
        Place(new V(17.31f,FellGround.Feet(17.31f,26.77f),26.77f),0,0);Switch(StreetIndex.Haifeng);
        ok&=Mathf.Abs(transform.position.z-26.77f)<.001f&&Mathf.Abs(transform.position.x)<2.79f;
        Switch(w);Place(start,angle.y,angle.x);
        Debug.Log($"MOOR CHECK {ok} worlds={Worlds} skin={sharedStreet[0].sharedMaterial.name}");
        Application.Quit(ok?0:3);
    }
}
