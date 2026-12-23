using UnityEngine;

public class LastTrain : MonoBehaviour
{
    void OnEnable(){Update();}
    void Update(){
        float x=Mathf.Repeat(106+Time.time*9.36f,201)-100.5f;
        transform.position=new Vector3(0,0,93.8f)+transform.right*x;
    }
}
