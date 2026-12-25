using UnityEngine;
using StrikeZone.Input;
using StrikeZone.Core;
namespace StrikeZone.Gameplay {
[RequireComponent(typeof(CharacterController))]
public sealed class PracticePlayer:MonoBehaviour {
public TouchStick move; public TouchLook look; public HoldButton jump; public Transform view;
public float speed=5, gravity=-20, jumpHeight=1.2f;
CharacterController motor; float pitch, vertical; bool jumped;
void Awake()=>motor=GetComponent<CharacterController>();
void Update(){
if(!view)return;
Vector2 m=move?move.Value:Vector2.zero;
Vector2 l=look?look.Consume():Vector2.zero;
l*=GameSettings.Sensitivity*.12f;
transform.Rotate(0,l.x,0);pitch=Mathf.Clamp(pitch-l.y,-85,85);view.localRotation=Quaternion.Euler(pitch,0,0);
bool pressed=jump&&jump.Held;
if(motor.isGrounded){vertical=-2;if(pressed&&!jumped)vertical=Mathf.Sqrt(-2*gravity*jumpHeight);}
jumped=pressed;vertical+=gravity*Time.deltaTime;
motor.Move((transform.TransformDirection(new Vector3(m.x,0,m.y))*speed+Vector3.up*vertical)*Time.deltaTime);
}
}
}