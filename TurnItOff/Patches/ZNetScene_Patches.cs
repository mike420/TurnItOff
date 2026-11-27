using HarmonyLib;

namespace TurnItOff.Patches;

// The edge cloud, ocean cloud and swamp mist prefabs are registered here; this adds the component that switches their copies in the world
[HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
internal static class ZNetScene_Awake_Patch
{
	private static void Postfix(ZNetScene __instance)
	{
		SpawnedEffects.AddToPrefabs(__instance);
	}
}
