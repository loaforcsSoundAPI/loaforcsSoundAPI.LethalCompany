using GameNetcodeStuff;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public class PlayerContext(AudioSource source, PlayerControllerB player) : IContext {
	public static PlayerContext FallbackPlayer { get; internal set; }

	public AudioSource Source => source;
	public PlayerControllerB Player => player;
}