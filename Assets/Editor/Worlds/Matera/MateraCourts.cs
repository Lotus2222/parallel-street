using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Matera {
        // Exposed limestone has a continuously eroded profile, interrupted by
        // bedding planes. Only the front lip touches the dressed masonry.
        static void Crag(V p,float w,float h,float depth,int col,bool hillside=false){
            int n=Max(6,CeilToInt(w*2.36f)),rows=Max(5,CeilToInt(h*2.41f));
            float seed=R(1,40);
            for(int j=0;j<=rows;j++){
                float v=(float)j/rows;
                float shelf=.11f*Sin(j*2.84f+seed)+.084f*Sin(j*.64f);
                for(int i=0;i<=n;i++){
                    float u=(float)i/n;
                    float f=PerlinNoise(u*w*.47f+seed,v*h*.42f);
                    float vein=PerlinNoise(u*w*1.54f,v*h*1.21f+seed);
                    float x=(u-.5f)*w+(i>0&&i<n?R(-.117f,.117f):0);
                    float y=v*h+(f-.5f)*.63f+R(-.08f,.08f);
                    float z=depth*(.64f+.77f*(f-.5f)+.364f*(vein-.5f))+shelf;
                    if(hillside){
                        // The strata are continuous behind the courts. Leave
                        // the bottom 4.5 metres for the vaults and thresholds.
                        float reveal=SmoothStep(0,1,InverseLerp(5.4f,8.25f,y));
                        z=Min(z*Lerp(.36f,1,reveal),Lerp(.83f,2.06f,reveal));
                    }
                    if(i==0||i==n||j==rows)z=-.41f;
                    V a=p+new V(x,y,z);
                    int c=Tone(col,.67f+f*.41f+vein*.23f);
                    Pt(a,Z,c,Tufa);
                    if(i*j==0)continue;
                    int s=pts.Count-1;
                    int left=s-1,down=s-n-1,corner=s-n-2;
                    Tri(corner,down,s);Tri(corner,s,left);
                    V normal=V.Cross(pts[down]-pts[left],a-pts[corner]).normalized;
                    normals[corner]=normal;
                    normals[left]=(normal+normals[left]).normalized;
                    normals[down]=(normal+normals[down]).normalized;
                    normals[s]=normal;
                }
            }
        }
        static void Steps(V basePoint,int dir,int count,float run,float rise,float span,bool rampart){
            for(int i=0;i<count;i++){
                float h=(i+1)*rise;
                V p=basePoint+X*dir*((i+.5f)*run);
                Stone(p+Y*(h*.5f-.32f),run,h+.64f,span,Tone(0xb99e7c,R(.88f,1.08f)));
                int stones=3+i%2;
                for(int j=0;j<stones;j++){
                    float length=span/stones;
                    var centre=p+Y*(h+R(-.008f,.009f))+Z*length*(j+.5f-stones*.5f);
                    Cut(centre,run+R(.021f,.055f),.104f,length-.006f,Tone(chalk,R(.78f,1.079f)),Pavement,.022f);
                }
                if(rampart){
                    V q=p+Z*(span*.5f+.132f);
                    Stone(q+Y*(h*.5f-.01f),run,h+1.099f,.296f,Tone(0xd7bf99,R(.92f,1.05f)));
                    Cut(q+Y*(h+.583f),run+.019f,.1f,.354f,cream,Stucco);
                }
            }
            if(!rampart){
                V a=basePoint+Y*rise+Z*(span*.5f-.056f);
                V b=a+X*dir*(count-1)*run+Y*rise*(count-1);
                Rail(a,b,.84f);
            }
        }
        static void Roof(V p,float w,float d,int col,bool tiled){
            Cut(p-Z*d*.5f,w+.28f,.173f,d+.282f,chalk);
            Cut(p-Z*d*.5f-Y*.149f,w+.107f,.14f,d+.156f,col);
            if(tiled){
                V top=p+Y*.82f-Z*d*.5f;
                for(int s=-1;s<=1;s+=2){
                    V slope=Z*(d*.5f+.221f)*s-Y*.689f;
                    Box(top+slope*.5f,X*(w*.5f+.176f),Y*.076f,slope*.5f,0x704535,Clay);
                    for(int i=0;i<w/.183f+1;i++){
                        V a=top+X*(i*.183f-w*.5f-.061f)+Y*.079f;
                        Tube(a,a+slope,.062f,Pick(0x9a6043,0xc07a56,0xaa593e,0xaf6b42),Clay,6,.081f,true);
                    }
                    V q=top+X*(w*.5f*s);
                    Face(q,q+Z*d*.5f-Y*.81f,q-Z*d*.5f-Y*.81f,col,Limestone);
                }
                Tube(top-X*w*.53f+Y*.08f,top+X*w*.53f+Y*.08f,.124f,0x9b6244,Clay,10,-1,true);
            }else{
                Cut(p+Y*.34f-Z*.054f,w,.55f,.244f,col);
                Cut(p+Y*.63f-Z*.054f,w+.127f,.104f,.333f,cream,Stucco);
                for(int s=-1;s<=1;s+=2)Cut(p+X*s*(w*.5f-.101f)-Z*d*.5f+Y*.32f,.208f,.54f,d,col);
            }
            V vent=p+X*w*.31f-Z*1.38f+Y*.43f;
            float height=R(1.02f,2.04f);
            Cut(vent+Y*(height*.5f),.477f,height,.49f,Tone(col,.86f));
            Cut(vent+Y*height,.623f,.112f,.63f,cream);
            for(int s=-1;s<=1;s+=2)Cut(vent+Y*(height+.16f)+X*.191f*s,.101f,.263f,.49f,chalk);
            Cut(vent+Y*(height+.321f),.607f,.085f,.644f,0xb3754a,Clay);
        }
        // One family court. A separate front, vault, stair and raised house
        // are set into the rock at different depths instead of a flat facade.
        static void Court(int side,int id,float z,float x,float width,float h,int tint,int type,bool upstairs){
            Begin("MT   Corte "+side+" "+id,side*x,G(z),z,-90*side);
            bool home=side==1&&id==1;
            float ledge=.192f;
            V floor=Y*ledge;
            float r=home?1.21f:type==2?1.67f:1.054f;
            float spring=type==2?1.586f:1.824f;
            float deep=home?.676f:type==2?2.83f:1.26f;
            float porch=Min(x-3.133f,type==1?1.78f:.92f);
            // Carry the porch right up to the recessed threshold, including
            // the last metre of the deep cave houses.
            float back=deep+.127f;
            Stone(new V(0,-.344f,(porch-back)*.5f),width,1.003f,porch+back,0xc7ad88);
            Cut(new V(0,.156f,(porch-back+.065f)*.5f),width,.085f,porch+back+.065f,chalk,Stucco);
            if(type==1)Stone(new V(0,h*.5f,-.887f),width,h,1.774f,tint);
            else{
                Cut(new V(0,.032f,porch+.123f),2.38f,.177f,.276f,0xddc9ab);
                Vault(floor,width,r,spring,h-ledge,deep,tint);
            }
            int wood=home?0x2b6259:Pick(0x573923,0x7f5738,0x46472e,0x28504d,0x543328);
            if(type!=1)Door(floor-Z*deep,home?1.61f:1.375f,1.978f,wood,home);
            if(type==2){
                Pool(floor+Y*2.38f-Z*1.543f,.58f);
                Wire(floor+Y*3.23f-Z*1.44f,floor+Y*2.51f-Z*1.44f,0,.014f);
                Tube(floor+Y*2.36f-Z*1.44f,floor+Y*2.51f-Z*1.44f,.088f,0xffcb88,Flame,9,.061f,true);
                Tube(floor+Y*2.49f-Z*1.44f,floor+Y*2.58f-Z*1.44f,.196f,wrought,Iron,12,.082f,true);
                Glow(floor+Y*2.43f-Z*1.44f,.96f,0xffad56);
                Stone(new V(0,h+.512f,-1.462f),width,1.162f,1.67f,tint,Tufa);
                Crag(new V(0,h-.066f,-.42f),width+.08f,1.865f,1.06f,0xc5ac88);
            }else if(type!=1)Roof(Y*h,width,3.84f,tint,false);
            int dir=(id+side)%2==0?1:-1;
            if(home)dir=-1;
            float offset=r+.396f+(width*.5f-r-.43f)*.53f;
            if(type==2&&id==3){
                // There is only a handspan of rock between the jamb and
                // the neighbouring terrace. Fit an iron vent instead of a sash.
                V vent=new V(-dir*2.152f,1.945f,.022f);
                Cut(vent,.329f,.603f,.063f,shadow,Tufa);
                for(int i=-1;i<=1;i++)Cut(vent+Z*.033f+X*i*.086f,.025f,.639f,.034f,wrought,Iron);
                Cut(vent-Y*.322f,.404f,.077f,.174f,cream);
            }else if(type!=1){
                float opening=home?.824f:type==2&&width<7.4f?.521f:.94f;
                float window=home?3.26f:opening<.9f?2.426f:offset;
                Aperture(new V(-dir*window,1.91f,.019f),home||id==0||id==4,width>7.4f&&type!=2,opening);
                if(id==0||id==5)Geranium(new V(-dir*window,1.228f,.272f),.747f);
            }
            if(home){
                // Stand proud of the projecting springer and keep a strip of
                // exposed wall between the number and the open shutter.
                V plaque=new V(1.932f,2.137f,.084f);
                Cut(plaque,.567f,.498f,.178f,cream,Stucco);
                Cut(plaque+Z*.111f,.507f,.438f,.062f,0x1c3344,Clay);
                Trio.Number14(plaque.x,plaque.y,.242f,.293f,cream,Stucco);
                Olive(new V(-2.844f,.198f,.568f),.89f);
                Geranium(new V(-2.183f,.198f,.512f),1.18f);
                Geranium(new V(1.779f,.198f,.436f),1.11f);
            }else if(type==1){
                // A high stone flight is built against this face below its own door.
                int count=width<5?16:18;
                float run=(width-1.68f)/count, rise=(h-.114f)/count;
                V a=new V(-width*.5f+.026f,ledge,1.006f);
                Steps(a,1,count,run,rise,1.347f,width>5);
                Stone(new V(width*.5f-.825f,h*.5f,.86f),1.65f,h,1.744f,chalk);
                Cut(new V(width*.5f-.825f,h,.86f),1.72f,.127f,1.838f,cream);
                Cactus(new V(width*.5f-.394f,h+.063f,1.425f),.862f);
            }else{
                if(id==2&&side==1)Fountain(new V(-2.073f,.198f,.012f));
                else if(id==4&&side<0){
                    V shrine=new V(dir*2.276f,1.788f,.013f);
                    Madonna(shrine);Pool(shrine+new V(0,-.22f,.42f),.26f);
                    Geranium(new V(dir*2.276f,.198f,.397f),1.368f);
                }else if(id==3)Cactus(new V(dir*2.09f,.198f,.493f),.69f);
                else if(id==0)Cactus(new V(dir*offset,.198f,.493f),1.18f);
                else if(side<0&&id==2)Olive(new V(-1.683f,.198f,.445f),.647f);
                else Olive(new V(dir*Min(offset,2.568f),.198f,.579f),.817f);
            }
            if(type!=1&&(id%2==0||home||side<0&&id==3)&&!(side<0&&id==2)){
                float u=home?1.84f:dir*(r+.611f);
                Light(new V(u,home?2.856f:2.914f,.082f),home?1.253f:1.268f);
            }
            if(side<0&&id==7)Light(new V(1.701f,2.744f,.082f),.874f);
            float y=h+(type==2?1.16f:0);
            if(upstairs){
                float upper=R(2.87f,3.61f);
                V origin=new V(type==1?0:R(-.24f,.27f),y,type==1?-.07f:type==2?-1.142f:-.624f);
                int plaster=Pick(0xebd3ad,0xffefd7,0xbfa987,0xd5b893);
                Stone(origin+Y*(upper*.5f-.159f)-Z*2.052f,width-.19f,upper+.32f,4.104f,plaster,Stucco);
                for(int j=-1;j<=1;j++){
                    V a=origin+X*j*width*.293f;
                    if(type==1&&j==1)Door(origin+X*(width*.5f-.863f)+Y*.064f,1.111f,1.915f,wood);
                    else if(type==1&&width<5) {
                        if(j<0)Aperture(origin-X*.756f+Y*1.653f,true,false,.791f);
                    }
                    else Aperture(a+Y*1.653f,(id+j)%3==0,j==0||width>7.92f);
                }
                Roof(origin+Y*upper,width-.17f,4.114f,plaster,id%2==1);
                if(type!=1&&type!=2)Balcony(origin+Y*.795f,2.74f,home||id==3);
                if(type==1)AnchoredLaundry(origin-X*width*.442f+Y*2.46f+Z*.82f,origin+X*width*.138f+Y*2.94f+Z*1.2f);
            }
            if(id%2==1&&type==0){
                float x0=(width*.5f-.135f)*-dir;
                Tube(new V(x0,.236f,.102f),new V(x0,h,.102f),.054f,0x625143,Iron,9,-1,true);
                for(int j=0;j<4;j++)Cut(new V(x0,.684f+j*.916f,.089f),.163f,.044f,.192f,wrought,Iron);
            }
            Finish();
        }
    }
}
