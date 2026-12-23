using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Keep low branches off the walking line. The limbs turn toward daylight
        // inside the wire line. No vertex of the crown is clipped to a box.
        static void LaneTree(int style,int tree,int side,float z){
            int id=2500+10*style+tree;
            var state=Random.state;
            Random.InitState(57901+id*113);
            bool alley=style==0,forest=style==7;
            float verge=alley?2.711f:forest?2.86f:2.68f;
            float high=alley?new[]{6.58f,6.22f,6.57f,5.69f}[tree]:forest?R(6.8f,8.37f):R(5.83f,7.36f);
            int leafTint=alley?new[]{0x75813b,0x687b34,0x858937,0x687432}[tree]:
                forest?Pick(0x446126,0x365727,0x546b2d):Pick(0x638837,0x59832d,0x759833);
            int bark=Pick(0x65503e,0x695e4c,0x524c40);
            float radius=R(.116f,.144f)*(high/6.35f);
            float drift=R(-.43f,.44f);
            float width=alley?1.053f:forest?1.25f:1.14f;
            float center=alley?1.287f:forest?1.67f:1.5f;
            float length=alley?R(1.24f,1.6f):R(1.63f,1.95f);
            Begin("Canopy-"+id,side*verge,G(z),z);
            // x here is distance from lane centre, y is height above the root.
            V Point(float x,float y,float dz)=>At(side*(x-verge),y,dz);
            void Limb(V a,V b,float start,float end){
                V d=(b-a).normalized;
                Tube(a-d*start*.28f,b+d*end*.24f,start,bark,oak,start>.067f?11:6,end);
            }
            V root=Point(verge,-.14f,0);
            V trunk=Point(verge-.036f,.64f,drift*.13f);
            V crook=Point(verge-R(.069f,.177f),1.91f,drift*.29f);
            V fork=Point(verge-(alley?.371f:.273f),2.53f,drift*.52f);
            Limb(root,trunk,radius*1.29f,radius);
            Limb(trunk,crook,radius,radius*.84f);
            Limb(crook,fork,radius*.85f,radius*.75f);
            // A split leader and alternating laterals. Each tree has its own
            // extent along the street, crown tilt and breaks between leaf sprays.
            float startAngle=R(0,tau);
            V leader=fork;
            int arms=alley||high>6.85f?10:8;
            for(int j=0;j<arms;j++){
                float u=j/(arms-1f),angle=startAngle+2.4f*j+R(-.36f,.36f);
                float spread=(1-.36f*u*u)*R(.83f,1.11f);
                float y=Lerp(alley?4.15f:3.94f,high-.19f,u)+R(-.12f,.14f);
                float dx=Cos(angle)*spread, dz=Sin(angle)*spread;
                // Side light pulls the upper limbs farther over the lane.
                // Give the two middle trees different crowns, leaving the water
                // tower visible below the higher spreading bough on the left.
                float arch=alley?SmoothStep(0,1,(u-.22f)*2.03f):0;
                float span=arch*(tree==2?.209f:tree==1?.079f:.246f);
                float across=center+width*.552f*dx-span*(.54f-.46f*dx);
                if(alley&&tree==2&&j==7)across=.817f;
                V tip=Point(across,y,drift+length*dz);
                V next=Point(Lerp(verge-(alley?.371f:.273f),center-.5f*span,.37f+.63f*u)+.09f*Cos(angle),
                    Lerp(3.34f,high-.36f,u),drift+.158f*Sin(angle));
                float thick=radius*(.75f-.63f*u);
                Limb(leader,next,thick,thick-radius*.061f);
                V bend=V.Lerp(leader,tip,.48f)+At(-side*R(.03f,.18f),R(-.1f,.16f),R(-.19f,.17f));
                Limb(leader,bend,.048f-.027f*u,.027f-.011f*u);
                Limb(bend,tip,.029f-.011f*u,.012f);
                int sprays=Random.Range(3,6);
                for(int k=0;k<sprays;k++){
                    float a=angle+tau*k/sprays+R(-.4f,.4f);
                    V node=tip+At(width*Cos(a)*R(.125f,.272f),R(-.29f,.396f),Sin(a)*R(.316f,.629f));
                    V branch=V.Lerp(bend,tip,R(.135f,.94f));
                    V joint=V.Lerp(branch,node,.59f)+At(R(-.067f,.069f),-.059f,R(-.084f,.074f));
                    Limb(branch,joint,.015f,.011f);
                    Limb(joint,node,.011f,.005f);
                    int shade=Tone(leafTint,R(.741f,1.003f)+.191f*u);
                    float r=R(.85f,1.13f);
                    Bush(node,At(.363f*width,R(.29f,.496f),R(.492f,.702f))*r,shade,alley?72:93,.75f);
                    for(int bud=0;bud<3;bud++){
                        V tuft=node+At(width*R(-.255f,.265f),R(-.31f,.443f),R(-.598f,.601f));
                        Limb(node,tuft,.006f,.002f);
                        Bush(tuft,At(.202f,.175f,.261f),Tone(shade,R(.92f,1.17f)),21,.64f);
                    }
                }
                if(alley&&j>1){
                    V spray=V.Lerp(next,tip,.44f);
                    Limb(next,spray,.014f,.005f);
                    Bush(spray,At(.406f,.384f,.532f),Tone(leafTint,.882f+.121f*u),64,.75f);
                }
                leader=next;
            }
            if(alley){
                // A narrow cut-out on the pavement follows the actual street
                // grade. The existing kerb forms the fourth edge of the pit.
                V down=At(0,-.072f,1);
                V soilCenter=V.right*(side*.044f);
                Box(soilCenter+V.up*.008f,V.right*.298f,V.up*.017f,down*.517f,0x53422e,path);
                Box(soilCenter+At(.326f*side,.018f,0),V.right*.032f,V.up*.042f,down*.581f,0x928474,stone);
                for(int s=-1;s<=1;s+=2){
                    Box(soilCenter+down*(s*.549f)+V.up*.017f,V.right*.294f,V.up*.041f,down*.032f,0x9a8c7b,stone);
                    for(int j=0;j<14;j++){
                        V p=soilCenter+down*(s*R(.216f,.492f))+At(R(-.238f,.246f),.024f,0);
                        Blade(p,At(R(-.067f,.071f),R(.019f,.099f),R(-.049f,.079f)),R(.007f,.018f),Pick(leafTint,0x948441,0x77703a));
                    }
                }
            }
            // Check actual generated leaf vertices rather than bending them
            // to fit the clearance. Include the slope along the longest limbs.
            for(int j=0;j<pts.Count;j++){
                if(ids[j].x!=leaf)continue;
                V v=pts[j];
                float height=v.y-G(v.z);
                if(height>1.4f&&height<2.62f)
                    throw new System.InvalidOperationException("Low branch on "+id);
                if(alley&&height>4.85f&&side*v.x+verge>2.895f)
                    throw new System.InvalidOperationException("Leaf in wire corridor on "+id);
            }
            // CollectKerbs measures the trunk as built, including the lean.
            Finish();
            Random.state=state;
        }
    }
}
