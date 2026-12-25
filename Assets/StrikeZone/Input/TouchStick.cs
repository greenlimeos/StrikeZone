using UnityEngine;
using UnityEngine.EventSystems;
namespace StrikeZone.Input {
public sealed class TouchStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
    public Vector2 Value { get; private set; }
    private int pointer = int.MinValue;
    public void OnPointerDown(PointerEventData e) { if(pointer != int.MinValue) return; pointer=e.pointerId; OnDrag(e); }
    public void OnDrag(PointerEventData e) {
        if(e.pointerId != pointer) return;
        var rect = (RectTransform)transform;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out var p))
            Value=Vector2.ClampMagnitude((p-rect.rect.center)/Mathf.Max(1,Mathf.Min(rect.rect.width,rect.rect.height)*.5f),1);
    }
    public void OnPointerUp(PointerEventData e) { if(e.pointerId==pointer) ResetStick(); }
    private void OnDisable()=>ResetStick();
    private void ResetStick(){pointer=int.MinValue; Value=Vector2.zero;}
}
}