using UnityEngine;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    // Periodic aggregate and a tangent-space height derivative, at one metre per tile.
    static Texture2D Aggregate(){
        const int side=512,mask=side-1;
        var random=new System.Random(807);
        var field=new float[side*side];
        var chips=new float[side*side];
        var pixel=new Color32[field.Length];
        for(int step=1;step<=32;step*=2){
            var grid=new float[side*side];
            for(int j=0;j<side;j+=step)for(int i=0;i<side;i+=step)
                grid[j*side+i]=(float)random.NextDouble()-.5f;
            for(int j=0;j<side;j++)for(int i=0;i<side;i++){
                int x0=i-i%step,y0=j-j%step,x1=(x0+step)&mask,y1=(y0+step)&mask;
                float t=SmoothStep(0,1,(float)(i-x0)/step),u=SmoothStep(0,1,(float)(j-y0)/step);
                float v=Lerp(Lerp(grid[y0*side+x0],grid[y0*side+x1],t),Lerp(grid[y1*side+x0],grid[y1*side+x1],t),u);
                int k=j*side+i;
                field[k]+=v*(step==1?.58f:step<8?.39f:.31f);
                if(step==4||step==2)chips[k]+=v;
            }
        }
        byte Pack(float f)=>(byte)Clamp(128+f*184,0,255);
        for(int j=0;j<side;j++)for(int i=0;i<side;i++){
            int k=j*side+i;
            float x=field[j*side+((i+1)&mask)]-field[j*side+((i-1)&mask)];
            float y=field[((j+1)&mask)*side+i]-field[((j-1)&mask)*side+i];
            pixel[k]=new Color32(Pack(x),Pack(y),Pack(field[k]),Pack(chips[k]));
        }
        var tile=new Texture2D(side,side,TextureFormat.RGBA32,true,true){filterMode=FilterMode.Trilinear,anisoLevel=4,wrapMode=TextureWrapMode.Repeat};
        tile.SetPixels32(pixel);tile.Apply(true,false);
        StoreLight(ref tile,"Aggregate");return tile;
    }
}