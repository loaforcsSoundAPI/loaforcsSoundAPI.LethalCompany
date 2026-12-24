using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public class ShipDoorContext(AudioSource source, HangarShipDoor shipDoor) : IContext {
    public static ShipDoorContext FallbackShipDoor { get; internal set; }

    public AudioSource Source => source;
    public HangarShipDoor ShipDoor => shipDoor;
}