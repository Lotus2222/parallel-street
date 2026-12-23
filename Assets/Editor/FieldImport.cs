using UnityEditor;
using UnityEngine;

// Preserve stereo imaging in the beds and uncompressed transients in the short steps.
// The editor and offline capture read the same 24 kHz data as the player.
class StreetFieldImport:AssetPostprocessor
{
    void OnPreprocessAudio(){
        if(!assetPath.StartsWith("Assets/Resources/StreetSound/"))return;
        var audio=(AudioImporter)assetImporter;
        var s=audio.defaultSampleSettings;
        s.loadType=AudioClipLoadType.DecompressOnLoad;
        s.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        s.compressionFormat=assetPath.EndsWith(".ogg")?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
        s.quality=.71f;
        audio.defaultSampleSettings=s;
        audio.forceToMono=false;
    }
}