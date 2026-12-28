using UnityEngine;

// A shared modal for the world picker and lens settings. Views are sampled
// from the same eye position. Choosing a card never moves the controller.
public partial class Walk
{
    bool settingsOpen;
    int selected;
    int mouseDown=-1;
    readonly RenderTexture[] views=new RenderTexture[earthCodes.Length];
    RenderTexture backdrop;
    Font labels;
    public Material menuInk;
    int frameWidth,frameHeight;
    const int columns=5;
    int RowCount=>(Worlds+columns-1)/columns;
    float CardHeight=>RowCount>4?107:118;
    float RowPitch=>CardHeight+(RowCount>4?12:14);
    float Footer=>80+RowPitch*RowCount+5;
    float PanelHeight=>Footer+67;
    // Stable public identifiers in Tab order. Asset numbers and travel keys
    // are separate. The hidden address never has a selectable card.
    static readonly string[] earthCodes={
        "earth-14", "earth-317", "earth-1922", "earth-8080", "earth-52",
        "earth-425", "earth-384", "earth-2000", "earth-273", "earth-618",
        "earth-818", "earth-3", "earth-480", "earth-909", "earth-128",
        "earth-365", "earth-67", "earth-24", "earth-8192", "earth-2",
        "earth-451", "earth-156", "earth-0660", "earth-13", "earth-303", "earth-1872",
        "earth-42","earth-108","earth-1920","earth-700",
    };
    const string UnlistedAddress="earth-404";
    static string EarthCode(int slot)=>slot==Unlisted?UnlistedAddress:earthCodes[slot-1];
    string MenuSubtitle=>EarthCode(World);
    static readonly float[] levels={7,17,24,12};
    static readonly Color amber=new Color32(255,216,155,255);
    static readonly Color ivory=new Color32(250,248,242,255);
    static readonly Color ashText=new Color32(215,224,230,255);
    static readonly Color ink=new Color32(24,26,31,255);
    static void ToggleScreen(){
        Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
    }
    void OpenSettings(bool lensOnly=false){
        if(settingsOpen)return;
        ResetTravel();
        if(falling)FinishFall();
        previewVeil=true;PauseSigns();HideVeil();sound.StopPursuit();ClearView();
        int here=World;
        selected=here==Unlisted?returnTo:here;mouseDown=-1;
        frameWidth=Screen.width;frameHeight=Screen.height;
        var previous=eye.targetTexture;
        var active=RenderTexture.active;
        var origin=eye.transform.localPosition;
        var lens=eye.fieldOfView;
        try{
            // The menu keeps a little context around a tightly zoomed view.
            eye.fieldOfView=Mathf.Max(steam?59:patio?78:rain?75:48,lens);
            for(int i=0;i<Worlds;i++){
                if(lensOnly&&i!=selected-1)continue;
                if(!lensOnly){
                    ShowWorld(i+1);
                    eye.transform.localPosition=(onStool&&i+1!=StreetIndex.Haifeng?Vector3.up*height:origin)+(Arrival(i+1)-transform.position);
                }
                var image=RenderTexture.GetTemporary(512,288,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
                views[i]=image;
                image.filterMode=FilterMode.Bilinear;
                eye.targetTexture=image;
                eye.Render();
            }
            // Bake once while opening. All layers sample the same camera framing.
            var scratch=RenderTexture.GetTemporary(256,144,0);
            backdrop=RenderTexture.GetTemporary(256,144,0);
            scratch.filterMode=backdrop.filterMode=FilterMode.Bilinear;
            scratch.wrapMode=backdrop.wrapMode=TextureWrapMode.Clamp;
            try{
                Graphics.Blit(views[selected-1],backdrop);
                for(int i=0;i<3;i++){
                    float step=1.36f+i*1.64f;
                    menuInk.SetVector("_FrostAxis",new Vector4(step/256,0,0,0));
                    Graphics.Blit(backdrop,scratch,menuInk,2);
                    menuInk.SetVector("_FrostAxis",new Vector4(0,step/144,0,0));
                    Graphics.Blit(scratch,backdrop,menuInk,2);
                }
            }finally{RenderTexture.ReleaseTemporary(scratch);}
        }finally{
            eye.targetTexture=previous;
            RenderTexture.active=active;
            eye.transform.localPosition=origin;
            eye.fieldOfView=lens;
            if(!lensOnly){ShowWorld(here);Physics.SyncTransforms();}
            previewVeil=false;
        }
        settingsOpen=true;
        if(!proof)Lock(false);
    }
    void ReleaseViews(){
        ReleaseLens();
        for(int i=0;i<views.Length;i++){
            if(views[i])RenderTexture.ReleaseTemporary(views[i]);
            views[i]=null;
        }
        if(backdrop)RenderTexture.ReleaseTemporary(backdrop);
        backdrop=null;
    }
    void CloseSettings(bool travel){
        if(!settingsOpen)return;
        SaveLens();
        settingsOpen=false;
        if(travel)Switch(selected);
        ResetHands();
        sound.Save();mouseDown=-1;
        ReleaseViews();
        if(!proof)Lock(true);
    }
    void OnDestroy(){
        DisposeCargo();
        wrist?.Dispose();wrist=null;
        CloseVeil();
        ReleaseTape();
        ReleaseViews();
        if(labels)Destroy(labels);
    }
    const int airBar=105,footBar=106,lensButton=107;
    const int audioButton=101,screenButton=102,backButton=103,goButton=104;
    Rect Zone(int id){
        if(id==airBar||id==footBar)return new Rect(id==airBar?521:733,19,101,42);
        if(id==audioButton)return new Rect(913,18,128,44);
        if(id==screenButton)return new Rect(1057,18,114,44);
        if(id==lensButton)return new Rect(649,Footer,179,46);
        if(id==backButton)return new Rect(836,Footer,136,46);
        if(id==goButton)return new Rect(983,Footer,187,46);
        if(id<1||id>Worlds)return Rect.zero;
        return new Rect(30+(id-1)%columns*231,80+MenuRow(id)*RowPitch,216,CardHeight);
    }
    int PickZone(Vector2 p){
        for(int id=1;id<=Worlds;id++)if(Zone(id).Contains(p))return id;
        for(int id=audioButton;id<=lensButton;id++)if(Zone(id).Contains(p))return id;
        return -1;
    }
    void Press(int id){
        if(id>=1&&id<=Worlds)selected=id;
        else if(id==backButton)CloseSettings(false);
        else if(id==goButton)CloseSettings(true);
        else if(id==audioButton)sound.ToggleMute();
        else if(id==screenButton)ToggleScreen();
        else if(id==lensButton)ShowLens(false);
    }
    float Scale=>settingsOpen?Mathf.Min(frameWidth/1328f,frameHeight/(PanelHeight+64)):Mathf.Min(frameWidth/1344f,frameHeight/756f);
    Vector2 Corner=>new Vector2(frameWidth*.5f-(settingsOpen?600:540)*Scale,frameHeight*.5f-(settingsOpen?PanelHeight*.5f:286)*Scale);
    Vector2 Pointer{
        get{
            var m=Input.mousePosition;
            var p=new Vector2(m.x*frameWidth/Screen.width,(Screen.height-m.y)*frameHeight/Screen.height);
            return (p-Corner)/Scale;
        }
    }
    static int MenuRow(int id)=>(id-1)/columns;
    int VerticalCard(int id,int direction){
        int row=MenuRow(id),col=(id-1)%columns;
        // Skip an unoccupied position, keeping the same column on wraparound.
        do{row=(row+direction+RowCount)%RowCount;}while(row*columns+col>=Worlds);
        return row*columns+col+1;
    }
    void SettingsKeys(){
        if(lensPage){LensKeys();return;}
        if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))selected=(selected+Worlds-2)%Worlds+1;
        if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)||(Input.GetKeyDown(KeyCode.Tab)&&!TabTravelLocked))selected=selected%Worlds+1;
        if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.DownArrow)){
            int dir=Input.GetKeyDown(KeyCode.UpArrow)?-1:1;
            selected=VerticalCard(selected,dir);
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
    void Glass(Rect r,float radius,Color colour,int mode=0,float stroke=0,Texture tex=null,Vector4 uv=default,float focus=0,float hover=0){
        Rect box=Pixels(r);
        menuInk.mainTexture=tex?tex:Texture2D.whiteTexture;
        menuInk.SetVector("_Form",new Vector4(box.width,box.height,radius*Scale,Mathf.Max(1,stroke*Scale)));
        menuInk.SetVector("_UvBox",uv==default?new Vector4(0,0,1,1):uv);
        menuInk.SetVector("_Optics",new Vector4(mode,focus,hover,Scale));
        menuInk.SetPass(1);
        GL.Begin(GL.QUADS);GL.Color(colour);
        Pen(Vector2.up,box.x,box.y);Pen(Vector2.one,box.xMax,box.y);
        Pen(Vector2.right,box.xMax,box.yMax);Pen(Vector2.zero,box.x,box.yMax);
        GL.End();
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
    void Key(float x,float w,string key,string action){
        Glass(new Rect(x,Footer+10,w,26),6,Tint(ivory,.12f));
        Label(new Rect(x,Footer+9,w,26),key,14,ivory,TextAnchor.MiddleCenter);
        Label(new Rect(x+w+8,Footer+7,97,32),action,15,ashText);
    }
    static string KeyName(int id)=>id==StreetIndex.Bharata?"Ctrl + '":id==StreetIndex.Expressionism?"Ctrl + ;":id==StreetIndex.Shambhala?"Ctrl + /":id==StreetIndex.Sunshower?"Ctrl + \\":id==StreetIndex.Sunrise?"Ctrl + ]":id==StreetIndex.Futuro?"Ctrl + [":id>12?"Ctrl + "+KeyName(id-12):id==12?"=":id==11?"−":(id%10).ToString();
    void Card(int id,bool hovered){
        Rect r=Zone(id);
        bool focus=selected==id,current=id==World;
        if(focus||hovered){
            float gap=focus?3.7f:2;
            Glass(new Rect(r.x-gap,r.y-gap,r.width+gap*2,r.height+gap*2),12+gap,
                focus?amber:Tint(ivory,.76f),1,focus?2.25f:1.1f);
        }
        Glass(r,12,Color.white,2,1,views[id-1],new Vector4(0,.5f-CardHeight/243f,1,CardHeight/121.5f),focus?1:0,hovered?1:0);
        Label(new Rect(r.x+12,r.yMax-33,r.width-24,32),EarthCode(id),16,focus?amber:ivory,TextAnchor.MiddleLeft,true);
        if(current){
            var here=new Rect(r.x+9,r.y+8,59,23);
            Glass(here,7,new Color(.035f,.058f,.087f,.83f));
            Glass(new Rect(here.x+9,here.y+8.5f,6,6),3,amber);
            Label(new Rect(here.x+20,here.y-1,38,23),"当前",13,ivory,TextAnchor.MiddleCenter);
        }
        if(focus||hovered){
            float w=id>12?65:24;
            var key=new Rect(r.xMax-w-9,r.y+8,w,23);
            Glass(key,7,focus?amber:Tint(ink,.84f));
            Label(new Rect(key.x,key.y-.7f,w,23),KeyName(id),13,focus?ink:ivory,TextAnchor.MiddleCenter,true);
        }
    }
    void Slide(int id,float x){
        Rect a=Zone(id);
        float u=Mathf.InverseLerp(a.xMin+4,a.xMax-4,x);
        sound.SetLevel(id==airBar,Mathf.Round(u*100)/100);
    }
    void VolumeBar(int id,string title,float level,int hot){
        Rect r=Zone(id);
        bool active=hot==id||mouseDown==id;
        Color tone=sound.Muted?Tint(ashText,.64f):ivory;
        float w=r.width-8,x=r.x+4,y=r.center.y,h=active?15:12;
        Label(new Rect(r.x-44,r.y-1,44,r.height),title,15,tone);
        Glass(new Rect(x,y-1.8f,w,3.6f),1.8f,Tint(ashText,.32f));
        if(level>.01f)Glass(new Rect(x,y-1.8f,Mathf.Max(w*level,3.6f),3.6f),1.8f,sound.Muted?ashText:amber);
        Glass(new Rect(x+w*level-h*.5f,y-h*.5f,h,h),h*.5f,active?amber:tone);
        Label(new Rect(r.xMax+11,r.y-1,54,r.height),Mathf.RoundToInt(100*level)+"%",14,ashText);
    }
    void Switches(int hot){
        VolumeBar(airBar,"环境",sound.Air,hot);
        VolumeBar(footBar,"脚步",sound.Steps,hot);
        Rect a=Zone(audioButton),b=Zone(screenButton);
        if(hot==audioButton)Glass(a,10,Tint(ivory,.135f));
        if(hot==screenButton)Glass(b,10,Tint(ivory,.135f));
        for(int i=0;i<4;i++){
            float h=sound.Muted?3:levels[i]*.82f;
            Glass(new Rect(a.x+17+i*4.6f,a.center.y-h*.5f,2.42f,h),1.21f,sound.Muted?ashText:amber);
        }
        Label(new Rect(a.x+45,a.y-1,81,44),sound.Muted?"已静音":"声音开启",15,ivory);
        Fill(new Rect(1049,29,1,22),Tint(ivory,.26f));
        for(int i=0;i<4;i++){
            float x=b.x+21+(i%2)*17,y=b.center.y-7+(i/2)*13;
            Fill(new Rect(x-(i%2)*5,y,7,1.8f),ivory);
            Fill(new Rect(x,y-(i/2)*5,1.8f,7),ivory);
        }
        Label(new Rect(b.x+51,b.y-1,71,44),Screen.fullScreen?"窗口化":"全屏",15,ivory);
    }
    public void DrawSettings(RenderTexture destination,int width,int heightPixels){
        if(!menuInk||previewVeil)return;
        bool dot=!settingsOpen&&Lens.dot&&Held!=Receiver&&!falling&&chapter!=Beat.Torn&&(proof||!eye.targetTexture);
        if(!settingsOpen&&!dot)return;
        frameWidth=width;frameHeight=heightPixels;
        if(settingsOpen)LoadType();
        var old=RenderTexture.active;
        RenderTexture.active=destination;
        GL.PushMatrix();
        try{
            GL.LoadPixelMatrix(0,width,heightPixels,0);
            if(dot)CentreDot(540,286,1);
            if(settingsOpen)DrawPage();
        }finally{
            GL.PopMatrix();RenderTexture.active=old;
        }
    }
    void DrawPage(){
        var full=new Rect(0,0,frameWidth,frameHeight);
        Print(full,views[(World==Unlisted?returnTo:World)-1],Color.white,true);
        Print(full,Texture2D.whiteTexture,new Color(.018f,.029f,.058f,.412f));
        Glass(new Rect(-24,-15,1248,PanelHeight+48),49,new Color(0,.015f,.032f,.54f),4,29);
        var panel=new Rect(0,0,1200,PanelHeight);
        Rect screen=Pixels(panel);
        float viewWidth=Mathf.Max(frameWidth,frameHeight*(16f/9)),viewHeight=viewWidth*9f/16;
        float u=screen.width/viewWidth,v=screen.height/viewHeight;
        Glass(panel,25,Color.white,3,1,backdrop,new Vector4(.5f-.5f*u,.5f-.5f*v,u,v));
        if(lensPage){DrawLens();return;}
        int hot=proof?-1:PickZone(Pointer);
        for(int i=0;i<3;i++)Line(33+9*i,51,24,-66,4,amber);
        Label(new Rect(78,15,179,46),"世界穿越",26,ivory,TextAnchor.MiddleLeft,true);
        Fill(new Rect(202,30,1,20),Tint(ashText,.44f));
        Label(new Rect(221,17,188,44),MenuSubtitle,16,ashText);
        Switches(hot);
        for(int i=1;i<=Worlds;i++)Card(i,hot==i);
        Key(30,32,"F","抬手 / 放手");
        Key(158,52,"Q / E","拨表");
        Key(275,54,"Shift","加速");
        if(!TabTravelLocked)Key(393,44,"Tab","按下红钮");
        Key(TabTravelLocked?393:534,32,"R","回到起点");
        LensEntry(hot==lensButton);
        var back=Zone(backButton);var go=Zone(goButton);
        if(hot==backButton)Glass(back,12,Tint(ivory,.12f));
        Label(back,"返回   Esc",16,ivory,TextAnchor.MiddleCenter);
        Glass(go,12,hot==goButton?new Color32(255,234,192,255):amber);
        Label(new Rect(go.x+20,go.y-1,96,go.height),selected==World?"继续游戏":"穿越",18,ink,TextAnchor.MiddleLeft,true);
        Label(new Rect(go.x+110,go.y-1,45,go.height),"Enter",13,Tint(ink,.81f),TextAnchor.MiddleCenter);
        Line(go.x+167,go.center.y-5,7,90,1.4f,ink);
        Line(go.x+167,go.center.y+2,10,180,1.4f,ink);
        Line(go.x+157,go.center.y+2,5,43,1.4f,ink);
        Line(go.x+157,go.center.y+2,5,-43,1.4f,ink);
    }
}
