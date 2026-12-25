using UnityEngine;
using System;
namespace StrikeZone.Combat {
public sealed class Health : MonoBehaviour {
[SerializeField, Min(1)] int maximum=100;
public int Current {get;private set;}
public bool Alive=>Current>0;
public event Action<int,int> Changed;
public event Action Died;
void Awake()=>ResetHealth();
public void ResetHealth(){Current=maximum;Changed?.Invoke(Current,maximum);}
public void Damage(int amount){if(!Alive||amount<=0)return;Current=Mathf.Max(0,Current-amount);Changed?.Invoke(Current,maximum);if(!Alive)Died?.Invoke();}
}
}