using HarmonyLib;
using UnityEngine;

namespace TurnItOff.Patches;

// The particles that are on all the time and the cloud layers are never switched by the game, so this sets them when the world loads
[HarmonyPatch(typeof(EnvMan), nameof(EnvMan.Awake))]
internal static class EnvMan_Awake_Patch
{
	private static void Postfix(EnvMan __instance)
	{
		Particles.ApplyAlwaysOn(__instance);
		Misc.ApplyClouds(__instance);
	}
}

// The game turns a weather's particles on when the weather starts; this turns the ones switched off in the config back off
[HarmonyPatch(typeof(EnvMan), nameof(EnvMan.SetParticleArrayEnabled))]
internal static class EnvMan_SetParticleArrayEnabled_Patch
{
	private static void Postfix(GameObject[] psystems, bool enabled)
	{
		if (enabled && psystems != null)
		{
			Particles.HideDisabled(psystems);
		}
	}
}
