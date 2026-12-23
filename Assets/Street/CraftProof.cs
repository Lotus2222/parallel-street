using System.Collections;
using UnityEngine;
public partial class Walk {
    IEnumerator CraftProof(string path){
        // Compare identical cameras across every world, including the street outside the menu.
        for(int j=1;j<=Worlds+1;j++){
            int id=j<=Worlds?j:Unlisted;
            if(id==Unlisted){ResetTravel();for(int t=0;t<10;t++)TapTab(100+t*.18);TickFall(2);}
            else DirectTravel(id);
            yield return null;
            if(World!=id)throw new System.Exception("World did not change");
            void Shoot(string label,float x,float z,float yaw,float pitch,float lens=59,int width=1536){
                Place(new Vector3(x,-z*.072f+.025f,z),yaw,pitch);
                eye.fieldOfView=lens;
                Snap(path,"Day"+j+label,width);
            }
            Shoot("Lane",-.56f,-1.14f,1.34f,-5,61);
            Shoot("Home",-.95f,2.08f,61,-8,62);
            Shoot("View",0,51.47f,0,j==StreetIndex.Rail?-9:0,67);
            Shoot("Court",-.65f,51.47f,32,22,64,1280);
            if(j==1||j==4||j==9||j==13||j>=StreetIndex.Rail)Shoot("Bike",1.02f,4.68f,94,30,56,1920);
            Debug.Log("PHOTOS "+j);
        }
        Application.Quit();
    }
}