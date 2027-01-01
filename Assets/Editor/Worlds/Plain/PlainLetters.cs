using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        // Reading the original bitmap in the editor keeps contour extraction
        // independent of platform texture compression and runtime readability.
        const string alphabet="0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ好学习天向上红星小通知时代银行拉自助存取款福高照工会驿站营业间保险疏开锁修卷帘门下水换打孔管花香鸟语迎新岁日丽风和贺早春大吉利转让电话丰源装饰公司伟五金油漆建材经永顺维机泵焊";
        const string brush="时代银行";
        const int side=128, columns=16;
        static Color32[] outlinePixels;
        static void ReturnEdges(int cell,V corner,V u,V v,V depth,int paintColor){
            if(outlinePixels==null){
                var tex=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
                try{
                    tex.LoadImage(System.IO.File.ReadAllBytes("Assets/Street/PlainType.png"));
                    if(tex.width!=columns*side||tex.height!=tex.width)throw new System.IO.InvalidDataException("PlainType cells");
                    outlinePixels=tex.GetPixels32();
                }finally{Object.DestroyImmediate(tex);}
            }
            int origin=side*(cell%columns+(columns-1-cell/columns)*side*columns);
            int Read(int x,int y)=>outlinePixels[origin+y*side*columns+x].r;
            // March squares in cell-space, then extrude the metal return of
            // each cut letter back to its mounting plate, including counters.
            const int step=2;
            V At(float x,float y)=>corner+u*((x-1.5f)/124)+v*((y-1.5f)/124);
            float Cut(int a,int b)=>step*(115f-a)/(b-a);
            void Join(V a,V b)=>Quad(a,b,b+depth,a+depth,paintColor,Ink);
            for(int y=0;y<side-step;y+=step)for(int x=0;x<side-step;x+=step){
                int a=Read(x,y),b=Read(x+step,y),c=Read(x+step,y+step),d=Read(x,y+step);
                int mask=(a>=115?1:0)|(b>=115?2:0)|(c>=115?4:0)|(d>=115?8:0);
                if(mask==0||mask==15)continue;
                V S()=>At(x+Cut(a,b),y);
                V N()=>At(x+Cut(d,c),y+step);
                V E()=>At(x+step,y+Cut(b,c));
                V W()=>At(x,y+Cut(a,d));
                switch(mask){
                    case 1:case 14: Join(S(),W());break;
                    case 2:case 13: Join(E(),S());break;
                    case 3:case 12: Join(W(),E());break;
                    case 4:case 11: Join(N(),E());break;
                    case 6:case 9: Join(N(),S());break;
                    case 7:case 8: Join(W(),N());break;
                    case 5: Join(S(),W());Join(N(),E());break;
                    case 10: Join(E(),S());Join(W(),N());break;
                }
            }
        }
        static void Letter(string text,V center,V normal,float width,float height,int color,int tag=Ink){
            V u=V.Cross(normal,Y).normalized*width/text.Length;
            V v=Y*height;
            int kind=tag==WhiteLight?1001:tag>=1000?tag:1000;
            bool raised=kind==1002||kind==1004||kind==1005;
            float depth=Min(.071f,height*.077f);
            for(int i=0;i<text.Length;i++){
                if(char.IsWhiteSpace(text[i]))continue;
                int cell=kind==1005?alphabet.Length+brush.IndexOf(text[i]):alphabet.IndexOf(text[i]);
                if(cell<0||(kind==1005&&cell<alphabet.Length))throw new System.Exception("Missing sign glyph "+text[i]);
                V corner=center+u*(i-.5f*text.Length)-v*.5f;
                void Print(V at,int tint,int code){
                    int start=pts.Count;
                    for(int j=0;j<4;j++){
                        int a=j==1||j==2?1:0,b=j<2?0:1;
                        pts.Add(at+u*a+v*b);normals.Add(normal);paint.Add(ColorFor(tint));
                        ids.Add(new Vector2(code+(cell%columns+(2+a*124)/128f)/(2.5f*columns),
                            (columns-1-cell/columns+(2+b*124)/128f)/columns));
                    }
                    Tri(start,start+2,start+1);Tri(start,start+3,start+2);
                }
                if(raised){
                    Print(corner+(u.normalized*.43f-Y*.74f)*depth,0x251c19,1000);
                    ReturnEdges(cell,corner,u,v,normal*depth,Tone(color,kind==1004?.58f:.72f));
                    corner+=normal*depth;
                }
                Print(corner,color,kind);
            }
        }
    }
}