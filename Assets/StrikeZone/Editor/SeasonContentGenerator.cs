using UnityEditor;
using UnityEngine;
using StrikeZone.Combat;
namespace StrikeZone.Editor {
public static class SeasonContentGenerator {
[MenuItem("Strike Zone/Generate Season Arsenal")]
public static void Generate(){
const string folder="Assets/StrikeZone/Configuration";
if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/StrikeZone","Configuration");
Create(folder,"Compact SMG",30,22,800,2,50);
Create(folder,"Pump Shotgun Prototype",8,80,65,3,18);
Create(folder,"Curved Blade Prototype",1,55,90,.1f,2);
Create(folder,"Tactical Blade Prototype",1,50,100,.1f,2);
AssetDatabase.SaveAssets();}
static void Create(string folder,string name,int ammo,int damage,float rpm,float reload,float range){
var path=folder+"/"+name+".asset";if(AssetDatabase.LoadMainAssetAtPath(path))return;
var w=ScriptableObject.CreateInstance<WeaponDefinition>();w.displayName=name;w.magazine=ammo;w.damage=damage;w.roundsPerMinute=rpm;w.reloadSeconds=reload;w.range=range;AssetDatabase.CreateAsset(w,path);}
}
}