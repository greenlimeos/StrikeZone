using UnityEngine;
namespace StrikeZone.Gameplay {
public sealed class SpawnPoint:MonoBehaviour {
public static SpawnPoint Choose(Vector3 avoid){
var points=FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
SpawnPoint best=null;float distance=-1;
foreach(var point in points){float d=(point.transform.position-avoid).sqrMagnitude;if(d>distance){best=point;distance=d;}}
return best;
}
}
}