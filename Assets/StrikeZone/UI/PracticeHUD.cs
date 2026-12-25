using UnityEngine;
using UnityEngine.UI;
using StrikeZone.Combat;
namespace StrikeZone.UI {
public sealed class PracticeHUD:MonoBehaviour {
public PracticeWeapon weapon; public Text ammo;
void Update(){if(weapon&&ammo)ammo.text=weapon.Reloading?"RELOADING":weapon.Ammo.ToString();}
}
}