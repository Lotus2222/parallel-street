using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    // Slot addresses are presentation only. The parcel owns its location.
    internal const int FilterSlot=2,CoreSlot=3;
    const int ItemCount=4,BagSize=12,LeftCell=BagSize,RightCell=13,FaceCell=14,Cells=15;
    readonly int[] packCell={0,1,2,3};
    bool inventoryOpen;
    int chosen=-1,cellFocus;
    bool BikeAccess=>BasketInReach&&BasketVisible();
    Parcel Entry(int id)=>id==FilterSlot?maskPiece:id==CoreSlot?corePiece:cargo.parts[id];
    static string EntryName(int id)=>id==FilterSlot?"磁吸面罩":id==CoreSlot?"机械核心":id==Receiver?"手枪枪身":"弹匣";
    int InPlace(Where location){
        if(cargo!=null)for(int id=0;id<ItemCount;id++)if(Entry(id)?.place==location)return id;
        return -1;
    }
    int LeftItem=>InPlace(Where.Left);
    bool Owned(int id){
        Where p=Entry(id).place;
        return p==Where.Hand||p==Where.Left||p==Where.Pack||p==Where.Worn;
    }
    int CellOf(int id){
        if(id<0)return -1;
        switch(Entry(id).place){
            case Where.Hand:return RightCell;
            case Where.Left:return LeftCell;
            case Where.Pack:return packCell[id];
            case Where.Worn:return FaceCell;
            default:return -1;
        }
    }
    int AtCell(int cell){
        for(int i=0;i<ItemCount;i++)if(CellOf(i)==cell)return i;
        return -1;
    }
    // The bicycle remains the crossing anchor. Leave carried objects
    // separately on nearby walkable ground so each can be picked up again.
    void DepartPack(){
        for(int i=0;i<ItemCount;i++){
            var p=Entry(i);
            if(p==null||p.place!=Where.Left&&p.place!=Where.Pack)continue;
            GroundNearFeet(p,true,(i+1)*.26f);
            MoveEntry(i,Where.Pavement);
        }
    }
    int FreePackCell(){
        for(int i=0;i<BagSize;i++)if(AtCell(i)<0)return i;
        return -1;
    }
    void MoveEntry(int id,Where to,int index=-1){
        if(to==Where.Pack){
            if(index<0)index=FreePackCell();
            if(index<0||index>=BagSize)return;
            packCell[id]=index;
        }
        if(id>=FilterSlot){
            var piece=Entry(id);
            if(piece.place==Where.Hand&&to!=Where.Hand)maskAmount=0;
            if(offDisplay==id&&to!=Where.Left){offDisplay=-1;offAmount=0;}
            piece.place=to;piece.world=World;
            hintTimer=3.4f;RestLoose();
            if(id==FilterSlot)DressSoldier();
        }else{
            SetParcel(id,to);RefreshCargo();
        }
    }
    bool CanMoveTo(int id,Where dest){
        if(id<0||action!=Manipulation.None||!Owned(id))return false;
        if(dest==Where.Worn)return id==FilterSlot&&!MaskWorn;
        if(dest==Where.Pack)return true;
        return (dest==Where.Left||dest==Where.Hand)&&dest!=Entry(id).place;
    }
    bool AssignItem(int id,Where dest,int index=-1){
        if(!CanMoveTo(id,dest))return false;
        if(dest==Where.Left||dest==Where.Hand){
            int other=InPlace(dest);
            if(other>=0)MoveEntry(other,Where.Pack);
        }
        if(dest==Where.Pack&&index>=0){
            int other=AtCell(index);
            if(other>=0&&other!=id)MoveEntry(other,Where.Pack,Entry(id).place==Where.Pack?packCell[id]:-1);
        }
        MoveEntry(id,dest,index);
        chosen=id;cellFocus=CellOf(id);
        ClickGun(Clack.Glove,.32f);
        return true;
    }
    void OpenInventory(){
        if(settingsOpen||cargo==null||respirator==null)return;
        OpenSettings(true);
        inventoryOpen=true;PrepareWardrobe();PrepareIcons();
        chosen=-1;
        foreach(int id in new[]{FilterSlot,CoreSlot,Receiver,Magazine}){
            if(Owned(id)){chosen=id;break;}
        }
        cellFocus=Max(0,CellOf(chosen));
    }
    int pressedCell=-1;
    bool itemDragging;
    Vector2 pressPoint,dragPoint;
    void CancelItemDrag(){pressedCell=-1;itemDragging=false;}
    static Where Destination(int i)=>i==LeftCell?Where.Left:i==RightCell?Where.Hand:i==FaceCell?Where.Worn:Where.Pack;
    static int InventoryHit(Vector2 point){
        for(int i=0;i<Cells;i++)if(CellBox(i).Contains(point))return i;
        return -1;
    }
    bool ValidDrop(int cell)=>cell>=0&&cell<Cells&&cell!=pressedCell&&CanMoveTo(chosen,Destination(cell));
    // A click only selects. Once the threshold is crossed the source
    // stays authoritative until release on a valid, compatible destination.
    void InventoryPointer(Vector2 point,bool down,bool held,bool up){
        if(down){
            CancelItemDrag();
            if(closePack.Contains(point)){CloseSettings(false);return;}
            pressedCell=chosen>=0&&featuredItem.Contains(point)?CellOf(chosen):InventoryHit(point);
            pressPoint=point;
        }
        if(pressedCell<0)return;
        dragPoint=point;
        if(!itemDragging&&(point-pressPoint).sqrMagnitude>25&&AtCell(pressedCell)>=0){
            chosen=AtCell(pressedCell);cellFocus=pressedCell;
            itemDragging=true;
        }
        if(up){
            int target=InventoryHit(point);
            if(itemDragging){
                if(ValidDrop(target))AssignItem(chosen,Destination(target),target<BagSize?target:-1);
            }else if(target==pressedCell&&AtCell(target)>=0){
                chosen=AtCell(target);cellFocus=target;
            }
            CancelItemDrag();
        }else if(!held&&!down)CancelItemDrag();
    }
    void InventoryKeys(){
        bool Down(KeyCode key)=>Input.GetKeyDown(key);
        if(Down(KeyCode.B)||Down(KeyCode.Escape)){CloseSettings(false);return;}
        InventoryPointer(Pointer,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0));
        if(!inventoryOpen||pressedCell>=0)return;
        int delta=Down(KeyCode.DownArrow)||Down(KeyCode.RightArrow)||Input.mouseScrollDelta.y<0?1:
            Down(KeyCode.UpArrow)||Down(KeyCode.LeftArrow)||Input.mouseScrollDelta.y>0?-1:0;
        if(delta!=0)for(int i=1;i<=Cells;i++){
            int next=(cellFocus+Cells+delta*i)%Cells;
            int found=AtCell(next);
            if(found>=0){cellFocus=next;chosen=found;break;}
        }
    }
}
