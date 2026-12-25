using UnityEngine;
using UnityEngine.EventSystems;
namespace StrikeZone.Input {
public sealed class HoldButton:MonoBehaviour,IPointerDownHandler,IPointerUpHandler {
int pointer=int.MinValue;
public bool Held=>pointer!=int.MinValue;
public void OnPointerDown(PointerEventData e){if(!Held)pointer=e.pointerId;}
public void OnPointerUp(PointerEventData e){if(pointer==e.pointerId)pointer=int.MinValue;}
void OnDisable()=>pointer=int.MinValue;
}
}