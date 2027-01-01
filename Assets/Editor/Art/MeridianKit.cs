using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

// Both districts share joinery at street scale. Structure, sections, furniture,
// the palettes and the horizon are authored separately for each place.
public static partial class BuildLane {
    static partial class Meridian {
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        const int chalk=0xefe7d4,cream=0xffebc0,ink=0x152936,jet=0x101b22,teal=0x127c83,
            oxide=0xd94c29,petrol=0x155565,cocoa=0x814632,light=0xffdda0,brass=0xe2ae66,
            enamel=70,steel=71,glazing=72,burn=73,lit=74,stone=75,facing=76,wood=77,
            render=141,iron=143,clear=144,bulb=145,plank=142,grass=155,brickwork=158;
        const int leafGreen=0x446742,creamWhite=0xebeae1,soot=0x252929,oxideRed=0xaa3321,ochre=0xe3a32e,ultra=0x244d8a;
        static Material lens;
        static V P3(float x,float y,float z)=>new V(x,y,z);
        static void Strut(V a,V b,float r,int color,int k=steel)=>Tube(a,b,r,color,k,10,-1,true);
        static V At(float angle)=>X*Cos(angle)+Y*Sin(angle);
        static void Hoop(V center,float radius,float size,int color,int k){
            for(int i=0;i<40;i++)Tube(center+radius*At(i*PI/20),center+radius*At((i+1)*PI/20),size,color,k,7);
        }
        // Signwriter's strokes in an 8 by 12 unit cell. Facade +x is screen left.
        static string Glyph(char c){
            switch(c){
                case 'A':return "0C408C 2676";
                case 'B':return "0C00507082764506 46768A6C0C";
                case 'C':return "8170502030010A2C6C8B";
                case 'D':return "0C005083895C0C";
                case 'E':return "80000C8C 0666";
                case 'F':return "80000C 0666";
                case 'G':return "817030010A2C6C8A8747";
                case 'H':return "000C 0686 808C";
                case 'I':return "404C";
                case 'J':return "80896C2C09";
                case 'K':return "000C 0880 368C";
                case 'L':return "000C8C";
                case 'M':return "0C0047808C";
                case 'N':return "0C008C80";
                case 'O':return "203060828A6C2C0A0220";
                case 'P':return "0C006082856707";
                case 'R':return "0C006082856606 468C";
                case 'S':return "82602002042666888A6C2C0A";
                case 'T':return "0080 404C";
                case 'U':return "00092C6C8980";
                case 'V':return "004C80";
                case 'W':return "001C457C80";
                case 'X':return "008C 0C80";
                case 'Y':return "004680 464C";
                case 'Z':return "00800C8C";
                case '1':return "13404C 1C7C";
                case '2':return "03206082840C8C";
                case '3':return "00804676888A6C2C0B";
                case '4':return "606C 600888";
                case '5':return "80000565888A6C2C0B";
                case '6':return "7020030A2C6C8A886606";
                case '7':return "00802C";
                case '8':return "2666858260200204260A2C6C8A8866";
                case '9':return "828A6C2C 6707040220608267";
                case '0':return "2060828A6C2C0A0220";
            }
            return "";
        }
        static void Letters(string word,V p,float size,int color,int tag,float tracking=.96f,bool vertical=false){
            int Num(char c)=>c<='9'?c-'0':c-'A'+10;
            for(int i=0;i<word.Length;i++){
                V at=p-(vertical?Y:X)*((i-(word.Length-1)*.5f)*size*tracking);
                foreach(string stroke in Glyph(word[i]).Split(' ')){
                    V point=at;
                    for(int j=0;j+1<stroke.Length;j+=2){
                        var prev=point;
                        point=at+size*(X*(4-Num(stroke[j]))+Y*(6-Num(stroke[j+1])))/12;
                        if(j>0&&prev!=point)Tube(prev,point,size*.048f,color,tag,8,-1,true);
                    }
                }
            }
        }
        // Deliberately split real glazing from the opaque frame. A layered
        // interior remains visible and the window survey sees individual sheets.
        static void Glaze(string id,float x,float y,float z,float yaw,int bays,float w,float h,int floors,float step,bool school,float start=0){
            Material old=mat;mat=lens;
            Begin(id+" glass",x,y,z,yaw);
            for(int j=0;j<floors;j++)for(int i=0;i<bays;i++){
                float l=-w*.5f+i*w/bays,r=l+w/bays;
                float bottom=start+j*step;
                Quad(P3(l,bottom,0),P3(r,bottom,0),P3(r,bottom+h,0),P3(l,bottom+h,0),school?0x79a39f:0x509092,school?clear:glazing);
            }
            Finish(false);mat=old;
        }
        static void Joinery(float w,float bottom,float h,int bays,int frame,int tag,float depth=0,bool transom=true){
            for(int j=0;j<=bays;j++){
                float x=w*(j/(float)bays-.5f);
                B(x,bottom+h*.5f,depth,.064f,h,.127f,frame,tag);
                B(x,bottom+h*.5f,depth+.073f,.026f,h,.026f,Tone(frame,1.24f),tag);
            }
            B(0,bottom,depth,w+.082f,.109f,.202f,frame,tag);
            B(0,bottom+h,depth,w+.082f,.112f,.167f,frame,tag);
            if(transom)B(0,bottom+.774f*h,depth-.03f,w,.059f,.129f,frame,tag);
        }
        static void Pendant(V at,float drop,bool square){
            var tip=at-Y*drop;
            Tube(at,tip,.014f,jet,iron);
            Tube(tip,tip-Y*.108f,.082f,jet,iron,14);
            if(square)B(tip.x,tip.y-.13f,tip.z,1.41f,.086f,.294f,0xffebc4,bulb);
            else{
                Pod(tip-Y*.215f,.165f,.169f,.165f,light,burn,14);
                Tube(tip-Y*.1f,tip-Y*.044f,.24f,brass,steel,24,.108f,true);
            }
        }
        static void Grove(V baseAt,float h,bool tall,int leaves){
            V fork=baseAt+P3(.13f,h*.52f,-.15f);
            Tube(baseAt,fork,.156f,0x594836,142,11,.084f);
            for(int j=0;j<14;j++){
                float a=j*2.4f;
                V center=fork+P3(Cos(a),0,Sin(a))*(h*(tall?.108f:.23f)*(1-j*.044f))+Y*h*(.04f+j*.031f);
                Tube(fork-Y*(.31f+j*.084f),center,.054f,0x61503a,142,7,.019f);
                float r=(tall?.116f:.17f)*h;
                Bush(center,new V(r,r*(tall?1.49f:.7f),r),Tone(leaves,R(.78f,1.18f)),55,.89f);
            }
        }
        static void Verge(int s,float width,int colour,int tag){
            V a=P(s*(3.02f+width*.5f),-15,-.088f),b=P(s*(3.02f+width*.5f),52,-.088f);
            Box((a+b)*.5f,X*(width*.5f),Y*.081f,(b-a)*.5f,colour,tag);
        }
        static void Fence(bool school){
            float top=G(52);
            int tag=school?iron:steel,c=school?soot:0x44585f;
            B(0,top-.17f,52.047f,38,.45f,.5f,school?creamWhite:chalk,school?render:stone);
            for(int j=-11;j<=11;j++){
                float x=j*1.69f;
                B(x,top+.543f,52,.056f,.98f,.081f,c,tag);
                B(x,top+.111f,52,.125f,.104f,.15f,c,tag);
            }
            for(int i=0;i<3;i++)Strut(P3(-19,top+.296f+i*.246f,52),P3(19,top+.296f+i*.246f,52),.018f,c,tag);
            Strut(P3(-19,top+1.006f,52),P3(19,top+1.006f,52),.052f,school?soot:cocoa,school?iron:wood);
        }
    }
}
