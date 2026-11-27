using HarmonyLib;
using UnityEngine;

namespace TurnItOff.Patches;

// While a piece's smoke is off, its spawner keeps its timing and blocked test but does not make the smoke. The game
// counts a spawner that has not spawned for 4 seconds as blocked, which stops smelters and puts fires out, so turning
// the spawner off would change the game; this keeps a blocked chimney working as before
[HarmonyPatch(typeof(SmokeSpawner), nameof(SmokeSpawner.Spawn))]
internal static class SmokeSpawner_Spawn_Patch
{
	private const float MinPlayerDistance = 64f;

	private static bool Prefix(SmokeSpawner __instance, float time)
	{
		var setting = Smoke.SettingFor(__instance);
		if (setting == null || setting.Value)
		{
			return true;
		}
		Player player = Player.m_localPlayer;
		if (player == null || Vector3.Distance(player.transform.position, __instance.transform.position) > MinPlayerDistance || !__instance.TestBlocked())
		{
			__instance.m_lastSpawnTime = time;
		}
		return false;
	}
}
