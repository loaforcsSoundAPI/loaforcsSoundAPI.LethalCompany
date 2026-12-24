using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using loaforcsSoundAPI.Core;
using loaforcsSoundAPI.LethalCompany.Reporting;
using loaforcsSoundAPI.Reporting;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Patches;

[HarmonyPatch(typeof(AudioReverbTrigger))]
static class AudioReverbTriggerPatch {
	[HarmonyPatch(nameof(AudioReverbTrigger.ChangeAudioReverbForPlayer)), HarmonyPostfix]
	static void LogFoundReverbPreset(ReverbPreset ___reverbPreset) {
		if (SoundReportHandler.CurrentReport == null) return;
		if (!___reverbPreset) return;

		LethalCompanySoundReport.foundReverbPresets.Add(___reverbPreset);
	}

	[HarmonyPatch(nameof(AudioReverbTrigger.changeVolume), MethodType.Enumerator), HarmonyTranspiler]
	static IEnumerable<CodeInstruction> ChangeVolumeTranspiler(IEnumerable<CodeInstruction> instructions) {
		MethodInfo audioSourceVolumeGetter = typeof(AudioSource).GetProperty(nameof(AudioSource.volume), BindingFlags.Instance | BindingFlags.Public).GetGetMethod();
		CodeMatcher codeMatcher = new CodeMatcher(instructions).MatchForward(useEnd: false,
			new(OpCodes.Ldfld), // '<changeVolume>d__20'::aud
			new(OpCodes.Callvirt, audioSourceVolumeGetter), // Match 'AudioSource.volume' call.
			new(OpCodes.Ldarg_0),
			new(OpCodes.Ldfld), // '<changeVolume>d__20'::changeVolumeTo
			new(OpCodes.Ldarg_0));

		if (codeMatcher.IsInvalid) {
			loaforcsSoundAPILethalCompany.Logger.LogError($"Could not match AudioReverbTrigger volume change in Coroutine.");

			return instructions;
		}

		object audioSourceField = codeMatcher.Operand; // '<changeVolume>d__20'::aud
		object changeVolumeToField = codeMatcher.Advance(3).Operand; // '<changeVolume>d__20'::changeVolumeTo
		codeMatcher.Start().MatchForward(useEnd: false,
			new(OpCodes.Ldarg_0),
			new(OpCodes.Ldc_I4_M1),
			new(OpCodes.Stfld)); // '<changeVolume>d__20'::'<>1__state' = -1

		if (codeMatcher.IsInvalid) {
			loaforcsSoundAPILethalCompany.Logger.LogError($"Could not match initial state assignment in Coroutine.");

			return instructions;
		}

		MethodInfo overrideChangeVolumeToInfo = typeof(AudioReverbTriggerPatch).GetMethod(nameof(OverrideChangeVolumeTo), BindingFlags.Static | BindingFlags.NonPublic);
		return codeMatcher.Advance(1).Insert(
			new(OpCodes.Ldfld, audioSourceField), // '<changeVolume>d__20'::aud
			new(OpCodes.Ldarg_0),
			new(OpCodes.Ldflda, changeVolumeToField), // '<changeVolume>d__20'::changeVolumeTo
			new(OpCodes.Call, overrideChangeVolumeToInfo), // Call 'OverrideChangeVolumeTo()' with the volume given as a ref parameter.
			new(OpCodes.Ldarg_0))
		.InstructionEnumeration();
	}

	static void OverrideChangeVolumeTo(AudioSource source, ref float changeVolumeTo) {
		AudioSourceAdditionalData data = AudioSourceAdditionalData.GetOrCreate(source);
		if (data.ReplacedWith?.Overrides?.Volume.HasValue == true) {
			changeVolumeTo = data.ReplacedWith.Overrides.Volume.Value; // Set 'AudioReverbTrigger.audioChanges.audioVolume' field.

			// TODO: Log properly, if AudioSourceAdditionalData Debugger is enabled.
			loaforcsSoundAPILethalCompany.Logger.LogInfo($"Changed {source} (gameobject: {source.name}) AudioReverbTrigger volume to: {changeVolumeTo})!");
			// Debuggers.AudioSourceAdditionalData?.Log($"Changed {source} (gameobject: {source.name}) AudioReverbTrigger volume to: {changeVolumeTo})");
		}
	}
}