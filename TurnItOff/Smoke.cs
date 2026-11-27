using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace TurnItOff;

// The Smoke settings: each smoke spawner is matched to the piece it belongs to by the piece's prefab name
internal static class Smoke
{
	// Each spawner's setting, or null when its piece has none, so the piece is looked up once per spawner
	private static readonly Dictionary<SmokeSpawner, ConfigEntry<bool>> s_settings = new Dictionary<SmokeSpawner, ConfigEntry<bool>>();

	internal static ConfigEntry<bool> SettingFor(SmokeSpawner spawner)
	{
		if (s_settings.TryGetValue(spawner, out ConfigEntry<bool> setting))
		{
			return setting;
		}
		if (s_settings.Count > 256)
		{
			RemoveDestroyed();
		}
		Piece piece = spawner.GetComponentInParent<Piece>();
		if (piece != null)
		{
			MainConfig.smoke.TryGetValue(Utils.GetPrefabName(piece.gameObject), out setting);
		}
		s_settings[spawner] = setting;
		return setting;
	}

	private static void RemoveDestroyed()
	{
		List<SmokeSpawner> destroyed = new List<SmokeSpawner>();
		foreach (SmokeSpawner spawner in s_settings.Keys)
		{
			if (spawner == null)
			{
				destroyed.Add(spawner);
			}
		}
		foreach (SmokeSpawner spawner in destroyed)
		{
			s_settings.Remove(spawner);
		}
	}
}
