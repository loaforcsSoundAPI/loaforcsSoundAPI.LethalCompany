using System.Collections.Generic;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.LethalCompany.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Enemy;

[SoundAPICondition("LethalCompany:enemy:name")]
public sealed class EnemyNameCondition : Condition<EnemyContext> {
    public List<EnemyContentReference> Value { get; private set; }

    /// <inheritdoc/>
    public override bool EvaluateWithContext(EnemyContext context) {
        if (!context.Enemy) return false;

        return Value.Find(it => it.Value == context.Enemy.enemyType) != null;
    }

    /// <inheritdoc/>
    public override List<IValidatable.ValidationResult> Validate() {
        List<IValidatable.ValidationResult> results = base.Validate();

        if (Value == null || Value.Count == 0) {
            results.Add(
                new IValidatable.ValidationResult(IValidatable.ResultType.FAIL, $"Value field for one \"LethalCompany:enemy:name\" condition in SoundPack '{Pack.Name}' is empty or missing!")
            );
        }

        return results;
    }
}