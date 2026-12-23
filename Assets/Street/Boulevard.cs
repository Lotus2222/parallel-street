using UnityEngine;

// Cross street only. Wrap out of sight beyond the flanking apartment blocks.
public sealed class Boulevard:MonoBehaviour {
    void Update(){
        Vector3 p=transform.localPosition;
        p.x=Mathf.Repeat(158f+Time.time*6.46f,194f)-97f;
        transform.localPosition=p;
    }
}
