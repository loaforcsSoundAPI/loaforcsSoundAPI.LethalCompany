using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public struct ItemContext(AudioSource source, GrabbableObject item) : IContext {
    public static GrabbableObject LastItemCollected { get; internal set; } // TODO: Maybe have multiple different Item fallbacks, with a way to pick between them?
    public readonly AudioSource Source => source;
    public readonly GrabbableObject Item => item;
    public readonly Item ItemProperties => item ? item.itemProperties : null;
}