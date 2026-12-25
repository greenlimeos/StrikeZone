using UnityEngine;
using StrikeZone.Combat;
namespace StrikeZone.Gameplay {
[RequireComponent(typeof(Health))]
public sealed class PracticeTarget:MonoBehaviour {
Health health; Renderer[] visuals; Collider[] colliders; float respawn;
void Awake(){health=GetComponent<Health>();visuals=GetComponentsInChildren<Renderer>();colliders=GetComponentsInChildren<Collider>();}
void OnEnable()=>health.Died+=OnDeath;
void OnDisable()=>health.Died-=OnDeath;
void OnDeath(){SetVisible(false);respawn=Time.time+3;}
void Update(){if(!health.Alive&&Time.time>=respawn){health.ResetHealth();SetVisible(true);}}
void SetVisible(bool value){foreach(var r in visuals)r.enabled=value;foreach(var c in colliders)c.enabled=value;}
}
}