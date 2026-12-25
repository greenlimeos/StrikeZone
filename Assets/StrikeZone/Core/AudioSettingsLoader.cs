using UnityEngine;
namespace StrikeZone.Core {public sealed class AudioSettingsLoader:MonoBehaviour {void Awake()=>AudioListener.volume=GameSettings.Volume;}}