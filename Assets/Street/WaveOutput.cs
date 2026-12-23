using System.IO;
using UnityEngine;
public partial class SummerSound
{
    static void WriteWave(float[] mix,string path){
        using(var writer=new BinaryWriter(File.Create(path))){
            writer.Write(0x46464952); writer.Write(36+mix.Length*2);writer.Write(0x45564157);
            writer.Write(0x20746d66);writer.Write(16);writer.Write((short)1);writer.Write((short)1);
            writer.Write(rate);writer.Write(rate*2);writer.Write((short)2);writer.Write((short)16);
            writer.Write(0x61746164);writer.Write(mix.Length*2);
            foreach(float v in mix)writer.Write((short)(Mathf.Clamp(v*2.45f,-1,1)*32767));
        }
    }
}
