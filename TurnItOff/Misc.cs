using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace TurnItOff;

// The Clouds and Ground Clutter settings: the game's cloud layers and ground clutter, which are not particle systems
internal static class Misc
{
	// The cloud renderers under the environment object (Clouds/offset/... and CloudCylinder/cylinder), by object name
	private static ConfigEntry<bool> CloudSetting(Renderer renderer)
	{
		switch (renderer.name)
		{
			case "cloud_plane":
				return MainConfig.clouds;
			case "cloud_plane_upper":
			case "cloud_plane_upper_downside":
				return MainConfig.highClouds;
			case "cloud_plane_rain":
			case "cloud_plane_rain_downside":
				return MainConfig.rainClouds;
			case "cylinder":
				return renderer.transform.parent != null && renderer.transform.parent.name == "CloudCylinder" ? MainConfig.distantClouds : null;
			default:
				return null;
		}
	}

	// Shows or hides the cloud layers to match their settings. The game never switches these renderers itself,
	// it only changes their materials, so hiding them stays hidden
	internal static void ApplyClouds(EnvMan envMan)
	{
		if (envMan == null)
		{
			return;
		}
		foreach (Renderer renderer in envMan.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			ConfigEntry<bool> setting = CloudSetting(renderer);
			if (setting != null && renderer.enabled != setting.Value)
			{
				renderer.enabled = setting.Value;
			}
		}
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
