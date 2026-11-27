using HarmonyLib;
using UnityEngine;

namespace TurnItOff.Patches;

// The snow that shows the way to a world event is switched on every second by the game while an event is on;
// this turns it back off when its setting is off
[HarmonyPatch(typeof(PersistentEventSystemDirectionHelper), nameof(PersistentEventSystemDirectionHelper.UpdatePersistentEventSystemParticleHelper))]
internal static class PersistentEventSystemDirectionHelper_Update_Patch
{
	private static void Postfix(PersistentEventSystemDirectionHelper __instance)
	{
		if (__instance.m_ps != null && Particles.IsDisabled(__instance.m_ps.name) && __instance.m_ps.emission.enabled)
		{
			ParticleSystem.EmissionModule emission = __instance.m_ps.emission;
			emission.enabled = false;
			__instance.m_ps.Clear();
		}
	}
}
