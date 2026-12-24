using System.Collections.Generic;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.SoundPacks.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Scrap;

[SoundAPICondition("LethalCompany:item:value")]
[SoundAPICondition("LethalCompany:scrap:value")]
public class ItemValueCondition : Condition<ItemContext> {
    public RangeOperator<int> Value { get; private set; } = new(0, int.MaxValue);

    /// <inheritdoc/>
    public override bool EvaluateWithContext(ItemContext context) {
        if (!context.Item) return false;
        if (context.Item.deactivated) return false;

        return Value.EvaluateRange(context.Item.scrapValue);
    }

    /// <inheritdoc/>
	public override bool EvaluateFallback(IContext context) {
        if (ItemContext.LastItemCollected == null) return false;
        if (!ItemContext.LastItemCollected.Item) return false;

        return EvaluateWithContext(ItemContext.LastItemCollected);
    }

    /// <inheritdoc/>
    public override List<IValidatable.ValidationResult> Validate() {
        List<IValidatable.ValidationResult> results = base.Validate();

        results.AddRange(Value.Validate());

        return results;
    }
}