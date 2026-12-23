using UnityEngine;

// One modal settings page. The views are sampled in a single frame
// from the same eye position. Choosing a card never moves the controller.
public partial class Walk
{
    bool settingsOpen;
    int selected;
    int mouseDown=-1;
    readonly RenderTexture[] views=new RenderTexture[worldNames.Length];
    RenderTexture backdrop;
    Font labels;
    public Material menuInk;
    int frameWidth,frameHeight;
    Texture2D fade;
    static readonly string[] worldNames={"午后","粗野派","苏维埃波","赛博朋克","墨西哥现代主义","蒸汽朋克","复古未来主义","Neo-Aero 新古早","砼核","巴洛克主义","装饰艺术","包豪斯","怀旧核","梦核","代谢派","太阳朋克","哥布林核","法国新浪潮","深井城"};
    static readonly float[] levels={7,17,24,12};
    static readonly Color amber=new Color32(255,205,135,255);
    static readonly Color ivory=new Color32(250,248,242,255);
    static readonly Color ashText=new Color32(197,200,204,255);
    static readonly Color ink=new Color32(24,26,31,255);
    float hintEnd=5.5f;
    static void ToggleScreen(){
        Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
    }
    void OpenSettings(){
        if(settingsOpen)return;
        ResetTravel();
        if(falling)FinishFall();
        int here=World;
        selected=here==Unlisted?returnTo:here;mouseDown=-1;hintEnd=0;
        frameWidth=Screen.width;frameHeight=Screen.height;
        var previous=eye.targetTexture;
        var active=RenderTexture.active;
        var origin=eye.transform.localPosition;
        var lens=eye.fieldOfView;
        try{
            // The menu keeps a little context around a tightly zoomed view.
            eye.fieldOfView=Mathf.Max(steam?59:patio?78:rain?75:48,lens);
            for(int i=0;i<Worlds;i++){
                ShowWorld(i+1);
                eye.transform.localPosition=origin+(Arrival(i+1)-transform.position);
                var image=RenderTexture.GetTemporary(512,288,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
                views[i]=image;
                image.filterMode=FilterMode.Bilinear;
                eye.targetTexture=image;
                eye.Render();
            }
            var half=RenderTexture.GetTemporary(224,126,0);
            half.filterMode=FilterMode.Bilinear;
            backdrop=RenderTexture.GetTemporary(56,32,0);
            backdrop.filterMode=FilterMode.Bilinear;
            Graphics.Blit(views[selected-1],half);
            Graphics.Blit(half,backdrop);
            RenderTexture.ReleaseTemporary(half);
        }finally{
            eye.targetTexture=previous;
            RenderTexture.active=active;
            eye.transform.localPosition=origin;
            eye.fieldOfView=lens;
            ShowWorld(here);Physics.SyncTransforms();
        }
        settingsOpen=true;
        if(!proof)Lock(false);
    }
    void ReleaseViews(){
        for(int i=0;i<views.Length;i++){
            if(views[i])RenderTexture.ReleaseTemporary(views[i]);
            views[i]=null;
        }
        if(backdrop)RenderTexture.ReleaseTemporary(backdrop);
        backdrop=null;
    }
    void CloseSettings(bool travel){
        if(!settingsOpen)return;
        if(travel)Switch(selected);
        sound.Save();mouseDown=-1;settingsOpen=false;
        ReleaseViews();
        if(!proof)Lock(true);
    }
    void OnDestroy(){
        ReleaseTape();
        ReleaseViews();
        if(labels)Destroy(labels);
        if(fade)Destroy(fade);
    }
    const int airBar=25,footBar=26;
    const int audioButton=21,screenButton=22,backButton=23,goButton=24;
    Rect Zone(int id){
        if(id==airBar||id==footBar)return new Rect(id==airBar?350:612,2,126,42);
        if(id==audioButton)return new Rect(820,0,122,46);
        if(id==screenButton)return new Rect(954,0,126,46);
        if(id==backButton)return new Rect(735,511,126,60);
        if(id==goButton)return new Rect(880,511,200,60);
        if(id>Worlds)return Rect.zero;
        if(Worlds>12){
            int row=MenuRow(id);
            float pitch=1098f/RowSize(row);
            return new Rect((id-1-row*6)*pitch,125+row*128,pitch-18,108);
        }
        if(baroque)return new Rect((id-1)%4*275,129+(id-1)/4*125,255,108);
        if(steam){
            int across=(Worlds+1)/2;
            bool second=id>across;
            float pitch=1104f/(second?Worlds-across:across);
            return new Rect(((id-1)%across)*pitch,second?330:151,pitch-24,157);
        }
        float slot=1104f/Worlds;
        if(patio)return new Rect((id-1)*slot,180,slot-24,244);
        return new Rect((id-1)*slot,rain?173:159,slot-24,rain?278:306);
    }
    int PickZone(Vector2 p){
        for(int id=1;id<=footBar;id++)if(Zone(id).Contains(p))return id;
        return -1;
    }
    void Press(int id){
        if(id>=1&&id<=Worlds)selected=id;
        else if(id==backButton)CloseSettings(false);
        else if(id==goButton)CloseSettings(true);
        else if(id==audioButton)sound.ToggleMute();
        else if(id==screenButton)ToggleScreen();
    }
    float Scale=>Mathf.Min(frameWidth/1344f,frameHeight/756f);
    Vector2 Corner=>new Vector2(frameWidth*.5f-540*Scale,frameHeight*.5f-286*Scale);
    Vector2 Pointer{
        get{
            var m=Input.mousePosition;
            var p=new Vector2(m.x*frameWidth/Screen.width,(Screen.height-m.y)*frameHeight/Screen.height);
            return (p-Corner)/Scale;
        }
    }
    // The third row holds the complete Ctrl key bank.
    static int MenuRow(int id)=>Mathf.Min((id-1)/6,2);
    int RowSize(int row)=>row==2?Worlds-12:6;
    int VerticalCard(int id,int direction){
        int row=(MenuRow(id)+direction+3)%3;
        int first=row*6+1,n=RowSize(row);
        return first+Mathf.Clamp(Mathf.FloorToInt(Zone(id).center.x*n/1098f),0,n-1);
    }
    void SettingsKeys(){
        if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))selected=(selected+Worlds-2)%Worlds+1;
        if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)||(Input.GetKeyDown(KeyCode.Tab)&&!TabTravelLocked))selected=selected%Worlds+1;
        if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.DownArrow)){
            int dir=Input.GetKeyDown(KeyCode.UpArrow)?-1:1;
            if(Worlds>12)selected=VerticalCard(selected,dir);
            else if(baroque)selected=(selected-1+Worlds+dir*4)%Worlds+1;
            else if(steam){
                Rect from=Zone(selected);
                float distance=float.MaxValue;
                for(int j=1;j<=Worlds;j++){
                    Rect to=Zone(j);
                    float dx=Mathf.Abs(to.center.x-from.center.x);
                    if(to.y!=from.y&&dx<distance){distance=dx;selected=j;}
                }
            }else selected=Input.GetKeyDown(KeyCode.UpArrow)?(selected+Worlds-2)%Worlds+1:selected%Worlds+1;
        }
        int shortcut=Shortcut();if(shortcut!=0)selected=shortcut;
        if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){Press(goButton);return;}
        if(Input.GetMouseButtonDown(0))mouseDown=PickZone(Pointer);
        if(mouseDown==airBar||mouseDown==footBar){
            Slide(mouseDown,Pointer.x);
            if(Input.GetMouseButtonUp(0)){sound.Save();mouseDown=-1;}
            return;
        }
        if(Input.GetMouseButtonUp(0)){
            int release=PickZone(Pointer);
            if(release==mouseDown)Press(release);
            mouseDown=-1;
        }
    }

    void LoadType(){
        if(labels)return;
        labels=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei UI","Microsoft YaHei","DengXian","SimHei","Noto Sans CJK SC"},32);
        fade=new Texture2D(1,128,TextureFormat.RGBA32,false);
        fade.wrapMode=TextureWrapMode.Clamp;fade.filterMode=FilterMode.Bilinear;
        for(int i=0;i<128;i++){
            float v=i/127f;
            fade.SetPixel(0,i,new Color(.028f,.043f,.083f,.92f*Mathf.Pow(1-v,steam?2.54f:3.3f)+.38f*Mathf.Pow(v,7)));
        }
        fade.Apply(false,true);
    }
    Rect Pixels(Rect r){
        Vector2 origin=Corner;float s=Scale;
        return Rect.MinMaxRect(Mathf.Round(origin.x+r.xMin*s),Mathf.Round(origin.y+r.yMin*s),
            Mathf.Round(origin.x+r.xMax*s),Mathf.Round(origin.y+r.yMax*s));
    }
    static Color Tint(Color c,float a)=>new Color(c.r,c.g,c.b,a);
    void BeginInk(Texture image,Color tint,bool glyph=false){
        menuInk.mainTexture=image;
        menuInk.SetFloat("_Glyph",glyph?1:0);
        menuInk.SetPass(0);
        GL.Begin(GL.QUADS);GL.Color(tint);
    }
    static void Pen(Vector2 uv,float x,float y){GL.TexCoord2(uv.x,uv.y);GL.Vertex3(x,y,0);}
    void Print(Rect r,Texture tex,Color color,bool crop=false){
        Vector2 lo=Vector2.zero,hi=Vector2.one;
        if(crop){
            float aspect=r.width*tex.height/(r.height*tex.width);
            lo=new Vector2(Mathf.Max(0,.5f-.5f*aspect),Mathf.Max(0,.5f-.5f/aspect));
            hi=Vector2.one-lo;
        }
        BeginInk(tex,color);
        Pen(new Vector2(lo.x,hi.y),r.x,r.y);Pen(hi,r.xMax,r.y);
        Pen(new Vector2(hi.x,lo.y),r.xMax,r.yMax);Pen(lo,r.x,r.yMax);
        GL.End();
    }
    void Fill(Rect r,Color c)=>Print(Pixels(r),Texture2D.whiteTexture,c);
    void Frame(Rect r,Color c,float t){
        r=Pixels(r);t=Mathf.Max(1,Mathf.Round(t*Scale));
        var white=Texture2D.whiteTexture;
        Print(new Rect(r.x,r.y,r.width,t),white,c);Print(new Rect(r.x,r.yMax-t,r.width,t),white,c);
        Print(new Rect(r.x,r.y+t,t,r.height-2*t),white,c);Print(new Rect(r.xMax-t,r.y+t,t,r.height-2*t),white,c);
    }
    void Label(Rect r,string words,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool strong=false){
        int px=Mathf.Max(10,Mathf.RoundToInt(size*Scale));
        FontStyle style=strong?FontStyle.Bold:FontStyle.Normal;
        labels.RequestCharactersInTexture(words,px,style);
        var box=Pixels(r);
        int w=0;
        foreach(char ch in words)if(labels.GetCharacterInfo(ch,out var glyph,px,style))w+=glyph.advance;
        float x=Mathf.Round(align==TextAnchor.MiddleRight?box.xMax-w:align==TextAnchor.MiddleCenter?box.center.x-w*.5f:box.x);
        float y=Mathf.Round(box.center.y+.368f*px);
        BeginInk(labels.material.mainTexture,color,true);
        foreach(char ch in words){
            if(!labels.GetCharacterInfo(ch,out var g,px,style))continue;
            Pen(g.uvTopLeft,x+g.minX,y-g.maxY);Pen(g.uvTopRight,x+g.maxX,y-g.maxY);
            Pen(g.uvBottomRight,x+g.maxX,y-g.minY);Pen(g.uvBottomLeft,x+g.minX,y-g.minY);
            x+=g.advance;
        }
        GL.End();
    }
    void Line(float x,float y,float length,float angle,float thickness,Color col){
        float t=angle*Mathf.Deg2Rad;
        Vector2 u=new Vector2(Mathf.Cos(t),Mathf.Sin(t)),v=new Vector2(-u.y,u.x)*(.5f*Scale*thickness);
        Vector2 a=Corner+new Vector2(x,y)*Scale,b=a+u*(length*Scale);
        BeginInk(Texture2D.whiteTexture,col);
        GL.Vertex(a-v);GL.Vertex(b-v);GL.Vertex(b+v);GL.Vertex(a+v);
        GL.End();
    }
    void Key(float x,float y,float w,string key,string action){
        Frame(new Rect(x,y,w,28),Tint(ivory,.43f),1.3f);
        Label(new Rect(x,y,w,27),key,14,ivory,TextAnchor.MiddleCenter);
        Label(new Rect(x+w+10,y-2,99,32),action,16,ashText);
    }
    void Card(int id,bool hovered){
        Rect r=Zone(id);
        bool focus=selected==id;
        var edge=new Rect(r.x-6,r.y-6,r.width+12,r.height+12);
        if(focus||hovered)Frame(edge,focus?amber:Tint(ivory,.71f),focus?3:1.5f);
        Print(Pixels(r),views[id-1],Color.white,true);
        Print(Pixels(r),fade,Color.white);
        if(!hovered&&!focus)Fill(r,Tint(ink,.16f));
        Label(new Rect(r.x+11,r.y+3,60,29),id.ToString("D2"),17,ivory,TextAnchor.MiddleLeft,true);
        if(id==World){
            Rect here=new Rect(r.xMax-95,r.y+6,86,29);
            Fill(here,focus&&patio?amber:Tint(ink,.77f));
            Label(here,"当前世界",14,focus&&patio?ink:ivory,TextAnchor.MiddleCenter);
        }
        Label(new Rect(r.x+(Worlds>12?11:patio?16:23),r.yMax-(Worlds>12?46:baroque?48:patio?59:68),r.width-22,48),worldNames[id-1],Worlds>12?18:baroque?20:patio?22:27,ivory,TextAnchor.MiddleLeft,true);
        if(focus&&(!patio||id!=World)){
            float x=r.xMax-(patio?44:51),y=patio?r.y+6:r.yMax-56;
            Fill(new Rect(x,y,28,28),amber);
            Line(x+6,y+14,8,45,2.8f,ink);Line(x+11,y+19,15,-47,2.8f,ink);
        }
    }
    void Slide(int id,float x){
        Rect a=Zone(id);
        float u=Mathf.InverseLerp(a.xMin+4,a.xMax-4,x);
        sound.SetLevel(id==airBar,Mathf.Round(u*100)/100);
    }
    void VolumeBar(int id,string title,float level,int hot){
        Rect r=Zone(id);
        var tint=sound.Muted?ashText:amber;
        float w=r.width-8,x=r.x+4,h=(hot==id||mouseDown==id)?7:5;
        Label(new Rect(r.x-56,0,56,46),title,16,ivory);
        Fill(new Rect(x,21,w,4),Tint(ashText,.38f));
        Fill(new Rect(x,21,w*level,4),tint);
        Fill(new Rect(x+w*level-h*.5f,15,h,16),tint);
        Label(new Rect(r.xMax+8,0,44,46),Mathf.RoundToInt(100*level)+"%",15,ashText);
    }
    void Switches(int hot){
        VolumeBar(airBar,"环境",sound.Air,hot);
        VolumeBar(footBar,"脚步",sound.Steps,hot);
        Rect a=Zone(audioButton),b=Zone(screenButton);
        if(hot==audioButton)Fill(a,Tint(ivory,.1f));
        if(hot==screenButton)Fill(b,Tint(ivory,.1f));
        for(int i=0;i<4;i++){
            float h=sound.Muted?3:levels[i];
            Fill(new Rect(a.x+12+i*5,a.center.y-h*.5f,2.5f,h),sound.Muted?ashText:amber);
        }
        Label(new Rect(a.x+41,0,85,46),sound.Muted?"已静音":"声音开启",17,ivory);
        Fill(new Rect(944,12,1,22),Tint(ivory,.33f));
        for(int i=0;i<4;i++){
            float x=b.x+13+(i%2)*21,y=15+(i/2)*14;
            Fill(new Rect(x-(i%2)*6,y,8,2),ivory);
            Fill(new Rect(x,y-(i/2)*4,2,6),ivory);
        }
        Label(new Rect(b.x+46,0,96,46),Screen.fullScreen?"窗口化":"全屏",17,ivory);
    }
    public void DrawSettings(RenderTexture destination,int width,int heightPixels){
        if(!menuInk||(!settingsOpen&&(proof||!dusk||Time.timeSinceLevelLoad>=hintEnd)))return;
        frameWidth=width;frameHeight=heightPixels;
        LoadType();
        var old=RenderTexture.active;
        RenderTexture.active=destination;
        GL.PushMatrix();
        try{
            GL.LoadPixelMatrix(0,width,heightPixels,0);
            DrawPage();
        }finally{
            GL.PopMatrix();RenderTexture.active=old;
        }
    }
    void DrawPage(){
        if(!settingsOpen){
            float a=Mathf.Clamp01(Mathf.Min(Time.timeSinceLevelLoad*3,(hintEnd-Time.timeSinceLevelLoad)*1.65f));
            Fill(new Rect(401,297,278,42),Tint(ink,.74f*a));
            Label(new Rect(401,297,278,41),"Esc   设置与穿越      /      空格   跳跃",15,Tint(ivory,a),TextAnchor.MiddleCenter);
            return;
        }
        var full=new Rect(0,0,frameWidth,frameHeight);
        Print(full,backdrop,Color.white,true);
        Print(full,Texture2D.whiteTexture,new Color(.045f,.057f,.086f,.798f));
        int hot=proof?-1:PickZone(Pointer);
        for(int i=0;i<3;i++)Line(2+9*i,34,25,-66,4.1f,amber);
        Label(new Rect(48,0,141,46),"平行街道",21,ivory,TextAnchor.MiddleLeft,true);
        Fill(new Rect(158,13,1.25f,21),Tint(ivory,.36f));
        Label(new Rect(182,0,115,46),"设置",19,ashText);
        Switches(hot);
        Fill(new Rect(0,63,1080,1),Tint(ivory,.21f));
        Label(new Rect(0,baroque?69:82,444,49),"世界穿越",baroque?29:34,ivory,TextAnchor.MiddleLeft,true);
        Label(new Rect(372,baroque?76:91,708,38),Worlds>12?"01–12   数字行 1 至 =       13–19   Ctrl + 1 至 7       方向键选择  /  Enter 确认":baroque?"快捷键   1 – 9    0    −    =          方向键选择    /    Enter 确认":"方向键选择    /    Enter 确认",16,ashText,TextAnchor.MiddleRight);
        for(int i=1;i<=Worlds;i++)Card(i,hot==i);
        Key(0,527,55,"空格","跳跃");
        Key(132,527,59,"Shift","加速");
        if(!TabTravelLocked)Key(265,527,46,"Tab","快速穿越");
        Key(TabTravelLocked?265:418,527,33,"R","回到起点");
        var back=Zone(backButton);var go=Zone(goButton);
        if(hot==backButton)Fill(back,Tint(ivory,.105f));
        Label(back,"返回   Esc",17,ivory,TextAnchor.MiddleCenter);
        Fill(go,hot==goButton?new Color32(255,225,179,255):amber);
        Label(new Rect(go.x+29,go.y,129,go.height),selected==World?"继续游戏":"穿越",20,ink,TextAnchor.MiddleLeft,true);
        Line(1023,541,26,0,2.4f,ink);
        Line(1049,541,13,135,2.4f,ink);Line(1049,541,13,-135,2.4f,ink);
    }
}
