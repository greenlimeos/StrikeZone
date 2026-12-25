#if STRIKEZONE_FUSION
using System;
using System.Threading.Tasks;
using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace StrikeZone.Networking {
public sealed class HostSession : MonoBehaviour {
    private NetworkRunner runner;
    public async Task<string> Connect(string room, bool host) {
        if(runner != null) return "Session already active";
        if(string.IsNullOrWhiteSpace(room)) return "Enter a room name";
        int index=SceneUtility.GetBuildIndexByScenePath("Assets/StrikeZone/Scenes/Gameplay.unity");
        if(index<0) return "Generate gameplay and configure build scenes";
        var go=new GameObject("Fusion Runner");
        DontDestroyOnLoad(go);
        runner=go.AddComponent<NetworkRunner>();
        runner.ProvideInput=true;
        var info=new NetworkSceneInfo();
        info.AddSceneRef(SceneRef.FromIndex(index),LoadSceneMode.Single);
        try {
            var result=await runner.StartGame(new StartGameArgs {
                GameMode=host?GameMode.Host:GameMode.Client, SessionName=room.Trim(),
                PlayerCount=8, Scene=info, SceneManager=go.AddComponent<NetworkSceneManagerDefault>()
            });
            if(result.Ok) return "";
            await Disconnect();
            return result.ShutdownReason.ToString();
        } catch(Exception e){await Disconnect();return e.Message;}
    }
    public async Task Disconnect(){
        var old=runner; runner=null;
        if(old!=null) await old.Shutdown();
    }
}
}
#endif
