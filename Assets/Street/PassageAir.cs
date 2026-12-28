using UnityEngine;
using System.IO;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// A vertical column over each 20 cm square of the surveyed street. Bit i is
// a solid render surface i/5 metres above the local grade. Unlike the
// player's controller, these columns have no invisible lateral stops.
public sealed class PassageAir {
    const int width=64,length=330;
    readonly ulong[] cells=new ulong[width*length];
    readonly bool field;
    public PassageAir(bool moor){field=moor;}
    static int X(float x)=>FloorToInt((x+6.4f)*5);
    static int Z(float z)=>FloorToInt((z+14)*5);
    float Bed(V p)=>field?FellGround.SurveyGrade(p.x,p.z):-.072f*p.z;
    static ulong Bits(int lo,int hi)=>(ulong.MaxValue<<Max(0,lo))&(ulong.MaxValue>>(63-Min(63,hi)));
    public bool Open(V p,float radius,float bottom,float top){
        int x0=X(p.x-radius),x1=X(p.x+radius),z0=Z(p.z-radius),z1=Z(p.z+radius);
        if(x0<0||x1>=width||z0<0||z1>=length)return false;
        float y=p.y-Bed(p);
        int a=FloorToInt((y+bottom)*5),b=FloorToInt((y+top)*5);
        if(a<0||b>=64)return false;
        ulong mask=Bits(a,b);
        for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++)
            if((cells[z*width+x]&mask)!=0)return false;
        return true;
    }
    // Estimate a common plane through seven adjacent 20 cm cells. The
    // first obstruction above the pedestrian must span the entire width.
    public float Underside(int col,int row){
        float highest=-100,lowest=100;
        for(int i=-3;i<=3;i++){
            ulong bits=cells[row*width+col+i];
            if((bits&0xffcUL)!=0||((bits>>12)&0x1ffffffffUL)==0)return -99;
            int j=12;while((bits&(1UL<<j))==0)j++;
            float y=j*.2f-.072f*(row*.2f-13.9f);
            highest=Max(highest,y);lowest=Min(lowest,y);
            if(highest-lowest>.21f)return -99;
        }
        return highest;
    }
    // Outside the camera the depth texture says nothing. Sample the
    // surveyed air all the way to the mask before inviting a turn.
    public bool ClearRay(V from,V to){
        int count=CeilToInt(V.Distance(from,to)*9);
        for(int k=1;k<count;k++)if(!Open(V.Lerp(from,to,k/(float)count),.012f,-.035f,.035f))return false;
        return true;
    }
    public static PassageAir[] Read(int worlds){
        var maps=new PassageAir[worlds+1];
        var file=Resources.Load<TextAsset>("WindowVeil/Passages");
        if(!file)return maps;
        using(var input=new BinaryReader(new MemoryStream(file.bytes))){
            if(input.ReadInt32()!=1)return maps;
            int total=Min(input.ReadInt32(),worlds);
            for(int i=1;i<=total;i++){
                if(!input.ReadBoolean())continue;
                var map=new PassageAir(i==StreetIndex.Moor);
                var bytes=input.ReadBytes(map.cells.Length*8);
                if(bytes.Length!=map.cells.Length*8)break;
                System.Buffer.BlockCopy(bytes,0,map.cells,0,bytes.Length);
                maps[i]=map;
            }
        }
        return maps;
    }
#if UNITY_EDITOR
    public static Mesh Station()=>DinamoWorks.Build();
    public void Mark(int x,int z,float lo,float hi){
        if(x<0||x>=width||z<0||z>=length||hi<.18f||lo>=12.8f)return;
        cells[z*width+x]|=Bits(FloorToInt(lo*5),FloorToInt(hi*5));
    }
    public void Save(BinaryWriter output){foreach(ulong value in cells)output.Write(value);}
#endif
}
