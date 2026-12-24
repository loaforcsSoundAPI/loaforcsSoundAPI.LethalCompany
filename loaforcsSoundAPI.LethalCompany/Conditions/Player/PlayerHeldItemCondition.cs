using System.Collections.Generic;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.LethalCompany.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Player;

[SoundAPICondition("LethalCompany:player:held_item")]
public class PlayerHeldItemCondition : Condition<PlayerContext> {
	public List<ItemContentReference> Value { get; private set; }

	/// <inheritdoc/>
	public override bool EvaluateWithContext(PlayerContext context) {
		if (!context.Player) return false;
		if (!context.Player.currentlyHeldObjectServer) return false;
		if (context.Player.isPlayerDead) return false;

		return Value.Find(it => it.Value == context.Player.currentlyHeldObjectServer.itemProperties) != null;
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
				new IValidatable.ValidationResult(IValidatable.ResultType.FAIL, $"Value field for one \"LethalCompany:player:held_item\" condition in SoundPack '{Pack.Name}' is empty or missing!")
			);
		}

		return results;
	}
}