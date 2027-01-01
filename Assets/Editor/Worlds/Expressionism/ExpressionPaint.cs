using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using Q=UnityEngine.Vector2;
public static partial class BuildLane {
    static partial class Expressionism {
        // Layout in metres on the inclined floor. One ink mask spans the
        // shared paving, so no raised decals, depth bias or extra colliders.
        const int W=768,H=4096;
        static readonly float[] lamps={-9.2f,1.19f,9.93f,17.68f,27.04f,34.38f,42.27f,49.24f};
        static readonly float[] trees={-5.01f,7.38f,20.46f,24.68f,36.81f,44.96f};
        static void PaintStones(Material skin){
            var seed=Random.state;
            Random.InitState(1920);
            var bytes=new byte[W*H];
            for(int i=0;i<bytes.Length;i++)bytes[i]=181;
            Q Pixel(Q p)=>new Q((p.x+6)*W/12,(p.y+16)*H/70);
            void Cut(int gray,Q a,Q b,Q c){
                a=Pixel(a);b=Pixel(b);c=Pixel(c);
                int first=Max(0,FloorToInt(Min(a.y,Min(b.y,c.y))));
                int last=Min(H,CeilToInt(Max(a.y,Max(b.y,c.y))));
                for(int y=first;y<last;y++){
                    float left=W,right=0,s=y+.5f;
                    void Side(Q p,Q q){
                        if((p.y>s)==(q.y>s))return;
                        float x=p.x+(q.x-p.x)*(s-p.y)/(q.y-p.y);
                        left=Min(left,x);right=Max(right,x);
                    }
                    Side(a,b);Side(b,c);Side(c,a);
                    int end=Min(W,RoundToInt(right));
                    for(int x=Max(0,RoundToInt(left));x<end;x++)bytes[y*W+x]=(byte)gray;
                }
            }
            void Stripe(int gray,Q p,Q q,float a,float b){
                Q v=new Q(p.y-q.y,q.x-p.x).normalized;
                Cut(gray,p-v*a,p+v*a,q+v*b);Cut(gray,p-v*a,q+v*b,q-v*b);
            }
            for(int i=0;i<16;i++){
                int s=i%2==0?-1:1;
                float z=-16.3f+4.5f*i;
                Q p=new Q(s*5.4f,z-2.8f),q=new Q(-s*R(.14f,2.96f),z+R(.3f,4.41f));
                int ink=Pick(39,27,62,47);
                Cut(ink,p,q,p+new Q(0,7.84f));
                Cut(ink+27,p+Q.up*3.24f,q+new Q(.72f*s,1.52f),p+Q.up*7.79f);
                Stripe(227,p+Q.up*7.15f,q+Q.up*1.32f,.49f,.003f);
                for(int j=0;j<12;j++){
                    Q tip=Q.Lerp(p,q,R(.29f,.99f))+Q.up*R(-.39f,.6f);
                    Stripe(Pick(46,84,136,212),p+Q.up*R(-.1f,.8f),tip,R(.011f,.067f),.004f);
                }
            }
            for(int j=0;j<lamps.Length;j++){
                int s=(j%2==0?1:-1);
                Q a=new Q(s*2.94f,lamps[j]),b=a+new Q(-s*3.87f,j%3==0?2.8f:-1.91f);
                Q c=b+new Q(-s*1.17f,.35f);
                Stripe(23,a,b,.193f,.059f);Stripe(23,b,c,.059f,.107f);
                Q tip=c+new Q(-s*.85f,.1f);
                Stripe(28,c,tip,.314f,.459f);Stripe(26,tip,tip+new Q(-s*.59f,.23f),.54f,.003f);
                Stripe(150,c,tip,.036f,.16f);
            }
            for(int i=0;i<trees.Length;i++){
                int s=i%2==0?-1:1;
                Q a=new Q(s*3.46f,trees[i]),b=a+new Q(-s*2.11f,-.3f),c=b+new Q(-s*1.08f,2.49f);
                Stripe(22,a,b,.557f,.224f);Stripe(22,b,c,.23f,.177f);
                for(int j=0;j<6;j++){
                    Q p=Q.Lerp(b,c,R(.18f,1)),q=p+new Q(R(-2.3f,1.89f),R(.28f,1.3f));
                    Stripe(24,p,q,.088f,.042f);
                    Stripe(24,q,q+new Q(R(-.83f,.69f),R(.31f,1.82f)),.053f,.002f);
                }
            }
            var tex=new Texture2D(W,H,TextureFormat.R8,true,true){name="Woodcut paving",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=6};
            tex.SetPixelData(bytes,0);tex.Apply(true,false);
            if(!studyOnly){
                const string path="Assets/Street/Woodcut paving.asset";
                var old=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if(old){EditorUtility.CopySerialized(tex,old);Object.DestroyImmediate(tex);tex=old;}
                else AssetDatabase.CreateAsset(tex,path);
            }
            skin.SetTexture("_Cuts",tex);
            if(!studyOnly)EditorUtility.SetDirty(skin);
            Random.state=seed;
        }
    }
}
