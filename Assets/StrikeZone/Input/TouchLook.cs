using UnityEngine;
using UnityEngine.EventSystems;
namespace StrikeZone.Input {
public sealed class TouchLook : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
    private int pointer=int.MinValue;
    private Vector2 delta;
    public void OnPointerDown(PointerEventData e){if(pointer==int.MinValue) pointer=e.pointerId;}
    public void OnDrag(PointerEventData e){if(e.pointerId==pointer) delta+=e.delta;}
    public void OnPointerUp(PointerEventData e){if(e.pointerId==pointer) pointer=int.MinValue;}
    public Vector2 Consume(){var result=delta;delta=Vector2.zero;return result;}
    private void OnDisable(){pointer=int.MinValue;delta=Vector2.zero;}
}
}