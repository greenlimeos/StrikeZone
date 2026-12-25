using System.Collections.Generic;
namespace StrikeZone.GameModes {
public sealed class InterceptionRules {
readonly Dictionary<int,int> carriers=new();
readonly HashSet<int> available=new();
readonly int total;
readonly float duration;
public int Round {get;private set;}=1;
public int AttackingTeam=>Round==1?0:1;
public int[] Scores {get;}=new int[2];
public float Remaining {get;private set;}
public bool Finished {get;private set;}
public InterceptionRules(int containers=10,float seconds=180){total=System.Math.Max(1,containers);duration=System.Math.Max(1,seconds);Reset();}
void Reset(){carriers.Clear();available.Clear();for(int i=0;i<total;i++)available.Add(i);Remaining=duration;}
public bool Pickup(int player,int team,int item){if(Finished||team!=AttackingTeam||carriers.ContainsKey(player)||!available.Remove(item))return false;carriers.Add(player,item);return true;}
public void Drop(int player){if(carriers.TryGetValue(player,out var item)){carriers.Remove(player);available.Add(item);}}
public bool Deliver(int player,int team){if(Finished||team!=AttackingTeam||!carriers.Remove(player))return false;Scores[team]++;if(Scores[team]>=total)Advance();return true;}
public void Tick(float dt){if(Finished)return;Remaining-=System.Math.Max(0,dt);if(Remaining<=0)Advance();}
void Advance(){if(Round==1){Round=2;Reset();}else{Finished=true;Remaining=0;carriers.Clear();}}
}
}