using HarmonyLib;

namespace TurnItOff.Patches;

// The game skips clutter entries that are not enabled when it grows a patch of ground, so the entries are set to match
// the Ground Clutter settings just before
[HarmonyPatch(typeof(ClutterSystem), nameof(ClutterSystem.GenerateVegPatch))]
internal static class ClutterSystem_GenerateVegPatch_Patch
{
	private static void Prefix(ClutterSystem __instance)
	{
		Misc.SyncClutter(__instance);
	}
}
