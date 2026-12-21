using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public class ItemContext(AudioSource source, GrabbableObject item) : IContext {
    public static ItemContext LastItemCollected { get; internal set; } // TODO: Maybe have multiple different Item fallbacks, with a way to pick between them?

    public AudioSource Source => source;
    public GrabbableObject Item => item;
    public Item ItemProperties => item ? item.itemProperties : null;
}