using System;
using UnityEngine;
namespace StrikeZone.Progression {
[Serializable] public sealed class SeasonProgress {
public int experience;
public int kills;
public int matches;
public int wins;
public int Level=>1+experience/1000;
public void RecordMatch(int confirmedKills,bool won){kills+=Mathf.Clamp(confirmedKills,0,100);matches++;if(won)wins++;experience+=100+Mathf.Clamp(confirmedKills,0,100)*10+(won?100:0);}
public void Save()=>PlayerPrefs.SetString("sz.season1",JsonUtility.ToJson(this));
public static SeasonProgress Load(){try{return JsonUtility.FromJson<SeasonProgress>(PlayerPrefs.GetString("sz.season1","{}"))??new SeasonProgress();}catch{return new SeasonProgress();}}
}
}