using UnityEngine;using UnityEngine.UI;
namespace StrikeZone.UI {public sealed class RoomScreen:MonoBehaviour {public InputField room;public Text status;
#if STRIKEZONE_FUSION
StrikeZone.Networking.HostSession session;
#endif
public async void Connect(bool host){
#if STRIKEZONE_FUSION
if(!session)session=gameObject.AddComponent<StrikeZone.Networking.HostSession>();if(status)status.text="Connecting...";var result=await session.Connect(room?room.text:"",host);if(status)status.text=string.IsNullOrEmpty(result)?"Connected":result;
#else
if(status)status.text="Import Fusion 2.1 and enable STRIKEZONE_FUSION.";
#endif
}}}