using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        static void CampusGarden(Exhibition exhibition){
            Begin("DM screenprint court",0,campus,0);
            B(0,-1.19f,137,381,2.374f,183,0x7d883d,grass);
            B(0,.031f,72.11f,5.842f,.113f,33.6f,0xd6cbb7,156);
            B(0,.021f,81.36f,86,.113f,5.61f,0xc6b8a5,156);
            B(.13f,.008f,66.81f,36,.112f,14.51f,0xbead97,156);
            B(0,.015f,60.82f,73,.12f,3.89f,0xd8c8b3,156);
            for(int s=-1;s<=1;s+=2){
                B(s*15.467f,2.275f,52.183f,25.003f,4.908f,.429f,0x874230,brickwork);
                B(s*15.467f,4.824f,52.223f,25.074f,.212f,.574f,0xd1cbc3,render);
                B(s*2.783f,.102f,66.51f,.27f,.053f,17.928f,soot,iron);
                B(s*2.783f,.119f,83.18f,.27f,.069f,8.265f,soot,iron);
                B(s*17.09f,.036f,67.56f,2.012f,.099f,15.26f,0x8e705b,156);
                for(int j=0;j<3;j++){
                    float z=62+j*5.862f;
                    V p=P3(s*3.461f,.119f,z);
                    Tube(p,p+Y*2.859f,.047f,soot,iron);
                    Tube(p,p+Y*.556f,.14f,soot,iron);
                    Pod(p+Y*3.014f,.206f,.206f,.206f,0xffedcc,bulb);
                }
                for(int j=0;j<2;j++){
                    V p=P3(s*(13.114f+j*3.67f),0,62.89f+j*8.136f);
                    Grove(p,7.626f+2.47f*j,j==1,j==0?0x739139:0x435722);
                }
                for(int j=0;j<4;j++){
                    float z=59.05f+j*4.16f;
                    B(21*s,.318f,z,6.89f,.65f,3.113f,0x995438,brickwork);
                    for(int k=-4;k<=4;k++){
                        V p=P3(s*(21+k*.74f),.926f,z);
                        Bush(p,P3(.92f,.617f,1.12f),Pick(0x3e6434,0x628232,0x224c29),58,1.44f);
                        Bush(p+Y*.507f,P3(.89f,.286f,.712f),j%2==1?0xd89018:0xa6261c,28,.75f);
                    }
                }
            }
            for(int n=0;n<16;n++){
                float y=4.689f-n*.302f;
                B(0,y-.291f,52.58f+n*.325f,5.933f,.586f,.329f,0xb9aa98,140);
                for(int s=-1;s<=1;s+=2)
                    B(s*2.856f,y+.138f,52.58f+n*.325f,.21f,.392f,.334f,soot,iron);
            }
            // Split paving into a tiled walk, a sunken planted terrace and a
            // recessed reflecting basin below the textile school.
            B(-8.362f,.239f,67.611f,9.083f,.39f,9.225f,0xb5ab9d,140);
            B(-8.362f,.454f,67.611f,8.55f,.046f,8.72f,0x397173,160);
            for(int j=-4;j<=4;j++){
                B(-8.35f+j*.92f,.51f,62.982f,.869f,.237f,.294f,0xe9e1d0,render);
                B(8.43f+j*.917f,.11f,71.81f,.874f,.076f,.743f,j==-4?oxideRed:j%3==0?soot:creamWhite,render);
            }
            // Cantilevered benches pick up the painted handrails on the stairs.
            for(int j=0;j<4;j++){
                V p=P3(j<2?-15.2f:13.97f,.119f,64.7f+(j%2)*5.129f);
                for(int s=-1;s<=1;s+=2){
                    V c=p+Z*s*1.37f;
                    B(c.x,.37f,c.z,.63f,.526f,.197f,soot,iron);
                }
                B(p.x,.643f,p.z,.813f,.169f,3.72f,0xc47731,plank);
            }
            for(int j=0;j<6;j++){
                V a=P3(-23.21f+j*3.312f,.1f,83.56f+j*.717f);
                B(a.x,.386f,a.z,3.632f,.782f,.974f,0x813f2f,brickwork);
                Bush(a+Y*.976f,P3(2,.475f,.614f),0x43621f,156,1.11f);
            }
            B(8.291f,.233f,67.27f,6.355f,.372f,5.667f,0xac9780,140);
            B(8.291f,.683f,67.27f,4.06f,.562f,3.812f,creamWhite,render);
            B(8.291f,.973f,67.27f,3.053f,.17f,2.644f,soot,iron);
            Tube(P3(8.291f,.991f,67.27f),P3(8.291f,4.898f,67.27f),.103f,soot,iron,16);
            Finish();
            // An asymmetric balance sculpture. Rigid discs and a canted
            // counterweight turn about a real pin in the plinth.
            Begin("DM counterpoise",8.291f,campus+3.681f,67.27f);
            exhibition.rotor=group;solid=false;
            Band(Y*.044f,X*1.971f,Y*1.971f,.081f,soot,iron);
            Band(Y*.047f,X*1.714f+Z*.511f,Y*1.802f,.029f,0xb1936d,iron);
            Strut(P3(-2.153f,-1.24f,0),P3(2.09f,1.705f,0),.087f,soot,iron);
            Pod(P3(1.14f,1.068f,0),.749f,.749f,.749f,0xc93217,iron,28);
            V centre=P3(-1.248f,-.698f,0);
            Tube(centre-Z*.227f,centre+Z*.231f,.937f,0xefae17,iron,44,-1,true);
            Box(P3(-.61f,.352f,0),X*.511f+Y*.386f,Y*.701f-X*.527f,Z*.094f,ultra,iron);
            Strut(X*.77f-Z*1.89f,-X*.77f+Z*1.89f,.073f,soot,iron);
            Pod(X*.77f-Z*1.89f,.39f,.39f,.39f,soot,iron);
            Box(-X*.77f+Z*1.89f,X*.36f,Y*.456f,Z*.132f,0xc33521,iron);
            Finish();
            Begin("DM garden stage",-8.37f,campus,68.88f);
            // A steel-and-brick plane intersects the pool, with a stepped weir.
            B(-2.21f,1.428f,1.789f,2.82f,2.716f,.263f,0x9d4024,brickwork);
            B(-2.071f,.707f,.864f,3.04f,.504f,2.147f,0xd2c7ae,render);
            B(-1.71f,1.62f,1.48f,3.8f,.133f,.984f,soot,iron);
            B(-3.192f,1.221f,1.43f,.137f,2.164f,.241f,soot,iron);
            B(-.89f,1.679f,.912f,1.992f,.067f,.481f,0x89d4be,160);
            B(-.89f,1.073f,.676f,1.94f,1.186f,.053f,0xb6dbd6,160);
            Finish();
        }
    }
}
