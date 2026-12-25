using UnityEngine;
using UnityEngine.SceneManagement;
namespace StrikeZone.Core {
public sealed class BootFlow : MonoBehaviour {
    private void Start() {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        SceneManager.LoadSceneAsync("Menu");
    }
}
}