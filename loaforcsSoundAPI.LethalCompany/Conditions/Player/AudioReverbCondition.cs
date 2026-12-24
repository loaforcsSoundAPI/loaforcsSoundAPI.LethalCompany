using System.Collections.Generic;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.LethalCompany.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Player;

[SoundAPICondition("LethalCompany:player:audio_reverb")]
[SoundAPICondition("LethalCompany:player:reverb_preset")]
public class AudioReverbCondition : Condition<PlayerContext> {
	public List<ReverbPresetContentReference> Value { get; private set; }

	/// <inheritdoc/>
	public override bool EvaluateWithContext(PlayerContext context) {
		if (!context.Player) return false;

		return Value.Find(it => it.Value == context.Player.reverbPreset) != null;
	}

	/// <inheritdoc/>
	public override bool EvaluateFallback(IContext context) {
		if (PlayerContext.FallbackPlayer == null) return false;
		if (!PlayerContext.FallbackPlayer.Player) return false;

		return EvaluateWithContext(PlayerContext.FallbackPlayer);
	}

	/// <inheritdoc/>
	public override List<IValidatable.ValidationResult> Validate() {
		List<IValidatable.ValidationResult> results = base.Validate();

		if (Value == null || Value.Count == 0) {
			results.Add(
				new IValidatable.ValidationResult(IValidatable.ResultType.FAIL, $"Value field for one \"LethalCompany:player:audio_reverb\" or \"LethalCompany:player:reverb_preset\" condition in SoundPack '{Pack.Name}' is empty or missing!")
			);
		}

		return results;
	}
}