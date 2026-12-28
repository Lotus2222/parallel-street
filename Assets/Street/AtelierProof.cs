using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Walk {
    // Each pair is rendered in the same frame. No jump of cloud, vapour,
    // traffic, water or time-driven lights can masquerade as added geometry.
    public void AtelierViews(string path,int width){
        int count=0;
        int previous=World;
        int current=0;
        GameObject layer=null;
        void View(int slot,string label,float x,float z,float yaw,float pitch,float fov=56){
            if(slot!=current){
                ShowWorld(slot);
                if(World!=slot)throw new System.InvalidOperationException("Travel failed");
                current=slot;
                var host=Street(slot).transform;
                layer=host.Find("Atelier").gameObject;
                if(!layer.activeInHierarchy||layer.GetComponentInChildren<Collider>())
                    throw new System.InvalidOperationException("Missing or solid layer "+slot);
                if(slot==3)host.GetComponentInChildren<SignalTrolley>().Animate(30);
                if(slot==StreetIndex.Portico)host.GetComponentInChildren<PorticoTrain>().Pose(0);
            }
            transform.position=new V(x,-.072f*z+.025f,z);
            eye.transform.localPosition=V.up*height;
            eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            eye.fieldOfView=fov;
            Physics.SyncTransforms();
            string key=EarthCode(slot)+"-"+label;
            layer.SetActive(false);
            try{Snap(path,key+"-before",width);}
            finally{layer.SetActive(true);}
            Snap(path,key,width);
            count++;
            Debug.Log($"ATELIER PAIR {key} eye={eye.transform.position:F3} yaw={yaw} pitch={pitch} fov={fov}");
        }
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        QualitySettings.shadowDistance=66;
        QualitySettings.shadowCascades=4;
        QualitySettings.shadowCascade4Split=new V(.095f,.258f,.55f);
        GetComponent<CharacterController>().enabled=false;
        var contact=eye.GetComponent<Contact>();
        if(contact)contact.player=this;

        View(3,"Street",-.56f,-1.14f,1.34f,-3);
        View(3,"Court",-1.46f,8.3f,-66.6f,15,32);
        View(3,"Press",.56f,12.95f,58,-6,52);
        View(3,"Stop",-.28f,51.4f,-11.5f,20,26);
        View(3,"Horizon",0,51.4f,0,-4,38);
        View(6,"Valve",.12f,24.56f,62,-6);
        View(6,"Works",.04f,50.08f,9,-7);
        View(6,"Drive",1.35f,50.78f,28,4,32);
        View(StreetIndex.Empire,"Boat",0,51.45f,0,1,42);
        View(StreetIndex.Empire,"Door",-.17f,4.57f,89,-6,61);
        View(StreetIndex.Empire,"Lane",-.56f,-1.14f,1.34f,-3);
        View(StreetIndex.Portico,"Lane",start.x,start.z,angle.y,angle.x);
        View(StreetIndex.Portico,"Clock",-.32f,.77f,34,-24,47);
        View(StreetIndex.Portico,"Return",-.75f,12.61f,164,-18);
        View(StreetIndex.Portico,"Square",-.22f,51.47f,0,4.59f,58);
        View(StreetIndex.Portico,"Station",.04f,51.53f,27,1,26);

        ShowWorld(previous);
        Debug.Log($"ATELIER CHECK pairs={count} errors=0");
    }
}
