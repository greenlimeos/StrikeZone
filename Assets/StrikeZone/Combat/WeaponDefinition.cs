using UnityEngine;
namespace StrikeZone.Combat {
[CreateAssetMenu(menuName="Strike Zone/Weapon")]
public sealed class WeaponDefinition : ScriptableObject {
    public string displayName = "Rifle";
    [Min(1)] public int magazine = 30;
    [Min(1)] public int damage = 25;
    [Min(1)] public float roundsPerMinute = 600;
    [Min(.1f)] public float reloadSeconds = 2;
    [Min(1)] public float range = 100;
}
}