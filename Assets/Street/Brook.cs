using System.Collections.Generic;
using UnityEngine;

public sealed class Brook : MonoBehaviour
{
    public List<Transform> drops=new List<Transform>(),fish=new List<Transform>(),rotors=new List<Transform>();
    public List<Vector3> points=new List<Vector3>(),shoal=new List<Vector3>();
    public List<float> sizes=new List<float>(),reach=new List<float>();
    public List<Transform> bodies=new List<Transform>(),wings=new List<Transform>();
    public List<Vector3> rests=new List<Vector3>();
    public void Float(Transform t,float s){drops.Add(t);points.Add(t.localPosition);sizes.Add(s);}
    public void Swim(Transform t,float r){fish.Add(t);shoal.Add(t.localPosition);reach.Add(r);}
    // Only the first three fish belong to the CRT. Their animation loses
    // frames before the signal disappears. Fish in floating bubbles stay live.
    internal float channelLoss;
    float heldFrame;
    void OnEnable(){SetTime(Time.timeSinceLevelLoad);}
    void Update(){SetTime(Time.timeSinceLevelLoad);}
    public void SetTime(float t){
        for(int j=0;j<rotors.Count;j++)rotors[j].localRotation=Quaternion.Euler(0,0,57*j+(14.2f+j*2.71f)*t);
        for(int j=0;j<bodies.Count;j++){
            float phase=Mathf.Repeat(t*.104f+j*.318f,1);
            float a=phase*2*Mathf.PI;
            float air=Mathf.Pow(Mathf.Max(0,Mathf.Sin((phase-.23f)*4.89f)),2);
            float pulse=2*Mathf.PI*t*(j==0?6.34f:7.21f)+j;
            float beat=Mathf.Lerp(40+27*Mathf.Sin(2*a),18+52*Mathf.Sin(pulse),Mathf.Min(1,air*5));
            float side=j==2?-1:1;
            bodies[j].position=rests[j]+air*new Vector3(side*(.651f+.443f*Mathf.Cos(3*a)),
                .4f+.123f*Mathf.Sin(4*a)+.028f*Mathf.Sin(pulse),.879f*Mathf.Sin(2*a));
            bodies[j].rotation=Quaternion.Euler(-8-14*air,38+air*(221+phase*360),12*air*Mathf.Sin(4*a));
            for(int m=0;m<2;m++)wings[j*2+m].localRotation=Quaternion.Euler(0,0,m==0?-beat:beat);
        }
        for(int j=0;j<drops.Count;j++){
            float k=j*11.3f+t*(.414f+.086f*(j%3));
            float r=sizes[j];
            drops[j].localPosition=points[j]+r*new Vector3(.414f*Mathf.Sin(k*.726f),
                .679f*Mathf.Sin(k)+.217f*Mathf.Cos(k*.621f),.293f*Mathf.Cos(k*.637f));
        }
        float delay=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.58f,channelLoss));
        if(delay<=0||t<heldFrame||(channelLoss<.51f&&t-heldFrame>.57f*delay))heldFrame=t;
        for(int j=0;j<fish.Count;j++){
            float a=(.724f+.069f*(j%4))*(j<3?heldFrame:t)+j*2.671f;
            float r=reach[j],s=Mathf.Sin(a);
            fish[j].localPosition=shoal[j]+r*new Vector3(s,.201f*Mathf.Sin(2*a),-.213f*Mathf.Cos(a));
            fish[j].localRotation=Quaternion.Euler(0,Mathf.Atan2(-s*.223f,Mathf.Cos(a))*Mathf.Rad2Deg,6*Mathf.Cos(2*a));
        }
    }
}
