using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    // The print occupies an ordinary quad on the actual backing. A viewer
    // looking at either face of a projecting lightbox reads left to right.
    const int lettering=230, backlit=231;
    static void PrintFace(V p,V normal,float width,float height,int cell,bool lit=false){
        V right=V.Cross(normal,V.up).normalized*(.5f*width);
        V top=V.up*(.5f*height);
        int start=pts.Count;
        int surface=lit?backlit:lettering;
        void Corner(V position,float u,float v){
            float x=(cell%4+.012f+u*.976f)*.25f;
            float y=1-(cell/4+.012f+v*.976f)*.25f;
            Pt(position,normal,0xffffff,surface,y);
            ids[ids.Count-1]=new Vector2(surface+x*.625f,y);
        }
        Corner(p-right+top,0,0);Corner(p+right+top,1,0);
        Corner(p+right-top,1,1);Corner(p-right-top,0,1);
        Joint(start,start+1,start+2,start+3);
    }
}
