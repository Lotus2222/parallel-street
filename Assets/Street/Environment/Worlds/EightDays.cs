using System.Collections;
using UnityEngine;

public partial class Walk
{
    struct Daylight {
        public Vector3 direction;
        public Color haze,top,fill,sun,road;
        public float fog;
        static Color Hue(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        public Daylight(float x,float y,float z,int h,int t,int f,int s,int r,float density){
            direction=new Vector3(x,y,z);haze=Hue(h);top=Hue(t);fill=Hue(f);sun=Hue(s);road=Hue(r);fog=density;
        }
    }
    static readonly Daylight[] days={
        new Daylight(-.63f,-.85f,.37f,0x343f4e,0x0c1420,0x283440,0x647581,0x4e4f4d,.0013f),
        new Daylight(.64f,-.93f,.79f,0xedd2ae,0x405663,0x999395,0xffcf91,0xad9079,.004f),
        new Daylight(-.44f,-1,.25f,0xc9d3d3,0x657987,0x9daaad,0x514f46,0x515962,.007f),
        new Daylight(.365f,-1,.542f,0xf9edd2,0x236c96,0x9ab3b7,0xaa8a5c,0xc6b589,.00438f),
        new Daylight(.476f,-.86f,.627f,0xffebce,0x488bb8,0x8796a8,0xffdb9d,0xaa8f70,.0037f),
        new Daylight(-.37f,-.78f,-1,0xe8e8e8,0x787878,0xa2a2a2,0x929292,0x929292,.0041f),
        new Daylight(.168f,-1,-.29f,0x344548,0x536767,0x5e6770,0xe6a15f,0x636768,.017f),
        new Daylight(.14f,-.89f,.427f,0xb6d9ec,0x649bc3,0x132332,0x0c141c,0x202732,.0029f),
        new Daylight(-.522f,-.904f,-.418f,0xc1c3b4,0x899896,0x85887b,0xe4d8ad,0x5b5b47,.0154f),
        new Daylight(-.737f,-.264f,-.556f,0xffdd80,0x103d41,0x242a32,0xffdea0,0xdb913a,.0014f),
        new Daylight(-.137f,-.348f,-1f,0xffdab0,0x465f73,0x889aa4,0xffb577,0x433f3b,.00875f),
        new Daylight(.42f,-.63f,-1,0xb2b9b2,0x414e5c,0x8e969c,0xe2c89a,0x444549,.0051f),
        new Daylight(-.81f,-.673f,.326f,0xffdcc5,0x67b2dd,0xa6a8da,0xffecb9,0xf1bf88,.00208f),
        new Daylight(.358f,-.094f,-.934f,0x9dadb3,0xa9b5b7,0xa4adb6,0xe6a581,0x96988e,.029f),
        new Daylight(.345f,-.465f,.939f,0xf7efe1,0x418ecc,0x86a4ae,0xffdc84,0x53594d,.0068f),
        new Daylight(.498f,-.691f,.972f,0xe2c8bd,0x235970,0x797987,0xffce83,0x876c51,.0035f),
        new Daylight(-.58f,-.53f,.71f,0x807781,0x4b5061,0x948279,0xf8d998,0x8d8583,.0015f),
        new Daylight(-.48f,-.92f,-.29f,0xc6d1cd,0x97a8ae,0x919b99,0xa69f8f,0x626d67,.0021f),
        new Daylight(-.37f,-.76f,.49f,0x26408b,0x142984,0x285db2,0x94beff,0x4e6dc8,.0025f),
        new Daylight(.538f,-.556f,.87f,0x3959b2,0x0b1748,0x687eb6,0xbccbf1,0x746c78,.0016f),
    };
    void SetDay(int world){
        int id=world<StreetIndex.FirstExtra?0:1+StreetIndex.Style(world);
        Shader.SetGlobalFloat("_Season",id);
        if(world==StreetIndex.Sunrise&&dawnPaint)Shader.SetGlobalTexture("_DawnPaint",dawnPaint);
        else if(Shader.GetGlobalTexture("_DawnPaint"))Shader.SetGlobalTexture("_DawnPaint",null);
        FellAtmosphere(world);
        if(world==StreetIndex.Sunshower)LightSunshower();
        if(world==StreetIndex.Pomegranate)LightNar();
        if(world==StreetIndex.Bastion)LightFort();
        if(world==StreetIndex.Shambhala)LightRidge();
        if(world==StreetIndex.Gorge)LightGorge();
        if(world==StreetIndex.Arles)LightArles();
        if(world==StreetIndex.Matera)LightMatera();
        if(id==0)return;
        if(world==StreetIndex.Futuro&&streetPaving)streetPaving.enabled=false;
        if(world==StreetIndex.Haifeng)BindHaifeng();
        if(world==StreetIndex.Zone)Shader.SetGlobalVectorArray("_Sumps",MarshTrack.Pools);
        if(world==StreetIndex.Empire)Shader.SetGlobalVectorArray("_CanalLights",CanalLights);
        if(world==StreetIndex.Shaft)Shader.SetGlobalTexture("_ShaftPrint",shaftPrint);
        if(world==StreetIndex.Paris)Shader.SetGlobalTexture("_ParisPrint",parisPrint);
        Daylight d=days[world-StreetIndex.FirstExtra];
        Shader.SetGlobalVector("_Haze",d.haze);
        Shader.SetGlobalVector("_High",d.top);
        Shader.SetGlobalVector("_FillDay",d.fill);
        Shader.SetGlobalVector("_SunDay",d.sun);
        Shader.SetGlobalVector("_RoadDay",d.road);
        Shader.SetGlobalFloat("_AirDay",d.fog);
    }
    IEnumerator EightProof(string path){
        for(int w=13;w<=Worlds;w++){
            Switch(w);
            yield return null;
            void View(string name,float x,float z,float a,float b,float f){
                Place(new Vector3(x,-.072f*z+.025f,z),a,b);eye.fieldOfView=f;
                Snap(path,"Day"+w+name,1600);
            }
            View("Lane",-.56f,-1.14f,1.34f,-5,61);
            View("Home",-.95f,2.08f,61,-8,62);
            View("Middle",.56f,12,-33,-9,65);
            View("View",0,51.47f,0,w==StreetIndex.Rail?-9:0,67);
            View("Court",-.65f,51.47f,32,22,64);
            Debug.Log("PHOTOS "+w);
        }
        Application.Quit();
    }
}
