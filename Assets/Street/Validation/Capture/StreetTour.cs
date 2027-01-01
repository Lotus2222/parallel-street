using System.Collections;
using System.IO;
using UnityEngine;

public partial class Walk
{
    IEnumerator Tour(string path,bool atRail){
        Time.captureFramerate=30;
        sound.Export(Path.Combine(path,"Air.wav"),atRail);
        const int w=1600,h=900;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var shot=new Texture2D(w,h,TextureFormat.RGB24,false);
        eye.enabled=false;eye.targetTexture=rt;
        body.enabled=false;
        for(int i=0;i<30*SummerSound.seconds;i++){
            float t=i/30f, travel=World==Unlisted?SummerSound.TapeDistance(t):SummerSound.TourDistance(t),z=start.z+travel;
            float k=travel/48.65f;
            float x=start.x+.68f*Mathf.SmoothStep(0,1,k*1.8f)-.36f*Mathf.Sin(k*2*Mathf.PI);
            float look=1.34f-4.83f*Mathf.Sin(k*2*Mathf.PI)+.63f*Mathf.Sin(14*k);
            float tilt=-3.0f-1.69f*Mathf.Sin(k*4*Mathf.PI)+2.09f*Mathf.SmoothStep(0,1,k);
            if(atRail){
                // Let the viewer follow the path from the courtyard to the
                // stairs and then look up again without moving the player.
                float Drift(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
                x=-.56f;z=51.52f;travel=0;
                look=-2.5f-8.9f*Drift(.45f,4.48f)-9.2f*Drift(5,8.92f)
                    +44.3f*Drift(9,16.37f)-22.1f*Drift(17.38f,21.65f);
                tilt=-2.7f+15.9f*Drift(.49f,4.62f)+2.3f*Drift(5,8.75f)
                    +11.8f*Drift(8.9f,11.89f)-15.9f*Drift(11.89f,16.28f)-14.1f*Drift(17.28f,21.61f);
                eye.fieldOfView=56-5.5f*Drift(.39f,4.53f)-13.5f*Drift(5,8.93f)
                    +16.6f*Drift(9,11.82f)-15.2f*Drift(12.02f,16.52f)+17.6f*Drift(17.33f,21.78f);
            }else if(World==Unlisted){
                HiddenJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Plain){
                float Drift(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
                float home=Drift(.34f,2.4f)-Drift(2.55f,4.32f);
                float shops=Drift(3.32f,5.16f)-Drift(5.45f,7.1f);
                float school=Drift(7.46f,9.21f)-Drift(9.8f,11.72f);
                float open=Drift(12.6f,16.6f);
                z+=3.98f*Mathf.SmoothStep(0,1,k);
                look=-31*(1-Drift(0,1.48f))+53*home-43*shops-41*school
                     -12*open+32*Drift(16.54f,18.77f)-19*Drift(19.05f,21.49f);
                tilt=-6+2*home+2*shops-6*school-6*(Drift(11.7f,13.93f)-Drift(14.27f,16.4f));
                eye.fieldOfView=64+3*home-14*open-9*Drift(18.73f,21.56f);
            }else if(World==StreetIndex.Bastion){
                FortJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Pomegranate){
                NarJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Shambhala){
                RidgeJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Sunshower){
                float Cue(float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));
                float home=Cue(.38f,2.82f)-Cue(2.97f,5.34f);
                float shrine=Cue(10.79f,13.68f)-Cue(13.74f,16.09f);
                float canopy=Cue(6.51f,8.04f)-Cue(8.06f,10.82f);
                float valley=Cue(17.15f,21.05f);
                x-=.33f*home+.83f*shrine;
                z+=3.98f*Mathf.SmoothStep(0,1,k);
                look=1.34f+55*home+66*shrine-12*canopy+8*valley;
                tilt=-3+4*home-5*shrine-14*canopy-2*valley;
                eye.fieldOfView=56+6*home+5*shrine+7*canopy+3*valley;
            }else if(World==StreetIndex.Paris){
                ParisJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World>=13){
                look+=Mathf.Sin(k*6.28f)*-12+24*Mathf.Sin(k*12.56f);
                tilt-=Mathf.Sin(k*3.14f)*8;
                eye.fieldOfView=61;
            }else if(InTrio){
                TrioJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(rime){
                WinterJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(aero){
                MeadowJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(orbit){
                // Turn towards the bicycle before crossing its front wheel.
                float Ease(float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));
                float towardDoor=Ease(1.32f,3.19f);
                float breakfast=Ease(.09f,1.30f)-towardDoor,porch=towardDoor-Ease(3.23f,5.24f);
                float Pan(float a,float b)=>Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.InverseLerp(a,b,k)),2);
                float kiosk=Pan(.293f,.532f);
                float terraceView=Pan(.556f,.744f),opening=Pan(.736f,.963f);
                x+=.627f*breakfast-.49f*porch+1.28f*kiosk-.36f*terraceView;
                look+=-29*breakfast+63*porch-31*kiosk+19*terraceView-7*opening;
                tilt+=3*breakfast+15*porch-4*kiosk-7*terraceView-4*opening+4*Mathf.SmoothStep(0,1,(k-.9f)*10);
                z+=3.958f*Mathf.SmoothStep(0,1,k);
                eye.fieldOfView=56+7*Mathf.SmoothStep(0,1,(k-.808f)*5.2f);
                orbit.GetComponent<Skyrail>().Pose(t);
            }else if(steam){
                float Glance(float a,float b)=>Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.InverseLerp(a,b,k)),2);
                float clock=Glance(.001f,.151f),bridge=Glance(.149f,.339f);
                float works=Glance(.313f,.527f),garden=Glance(.552f,.765f);
                x+=.543f*clock+.84f*garden-.61f*works;
                z+=3.95f*Mathf.SmoothStep(0,1,k);
                look+=-26*clock+7*bridge+28*works-17*garden+6*Mathf.SmoothStep(0,1,(k-.825f)*5.9f);
                tilt+=-8*clock-6*bridge-5*works+2*garden-6*Glance(.731f,.959f)+3*Mathf.SmoothStep(0,1,(k-.916f)*12);
                eye.fieldOfView=56+6*Mathf.SmoothStep(0,1,(k-.818f)*5.5f);
                steam.GetComponent<SteamTime>().SetTime(t);
            }else if(patio){
                float Glance(float a,float b)=>Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.InverseLerp(a,b,k)),2);
                float bike=Glance(.003f,.135f), garden=Glance(.124f,.365f);
                float stairs=Glance(.36f,.58f), fountain=Glance(.584f,.827f);
                x+=.95f*garden+1.16f*fountain-.57f*stairs;
                z+=3.96f*Mathf.SmoothStep(0,1,k);
                look+=31*bike-21*garden+23*stairs-45*fountain;
                tilt+=11*bike-7*garden-4*stairs+11*fountain+6*Mathf.SmoothStep(0,1,(k-.83f)*6);
            }else if(rain){
                float cafe=Mathf.Sin(Mathf.PI*Mathf.Clamp01(k/.23f));
                float wash=Mathf.Sin(Mathf.PI*Mathf.Clamp01((k-.23f)/.22f));
                float bicycle=Mathf.Sin(Mathf.PI*Mathf.Clamp01(k/.113f));
                x+=.45f*cafe*cafe;
                look+=20*bicycle*bicycle-8*cafe*cafe+15*wash*wash;
                tilt+=10*bicycle*bicycle-4*cafe*cafe-5*wash*wash+6*Mathf.Sin(Mathf.Clamp01((k-.46f)/.23f)*Mathf.PI);
                z+=3.99f*Mathf.SmoothStep(0,1,k);
                tilt-=4.89f*Mathf.SmoothStep(0,1,(k-.68f)*3.2f);
            }else if(dusk){
                float mural=Mathf.Sin(Mathf.Clamp01(k/.286f)*Mathf.PI);
                float kitchens=Mathf.Sin(Mathf.Clamp01((k-.25f)/.339f)*Mathf.PI);
                float porch=Mathf.Sin(Mathf.Clamp01((k-.55f)/.297f)*Mathf.PI);
                x+=1.49f*mural*mural;
                look+=-26*mural*mural+15*kitchens*kitchens-17*porch*porch;
                tilt-=13*mural*mural+7*kitchens*kitchens+5*porch*porch;
            }else if(terrace){
                // Glance up the folded stair and take in the connecting
                // gallery before settling on the skyline.
                float glance=Mathf.Sin(Mathf.Clamp01(k/.231f)*Mathf.PI);
                float passage=Mathf.Sin(Mathf.Clamp01((k-.193f)/.31f)*Mathf.PI);
                float yard=Mathf.Sin(Mathf.Clamp01((k-.433f)/.275f)*Mathf.PI);
                x+=glance*glance*.86f;
                look+=-16*glance*glance+10*yard*yard;
                tilt-=7*glance*glance+9*passage*passage+4*yard*yard;
            }
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*(height+.009f*Mathf.Sin(travel*2*Mathf.PI/.843f));
            eye.transform.localRotation=Quaternion.Euler(tilt,look,0);
            var prev=RenderTexture.active;eye.Render();RenderTexture.active=rt;
            shot.ReadPixels(new Rect(0,0,w,h),0,0,false);
            File.WriteAllBytes(Path.Combine(path,"Street"+i.ToString("D4")+".jpg"),shot.EncodeToJPG(95));
            RenderTexture.active=prev;
            if(i%150==0)Debug.Log("Tour "+i);
            yield return null;
        }
        eye.targetTexture=null;
        RenderTexture.ReleaseTemporary(rt);Destroy(shot);
        Debug.Log("Tour complete.");
    }
    void Snap(string path,string name,int w,int overrideHeight=0){
        int h=overrideHeight>0?overrideHeight:w*9/16;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var prev=RenderTexture.active;eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
        var t=new Texture2D(w,h,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,w,h),0,0);t.Apply();
        File.WriteAllBytes(Path.Combine(path,name+".png"),t.EncodeToPNG());
        eye.targetTexture=null;RenderTexture.active=prev;
        if(Application.isPlaying)Destroy(t);else DestroyImmediate(t);
        RenderTexture.ReleaseTemporary(rt);
    }
}
