using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public class DropshipContext(AudioSource source, ItemDropship dropship) : IContext {
    public static DropshipContext FallbackDropship { get; internal set; }

    public AudioSource Source => source;
    public ItemDropship Dropship => dropship;
}