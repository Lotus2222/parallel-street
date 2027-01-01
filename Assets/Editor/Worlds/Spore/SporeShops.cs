using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
 static partial class Trio {
  public static partial class Spore {
    // Shops are addressed in local lot space. +Z faces the street and +X is
    // left when seen from outside. Every sign uses the same handmade type plate.
    static void Ink(V p,V across,V up,int word,int colour){
        int i=pts.Count;
        void Glyph(float u,float v){
            Pt(p+across*(u-.5f)+up*(v-.5f),V.Cross(up,across).normalized,colour,1180);
            ids[pts.Count-1]=new Vector2(1180+((word%2)*.5f+.005f+u*.49f)*.25f,1-((word/2)+.964f-.928f*v)/16f);
        }
        Glyph(0,0);Glyph(1,0);Glyph(1,1);Glyph(0,1);
        Tri(i,i+2,i+1);Tri(i,i+3,i+2);
    }
    static V Ray2(float t)=>sx*Cos(t)+sy*Sin(t);
    static void Record(V p,float r,int c,bool sun){
        Tube(p,p+sz*.012f,r,sun?0xe4442f:0x1f1c2b,1162,32,-1,true);
        p+=sz*.014f;
        Tube(p,p+sz*.005f,r*.39f,c,1161,24,-1,true);
        for(int j=0;j<18;j++){
            float a=j*2*PI/18;
            var ray=Ray2(a);
            if(sun)Face(p+Ray2(a-.116f)*r*.38f,p+ray*r*.96f,p+Ray2(a+.116f)*r*.38f,0xffd861,1165);
            else if((j>4&&j<8)||(j>13&&j<16))
                Face(p+Ray2(a-.08f)*r*.93f,p+ray*r*.46f,p+Ray2(a+.08f)*r*.91f,0x413945,1162);
        }
        Tube(p,p+sz*.013f,r*.06f,0xfad99b,1161,7,-1,true);
    }
    static void Posters(V p,float w,int j){
        int[] colours={0xe54e2d,0x355d98,0xe6a123,0xb93e70,0x457459};
        int c=colours[j%5],d=j%3==1?0xffd553:0xffe4ac;
        B(p.x,p.y,p.z,w,w*1.47f,.033f,d,1165);
        B(p.x,p.y,p.z+.021f,w*.938f,w*1.41f,.012f,c,1165);
        p+=sz*.037f;
        Ink(p+sy*(.532f*w),-sx*w*.84f,sy*.212f*w,(j%4==0?22:j%4==1?23:j%4==2?30:21),d);
        Ink(p-sy*(.534f*w),-sx*w*.79f,sy*.159f*w,(j%4==0?28:j%4==1?24:j%4==2?31:25),d);
        if(j%3==0){
            for(int i=0;i<24;i++)Tube(p+Ray2(i*PI/12)*w*.33f,p+Ray2((i+1)*PI/12)*w*.33f,w*.022f,d,1165,4);
            Tube(p+sy*w*.32f,p-sy*w*.32f,w*.024f,d,1165,5);
            for(int s=-1;s<=1;s+=2)Tube(p,p+new V(s*.24f,-.23f,0)*w,w*.022f,d,1165,5);
        }else Record(p,w*.372f,colours[(j+2)%5],j%2==1);
    }
    static void Market(int side,int id,float z,float w,float x){
        var rnd=Random.state;
        Random.InitState(1967+side*400+id);
        int h=id+(side>0?5:0);
        int[] trims={0x395b4b,0x173b48,0x723a29,0x325a5d,0xc48237,0x15483c,0x375741,0x29222b,0x723c39,0x2a685c};
        int[] inks={0xeee1ac,0xffbf4c,0xffdfa3,0xffc778,0x483524,0xff8e48,0xffe7ad,0xffcf68,0xffdaa8,0xffce6a};
        int[] flags={16,17,18,29,24,19,26,21,20,30};
        const int soot=0x1d2427,clay=0x954f35,milk=0xf0dbad;
        int trim=trims[h],gold=inks[h];
        float r=w*.5f;
        Lot("Spore - South Village "+h,side,z,x);
        VillageUpper(side,id,w);
        bool flat=h==6||h==0||h==3;
        float baseY=h==6?.79f:h==7?-.28f:.19f;
        // Brownstone, fascia, pier and recessed doors.
        B(0,1.28f,-3.98f,w,4.58f,6.12f,clay,1160);
        B(0,3.32f,-.422f,w,.5f,1.13f,trim,1163);
        B(0,3.53f,.108f,w+.08f,.114f,.39f,0xb79873,1161);
        B(0,baseY-.555f,-.13f,w,1.1f,.85f,0x887762,1161);
        if(h==7)Ink(new V(0,2.43f,-.105f),-sx*1.49f,sy*.17f,11,0xffcb66);
        if(h==1)Ink(new V(0,2.29f,-.234f),-sx*1.346f,sy*.137f,10,0xffcd82);
        for(int s=-1;s<=1;s+=2){
            B(s*(r-.184f),1.3f,-.37f,.37f,4.11f,1.16f,clay,1160);
            B(s*(r-.191f),.32f,.229f,.406f,.98f,.192f,0x887b70,1161);
            B(s*.892f,1.49f,-.235f,.163f,3.21f,.85f,trim,1163);
            B(s*.751f,1.5f,-.338f,.11f,3.14f,.2f,0x70442d,1163);
            B(s*.373f,baseY+1.145f,-.43f,.743f,2.29f,.116f,trim,1163);
            B(s*.37f,baseY+1.33f,-.369f,.539f,1.534f,.039f,0x2c4846,144);
            B(s*.37f,baseY+.31f,-.315f,.511f,.31f,.056f,0x785744,1163);
            Tube(new V(s*.109f,baseY+.81f,-.28f),new V(s*.109f,baseY+1.24f,-.28f),.029f,0xdaa848,1123);
            B(s*.33f,baseY+1.55f,-.346f,.647f,.038f,.055f,trim,1163);
            float mw=r-1.36f,cx=s*(.99f+mw*.5f);
            B(cx,.19f,-.374f,mw,1.15f,1.1f,flat?clay:trim,flat?1160:1163);
            B(cx,.778f,.028f,mw,.133f,.45f,milk,1161);
            B(cx,1.854f,-.73f,mw,2.02f,.052f,flat?0x19252b:0x483124,flat?144:1163);
            int count=Max(2,RoundToInt(mw/.87f));
            for(int j=0;j<=count;j++){
                float xx=cx+mw*(j/(float)count-.5f);
                B(xx,1.93f,.006f,.065f,2.26f,.116f,trim,1163);
                if(j==count)continue;
                float u=xx+.5f*mw/count;
                B(u,2.433f,-.244f,.42f,.05f,.58f,0xe4ab65,1114);
                if(flat){
                    B(u,1.782f,-.168f,mw/count-.07f,1.78f,.052f,0x1e3c3c,144);
                    B(u,1.76f,-.113f,.041f,1.83f,.036f,milk,1163);
                }
            }
            B(cx,1.886f,.018f,mw,.06f,.091f,trim,1163);
            B(cx,2.343f,.019f,mw,.049f,.093f,trim,1163);
            if(!flat){
                for(int row=0;row<2;row++){
                    B(cx,.861f+.77f*row,-.279f,mw,.049f,.51f,0x97532f,1163);
                    int n=Max(1,FloorToInt(mw/.53f));
                    for(int i=0;i<n;i++){
                        V p=new V(cx+((i+.5f)/n-.5f)*mw,1.054f+row*.76f,-.21f);
                        if(h==1){
                            int col=Pick(0xd56032,0xd99848,0xa12724,0x34928b,0xe4c276,0x805797);
                            B(p.x,p.y,p.z,.425f,.425f,.024f,col,1165);
                            Record(p+sz*.018f,.193f,0xf78732,false);
                        }else if(row==1||h==7)Posters(p+sy*.108f,.392f,h+i+row);
                        else {
                            for(int t=-2;t<=2;t++){
                                float a=R(.184f,.372f);
                                B(p.x+t*.075f,.89f+.5f*a,p.z,.068f,a,.22f,Pick(0xc3a365,0xbb5532,0x3a6553,0xbd772d),1163);
                            }
                        }
                    }
                }
            }
            if(s==1||h==6)Posters(new V(s*(r-.24f),1.54f,.228f),.455f,h);
        }
        // Sealed basement entrance. The steps and ironwork run around the cellar cut.
        if(h==6||h==0||h==7){
            int count=h==6?5:3;
            for(int j=0;j<count;j++){
                float y=baseY*(1-j/(float)count);
                B(0,y-.314f,.136f+j*.281f,1.83f,.621f,1.153f,0x896c58,1161);
            }
            for(int s=-1;s<=1;s+=2){
                V a=new V(.94f*s,baseY+.91f,.202f),b=new V(.94f*s,.84f,count*.281f+.53f);
                Tube(a,b,.04f,soot,1162,9);
                for(int j=0;j<=12;j++){
                    V t=V.Lerp(a,b,j/12f);
                    Tube(t-sy*.969f,t,j%4==0?.031f:.017f,soot,1162,6);
                }
            }
        }else B(0,.038f,.04f,1.875f,.279f,1.49f,0x88765d,1161);
        if(h==6){
            B(0,3.206f,.194f,.636f,.486f,.148f,0x152d28,1163);
            Ink(new V(0,3.205f,.276f),-sx*.45f,sy*.306f,15,0xffdf88);
            for(int s=-1;s<=1;s+=2){
                V a=new V(s*1.133f,2.29f,.341f);
                Tube(a-sy*.19f,a+sy*.19f,.14f,0xffc063,1114,9,.118f,true);
                Tube(a+sy*.19f,a+sy*.32f,.186f,0x563328,1162,9,.044f,true);
            }
        }else{
            B(0,2.959f,.174f,w-.12f,.724f,.182f,trim,1163);
            for(int q=-1;q<=1;q+=2)B(0,2.96f+q*.325f,.275f,w-.16f,.034f,.04f,gold,1123);
            Ink(new V(0,2.96f,.278f),-sx*Min(w-.59f,h==2?4.2f:6.47f),sy*.472f,h,gold);
        }
        if(!flat&&h!=7){
            int shade=h==1?0xbc4625:h==2?0x8b3526:h==4?0x367758:0xbb802b;
            int pieces=RoundToInt(w/.34f);
            for(int j=0;j<pieces;j++){
                float u=j*w/pieces-r,v=u+w/pieces;
                int col=j%2==0?shade:0xe4c791;
                V a=new V(u,2.628f,.185f),b=new V(u,2.292f,1.241f),dx=sx*(v-u);
                Quad(a,a+dx,b+dx,b,col,1165);
                Quad(b,b-sy*.178f,b+dx-sy*.178f,b+dx,col,1165);
                for(int k=0;k<6;k++)Face(b-sy*.171f+dx*.5f,b-sy*.17f+dx*.5f+Ray2(PI+k*PI/6)*.154f,b-sy*.17f+dx*.5f+Ray2(PI+(k+1)*PI/6)*.154f,col,1165);
            }
        }
        // Projecting enamel lightboxes, on both faces so they work on the return walk.
        float post=(r-.38f)*side;
        B(post,3.92f,1.01f,.075f,.084f,2,soot,1162);
        B(post,3.37f,1.396f,.167f,.905f,1.286f,trim,1163);
        for(int q=-1;q<=1;q+=2){
            var p=new V(post+.089f*q,3.396f,1.396f);
            Ink(p,sz*1.066f*q,sy*.425f,h==6?24:flags[h],gold);
            for(int j=-4;j<=4;j++){
                for(int l=-1;l<=1;l+=2){
                    var tip=p+sy*(l*.35f)+sz*(j*.14f);
                    Tube(tip,tip+sx*q*.016f,.022f,0xffb151,1114,6,-1,true);
                }
            }
        }
        Finish();
        if(h==2){
            Lot("Spore - folk cafe",side,z,x);
            CafeProps();Finish();
        }
        Lot("Spore Choir - Dream facade "+h,side,z,x);
        Fable(side,id,w);Finish();
        Random.state=rnd;
    }
  }
 }
}