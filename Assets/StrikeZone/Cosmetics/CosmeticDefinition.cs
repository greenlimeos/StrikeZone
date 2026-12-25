using UnityEngine;
namespace StrikeZone.Cosmetics {
[CreateAssetMenu(menuName="Strike Zone/Cosmetic")]
public sealed class CosmeticDefinition:ScriptableObject {
public enum Kind { WeaponSkin, KnifeSkin, Sticker, Character }
public string itemId,displayName,collection;
public Kind type;
public Sprite icon;
public Material material;
}
}