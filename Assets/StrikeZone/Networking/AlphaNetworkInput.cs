#if STRIKEZONE_FUSION
using Fusion;
using UnityEngine;
namespace StrikeZone.Networking {
public struct AlphaNetworkInput:INetworkInput {
public Vector2 Move;
public Vector2 Look;
public NetworkButtons Buttons;
}
public enum AlphaButton { Jump, Fire, Reload, NextWeapon }
}
#endif