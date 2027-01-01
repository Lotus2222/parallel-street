using UnityEngine;
using static UnityEngine.Mathf;

// The three valve openings drive both the sound and the face. Pitch values
// are the initial, stressed and released speeds of a little vibrating reed.
internal sealed class MerchantVoice
{
    const int Rate=24000;
    const float Tau=2*PI;
    static readonly float[] Onset={.05f,.36f,.85f};
    readonly struct Syllable
    {
        public readonly float length,gain,from,stress,to;
        public Syllable(float seconds,float level,float a,float b,float c){
            length=seconds;gain=level;from=a;stress=b;to=c;
        }
        public float Pressure(float t){
            if(t<=0 || t>=length)return 0;
            float u=t/length;
            return gain*SmoothStep(0,1,t/.022f)*SmoothStep(1,0,(u-.54f)/.46f)
                *(.84f+.16f*Cos(9*u-1.45f));
        }
    }
    static readonly Syllable[,] Speech={
        // A short call, a listening pause, then a second look.
        {new Syllable(.16f,.77f,132,194,153),new Syllable(.28f,1,159,218,159),new Syllable(.27f,.74f,121,131,173)},
        // Two hesitant pumps, then the pressure rises on the question.
        {new Syllable(.24f,.64f,144,123,107),new Syllable(.13f,.51f,128,158,132),new Syllable(.46f,1,110,139,224)},
        // The long middle stroke accompanies the presenting gesture.
        {new Syllable(.13f,.76f,120,148,122),new Syllable(.43f,1,136,226,176),new Syllable(.19f,.81f,185,148,113)},
        // A last little puff as the valve closes.
        {new Syllable(.27f,1,171,208,140),new Syllable(.19f,.81f,163,145,115),new Syllable(.36f,.6f,139,122,86)},
        // A soft double intake and the long, newly steady exhale on the bow.
        {new Syllable(.22f,.63f,110,146,154),new Syllable(.34f,.88f,152,221,175),new Syllable(.48f,.9f,178,191,116)}
    };
    public static float Accent(int index,float t){
        float a=0;
        for(int j=0;j<3;j++)a+=Speech[index,j].Pressure(t-Onset[j]);
        return Clamp01(a);
    }

    readonly AudioClip[] clips;
    readonly AudioClip[] heels=new AudioClip[2];
    public MerchantVoice(bool steam){
        clips=new AudioClip[steam?4:5];
        for(int k=0;k<clips.Length;k++){
            float[] data=Render(steam,k);
            var clip=AudioClip.Create((steam?"Valve ":"Receiver ")+k,data.Length,1,Rate,false);
            clip.SetData(data,0);
            clips[k]=clip;
        }
        if(steam)for(int side=0;side<2;side++){
            // Heel, toe, then a short pressure release from the shin.
            var samples=new float[Rate/5];
            var rng=new System.Random(963+side);
            float air=0;
            for(int i=0;i<samples.Length;i++){
                float t=i/(float)Rate;
                float noise=(float)rng.NextDouble()*2-1;
                air+=.43f*(noise-air);
                float heel=Exp(-54*t)*(.32f*Sin(Tau*(158+side*11)*t)+.29f*noise)
                          +.2f*Exp(-38*t)*Sin(Tau*(1430+side*124)*t);
                float u=Max(0,t-.039f);
                float toe=u>0?.23f*Exp(-80*u)*(.58f*noise+Sin(Tau*719*u)):0;
                samples[i]=(heel+toe+.16f*air*Exp(-19*u))*Clamp01((samples.Length-i)/180f);
            }
            heels[side]=AudioClip.Create("Boot "+side,samples.Length,1,Rate,false);
            heels[side].SetData(samples,0);
        }
    }
    public AudioClip Phrase(int index)=>clips[index];
    public AudioClip Heel(int index)=>heels[index];
    public void Dispose(){
        foreach(var c in heels)if(c)Object.Destroy(c);
        for(int k=0;k<clips.Length;k++){
            if(clips[k])Object.Destroy(clips[k]);
            clips[k]=null;
        }
    }

