using System.Collections.Generic;
namespace StrikeZone.GameModes {
public sealed class ArmsRaceRules {
readonly Dictionary<int,int> stages=new();
readonly int count;
public int? Winner {get;private set;}
public ArmsRaceRules(int weaponCount){count=System.Math.Max(1,weaponCount);}
public void Join(int id){if(!stages.ContainsKey(id))stages.Add(id,0);}
public void Leave(int id)=>stages.Remove(id);
public int Stage(int id)=>stages.TryGetValue(id,out var stage)?stage:0;
public void Kill(int killer,int victim){if(Winner.HasValue||killer==victim||!stages.ContainsKey(killer)||!stages.ContainsKey(victim))return;int next=Stage(killer)+1;if(next>=count)Winner=killer;else stages[killer]=next;}
}
}