using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void TowerBlock(int i,float x,float z,int n,int bays,int c,float baseY=0){
            float w=bays*2.55f,h=n*3.13f;
            B(x,baseY+h*.5f,z+5,w,h,10,c,i==0?brickwork:wall);
            B(x,baseY+h,z+5,w+.62f,.42f,10.62f,trim[i],stone);
            for(int f=0;f<n;f++){
                float y=baseY+1.47f+3.13f*f;
                for(int j=0;j<bays;j++){
                    if(f==0&&baseY==0&&z<111&&Abs(x)<54&&j==bays/2)continue;
                    float u=x+2.55f*(j-(bays-1)*.5f);
                    bool lit=R()<(i==7?.7f:.09f);
                    B(u,y,z-.104f,1.52f,1.646f,.25f,lit?honey:0x324451,lit?glow:pane);
                    if(i==0&&f>0&&j%3==1)B(u,y-.626f,z-.44f,2.071f,.657f,.942f,Tone(c,1.09f),stone);
                }
            }
            Frontage(i,x,z,n,bays,c,baseY);
            if(z<111&&baseY==0&&Abs(x)<54){
                Landing(i,x+(bays%2==0?1.275f:0),z,trim[i]);
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*(w*.5f-.38f);
                    B(u,h*.5f,z-.187f,.128f,h,.191f,trim[i],rail);
                    B(u,h+.264f,z+1,.52f,.677f,.49f,trim[i],stone);
                    if(i!=6&&i!=0){
                        B(u-s*1.52f,h+.66f,z+4,2.142f,1.369f,3.131f,c,stone);
                        B(u-s*1.52f,h+1.421f,z+4,2.397f,.169f,3.358f,trim[i],rail);
                    }
                }
                if(i==0){
                    for(int f=0;f<n;f++)for(int s=-1;s<=1;s+=2){
                        float u=x+s*(w*.5f+.06f),y=1.541f+f*3.13f;
                        B(u,y,z+3.478f,.179f,1.438f,1.541f,0x4a4540,pane);
                        B(u+s*.111f,y-.789f,z+3.478f,.348f,.135f,2.038f,0xc6ae8a,stone);
                        B(u+s*.112f,y,z+3.478f,.083f,1.498f,.098f,0xb19a78,rail);
                    }
                }
                if(i==0)for(int f=1;f<n;f++){
                    float y=f*3.13f;
                    for(int j=0;j<bays;j+=3){
                        float u=x+(j+1-(bays-1)*.5f)*2.55f;
                        B(u,y+1.264f,z-1.028f,2.272f,.092f,.162f,trim[i],rail);
                        for(int k=-3;k<=3;k++)B(u+k*.357f,y+.931f,z-1.029f,.042f,.731f,.046f,trim[i],rail);
                    }
                }
            }
            
        }
        static void Skyline(int i){
            if(i==1){
                Reverie();
                for(int j=-5;j<=5;j++){
                    float x=j*18,z=117;
                    B(x-9,6,z,1.764f,13,5.56f,0xffc9bb,wall);
                    BathArch(At(x,12,z),9,10.6f,1.83f,5.48f,0xffc9bb,wall);
                    if(j%2==0)Pod(At(x,10,z),4.57f,4.57f,4.57f,0xffdd95,181,22);
                }
                for(int j=0;j<27;j++)B(-24+j*1.231f,1+j*.713f,86,1.231f,.796f,6.63f,paper,wall);
                const float landing=8.6215f+3.365f;
                B(landing,19.951f,86,6.73f,.722f,6.87f,paper,wall);
                B(landing,25.46f,86,6.11f,10.31f,.73f,paper,wall);
                B(landing,25.38f,85.52f,5.04f,9.61f,.361f,0xffe697,glow);
                BathClock(At(landing,26.57f,85.365f),2.01f,-1);
                Pod(At(landing+1.73f,23.468f,85.215f),.331f,.331f,.332f,0xbe6a77,brass,14);
                return;
            }
            if(i==3){
                VerticalCity();
                ServiceYard();
            }else if(i==7){
                Woodland();
            }else if(i==6){
                GardenCity();
            }else{
                for(int j=-5;j<=5;j++){
                    float x=j*23.75f,z=96+R(-2,5)+Abs(j)*1.32f;
                    if(j==0){
                        Disc(At(1,11,117),1.776f,22,0xbb9877,stone);
                        Tube(At(1,21,117),At(1,24,117),1.89f,0xbfb5a6,stone,18,5.213f);
                        Disc(At(1,25,117),5.24f,2.23f,0xaf5842,brickwork);
                        Disc(At(1,26.34f,117),5.52f,.573f,0xd7c9ac,stone);
                        MillTank();
                        continue;
                    }
                    int n=Random.Range(3,7);
                    int c=Pick(0xb48465,0xe2bb87);
                    TowerBlock(i,x,z,n,6,c);
                    float y=n*3.13f;
                    Hip(x,y+.327f,z+5,7.974f,5.317f,2.016f,Pick(0x6d594b,0x654b39,0x565354));
                }
            }
            OuterDistrict(i);
        }
    }
}
