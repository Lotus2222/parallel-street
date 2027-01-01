using UnityEngine;
using static UnityEngine.TextAnchor;

public partial class Walk {
    static readonly Rect closePack=new Rect(1151,27,50,50),featuredItem=new Rect(157,90,342,342);
    static readonly string[] gearLabels={"左手","右手","面部"};
    static readonly Color mist=new Color32(228,236,246,255),litSlot=new Color32(255,212,114,255);
    Texture2D maskArt,gloveArt;
    Material packGlass;
    void PrepareWardrobe(){
        if(!maskArt)maskArt=Resources.Load<Texture2D>("Earth1/Respirator-Art");
        if(!gloveArt)gloveArt=Resources.Load<Texture2D>("Earth1/Glove-Art");
        if(!packGlass)packGlass=new Material(Resources.Load<Shader>("PackGlass")){hideFlags=HideFlags.HideAndDontSave};
        CancelItemDrag();OpenStudio();
    }
    // Every lens samples the same blurred street in screen coordinates,
    // including in a 4:3 window or on an ultrawide display.
    void Frost(Rect r,float radius,Color tint,bool sheet=false){
        Rect box=Pixels(r);
        float w=Mathf.Max(frameWidth,frameHeight*(16f/9)),h=w*9/16;
        packGlass.mainTexture=backdrop;
        packGlass.SetFloat("_Pane",sheet?0:1);
        packGlass.SetColor("_Tint",tint);
        packGlass.SetVector("_Form",new Vector4(box.width,box.height,radius*Scale,Mathf.Max(.9f,Scale)));
        packGlass.SetVector("_Crop",new Vector4(.5f+(box.center.x-frameWidth*.5f)/w,.5f-(box.center.y-frameHeight*.5f)/h,box.width/w,box.height/h));
        packGlass.SetPass(0);
        GL.Begin(GL.QUADS);
        Pen(Vector2.up,box.x,box.y);Pen(Vector2.one,box.xMax,box.y);
        Pen(Vector2.right,box.xMax,box.yMax);Pen(Vector2.zero,box.x,box.yMax);GL.End();
    }
    static Rect CellBox(int i){
        if(i<BagSize)return new Rect(39+98*i,556,84,84);
        return new Rect(1044,116+(i==FaceCell?0:i==LeftCell?127:254),90,90);
    }
    void SlotGlyph(int cell,Rect r,float opacity){
        bool face=cell==FaceCell;
        var icon=face?maskArt:gloveArt;
        if(!icon)return;
        const float pad=17;
        var a=Pixels(new Rect(r.x+pad,r.y+pad,r.width-2*pad,r.height-2*pad));
        if(!face)a.x+=a.width*.042f;
        if(cell==LeftCell){a.x+=a.width;a.width=-a.width;}
        // Use the drawn alpha silhouette for empty slots. Only occupied
        // slots display a fully coloured inventory item.
        BeginInk(icon,new Color(.84f,.87f,.90f,opacity*.59f),true);
        Pen(Vector2.up,a.x,a.y);Pen(Vector2.one,a.xMax,a.y);
        Pen(Vector2.right,a.xMax,a.yMax);Pen(Vector2.zero,a.x,a.yMax);GL.End();
    }
    void PackSlot(int i,Vector2 mouse){
        Rect box=CellBox(i);
        int id=AtCell(i);
        bool hot=box.Contains(mouse),on=id>=0&&id==chosen,source=itemDragging&&pressedCell==i;
        bool valid=itemDragging&&ValidDrop(i);
        bool face=i==FaceCell,guide=face&&chosen==FilterSlot&&!MaskWorn;
        Color edge=hot&&itemDragging&&!source?(valid?new Color(.65f,1,.86f):new Color(1,.47f,.38f)):
            on?litSlot:hot?ivory:valid?new Color(.65f,1,.86f):mist;
        Frost(box,22,Tint(on?litSlot:hot?ivory:ink,on?.25f:hot?.21f:.29f));
        if(on||hot||valid)Glass(box,22,Tint(edge,hot||on?.98f:.57f),1,on||hot?2.4f:1.4f);
        if(i>=LeftCell){
            Label(new Rect(box.xMax+16,box.y,58,box.height),gearLabels[i-LeftCell],18,ivory,MiddleLeft);
            if(id<0)SlotGlyph(i,box,hot||guide?.86f:.64f);
        }
        if(id<0)return;
        var icon=IconFor(id);
        if(icon)Print(Pixels(new Rect(box.x+6,box.y+6,box.width-12,box.height-12)),icon,Tint(Color.white,source?.26f:1));
        if(id==Magazine||id==Receiver&&cargo.Complete){
            var badge=new Rect(box.xMax-32,box.yMax-28,25,21);
            Glass(badge,10,Tint(ink,.88f));Label(badge,cargo.rounds.ToString(),15,ivory,MiddleCenter,true);
        }
    }
    void ContactShade(Rect r,float opacity){
        var box=Pixels(r);
        packGlass.SetFloat("_Pane",2);
        packGlass.SetColor("_Tint",new Color(0,0,0,opacity));packGlass.SetPass(0);
        GL.Begin(GL.QUADS);
        Pen(Vector2.up,box.x,box.y);Pen(Vector2.one,box.xMax,box.y);
        Pen(Vector2.right,box.xMax,box.yMax);Pen(Vector2.zero,box.x,box.yMax);GL.End();
    }
    void ItemDetails(){
        if(chosen<0){
            Label(new Rect(85,243,487,56),"背包为空",26,mist,MiddleCenter);
            return;
        }
        string title=chosen==Receiver&&cargo.Complete?"手枪":EntryName(chosen);
        if(chosen==Magazine||chosen==Receiver&&cargo.Complete)title+="    "+cargo.rounds+" / "+Capacity;
        var icon=IconFor(chosen);
        if(icon){
            ContactShade(new Rect(169,376,318,48),.22f);
            Print(Pixels(featuredItem),icon,Tint(Color.white,itemDragging?.47f:1));
        }
        Label(new Rect(58,413,540,57),title,30,ivory,MiddleCenter,true);
    }
    void DrawInventory(){
        Vector2 mouse=itemDragging?dragPoint:proof?new Vector2(-100,-100):Pointer;
        Glass(new Rect(-24,-10,1288,735),58,new Color(0,.015f,.032f,.53f),4,31);
        Frost(new Rect(0,0,1240,688),42,Color.clear,true);
        Label(new Rect(46,21,150,58),"物品栏",32,ivory,MiddleLeft,true);
        Label(new Rect(171,26,242,52),MenuSubtitle,18,Tint(mist,.86f));
        Frost(closePack,25,Tint(ivory,closePack.Contains(mouse)?.26f:.04f));
        Line(1167,43,25,45,2.4f,ivory);Line(1167,61,25,-45,2.4f,ivory);
        ItemDetails();
        Glass(new Rect(632,41,375,469),180,new Color(.54f,.68f,.85f,.18f),4,158);
        ContactShade(new Rect(673,476,267,47),.45f);
        if(studioImage)Print(Pixels(new Rect(680,26,242,484)),studioImage,Color.white);
        int count=0;
        for(int i=0;i<BagSize;i++)if(AtCell(i)>=0)count++;
        Label(new Rect(43,496,75,45),"背包",21,ivory,MiddleLeft,true);
        Label(new Rect(106,497,168,45),count+" / "+BagSize,17,mist);
        for(int i=0;i<Cells;i++)PackSlot(i,mouse);
        if(itemDragging&&chosen>=0&&IconFor(chosen)){
            var r=new Rect(mouse.x-42,mouse.y-42,84,84);
            Frost(r,22,Tint(ink,.32f));
            Print(Pixels(r),IconFor(chosen),Color.white);
        }
    }
}
