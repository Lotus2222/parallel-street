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
        new Daylight(-.47f,-.48f,-1,0xffda9a,0x86aabc,0xafa19e,0xb78646,0x917d67,.0062f),
        new Daylight(.31f,-1,.7f,0xffc5d8,0x7562bf,0xc6add4,0x675b69,0xf7dccd,.011f),
        new Daylight(-.44f,-1,.25f,0xc9d3d3,0x657987,0x9daaad,0x514f46,0x515962,.007f),
        new Daylight(.42f,-1,.84f,0xd2ece7,0x207ca6,0xa8bfbe,0x917952,0xcda875,.00368f),
        new Daylight(.32f,-.82f,-1,0xb0c7bd,0x425b63,0x8d927d,0xa38448,0x68553c,.0087f),
        new Daylight(-.37f,-.78f,-1,0xe8e8e8,0x787878,0xa2a2a2,0x929292,0x929292,.0041f),
        new Daylight(.168f,-1,-.29f,0x344548,0x536767,0x5e6770,0xe6a15f,0x636768,.017f)
    };
    void SetDay(int world){
        int id=world<StreetIndex.FirstExtra?0:1+StreetIndex.Style(world);
        Shader.SetGlobalFloat("_Season",id);
        if(id==0)return;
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