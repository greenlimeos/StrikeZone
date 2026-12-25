using UnityEngine;
using StrikeZone.Input;
namespace StrikeZone.Combat {
public sealed class PracticeWeapon:MonoBehaviour {
public WeaponDefinition definition; public Camera aim; public HoldButton fire,reload; public LayerMask hitMask=~0;
public int Ammo{get;private set;} public bool Reloading{get;private set;}
float nextShot,readyAt;
void Start(){if(definition)Ammo=definition.magazine;}
void Update(){
if(!definition||!aim)return;
if(Reloading){if(Time.time>=readyAt){Ammo=definition.magazine;Reloading=false;}return;}
if((reload&&reload.Held)||Ammo==0){if(Ammo<definition.magazine){Reloading=true;readyAt=Time.time+definition.reloadSeconds;}return;}
if(!fire||!fire.Held||Time.time<nextShot)return;
nextShot=Time.time+60f/Mathf.Max(1,definition.roundsPerMinute);Ammo--;
if(Physics.Raycast(aim.transform.position,aim.transform.forward,out var hit,definition.range,hitMask,QueryTriggerInteraction.Ignore)){
var health=hit.collider.GetComponentInParent<Health>();if(health&&health.transform.root!=transform.root)health.Damage(definition.damage);
}
}
}
}