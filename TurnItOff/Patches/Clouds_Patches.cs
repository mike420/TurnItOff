using HarmonyLib;

namespace TurnItOff.Patches;

// The cloud layers are switched on by their RenderGroupSubscriber when the world loads and on leaving a dungeon;
// this switches them straight back off while their setting is off
[HarmonyPatch(typeof(RenderGroupSubscriber), nameof(RenderGroupSubscriber.OnGroupChanged))]
internal static class RenderGroupSubscriber_OnGroupChanged_Patch
{
	private static void Postfix(RenderGroupSubscriber __instance, bool shouldRender)
	{
		if (!shouldRender || __instance.m_renderer == null)
		{
			return;
		}
		var setting = Misc.CloudSetting(__instance.m_renderer);
		if (setting != null && !setting.Value)
		{
			__instance.m_renderer.enabled = false;
		}
	}
}

// The horizon clouds are emitted one by one by DistantFogEmitter rather than by the particle systems' emission, so
// this skips the emitter and clears what it placed while Horizon Clouds is off
[HarmonyPatch(typeof(DistantFogEmitter), nameof(DistantFogEmitter.Update))]
internal static class DistantFogEmitter_Update_Patch
{
	private static bool Prefix(DistantFogEmitter __instance)
	{
		if (MainConfig.horizonClouds.Value)
		{
			return true;
		}
		if (__instance.m_psystems != null)
		{
			foreach (UnityEngine.ParticleSystem system in __instance.m_psystems)
			{
				if (system != null && system.particleCount > 0)
				{
					system.Clear();
				}
			}
		}
		return false;
	}
}
