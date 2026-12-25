using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using StrikeZone.Combat;
using StrikeZone.Gameplay;
namespace StrikeZone.Editor {
public static class AlphaContentGenerator {
const string Root="Assets/StrikeZone";
[MenuItem("Strike Zone/Generate Alpha Weapons")]
public static void Weapons(){
if(!AssetDatabase.IsValidFolder(Root+"/Configuration"))AssetDatabase.CreateFolder(Root,"Configuration");
Make("Rifle",30,25,600,2,100);Make("Pistol",12,34,300,1.4f,60);Make("SMG",25,18,850,1.8f,45);AssetDatabase.SaveAssets();}
static void Make(string name,int ammo,int damage,float rpm,float reload,float range){
string path=Root+"/Configuration/"+name+".asset";if(AssetDatabase.LoadMainAssetAtPath(path))return;
var w=ScriptableObject.CreateInstance<WeaponDefinition>();w.displayName=name;w.magazine=ammo;w.damage=damage;w.roundsPerMinute=rpm;w.reloadSeconds=reload;w.range=range;AssetDatabase.CreateAsset(w,path);}
[MenuItem("Strike Zone/Make Depot Map")] public static void Depot()=>Map("Depot",false);
[MenuItem("Strike Zone/Make Courtyard Map")] public static void Courtyard()=>Map("Courtyard",true);
static void Map(string name,bool courtyard){
if(!AssetDatabase.IsValidFolder(Root+"/Scenes"))AssetDatabase.CreateFolder(Root,"Scenes");
string path=Root+"/Scenes/"+name+".unity";if(AssetDatabase.LoadMainAssetAtPath(path))return;
if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
var geometry=new GameObject("Geometry").transform;
Block(geometry,"Floor",new Vector3(0,-.5f,0),new Vector3(32,1,32));
for(int i=-1;i<=1;i+=2){Block(geometry,"Boundary",new Vector3(i*16,2,0),new Vector3(1,4,32));Block(geometry,"Boundary",new Vector3(0,2,i*16),new Vector3(32,4,1));}
for(int i=0;i<6;i++){float x=(i%3-1)*8;float z=i<3?-5:5;Block(geometry,"Cover",new Vector3(x,1.5f,z),courtyard?new Vector3(3,3,3):new Vector3(5,3,2));}
for(int i=0;i<8;i++){var p=new GameObject("Spawn "+i);p.transform.position=new Vector3(i%2==0?-12:12,.1f,(i/2-1.5f)*7);p.AddComponent<SpawnPoint>();}
EditorSceneManager.SaveScene(scene,path);}
static void Block(Transform parent,string name,Vector3 position,Vector3 scale){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent);g.transform.position=position;g.transform.localScale=scale;}
}
}