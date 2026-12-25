using System;
using System.Collections.Generic;
using UnityEngine;
namespace StrikeZone.GameModes {
public sealed class DeathmatchRules {
public sealed class Entry { public int Kills {get;internal set;} public int Deaths {get;internal set;} }
readonly Dictionary<int,Entry> scores=new();
public IReadOnlyDictionary<int,Entry> Scores=>scores;
public float Remaining {get;private set;}
public int ScoreLimit {get;}
public bool Finished {get;private set;}
public event Action Changed;
public DeathmatchRules(float duration=300,int limit=30){Remaining=Mathf.Max(1,duration);ScoreLimit=Mathf.Max(1,limit);}
public void Join(int id){if(!scores.ContainsKey(id)){scores.Add(id,new Entry());Changed?.Invoke();}}
public void Leave(int id){if(scores.Remove(id))Changed?.Invoke();}
public void Tick(float seconds){if(Finished)return;Remaining=Mathf.Max(0,Remaining-Mathf.Max(0,seconds));Finished=Remaining<=0;}
public void RecordDeath(int victim,int killer){if(Finished||!scores.TryGetValue(victim,out var v))return;v.Deaths++;if(victim!=killer&&scores.TryGetValue(killer,out var k)){k.Kills++;Finished=k.Kills>=ScoreLimit;}Changed?.Invoke();}
}
}