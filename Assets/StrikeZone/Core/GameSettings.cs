using UnityEngine;
namespace StrikeZone.Core {
public static class GameSettings {
    public static float Sensitivity {
        get => PlayerPrefs.GetFloat("sz.sensitivity", 1f);
        set { PlayerPrefs.SetFloat("sz.sensitivity", Mathf.Clamp(value, .1f, 5f)); PlayerPrefs.Save(); }
    }
    public static float Volume {
        get => PlayerPrefs.GetFloat("sz.volume", 1f);
        set { AudioListener.volume = Mathf.Clamp01(value); PlayerPrefs.SetFloat("sz.volume", AudioListener.volume); PlayerPrefs.Save(); }
    }
}
}