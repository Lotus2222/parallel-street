using System;
using System.Collections;
using System.IO;
using UnityEngine;

public partial class Walk
{
    IEnumerator Proof(){
        yield return null;yield return null;
        string[] args=Environment.GetCommandLineArgs();
        string path=args[Array.IndexOf(args,"-streetProof")+1];
        Directory.CreateDirectory(path);
        Debug.Log("Alley graphics: "+SystemInfo.graphicsDeviceName+" | "+SystemInfo.graphicsDeviceType);
        if(Array.IndexOf(args,"-streetStory")>=0){yield return CoreStoryProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMerchants")>=0){yield return MerchantProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSoldier")>=0){yield return SoldierProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSpore")>=0){yield return SporeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetInventory")>=0){yield return InventoryProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMask")>=0){yield return MaskProof(path);yield break;}
        if(Array.IndexOf(args,"-streetStance")>=0){yield return StanceProof(path);yield break;}
        if(Array.IndexOf(args,"-streetGunKeys")>=0){yield return GunKeysProof(path);yield break;}
        if(Array.IndexOf(args,"-streetPunch")>=0){yield return PunchProof(path);yield break;}
        if(Array.IndexOf(args,"-streetRain")>=0){yield return WristRainProof(path);yield break;}
        if(Array.IndexOf(args,"-streetStrike")>=0){yield return StrikeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSidearm")>=0){yield return SidearmProof(path);yield break;}
        if(Array.IndexOf(args,"-streetWave")>=0){yield return WaveProof(path);yield break;}
        if(Array.IndexOf(args,"-streetFieldBook")>=0){yield return FieldBookProof(path);yield break;}
        if(Array.IndexOf(args,"-streetOptics")>=0){yield return PassageOpticsProof(path);yield break;}
        if(Array.IndexOf(args,"-streetWrist")>=0){yield return WristProof(path);yield break;}
        if(Array.IndexOf(args,"-streetAtelier")>=0){AtelierViews(path,1600);Application.Quit();yield break;}
        if(Array.IndexOf(args,"-streetGrid")>=0){yield return GridProof(path);yield break;}
        if(Array.IndexOf(args,"-streetLens")>=0){yield return LensProof(path,args);yield break;}
        if(Array.IndexOf(args,"-streetPlain")>=0){yield return PlainProof(path);yield break;}
        if(Array.IndexOf(args,"-streetBastion")>=0){yield return FortProof(path);yield break;}
        if(Array.IndexOf(args,"-streetPomegranate")>=0){yield return NarProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMatera")>=0){yield return MateraProof(path);yield break;}
        if(Array.IndexOf(args,"-streetGorge")>=0){yield return GorgeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetArles")>=0){yield return ArlesProof(path);yield break;}
        if(Array.IndexOf(args,"-streetArlesFilm")>=0){yield return ArlesFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetExpressionism")>=0){yield return ExpressionismProof(path);yield break;}
        if(Array.IndexOf(args,"-streetExpressionismFilm")>=0){yield return ExpressionismFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetSunshower")>=0){yield return SunshowerProof(path);yield break;}
        if(Array.IndexOf(args,"-streetShambhala")>=0){yield return RidgeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSunriseFilm")>=0){yield return SunriseFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetSunrise")>=0){yield return SunriseProof(path);yield break;}
        if(Array.IndexOf(args,"-streetVeil")>=0){yield return VeilProof(path);yield break;}
        if(Array.IndexOf(args,"-streetAudio")>=0){yield return StreetAudioCheck(path);yield break;}
        if(Array.IndexOf(args,"-streetKerbs")>=0){yield return KerbProof();yield break;}
        if(Array.IndexOf(args,"-streetMoorFilm")>=0){yield return MoorFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetFuturo")>=0){yield return FuturoProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMoor")>=0){yield return MoorProof(path);yield break;}
        if(Array.IndexOf(args,"-streetDongmen")>=0){yield return DongmenProof(path);yield break;}
        if(Array.IndexOf(args,"-streetPortico")>=0){yield return PorticoProof(path);yield break;}
        if(Array.IndexOf(args,"-streetZone")>=0){yield return ZoneProof(path);yield break;}
        if(Array.IndexOf(args,"-streetEmpire")>=0){yield return EmpireProof(path);yield break;}
        if(Array.IndexOf(args,"-streetShaft")>=0){yield return CheckShaft(path);yield break;}
        if(Array.IndexOf(args,"-streetParis")>=0){yield return ParisProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMemory")>=0){yield return MemoryProof(path);yield break;}
        if(Array.IndexOf(args,"-streetVista")>=0){yield return VistaProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMotion")>=0){yield return MotionProof(path);yield break;}
        if(Array.IndexOf(args,"-streetCourtyard")>=0){yield return CourtyardProof(path);yield break;}
        if(Array.IndexOf(args,"-streetDistrict")>=0){yield return DistrictProof(path);yield break;}
        if(Array.IndexOf(args,"-streetCraft")>=0){yield return CraftProof(path);yield break;}
        if(Array.IndexOf(args,"-streetEight")>=0){yield return EightProof(path);yield break;}
        if(undertow&&Array.IndexOf(args,"-streetLoopMovie")>=0){
            yield return RecordLoop(path);
            yield break;
        }
        if(undertow&&Array.IndexOf(args,"-streetTaps")>=0){
            yield return CheckTaps(path,Array.IndexOf(args,"-streetMovie")>=0);
            yield break;
        }
        if(Array.IndexOf(args,"-streetCrossings")>=0){
            yield return CheckCrossings(path);
            yield break;
        }
        if(Array.IndexOf(args,"-streetMovie")>=0){
            int which=Array.IndexOf(args,"-streetWorld");
            if(which>=0&&which+1<args.Length&&int.TryParse(args[which+1],out int id)&&id>0&&id<=Worlds)Switch(id);
            yield return Tour(path,Array.IndexOf(args,"-streetPan")>=0);Application.Quit();yield break;
        }
        Snap(path,"Start",1920);
        if(terrace && Array.IndexOf(args,"-streetLightStudy")>=0){
            var light=RenderSettings.sun.transform;
            var previous=light.rotation;
            Vector3[] directions={new Vector3(-.41f,-1,.61f),new Vector3(-.48f,-1,1.63f),
                new Vector3(-.67f,-1,-1.246f),new Vector3(-.625f,-1,-.51f),
                new Vector3(-.33f,-1,-1.485f),new Vector3(.32f,-1,1.24f)};
            if(patio)directions=new[]{new Vector3(-.595f,-1,-.546f),new Vector3(-.48f,-1,.987f),
                new Vector3(-.55f,-1,-.772f),new Vector3(-.577f,-1,.347f),
                new Vector3(-.32f,-1,-.677f),new Vector3(.462f,-1,.863f)};
            for(int j=0;j<directions.Length;j++){
                light.rotation=Quaternion.LookRotation(directions[j]);
                Snap(path,"Study-"+j,1024);
            }
            light.rotation=previous;
        }
        bool transfer=true;
        if(terrace){
            Switch(1);Snap(path,"Afternoon",1600);
            transfer=afternoon.activeSelf&&!terrace.activeSelf;
            Switch(StreetIndex.Spore);Snap(path,"Spore",1600);
            transfer&=terrace.activeSelf&&!afternoon.activeSelf&&transform.position==start;
            if(dusk){Switch(3);transfer&=dusk.activeSelf&&!terrace.activeSelf&&transform.position==start;}
            if(rain){Snap(path,"Dusk",1280);Switch(4);transfer&=Raining&&!dusk.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(patio){Snap(path,"Night",1280);Switch(5);transfer&=World==5&&!rain.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(steam){Snap(path,"Petals",1280);Switch(6);transfer&=InSteam&&!patio.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(orbit){Snap(path,"Steam",1280);Switch(7);transfer&=World==7&&!steam.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(aero){Snap(path,"Orbit",1280);Switch(8);transfer&=World==8&&!orbit.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(rime){Snap(path,"Aero",1280);Switch(9);transfer&=InRime&&!aero.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(baroque)Snap(path,"Winter",1280);
            for(int w=10;w<=Worlds;w++){
                Switch(w);transfer&=World==w&&!Street(w-1).activeSelf&&transform.position==start;
                Snap(path,"Arrival"+w,1920);
            }
        }
        for(int i=0;i<540;i++){
            body.Move(new Vector3(0,-.045f,.1f));
            if(terrace && i%50==13){
                var p=transform.position;var r=eye.transform.rotation;
                for(int j=1;j<=Worlds;j++)Switch(j);
                transfer&=p==transform.position&&r==eye.transform.rotation;
            }
            if(i==159||i==353||i==498||i==446){
                eye.transform.localRotation=Quaternion.Euler(i==498?2:-3,0,0);
                Snap(path,"Walk-"+i,1600);
            }
        }
        Vector3 end=transform.position;
        if(dusk){
            Switch(1);Snap(path,"SummerEdge",1280);Switch(2);Snap(path,"TerraceEdge",1280);
            Switch(3);Snap(path,"Signal",1920);
            if(rain){Switch(4);eye.transform.localRotation=Quaternion.Euler(-8.5f,0,0);Snap(path,"Harbour",1920);}
            if(patio){Switch(5);eye.transform.localRotation=Quaternion.Euler(4,0,0);Snap(path,"Valley",1920);}
            if(steam){
                Switch(6);eye.transform.localRotation=Quaternion.Euler(1.3f,0,0);eye.fieldOfView=62;
                Snap(path,"Lock",1920);eye.fieldOfView=56;
            }
            if(orbit){
                Switch(7);eye.transform.localRotation=Quaternion.Euler(.5f,1,0);eye.fieldOfView=63;
                orbit.GetComponent<Skyrail>().Pose(20.13f);
                Snap(path,"Park",1920);eye.fieldOfView=56;
            }
            if(aero){
                Switch(8);eye.transform.localRotation=Quaternion.Euler(-2,1,0);eye.fieldOfView=62;
                Snap(path,"Meadow",1920);eye.fieldOfView=56;
            }
            if(rime){
                Switch(9);eye.transform.localRotation=Quaternion.Euler(-10,0,0);eye.fieldOfView=64;
                Snap(path,"Mass",1920);eye.fieldOfView=56;
            }
            if(baroque)Switch(Worlds);
            var lightView=eye.transform.localRotation;
            float field=eye.fieldOfView;
            void Inspect(string label,float tilt,float yaw,float fov=56,int width=1280){
                eye.transform.localRotation=Quaternion.Euler(tilt,yaw,0);
                eye.fieldOfView=fov;
                Snap(path,label,width);
            }
            Inspect("Down",11.5f,-11.6f,49,1920);
            Inspect("Overlook",13.2f,-11.4f,50.5f,1920);
            Inspect("Basin",22,0,56,1920);
            Inspect("West",33,-33);Inspect("East",29,32);
            Inspect("Foot",55,0);Inspect("Cinema",12,24,34,1600);
            Inspect("Courtyard",15,-22,32,1600);
            Switch(1);Inspect("SummerDown",24,0);
            Switch(2);Inspect("TerraceDown",24,0);
            Switch(Worlds);eye.fieldOfView=field;eye.transform.localRotation=lightView;
            transfer&=end==transform.position;
        }
        for(int i=0;i<100;i++)body.Move(new Vector3(-.1f,-.04f,0));
        Vector3 left=transform.position;
        if(dusk){eye.transform.localRotation=Quaternion.Euler(22,-53,0);Snap(path,"FarLeft",1280);}
        for(int i=0;i<200;i++)body.Move(new Vector3(.1f,-.04f,0));
        Vector3 right=transform.position;
        if(dusk){eye.transform.localRotation=Quaternion.Euler(22,53,0);Snap(path,"FarRight",1280);}
        Place(start,0,0);
        for(int i=0;i<180;i++)body.Move(new Vector3(0,-.04f,-.1f));
        Vector3 back=transform.position;
        bool ok=end.z>50 && end.z<52 && Mathf.Abs(end.y+.072f*end.z)<.15f && left.x>-3.4f&&left.x< -2f &&right.x<3.4f&&right.x>2f&&back.z> -14&&back.z< -13;
        if(terrace){
            // A post in Afternoon coincides with empty paving in Terraces.
            Place(new Vector3(2.256f,-.072f*7.17f+.03f,7.17f),31,8);
            Switch(1);
            transfer&=transform.position.x<2.24f&&!Blocked(transform.position,afternoon.transform);
            Switch(Worlds);
        }
        ok&=transfer;
        Debug.Log($"LANE CHECK {ok} switch={transfer} end={end}, sides={left} {right} back={back}");
        Place(new Vector3(.45f,-.072f*15+.03f,15),190,-6);
        Snap(path,"Reverse",1600);
        Place(new Vector3(.9f,-.072f*6+.03f,6),-62,-9);
        Snap(path,"Door",1600);
        if(rain){
            Place(new Vector3(-.46f,-.072f*2.31f+.03f,2.31f),51,12);
            eye.fieldOfView=45;
            for(int w=1;w<=Worlds;w++){Switch(w);Snap(path,"Anchor"+w,1280);}
            eye.fieldOfView=56;
            if(baroque){
                TrioProof(path);Application.Quit(ok?0:2);yield break;
            }
            if(rime){
                WinterProof(path);
                Application.Quit(ok?0:2);yield break;
            }
            if(aero){
                MeadowProof(path);
                Application.Quit(ok?0:2);yield break;
            }
            if(orbit){
                void AtOrbit(string label,float x,float z,float yaw,float pitch,float fov=56){
                    Place(new Vector3(x,-.072f*z+.025f,z),yaw,pitch);eye.fieldOfView=fov;
                    Snap(path,label,1920);
                }
                AtOrbit("Nook",.69f,.2f,-43,1);
                AtOrbit("Home",-.65f,1.15f,36,-9);
                AtOrbit("Mail",.72f,2.12f,-32,-7);
                AtOrbit("Garden",-.43f,9.62f,29,-2);
                AtOrbit("Soda",1.19f,20.56f,-44,-4);
                AtOrbit("Upper",-.66f,27.13f,44,-13);
                AtOrbit("Bay",.62f,34.72f,-41,-7);
                AtOrbit("Back",-.36f,-3.46f,182,-6);
                AtOrbit("Hill",-.51f,51.13f,179,-6);
                AtOrbit("Rail",-.51f,51.47f,-2,9);
                AtOrbit("Horizon",-.42f,51.44f,2,-7.5f,49);
                Application.Quit(ok?0:2);yield break;
            }
            if(steam){
                void Look(string label,float x,float z,float turn,float tilt,float fov=56){
                    Place(new Vector3(x,-.072f*z+.025f,z),turn,tilt);eye.fieldOfView=fov;
                    Snap(path,label,1920);
                }
                Look("Clockmaker",.95f,.41f,-35,-12);
                Look("Fourteen",-.66f,1.16f,42,-3);
                Look("Gables",.38f,7.67f,-13,-26);
                Look("Back",.59f,-4.04f,178,-6);
                Look("Arch",-.42f,11,12,-14);
                Look("Boiler",-.91f,21.36f,49,-6);
                Look("Yard",1.66f,34.8f,-47,3);
                Look("UpHill",-.35f,50.45f,179,-9);
                Look("Engine",.01f,51.4f,12.4f,3.6f,36);
                Look("Balloon",-.64f,51.45f,-2,-18,45);
                Application.Quit(ok?0:2);yield break;
            }
            if(patio){
                void At(string label,float x,float z,float turn,float tilt){
                    Place(new Vector3(x,-.072f*z+.025f,z),turn,tilt);
                    Snap(path,label,1920);
                }
                At("Fountain",1.25f,33,-51,6);
                At("Spout",-.82f,37,-67,14);
                At("Violet",-1.36f,1.75f,39,-8);
                At("Patio",1.22f,12.6f,-55,-6);
                At("Stairs",-.85f,21.5f,56,-7);
                At("Roof",.05f,50,180,-8);
                At("Behind",-.7f,-5,175,-5);
                At("Bloom",.69f,3.33f,-18,-27);
                At("Corner",1.2f,27.6f,-35,-4);
                Application.Quit(ok?0:2);yield break;
            }
            Place(new Vector3(.9f,.10f,-.75f),-16,-12);Snap(path,"Ice",1600);
            Place(new Vector3(-.49f,-.072f*6+.02f,6),29,-6);Snap(path,"Laundrette",1600);
            Place(new Vector3(.16f,-.072f*21+.02f,21),-5,14);Snap(path,"Rain",1600);
            Place(new Vector3(-.32f,-.072f*35+.02f,35),4,-5);Snap(path,"Out",1600);
        }else if(dusk){
            Place(new Vector3(.88f,.09f,-.8f),-23,-13);
            Snap(path,"Mosaic",1920);
            Place(new Vector3(-.61f,-.072f*2+.025f,2),59,-7);
            Snap(path,"Kitchen",1600);
            Place(new Vector3(.43f,-.072f*27+.025f,27),-64,-9);
            Snap(path,"Porch",1600);
        }else if(terrace){
            Place(new Vector3(1.52f,-.072f*2.42f+.03f,2.42f),-40,-16);
            Snap(path,"Stair",1920);
            Place(new Vector3(-1.3f,-.072f*10+.03f,10),42,-12);
            Snap(path,"Court",1600);
        }
        Application.Quit(ok?0:2);
    }
}
