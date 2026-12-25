using UnityEditor;
using UnityEngine;
namespace StrikeZone.Editor {
public static class BuildSetup {
    [MenuItem("Strike Zone/Configure Build Scenes")]
    public static void Configure(){
        string[] names={"Boot","Menu","Gameplay"};
        var scenes=new EditorBuildSettingsScene[names.Length];
        for(int i=0;i<names.Length;i++){
            string path="Assets/StrikeZone/Scenes/"+names[i]+".unity";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null){Debug.LogError("Generate "+names[i]+" first.");return;}
            scenes[i]=new EditorBuildSettingsScene(path,true);
        }
        EditorBuildSettings.scenes=scenes;
        PlayerSettings.productName="Strike Zone";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
    }
}
}