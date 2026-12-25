#if STRIKEZONE_FUSION
using Fusion;
using UnityEngine;
using StrikeZone.Combat;
using StrikeZone.Gameplay;
namespace StrikeZone.Networking {
[RequireComponent(typeof(NetworkTransform))]
public sealed class AlphaNetworkPlayer:NetworkBehaviour {
public WeaponDefinition[] weapons;
public Transform view;
public Camera localCamera;
public LayerMask worldMask=~0;
[Networked] public int Health {get;set;}
[Networked] public int Ammo {get;set;}
[Networked] public int WeaponIndex {get;set;}
[Networked] public int Kills {get;set;}
[Networked] public int Deaths {get;set;}
[Networked] public float Pitch {get;set;}
[Networked] public TickTimer Cooldown {get;set;}
[Networked] public TickTimer Reload {get;set;}
[Networked] public TickTimer Respawn {get;set;}
[Networked] NetworkButtons Previous {get;set;}
public override void Spawned(){
if(localCamera)localCamera.enabled=Object.HasInputAuthority;
if(Object.HasStateAuthority){Health=100;Equip(0);}
}
void Equip(int index){if(weapons==null||weapons.Length==0)return;WeaponIndex=index%weapons.Length;Ammo=weapons[WeaponIndex].magazine;Reload=TickTimer.None;}
public override void FixedUpdateNetwork(){
if(!Object.HasStateAuthority)return;
if(Health<=0){if(Respawn.Expired(Runner)){var p=SpawnPoint.Choose(transform.position);if(p)GetComponent<NetworkTransform>().Teleport(p.transform.position,p.transform.rotation);Health=100;Equip(WeaponIndex);}return;}
if(!GetInput<AlphaNetworkInput>(out var input))return;
var pressed=input.Buttons.GetPressed(Previous);Previous=input.Buttons;
var look=Vector2.ClampMagnitude(input.Look,30);
transform.Rotate(0,look.x,0);Pitch=Mathf.Clamp(Pitch-look.y,-85,85);
var movement=Vector2.ClampMagnitude(input.Move,1);
var step=transform.TransformDirection(new Vector3(movement.x,0,movement.y))*5*Runner.DeltaTime;
if(step.sqrMagnitude>0&&!Physics.SphereCast(transform.position+Vector3.up*.6f,.25f,step.normalized,step.magnitude,worldMask,QueryTriggerInteraction.Ignore))transform.position+=step;
if(weapons==null||weapons.Length==0)return;
if(pressed.IsSet((int)AlphaButton.NextWeapon))Equip(WeaponIndex+1);
var w=weapons[WeaponIndex];if(!w)return;
if(Reload.IsRunning){if(!Reload.Expired(Runner))return;Ammo=w.magazine;Reload=TickTimer.None;}
if(Ammo==0||pressed.IsSet((int)AlphaButton.Reload)){if(Ammo<w.magazine)Reload=TickTimer.CreateFromSeconds(Runner,w.reloadSeconds);return;}
if(!input.Buttons.IsSet((int)AlphaButton.Fire)||!Cooldown.ExpiredOrNotRunning(Runner))return;
Cooldown=TickTimer.CreateFromSeconds(Runner,60f/Mathf.Max(1,w.roundsPerMinute));Ammo--;
var origin=transform.position+Vector3.up*1.6f;
var direction=Quaternion.Euler(Pitch,transform.eulerAngles.y,0)*Vector3.forward;
if(Physics.Raycast(origin,direction,out var hit,w.range,worldMask,QueryTriggerInteraction.Ignore)){
var target=hit.collider.GetComponentInParent<AlphaNetworkPlayer>();if(target&&target!=this&&target.Health>0){target.Health=Mathf.Max(0,target.Health-w.damage);if(target.Health==0){Kills++;target.Deaths++;target.Respawn=TickTimer.CreateFromSeconds(Runner,3);}}
}
}
public override void Render(){if(view)view.localRotation=Quaternion.Euler(Pitch,0,0);}
}
}
#endif