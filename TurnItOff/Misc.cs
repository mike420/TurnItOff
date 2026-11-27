using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace TurnItOff;

// The Clouds and Ground Clutter settings: the game's cloud layers and ground clutter, which are not particle systems
internal static class Misc
{
	// The cloud layers under the environment object that are drawn: the main layer is EnvMan.m_clouds
	// (Clouds/offset/cloud_plane_upper_downside), and the distant clouds are CloudCylinder/cylinder. The other planes
	// under Clouds/offset are inactive in the game and never drawn
	internal static ConfigEntry<bool> CloudSetting(Renderer renderer)
	{
		if (renderer == null)
		{
			return null;
		}
		EnvMan envMan = EnvMan.instance;
		if (envMan != null && renderer == envMan.m_clouds)
		{
			return MainConfig.clouds;
		}
		if (renderer.name == "cylinder" && renderer.transform.parent != null && renderer.transform.parent.name == "CloudCylinder")
		{
			return MainConfig.distantClouds;
		}
		return null;
	}

	// Shows or hides the cloud layers to match their settings. Both have a RenderGroupSubscriber, which switches them
	// off indoors and on again outdoors; that switch is patched to keep them off, and turning one back on here leaves
	// it off while its render group is not showing
	internal static void ApplyClouds(EnvMan envMan)
	{
		if (envMan == null)
		{
			return;
		}
		foreach (Renderer renderer in envMan.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			ConfigEntry<bool> setting = CloudSetting(renderer);
			if (setting == null)
			{
				continue;
			}
			bool shown = setting.Value && IsGroupShowing(renderer);
			if (renderer.enabled != shown)
			{
				renderer.enabled = shown;
			}
		}
	}

	private static bool IsGroupShowing(Renderer renderer)
	{
		RenderGroupSubscriber subscriber = renderer.GetComponent<RenderGroupSubscriber>();
		return subscriber == null || RenderGroupSystem.IsGroupActive(subscriber.Group);
	}

	// Set when a clutter setting changes, so the next update turns the game's clutter entries on or off again
	private static bool s_clutterDirty = true;
	private static int s_clutterCount = -1;

	// The clutter system last synced. Each world load makes a new one with fresh entries, which need syncing even when
	// they number the same as the last world's
	private static ClutterSystem s_clutterSystem;

	// The game's own on/off for each clutter entry, so entries it turned off stay off whatever the settings say
	private static readonly Dictionary<ClutterSystem.Clutter, bool> s_vanillaEnabled = new Dictionary<ClutterSystem.Clutter, bool>();

	// Clears the clutter showing now, so the game grows it again to match the changed settings
	internal static void ApplyClutter()
	{
		s_clutterDirty = true;
		ClutterSystem.instance?.ClearAll();
	}

	// Turns each clutter entry on or off to match its settings. The biome location lists add entries after the clutter
	// system starts, so this runs again whenever the number of entries changes
	internal static void SyncClutter(ClutterSystem system)
	{
		if (system == null || system.m_clutter == null || (!s_clutterDirty && system == s_clutterSystem && system.m_clutter.Count == s_clutterCount))
		{
			return;
		}
		s_clutterDirty = false;
		s_clutterSystem = system;
		s_clutterCount = system.m_clutter.Count;

		foreach (ClutterSystem.Clutter entry in system.m_clutter)
		{
			if (entry == null)
			{
				continue;
			}
			if (!s_vanillaEnabled.TryGetValue(entry, out bool vanilla))
			{
				vanilla = entry.m_enabled;
				s_vanillaEnabled[entry] = vanilla;
			}
			entry.m_enabled = vanilla && IsClutterOn(entry.m_prefab != null ? entry.m_prefab.name : null);
		}
	}

	private static bool IsClutterOn(string prefab)
	{
		if (prefab == null)
		{
			return true;
		}
		return !MainConfig.clutter.TryGetValue(prefab, out var entry) || entry.Value;
	}
}
