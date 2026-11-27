using HarmonyLib;

namespace TurnItOff.Patches;

// The Mistlands mist is spawned by ParticleMist itself, and the global mist is not part of any weather, so the game never
// stops it; this skips the spawning and clears the mist while its setting is off. Turning it back on lets it spawn again
[HarmonyPatch(typeof(ParticleMist), nameof(ParticleMist.Update))]
internal static class ParticleMist_Update_Patch
{
	private static bool Prefix(ParticleMist __instance)
	{
		if (__instance.m_ps == null || !Particles.IsDisabled(__instance.m_ps.name))
		{
			return true;
		}
		if (__instance.m_ps.particleCount > 0)
		{
			__instance.m_ps.Clear();
		}
		return false;
	}
}
