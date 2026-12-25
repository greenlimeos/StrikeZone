using UnityEngine;
using UnityEngine.UI;
namespace StrikeZone.UI {
public sealed class CrosshairSettings:MonoBehaviour {
public RectTransform top,bottom,left,right;
public Image[] lines;
public void Apply(float gap,float length,float thickness,Color color){
gap=Mathf.Clamp(gap,0,40);length=Mathf.Clamp(length,2,40);thickness=Mathf.Clamp(thickness,1,8);
Set(top,new Vector2(0,gap+length/2),new Vector2(thickness,length));
Set(bottom,new Vector2(0,-gap-length/2),new Vector2(thickness,length));
Set(left,new Vector2(-gap-length/2,0),new Vector2(length,thickness));
Set(right,new Vector2(gap+length/2,0),new Vector2(length,thickness));
if(lines!=null)foreach(var line in lines)if(line)line.color=color;
}
static void Set(RectTransform r,Vector2 p,Vector2 s){if(!r)return;r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=p;r.sizeDelta=s;}
}
}