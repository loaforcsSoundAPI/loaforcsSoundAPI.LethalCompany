using System.Collections.Generic;
using JetBrains.Annotations;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.SoundPacks.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Ship;

[SoundAPICondition("LethalCompany:ship:door_state")]
public class ShipDoorStateCondition : Condition<ShipDoorContext> {
    [CanBeNull]
    public bool? Closed { get; private set; }

    public RangeOperator<float> DoorPower { get; private set; } = new(0.0f, 100.0f);

    public bool? Overheated { get; private set; }

    /// <inheritdoc/>
    public override bool EvaluateWithContext(ShipDoorContext context) {
		if (!StartOfRound.Instance) return false;
        if (!context.ShipDoor) return false;

        bool result = !Closed.HasValue || StartOfRound.Instance.hangarDoorsClosed == Closed.Value;
        if (result && DoorPower.Bounds != null) {
            result = DoorPower.EvaluateRange(context.ShipDoor.doorPower * 100.0f); // Evaluate value as a percentage.
        }
        if (result && Overheated.HasValue) {
            result = context.ShipDoor.overheated == Overheated.Value;
        }

        return result;
    }

    /// <inheritdoc/>
    public override bool EvaluateFallback(IContext context) {
        if (ShipDoorContext.FallbackShipDoor == null) return false;
        if (!ShipDoorContext.FallbackShipDoor.ShipDoor) return false;

        return EvaluateWithContext(ShipDoorContext.FallbackShipDoor);
    }

    /// <inheritdoc/>
    public override List<IValidatable.ValidationResult> Validate() {
        List<IValidatable.ValidationResult> results = base.Validate();

        if (DoorPower.Bounds != null) {
            results.AddRange(DoorPower.Validate());
        }

        return results;
    }
}