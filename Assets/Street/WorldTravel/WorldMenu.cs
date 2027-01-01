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
    const int columns=4,visibleRows=3,scrollBar=108;
    const float cardWidth=300,CardHeight=168,cardGap=18,RowPitch=CardHeight+cardGap;
    const float gridLeft=34,gridTop=92,gridHeight=visibleRows*RowPitch-cardGap;
    static readonly Rect cardWindow=new Rect(gridLeft-6,gridTop-6,columns*(cardWidth+cardGap)-cardGap+12,gridHeight+12);
    static readonly Rect track=new Rect(1302,gridTop,36,gridHeight);
    float menuScroll,scrollGoal,thumbGrab;
    int RowCount=>(Worlds+columns-1)/columns;
    float ScrollLimit=>Mathf.Max(0,RowCount-visibleRows)*RowPitch;
    float ThumbHeight=>Mathf.Clamp(track.height*visibleRows/RowCount,52,track.height);
    float ThumbTop=>track.y+(track.height-ThumbHeight)*Mathf.InverseLerp(0,ScrollLimit,menuScroll);
    // F2 has its own fixed layout, independent of the number of streets.
    const float HintOffset=20;
    float Footer=>lensPage?799:675;
    float PanelHeight=>inventoryOpen?688:lensPage?866:756;
    float PanelWidth=>inventoryOpen?1240:lensPage?1200:1360;
    // Stable public identifiers in Tab order. Asset numbers and travel keys
    // are separate. The hidden address never has a selectable card.
    static readonly string[] earthCodes={
        "earth-14", "earth-1922", "earth-8080", "earth-52",
        "earth-425", "earth-384", "earth-2000", "earth-273", "earth-618",
        "earth-818", "earth-3", "earth-130", "earth-1969", "earth-128",
        "earth-365", "earth-79", "earth-24", "earth-8192", "earth-2",
        "earth-451", "earth-156", "earth-0660", "earth-13", "earth-303", "earth-1872",
        "earth-42","earth-108","earth-1920","earth-175","earth-1888","earth-1964","earth-1967",
    };
    const string UnlistedAddress="earth-404";
    static string EarthCode(int slot)=>slot==Unlisted?UnlistedAddress:earthCodes[StreetIndex.Position(slot)-1];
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
        SetScroll((MenuRow(selected)-visibleRows/2)*RowPitch);
        frameWidth=Screen.width;frameHeight=Screen.height;
        var previous=eye.targetTexture;
        var active=RenderTexture.active;
        var origin=eye.transform.localPosition;
        var lens=eye.fieldOfView;
        try{
            if(!lensOnly&&soldierRoot)soldierRoot.gameObject.SetActive(false);
            if(!lensOnly&&fieldHands)fieldHands.gameObject.SetActive(false);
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
            if(!lensOnly&&soldierRoot)soldierRoot.gameObject.SetActive(true);
            if(!lensOnly&&fieldHands&&wrist.FieldActive)fieldHands.gameObject.SetActive(true);
            previewVeil=false;
        }
        settingsOpen=true;
        if(!proof)Lock(false);
    }
    void ReleaseViews(){
        if(inventoryOpen){CloseStudio();CancelItemDrag();ReleaseItemPreview();inventoryOpen=false;}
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
        DisposeStudio();ReleaseSoldier();DisposeCargo();
        wrist?.Dispose();wrist=null;
        CloseVeil();
        ReleaseTape();
        ReleaseViews();
        if(labels)Destroy(labels);
    }
    const int airBar=105,footBar=106,lensButton=107;
    const int audioButton=101,screenButton=102,backButton=103,goButton=104;
    Rect Zone(int id){
        if(lensPage){
            if(id==screenButton)return new Rect(1057,18,114,44);
            if(id==backButton)return new Rect(836,Footer,136,46);
            if(id==goButton)return new Rect(983,Footer,187,46);
        }
        if(id==airBar||id==footBar)return new Rect(id==airBar?597:838,20,115,50);
        if(id==audioButton)return new Rect(1033,20,148,50);
        if(id==screenButton)return new Rect(1200,20,126,50);
        if(id==lensButton)return new Rect(739,Footer,192,54);
        if(id==backButton)return new Rect(949,Footer,146,54);
        if(id==goButton)return new Rect(1113,Footer,213,54);
        if(id==scrollBar)return track;
        if(id<1||id>Worlds)return Rect.zero;
        return new Rect(gridLeft+(StreetIndex.Position(id)-1)%columns*(cardWidth+cardGap),
            gridTop+MenuRow(id)*RowPitch-menuScroll,cardWidth,CardHeight);
    }
    int PickZone(Vector2 p){
        if(ScrollLimit>0&&track.Contains(p))return scrollBar;
        if(cardWindow.Contains(p))
            for(int id=1;id<=Worlds;id++)if(Zone(id).Contains(p))return id;
        for(int id=audioButton;id<=lensButton;id++)if(Zone(id).Contains(p))return id;
        return -1;
    }
    void SetScroll(float y){menuScroll=scrollGoal=Mathf.Clamp(y,0,ScrollLimit);}
    void RevealCard(int id){
        float top=MenuRow(id)*RowPitch;
        SetScroll(Mathf.Clamp(menuScroll,top+CardHeight-gridHeight,top));
    }
    void Press(int id){
        if(id>=1&&id<=Worlds){selected=id;RevealCard(id);}
        else if(id==backButton)CloseSettings(false);
        else if(id==goButton)CloseSettings(true);
        else if(id==audioButton)sound.ToggleMute();
        else if(id==screenButton)ToggleScreen();
        else if(id==lensButton)ShowLens(false);
    }
    float Scale=>settingsOpen?Mathf.Min(frameWidth/(PanelWidth+(lensPage?128:96)),frameHeight/(PanelHeight+64)):Mathf.Min(frameWidth/1344f,frameHeight/756f);
    Vector2 Corner=>new Vector2(frameWidth*.5f-(settingsOpen?PanelWidth*.5f:540)*Scale,frameHeight*.5f-(settingsOpen?PanelHeight*.5f:286)*Scale);
    Vector2 Pointer{
        get{
            var m=Input.mousePosition;
            var p=new Vector2(m.x*frameWidth/Screen.width,(Screen.height-m.y)*frameHeight/Screen.height);
            return (p-Corner)/Scale;
        }
    }
    static int MenuRow(int id)=>(StreetIndex.Position(id)-1)/columns;
    int VerticalCard(int id,int direction){
        int row=MenuRow(id),col=(StreetIndex.Position(id)-1)%columns;
        // Skip an unoccupied position, keeping the same column on wraparound.
        do{row=(row+direction+RowCount)%RowCount;}while(row*columns+col>=Worlds);
        return StreetIndex.At(row*columns+col+1);
    }
    void PickerInput(Vector2 p,float wheel,bool down,bool held,bool up,float dt){
        if(down){
            // Freeze the grid under the pointer until the click is resolved.
            SetScroll(menuScroll);
            mouseDown=PickZone(p);
            if(mouseDown==scrollBar){
                float offset=p.y-ThumbTop;
                thumbGrab=offset>=0&&offset<=ThumbHeight?offset:ThumbHeight*.5f;
            }
        }
        if(!down&&!held&&!up)mouseDown=-1;
        if(mouseDown==scrollBar){
            float travel=track.height-ThumbHeight;
            if(travel>0)SetScroll(ScrollLimit*(p.y-track.y-thumbGrab)/travel);
            if(up)mouseDown=-1;
            return;
        }
        if(mouseDown==airBar||mouseDown==footBar){
            Slide(mouseDown,p.x);
            if(up){sound.Save();mouseDown=-1;}
            return;
        }
        if(up){
            int hit=mouseDown;mouseDown=-1;
            if(hit>0&&PickZone(p)==hit)Press(hit);
            return;
        }
        if(mouseDown!=-1)return;
        scrollGoal=Mathf.Clamp(scrollGoal-wheel*RowPitch,0,ScrollLimit);
        menuScroll=Mathf.Lerp(menuScroll,scrollGoal,1-Mathf.Exp(-25*dt));
        if(Mathf.Abs(scrollGoal-menuScroll)<.25f)menuScroll=scrollGoal;
    }
    void SettingsKeys(){
        if(lensPage){LensKeys();return;}
        int next=Shortcut();
        if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))next=StreetIndex.Step(selected,-1);
        if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)||(Input.GetKeyDown(KeyCode.Tab)&&!TabTravelLocked))next=StreetIndex.Step(selected);
        if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))next=VerticalCard(selected,-1);
        if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))next=VerticalCard(selected,1);
        if(Input.GetKeyDown(KeyCode.PageUp))next=StreetIndex.At(Mathf.Max(1,StreetIndex.Position(selected)-visibleRows*columns));
        if(Input.GetKeyDown(KeyCode.PageDown))next=StreetIndex.At(Mathf.Min(Worlds,StreetIndex.Position(selected)+visibleRows*columns));
        if(Input.GetKeyDown(KeyCode.Home))next=1;
        if(Input.GetKeyDown(KeyCode.End))next=StreetIndex.At(Worlds);
        if(next>0){mouseDown=-1;Press(next);}
        if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){Press(goButton);return;}
        PickerInput(Pointer,Input.mouseScrollDelta.y,Input.GetMouseButtonDown(0),
            Input.GetMouseButton(0),Input.GetMouseButtonUp(0),Time.unscaledDeltaTime);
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
    void Key(float x,float w,string key,string action,float offset=0){
        float y=Footer+offset;
        Glass(new Rect(x,y+10,w,lensPage?26:29),6,Tint(ivory,.13f));
        Label(new Rect(x,y+9,w,lensPage?26:29),key,lensPage?14:16,ivory,TextAnchor.MiddleCenter);
        Label(new Rect(x+w+9,y+8,97,32),action,lensPage?15:17,ashText);
    }
    static string KeyName(int id)=>id switch{
        11=>"−",12=>"=",
        StreetIndex.Haifeng=>"Ctrl + −",StreetIndex.Moor=>"Ctrl + =",
        StreetIndex.Futuro=>"Ctrl + [",StreetIndex.Sunrise=>"Ctrl + ]",
        StreetIndex.Sunshower=>"Ctrl + \\",StreetIndex.Shambhala=>"Ctrl + /",
        StreetIndex.Expressionism=>"Ctrl + ;",StreetIndex.Gorge=>"Ctrl + '",
        StreetIndex.Arles=>"Ctrl + ,",
        StreetIndex.Matera=>"Ctrl + .",
        _=>string.Empty
    };
    void Card(int id,bool hovered){
        Rect r=Zone(id);
        if(r.yMax+5<cardWindow.yMin||r.yMin-5>cardWindow.yMax)return;
        bool focus=selected==id,current=id==World;
        if(focus||hovered){
            float gap=focus?4.5f:3;
            Glass(new Rect(r.x-gap,r.y-gap,r.width+gap*2,r.height+gap*2),14+gap,
                focus?amber:Tint(ivory,.76f),1,focus?2.75f:1.5f);
        }
        float span=r.height*16/(r.width*9);
        Glass(r,14,Color.white,2,1,views[id-1],new Vector4(0,(1-span)*.5f,1,span),focus?1:0,hovered?1:0);
        Label(new Rect(r.x+15,r.yMax-33,r.width-30,32),id==StreetIndex.Spore?"孢子之城   ·   "+EarthCode(id):EarthCode(id),19,focus?amber:ivory,TextAnchor.MiddleLeft,true);
        if(current){
            var here=new Rect(r.x+12,r.y+11,71,28);
            Glass(here,8,new Color(.035f,.058f,.087f,.85f));
            Glass(new Rect(here.x+11,here.y+10,8,8),4,amber);
            Label(new Rect(here.x+22,here.y-1,42,28),"当前",15,ivory,TextAnchor.MiddleCenter,true);
        }
        string shortcut=KeyName(id);
        if(shortcut.Length>0)
            Label(new Rect(r.xMax-107,r.yMax-33,92,32),shortcut,15,focus?amber:ashText,TextAnchor.MiddleRight);
        if(focus){
            Glass(new Rect(r.xMax-40,r.y+11,28,28),14,amber);
            Line(r.xMax-33,r.y+25,6.6f,45,2.6f,ink);
            Line(r.xMax-29.5f,r.y+29.6f,13.5f,-45,2.6f,ink);
        }
    }
    void DrawWorlds(int hot){
        // Restrict the preview, border and glyph passes to the same physical
        // pixels. Keep all input and drawing in the original panel space.
        var clip=Pixels(cardWindow);
        GL.PushMatrix();
        try{
            GL.Viewport(new Rect(clip.x,frameHeight-clip.yMax,clip.width,clip.height));
            GL.LoadPixelMatrix(clip.xMin,clip.xMax,clip.yMax,clip.yMin);
            for(int i=1;i<=Worlds;i++)Card(i,hot==i);
        }finally{
            GL.Viewport(new Rect(0,0,frameWidth,frameHeight));
            GL.PopMatrix();
        }
        if(ScrollLimit<=0)return;
        bool active=hot==scrollBar||mouseDown==scrollBar;
        float x=track.center.x,w=active?13:10;
        Glass(new Rect(x-4,track.y,8,track.height),4,Tint(ink,.48f));
        Glass(new Rect(x-w*.5f,ThumbTop,w,ThumbHeight),w*.5f,active?amber:Tint(ivory,.79f));
        for(int i=-1;i<=1;i++)
            Fill(new Rect(x-3,ThumbTop+ThumbHeight*.5f+5*i-1,6,2),Tint(ink,.6f));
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
        float w=r.width-8,x=r.x+4,y=r.center.y,h=active?18:14;
        Label(new Rect(r.x-51,r.y-1,50,r.height),title,17,tone);
        Glass(new Rect(x,y-2.25f,w,4.5f),2.25f,Tint(ashText,.32f));
        if(level>.01f)Glass(new Rect(x,y-2.25f,Mathf.Max(w*level,4.5f),4.5f),2.25f,sound.Muted?ashText:amber);
        Glass(new Rect(x+w*level-h*.5f,y-h*.5f,h,h),h*.5f,active?amber:tone);
        Label(new Rect(r.xMax+12,r.y-1,54,r.height),Mathf.RoundToInt(100*level)+"%",16,ashText);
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
        Label(new Rect(a.x+48,a.y-1,90,a.height),sound.Muted?"已静音":"声音开启",17,ivory);
        Fill(new Rect(1189,32,1,26),Tint(ivory,.26f));
        for(int i=0;i<4;i++){
            float x=b.x+21+(i%2)*17,y=b.center.y-7+(i/2)*13;
            Fill(new Rect(x-(i%2)*5,y,7,1.8f),ivory);
            Fill(new Rect(x,y-(i/2)*5,1.8f,7),ivory);
        }
        Label(new Rect(b.x+51,b.y-1,71,b.height),Screen.fullScreen?"窗口化":"全屏",17,ivory);
    }
    public void DrawSettings(RenderTexture destination,int width,int heightPixels){
        if(!menuInk||previewVeil)return;
        bool dot=!settingsOpen&&Lens.dot&&Held!=Receiver&&!falling&&chapter!=Beat.Torn&&(proof||!eye.targetTexture);
        if(!settingsOpen&&!dot&&maskHint==null)return;
        frameWidth=width;frameHeight=heightPixels;
        if(settingsOpen||maskHint!=null)LoadType();
        var old=RenderTexture.active;
        RenderTexture.active=destination;
        GL.PushMatrix();
        try{
            GL.LoadPixelMatrix(0,width,heightPixels,0);
            if(dot)CentreDot(540,286,1);
            if(settingsOpen)DrawPage();
            else if(maskHint!=null)DrawMaskHint();
        }finally{
            GL.PopMatrix();RenderTexture.active=old;
        }
    }
    void DrawPage(){
        var full=new Rect(0,0,frameWidth,frameHeight);
        Print(full,views[(World==Unlisted?returnTo:World)-1],Color.white,true);
        Print(full,Texture2D.whiteTexture,new Color(.018f,.029f,.058f,.412f));
        if(inventoryOpen){DrawInventory();return;}
        Glass(new Rect(-24,-15,PanelWidth+48,PanelHeight+48),49,new Color(0,.015f,.032f,.54f),4,29);
        var panel=new Rect(0,0,PanelWidth,PanelHeight);
        Rect screen=Pixels(panel);
        float viewWidth=Mathf.Max(frameWidth,frameHeight*(16f/9)),viewHeight=viewWidth*9f/16;
        float u=screen.width/viewWidth,v=screen.height/viewHeight;
        Glass(panel,25,Color.white,3,1,backdrop,new Vector4(.5f-.5f*u,.5f-.5f*v,u,v));
        if(lensPage){DrawLens();return;}
        int hot=proof||mouseDown==scrollBar?-1:PickZone(Pointer);
        for(int i=0;i<3;i++)Line(36+10*i,58,29,-66,4.5f,amber);
        Label(new Rect(86,18,141,50),"世界穿越",30,ivory,TextAnchor.MiddleLeft,true);
        Fill(new Rect(230,32,1,26),Tint(ashText,.44f));
        Label(new Rect(253,19,275,50),selected==World?MenuSubtitle:MenuSubtitle+"   →   "+EarthCode(selected),18,ivory);
        Switches(hot);
        DrawWorlds(hot);
        Fill(new Rect(34,655,1292,1),Tint(ivory,.19f));
        Key(34,35,"F","腕表",-HintOffset);
        Key(139,57,"Q / E","拨表",-HintOffset);
        Key(261,35,"B","物品栏",-HintOffset);
        Key(383,55,"Shift","加速",-HintOffset);
        Key(504,48,"Ctrl","蹲伏",-HintOffset);
        if(!TabTravelLocked)Key(618,45,"Tab","穿越",-HintOffset);
        Key(34,82,"E / 中键","拾取 / 组装",HintOffset);
        Key(226,35,"R","退匣",HintOffset);
        Key(324,35,"Q","抛出",HintOffset);
        Key(422,35,"V","检视",HintOffset);
        Key(520,35,"X","轻放",HintOffset);
        Key(618,35,"G","坐下",HintOffset);
        LensEntry(hot==lensButton);
        var back=Zone(backButton);var go=Zone(goButton);
        if(hot==backButton)Glass(back,12,Tint(ivory,.12f));
        Label(back,"返回   Esc",18,ivory,TextAnchor.MiddleCenter);
        Glass(go,12,hot==goButton?new Color32(255,234,192,255):amber);
        Label(new Rect(go.x+23,go.y-1,96,go.height),selected==World?"继续游戏":"穿越",20,ink,TextAnchor.MiddleLeft,true);
        Label(new Rect(go.x+122,go.y-1,49,go.height),"Enter",15,Tint(ink,.81f),TextAnchor.MiddleCenter);
        Line(go.xMax-22,go.center.y-6,8,90,1.6f,ink);
        Line(go.xMax-22,go.center.y+2,12,180,1.6f,ink);
        Line(go.xMax-34,go.center.y+2,6,43,1.6f,ink);
        Line(go.xMax-34,go.center.y+2,6,-43,1.6f,ink);
    }
}
