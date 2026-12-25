using System;
namespace StrikeZone.GameModes {
public sealed class DefuseRules {
public enum Phase { Buy, Live, Planted, Ended }
public enum Team { Attack, Defense }
public Phase State {get;private set;}=Phase.Buy;
public Team? Winner {get;private set;}
public float Remaining {get;private set;}=15;
public int AttackScore {get;private set;}
public int DefenseScore {get;private set;}
public event Action<Team> RoundEnded;
public void Tick(float dt){if(State==Phase.Ended)return;Remaining=Math.Max(0,Remaining-Math.Max(0,dt));if(Remaining>0)return;if(State==Phase.Buy){State=Phase.Live;Remaining=120;}else End(State==Phase.Planted?Team.Attack:Team.Defense);}
public bool Plant(){if(State!=Phase.Live)return false;State=Phase.Planted;Remaining=40;return true;}
public bool Defuse(){if(State!=Phase.Planted)return false;End(Team.Defense);return true;}
public void Elimination(int attackers,int defenders){if(State!=Phase.Live&&State!=Phase.Planted)return;if(defenders==0)End(Team.Attack);else if(attackers==0&&State!=Phase.Planted)End(Team.Defense);}
void End(Team team){State=Phase.Ended;Winner=team;if(team==Team.Attack)AttackScore++;else DefenseScore++;RoundEnded?.Invoke(team);}
public void NextRound(){if(State!=Phase.Ended)return;State=Phase.Buy;Winner=null;Remaining=15;}
}
}