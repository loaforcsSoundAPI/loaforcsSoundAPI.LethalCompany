using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public class VehicleContext(AudioSource source, VehicleController vehicle) : IContext {
    public static VehicleContext FallbackVehicle { get; internal set; }

    public AudioSource Source => source;
    public VehicleController Vehicle => vehicle;
}