using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Player;

[SoundAPICondition("LethalCompany:player:is_alone")]
public class PlayerAloneCondition : Condition<PlayerContext> {
	public bool? Value { get; private set; }

	/// <inheritdoc/>
	public override bool EvaluateWithContext(PlayerContext context) {
		if (!context.Player) return false;

		return context.Player.isPlayerAlone == (Value ?? true);
	}

	/// <inheritdoc/>
	public override bool EvaluateFallback(IContext context) {
		if (PlayerContext.FallbackPlayer == null) return false;
		if (!PlayerContext.FallbackPlayer.Player) return false;

		return EvaluateWithContext(PlayerContext.FallbackPlayer);
	}
}