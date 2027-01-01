using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    bool lensPage,lensOnly,usingKeys;
    int lensFocus;
    float sampleFovAngle;
    Vector2 lastPointer;
    RenderTexture lensSample;
    const int profileRow=201, fovRow=202, sensitivityRow=203, bobRow=204, zoomRow=205,
              motionRow=206, dotRow=207, flickerRow=208, syncRow=209, capRow=210,
              gunVolumeRow=211, sightRow=212, resetLens=213, previewZoom=214;
    static readonly string[] sightNames={"细十字","微点","环点","三线","尖角","关闭"};
    const int noSight=5;
    static readonly string[] zoomNames={"标准","舒缓","关闭"};
    static readonly string[] motionNames={"完整","减弱","平稳"};

    // Render once at the widest field. Cropping the perspective image
    // previews the lens without moving the player or advancing the hunt.
    void ShowLens(bool direct){
        if(!settingsOpen||lensPage)return;
        lensOnly=direct;mouseDown=-1;lensFocus=profileRow;usingKeys=false;
        lastPointer=Pointer;sampleFovAngle=Lens.fov;
        var target=eye.targetTexture;var active=RenderTexture.active;
        float fov=eye.fieldOfView;
        int width=Clamp(RoundToInt(864f*Screen.width/Max(1,Screen.height)),576,2304);
        previewVeil=true;
        try{
            lensSample=RenderTexture.GetTemporary(width,864,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lensSample.filterMode=FilterMode.Bilinear;
            eye.targetTexture=lensSample;eye.fieldOfView=76;eye.Render();
        }finally{
            eye.targetTexture=target;eye.fieldOfView=fov;RenderTexture.active=active;previewVeil=false;
        }
        lensPage=true;
    }
    void ReleaseLens(){
        if(lensSample)RenderTexture.ReleaseTemporary(lensSample);
        lensSample=null;lensPage=lensOnly=false;mouseDown=-1;
    }
    void LeaveLens(){
        SaveLens();
        if(lensOnly)CloseSettings(false);
        else ReleaseLens();
    }
    Rect LensZone(int id){
        if(id==profileRow)return new Rect(30,80,1140,88);
        if(id>=fovRow&&id<=dotRow)return new Rect(30,217+52*(id-fovRow),626,50);
        if(id>=flickerRow&&id<=gunVolumeRow)return new Rect(30,565+52*(id-flickerRow),626,50);
        if(id==sightRow)return new Rect(698,543,472,53);
        if(id==previewZoom)return new Rect(698,461,472,44);
        if(id==resetLens)return new Rect(30,Footer,180,46);
        return Zone(id);
    }
    int SightAt(Vector2 p){
        var b=LensZone(sightRow);
        return Clamp((int)((p.x-b.x)*sightNames.Length/b.width),0,sightNames.Length-1);
    }
    int LensHit(Vector2 p){
        for(int i=profileRow;i<=previewZoom;i++)if(LensZone(i).Contains(p))return i;
        if(lensSample&&LensPreviewRect().Contains(p))return previewZoom;
        foreach(int id in lensButtons)if(Zone(id).Contains(p))return id;
        return -1;
    }
    static readonly int[] lensButtons={screenButton,backButton,goButton};
    static bool IsRange(int row)=>(row>=fovRow&&row<=bobRow)||row==gunVolumeRow;
    static int LowEnd(int row)=>row==fovRow?34:row==sensitivityRow?20:0;
    static int HighEnd(int row)=>row==fovRow?76:row==sensitivityRow?200:row==gunVolumeRow?maxGunVolume:100;
    int RangeValue(int row)=>row==fovRow?Lens.fov:row==sensitivityRow?Lens.sensitivity:row==gunVolumeRow?Lens.gunVolume:Lens.bob;
    static int Increment(int row)=>row==fovRow?1:5;
    const float minBar=225,maxBar=540,choiceLeft=295,choiceWidth=352;
    void RangeSet(int row,int value){
        value=Clamp(value,LowEnd(row),HighEnd(row));
        if(value==RangeValue(row))return;
        if(row==fovRow){Lens.fov=value;SetBaseLens();sampleFovAngle=value;}
        else if(row==sensitivityRow)Lens.sensitivity=value;
        else if(row==gunVolumeRow)Lens.gunVolume=value;
        else Lens.bob=value;
        lensDirty=true;
    }
    void DragLens(int row,float x){
        float t=InverseLerp(minBar,maxBar,x);int n=Increment(row);
        RangeSet(row,RoundToInt(Lerp(LowEnd(row),HighEnd(row),t)/n)*n);
    }
    // direction is +/-1 from the keyboard, or zero for a direct selection.
    void LensChange(int row,int direction,int choice=-1){
        bool step=direction!=0;
        if(IsRange(row)){
            if(step)RangeSet(row,RangeValue(row)+direction*Increment(row));
            return;
        }
        if(row==capRow&&Lens.sync)return;
        switch(row){
            case profileRow:
                profiles.comfort=step?direction>0:!profiles.comfort;
                break;
            case resetLens:
                if(profiles.comfort)profiles.gentle=LensProfile.Defaults(true);
                else profiles.normal=LensProfile.Defaults(false);
                break;
            case sightRow:
                int n=sightNames.Length;
                Lens.sight=choice>=0?Clamp(choice,0,n-1):(Lens.sight+n+(step?direction:1))%n;
                break;
            case dotRow:Lens.dot=step?direction>0:!Lens.dot;break;
            case flickerRow:Lens.flicker=step?direction>0:!Lens.flicker;break;
            case syncRow:Lens.sync=step?direction>0:!Lens.sync;break;
            case zoomRow:Lens.zoom=choice>=0?choice:(Lens.zoom+3+(step?direction:1))%3;break;
            case motionRow:Lens.motion=choice>=0?choice:(Lens.motion+3+(step?direction:1))%3;break;
            case capRow:
                int count=frameCaps.Length;
                Lens.limit=frameCaps[(System.Array.IndexOf(frameCaps,Lens.limit)+count+(step?direction:1))%count];
                break;
            default:return;
        }
        if(row==profileRow||row==resetLens){
            SetBaseLens();sampleFovAngle=Lens.fov;
        }
        if(row==profileRow||row==resetLens||row==syncRow||row==capRow)ApplyDisplay();
        lensDirty=true;
    }
    void LensClick(int row,Vector2 p){
        if(row==backButton){LeaveLens();return;}
        if(row==goButton){CloseSettings(false);return;}
        if(row==screenButton){ToggleScreen();return;}
        if(row==previewZoom||row<profileRow)return;
        if(row==capRow&&Lens.sync)return;
        if(row<=sightRow)lensFocus=row;
        if(row==sightRow){LensChange(row,0,SightAt(p));return;}
        if(row==zoomRow||row==motionRow){
            if(p.x>=choiceLeft)LensChange(row,0,Clamp((int)((p.x-choiceLeft)*3/choiceWidth),0,2));
        }else if(row==capRow){
            if(p.x>=choiceLeft)LensChange(row,p.x<choiceLeft+choiceWidth*.5f?-1:1);
        }else if(!IsRange(row))LensChange(row,0);
    }
    void LensInput(Vector2 p,bool down,bool held,bool up){
        int hot=LensHit(p);
        if((p-lastPointer).sqrMagnitude>1||down){usingKeys=false;lastPointer=p;}
        if(down){
            mouseDown=hot;
            if(IsRange(hot)){
                lensFocus=hot;
                if(p.x<minBar-18||p.x>maxBar+18)mouseDown=-1;
            }
        }
        if(IsRange(mouseDown)&&(down||held||up))DragLens(mouseDown,p.x);
        if(up){
            int hit=mouseDown;mouseDown=-1;
            if(hit==hot&&!IsRange(hit))LensClick(hit,p);
        }else if(!held&&!down)mouseDown=-1;
    }
    void FocusLens(int dir){
        int n=sightRow-profileRow+1;
        do{lensFocus=profileRow+(lensFocus-profileRow+n+dir)%n;}
        while(lensFocus==capRow&&Lens.sync);
        usingKeys=true;
    }
    void LensKeys(){
        if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){CloseSettings(false);return;}
        if(Input.GetKeyDown(KeyCode.UpArrow))FocusLens(-1);
        if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.Tab))FocusLens(1);
        int delta=Input.GetKeyDown(KeyCode.LeftArrow)?-1:Input.GetKeyDown(KeyCode.RightArrow)?1:0;
        if(delta!=0||Input.GetKeyDown(KeyCode.Space)){
            usingKeys=true;LensChange(lensFocus,delta);
        }
        LensInput(Pointer,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0));
        if(!lensPage)return;
        bool zoom=Input.GetMouseButton(1)||mouseDown==previewZoom;
        sampleFovAngle=EaseLens(sampleFovAngle,Lens.fov,zoom,Min(.06f,Time.unscaledDeltaTime));
    }
}