    static float[] Render(bool steam,int index){
        var x=new float[Rate*3/2];
        var rng=new System.Random((steam?1117:4111)+index*317);
        float Noise()=>2*(float)rng.NextDouble()-1;
        // An inharmonic pair of shell resonances over a short contact.
        void Click(float at,float gain,float centre,float decay){
            int offset=RoundToInt(at*Rate);
            int end=Min(x.Length-offset,RoundToInt(decay*6*Rate));
            for(int i=0;i<end;i++){
                float t=i/(float)Rate,r=Tau*centre*t;
                float hit=Noise()*Exp(-t*490);
                float rim=(.44f*Sin(r)+.24f*Sin(1.634f*r))*Exp(-t/decay);
                x[i+offset]+=gain*Min(1,i/7f)*(hit+rim);
            }
        }
        for(int j=0;j<3;j++){
            var s=Speech[index,j];
            float start=Onset[j],stop=start+s.length;
            if(steam){
                // The valve breathes out after the spring catches.
                Click(start,.15f*s.gain,1078,.012f);
                Click(start+.033f,.097f*s.gain,1347,.009f);
                Click(stop-.018f,.12f*s.gain,834,.016f);
                int offset=RoundToInt((stop-.052f)*Rate);
                float a=0,b=0;
                for(int i=0;i<Rate/5;i++){
                    float t=i/(float)Rate;
                    a+=.51f*(Noise()-a);b+=.135f*(a-b);
                    x[offset+i]+=.22f*s.gain*(a-b)*SmoothStep(0,1,t/.037f)*Exp(-t*21);
                }
            }else{
                Click(start,.25f*s.gain,561,.021f);
                Click(start+.013f,.12f*s.gain,2064,.039f);
                if(j==(index==1?0:2)){
                    Click(stop,index==2?.19f:.085f,2318,.043f);
                    Click(stop+.048f,.061f,1931,.031f);
                }
            }
            int first=RoundToInt(start*Rate),count=RoundToInt(s.length*Rate);
            float phase=0,high=0,low=0,drift=0,cone=0;
            for(int i=0;i<count;i++){
                float t=i/(float)Rate,u=t/s.length;
                float pitch=u<.34f?SmoothStep(s.from,s.stress,u/.34f):SmoothStep(s.stress,s.to,(u-.34f)/.66f);
                float n=Noise();
                high+=.54f*(n-high);
                low+=.093f*(high-low);
                drift+=.016f*(low-drift);
                pitch*=steam?1.86f+.04f*Sin(38*t)+.11f*drift+.25f*Sin(PI*u+j):
                    1+.023f*Sin(93*t)+.51f*drift;
                phase+=pitch/Rate;
                phase-=Floor(phase);
                float p=Tau*phase,air=high-low;
                // Each new reed pulse excites the hollow mouth. Shortening the
                // cavity during a stroke changes the vowel as well as the pitch.
                float open=Sin(PI*u);
                float cavity=(steam?730:469)+235*open+73*((index+j)%3);
                float vowel=Sin(p*cavity/pitch)*Exp(-4.3f*phase)*(1-phase);
                float y;
                if(steam){
                    float reed=Sin(p+.11f*Sin(p))+.135f*Sin(2*p+.18f);
                    y=.285f*reed+.18f*vowel+air*(.13f+.22f*(1-open)+.047f*reed);
                }else{
                    float buzz=.37f*Sin(p+.67f*Sin(2*p))+.28f*Sin(2*p)+.83f*vowel;
                    float grit=.86f+.13f*Sin(146*t)+.24f*low;
                    float radio=(float)System.Math.Tanh(buzz*grit*1.95f)+.25f*air;
                    cone+=.411f*(radio-cone);
                    y=.49f*cone;
                }
                x[first+i]+=s.Pressure(t)*y;
            }
        }
        // Mechanical punctuation in the gaps between the reed strokes.
        if(steam&&index==1){
            for(int i=0;i<6;i++)Click(.56f+.034f*i+.003f*i*i,.16f,1570-58*i,.017f);
        }else if(steam&&index==2){
            Click(.72f,.21f,1221,.075f);Click(1.17f,.23f,1652,.084f);
        }else if(!steam&&index==2){
            Click(1.17f,.18f,1627,.102f);Click(1.20f,.14f,2872,.086f);
        }
        // Match perceived levels without driving the short metal hits to full scale.
        float sum=0,peak=0,dc=0;
        for(int i=0;i<x.Length;i++){
            dc+=.007f*(x[i]-dc);
            x[i]-=dc;
            sum+=x[i]*x[i];peak=Max(peak,Abs(x[i]));
        }
        float level=Min(.63f/peak,.105f/Sqrt(sum/x.Length));
        for(int i=0;i<x.Length;i++)x[i]*=level*Min(1,(x.Length-1-i)/480f);
        return x;
    }
}
