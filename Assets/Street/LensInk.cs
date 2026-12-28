using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    static readonly Color slate=new Color32(11,19,29,255);
    void CentreDot(float x,float y,float size){
        float r=Max(1.45f/Scale,size*2.45f);
        Glass(new Rect(x-r-1,y-r-1,2*r+2,2*r+2),r+1,Tint(slate,.66f));
        Glass(new Rect(x-r,y-r,2*r,2*r),r,Tint(Color.white,.84f));
    }
    void Knobs(float x,float y,Color c,float size=1){
        for(int i=0;i<3;i++){
            float h=y+size*(i-1)*6.6f,k=x+(i==1?4:-4)*size;
            Line(x-10*size,h,20*size,0,1.7f*size,c);
            Glass(new Rect(k-2.6f*size,h-2.6f*size,5.2f*size,5.2f*size),2.6f*size,c);
        }
    }
    void LensEntry(bool hot){
        Rect r=Zone(lensButton);
        Glass(r,11,Tint(ivory,hot?.21f:.096f));
        Knobs(r.x+22,r.center.y,amber,.93f);
        Label(new Rect(r.x+43,r.y-1,95,r.height),"镜头与显示",16,ivory,TextAnchor.MiddleLeft,true);
        Label(new Rect(r.x+134,r.y-1,33,r.height),"F2",14,amber,TextAnchor.MiddleCenter);
    }
    void LensToggle(float end,float y,bool on,bool hot){
        Color rail=on?amber:Tint(ashText,hot?.42f:.25f);
        Glass(new Rect(end-52,y-14,52,28),14,rail);
        Glass(new Rect(end-(on?25:49),y-11,22,22),11,on?ink:ivory);
    }
    void ShowProfile(int hot){
        bool active=profiles.comfort,hover=hot==profileRow;
        Rect rect=LensZone(profileRow);
        Glass(rect,15,active?Tint(new Color32(94,65,27,255),.50f):Tint(slate,.32f));
        Glass(rect,15,Tint(active||hover?amber:ivory,hover?.78f:active?.48f:.16f),1,1.4f);
        float x=76,y=rect.center.y;
        // A horizon held between four focus marks.
        Glass(new Rect(x-26,y-26,52,52),26,Tint(amber,.11f));
        for(int i=0;i<4;i++){
            float a=x+(i%2==0?-13:13),b=y+(i<2?-11:11);
            Line(a,b,i%2==0?7:-7,0,2.2f,amber);
            Line(a,b,i<2?7:-7,90,2.2f,amber);
        }
        Line(x-15,y,9,0,1.7f,amber);Line(x+6,y,9,0,1.7f,amber);
        Glass(new Rect(x-3,y-3,6,6),3,amber);
        Label(new Rect(123,90,590,34),"舒适模式",22,ivory,TextAnchor.MiddleLeft,true);
        Label(new Rect(123,124,860,31),active?"正在使用舒适模式。下方调整会单独保存，关闭后回到原来的设置。":
            "一键减轻镜头晃动，放缓变焦，开启中心圆点和垂直同步。",16,ashText);
        Label(new Rect(958,99,112,48),active?"已开启":"已关闭",17,active?amber:ashText,TextAnchor.MiddleRight,true);
        LensToggle(1139,y,active,hover);
    }
    void LensHeading(float x,float y,float w,string title){
        Label(new Rect(x,y,135,30),title,17,amber,TextAnchor.MiddleLeft,true);
        float start=x+title.Length*17+16;
        Fill(new Rect(start,y+16,x+w-start,1),Tint(ashText,.21f));
    }
    void DrawRange(int row,float y,bool focused){
        float value=RangeValue(row),t=InverseLerp(LowEnd(row),HighEnd(row),value);
        float x=Lerp(minBar,maxBar,t);
        Glass(new Rect(minBar,y-2,maxBar-minBar,4),2,Tint(ashText,.29f));
        if(x-minBar>=4)Glass(new Rect(minBar,y-2,x-minBar,4),2,amber);
        if(focused)Glass(new Rect(x-14,y-14,28,28),14,Tint(amber,.22f));
        Glass(new Rect(x-8,y-8,16,16),8,focused?amber:ivory);
        string read=row==fovRow?value+"°":value+"%";
        Label(new Rect(552,y-20,90,40),read,18,focused?amber:ivory,TextAnchor.MiddleRight,true);
    }
    static readonly string[] lensTitles={"舒适模式","垂直视野","鼠标灵敏度","行走起伏","右键变焦","强制镜头运动","中心圆点","灯光闪烁","垂直同步","帧率上限","持枪准星"};
    void LensRow(int id,int focused){
        Rect row=LensZone(id);
        float y=row.center.y;
        bool active=focused==id,disabled=id==capRow&&Lens.sync;
        if(active&&!disabled)Glass(row,10,Tint(ivory,.088f));
        if(id!=dotRow&&id!=capRow)Fill(new Rect(row.x+13,row.yMax+1,row.width-26,1),Tint(ashText,.105f));
        Label(new Rect(45,y-21,176,40),lensTitles[id-profileRow],19,disabled?Tint(ashText,.66f):ivory);
        if(IsRange(id)){DrawRange(id,y,active);return;}
        if(id==dotRow||id==syncRow||id==flickerRow){
            LensToggle(644,y,id==dotRow?Lens.dot:id==flickerRow?Lens.flicker:Lens.sync,active);
            return;
        }
        var choices=new Rect(choiceLeft,y-21,choiceWidth,42);
        Glass(choices,10,Tint(slate,disabled?.18f:.36f));
        if(id==capRow){
            string value=disabled?"跟随屏幕刷新率":Lens.limit<0?"不限帧率":Lens.limit+"  FPS";
            Label(choices,value,17,disabled?Tint(ashText,.79f):ivory,TextAnchor.MiddleCenter,!disabled);
            if(!disabled){
                for(int i=0;i<2;i++){
                    float x=i==0?choices.x+19:choices.xMax-19;
                    Line(x,y,9,i==0?45:135,2,active?amber:ivory);
                    Line(x,y,9,i==0?-45:-135,2,active?amber:ivory);
                }
            }
            return;
        }
        var names=id==zoomRow?zoomNames:motionNames;
        for(int i=0;i<3;i++){
            bool selected=(id==zoomRow?Lens.zoom:Lens.motion)==i;
            float w=choiceWidth/3;
            var cell=new Rect(choiceLeft+w*i+3,y-18,w-6,36);
            if(selected)Glass(cell,8,amber);
            else if(active&&!usingKeys&&cell.Contains(Pointer))Glass(cell,8,Tint(ivory,.16f));
            Label(cell,names[i],17,selected?ink:ivory,TextAnchor.MiddleCenter,selected);
        }
    }
    Rect LensPreviewRect(){
        const float x=698,w=472;
        float aspect=lensSample.width/(float)lensSample.height;
        float a=Min(w,242*aspect),b=a/aspect;
        return new Rect(x+(w-a)*.5f,217+(242-b)*.5f,a,b);
    }
    void SightExample(int style,Vector2 centre,Color tint,bool preview){
        float span=preview?34:40;
        Glass(new Rect(centre.x-span*.5f,centre.y-span*.5f,span,span),0,tint,preview?6:5,
              focus:style,hover:preview?1.14f:1.32f);
    }
    void SightStrip(int hot,int sample){
        Rect r=LensZone(sightRow);
        Label(new Rect(698,503,236,35),"持枪准星",17,amber,TextAnchor.MiddleLeft,true);
        Label(new Rect(962,503,206,35),sightNames[sample],16,ivory,TextAnchor.MiddleRight);
        Glass(r,12,Tint(slate,.46f));
        float w=r.width/sightNames.Length;
        bool keyboard=usingKeys&&lensFocus==sightRow;
        if(keyboard)Glass(r,12,Tint(amber,.79f),1,1.25f);
        for(int i=0;i<sightNames.Length;i++){
            var cell=new Rect(r.x+i*w+4,r.y+4,w-8,r.height-8);
            bool chosen=Lens.sight==i,hover=hot==sightRow&&sample==i;
            if(chosen)Glass(cell,9,amber);
            else if(hover)Glass(cell,9,Tint(ivory,.14f));
            SightExample(i,cell.center,chosen?ink:hover?amber:ivory,false);
        }
    }
    void LensSample(int hot){
        const float x=698,w=472;
        LensHeading(x,181,w,"视野预览");
        Rect rect=LensPreviewRect();
        float k=Tan(sampleFovAngle*Deg2Rad*.5f)/Tan(38*Deg2Rad);
        Glass(rect,14,Color.white,-1,0,lensSample,new Vector4(.5f-.5f*k,.5f-.5f*k,k,k));
        Glass(rect,14,Tint(ivory,.32f),1,1);
        bool pointing=!proof&&!usingKeys&&hot==sightRow;
        int sample=pointing?SightAt(Pointer):Lens.sight;
        bool demo=pointing||lensFocus==sightRow||Held==Receiver;
        if(demo&&hot!=dotRow){
            if(sample!=noSight)SightExample(sample,rect.center,Color.white,true);
        }else if(Lens.dot)CentreDot(rect.center.x,rect.center.y,1);
        SightStrip(hot,sample);
        Rect zoom=LensZone(previewZoom);
        bool down=Lens.zoom!=2&&(mouseDown==previewZoom||(!proof&&Input.GetMouseButton(1)));
        if(hot==previewZoom&&Lens.zoom!=2)Glass(zoom,10,Tint(ivory,.09f));
        Color c=down?amber:ashText;
        Glass(new Rect(x+9,zoom.center.y-11,16,22),8,c,1,1.65f);
        Line(x+17,zoom.y+11,9,90,1.45f,c);
        int z=RoundToInt(sampleFovAngle);
        Label(new Rect(x+36,zoom.y-1,370,44),Lens.zoom==2?"右键变焦已关闭":down?"松开还原视野":"按住右键或预览图查看变焦",16,c);
        Label(new Rect(x+w-80,zoom.y-1,70,44),z+"°",17,c,TextAnchor.MiddleRight,true);
    }
    static readonly string[][] lensTips=System.Array.ConvertAll(new string[]{
        "两套设置分别保存，切换后仍可单独调整。\n舒适模式默认关闭行走起伏，减慢转向，\n让被抓和坠落时的镜头保持平稳。",
        "角度越大，能看到的街景越宽。\n滚轮可以临时改变视野，按 R 回到起点时\n会恢复这里的角度。",
        "降低灵敏度，转身时画面移动得更慢。\n100% 对应游戏原来的转向速度。",
        "控制行走、奔跑时镜头的上下起伏。\n调到 0% 可完全关闭，脚步声照常保留。\n在 earth-156 行走时，镜头始终平稳。",
        "舒缓模式放慢变焦并减小放大倍数。\n关闭后，按住右键不会改变视野。",
        "控制被抓或坠落时的镜头翻转、晃动和变焦。\n选择平稳，镜头会保持原来的方向。\n角色动作和游戏难度不变。",
        "空手时，在画面正中保留一个小圆点。\n转动视角时，它的位置保持不变。\n可以在上方预览效果。",
        "追猎后期，部分街灯和招牌会忽明忽暗。\n关闭后，供电始终稳定。舒适模式默认关闭。\n这个选项不影响追猎难度。",
        "让画面跟随屏幕刷新，减少转身时的画面撕裂。\n开启后，帧率上限跟随屏幕刷新率。\n实际帧率还取决于电脑性能。",
        "选择每秒最多渲染的画面数。\n关闭垂直同步后可调整，原来的上限会保留。",
        "拿起手枪时自动显示，抬腕或放下枪时隐藏。\n移动到图形上预览，点击即可选用。\n空手时的中心圆点单独设置。"
    },tip=>tip.Split('\n'));
    void LensHelp(int row){
        if(row==previewZoom)row=zoomRow;
        bool reset=row==resetLens;
        if(reset)row=profileRow;
        if(row<profileRow||row>sightRow)row=lensFocus==sightRow?sightRow:syncRow;
        Rect r=new Rect(698,610,472,162);
        Glass(r,15,Tint(slate,.32f));
        Glass(new Rect(721,627,21,21),10.5f,amber,1,1.6f);
        Label(new Rect(721,626,21,21),"i",15,amber,TextAnchor.MiddleCenter,true);
        Label(new Rect(753,613,383,47),reset?"恢复默认值":lensTitles[row-profileRow],18,amber,TextAnchor.MiddleLeft,true);
        if(reset){
            Label(new Rect(721,654,436,30),profiles.comfort?"恢复舒适模式的默认设置。":"恢复普通模式的默认设置。",16,ashText);
            Label(new Rect(721,685,436,30),"另一套设置会保留。",16,ashText);
            return;
        }
        var lines=lensTips[row-profileRow];
        for(int i=0;i<lines.Length;i++)Label(new Rect(721,654+i*31,436,30),lines[i],16,ashText);
    }
    void DrawLens(){
        int hot=proof?-1:LensHit(Pointer);
        int focus=usingKeys?lensFocus:mouseDown>=0?mouseDown:hot;
        for(int i=0;i<3;i++)Line(33+9*i,51,24,-66,4,amber);
        Label(new Rect(78,15,167,46),"镜头与显示",26,ivory,TextAnchor.MiddleLeft,true);
        Fill(new Rect(232,30,1,20),Tint(ashText,.44f));
        Label(new Rect(253,17,250,44),MenuSubtitle,17,ashText);
        int hz=RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
        Label(new Rect(610,17,405,44),hz>0?"屏幕刷新率    "+hz+" Hz":"屏幕刷新率    自动",16,ashText,TextAnchor.MiddleRight);
        var mode=Zone(screenButton);
        Glass(mode,10,Tint(ivory,hot==screenButton?.2f:.09f));
        Label(new Rect(mode.x+9,mode.y-1,56,44),Screen.fullScreen?"窗口化":"全屏",16,ivory,TextAnchor.MiddleCenter);
        Label(new Rect(mode.x+68,mode.y,36,44),"F11",14,amber,TextAnchor.MiddleCenter);
        ShowProfile(focus);
        LensHeading(31,181,624,"镜头");
        LensHeading(31,572,624,"显示");
        for(int id=fovRow;id<=capRow;id++)LensRow(id,focus);
        LensSample(hot);LensHelp(focus);
        Fill(new Rect(30,785,1140,1),Tint(ashText,.23f));
        var reset=LensZone(resetLens);
        if(hot==resetLens)Glass(reset,11,Tint(ivory,.13f));
        Label(new Rect(reset.x+12,Footer,124,46),"恢复默认值",16,ivory);
        Label(new Rect(reset.x+132,Footer,26,46),"R",14,amber,TextAnchor.MiddleCenter);
        Key(238,56,"↑ ↓","选择");Key(366,56,"← →","调整");Key(497,56,"空格","切换");
        Rect back=Zone(backButton),done=Zone(goButton);
        if(hot==backButton)Glass(back,10,Tint(ivory,.13f));
        Label(back,lensOnly?"返回   Esc":"世界穿越   Esc",16,ivory,TextAnchor.MiddleCenter);
        Glass(done,12,hot==goButton?new Color32(255,234,192,255):amber);
        Label(new Rect(done.x+17,done.y-1,100,46),"保存并继续",18,ink,TextAnchor.MiddleCenter,true);
        Label(new Rect(done.x+122,done.y,48,46),"Enter",14,Tint(ink,.83f),TextAnchor.MiddleCenter);
    }
}
