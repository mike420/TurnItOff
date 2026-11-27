using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace TurnItOff;

// The edge clouds, ocean clouds and swamp mist are particle effects the game places in the world like vegetation, so they
// are not part of any weather. This component is added to their prefabs and switches each copy to match its setting while it exists
internal class SpawnedEffects : MonoBehaviour
{
	// The effect prefabs and the settings that switch them
	private static readonly Dictionary<string, ConfigEntry<bool>> Prefabs = new Dictionary<string, ConfigEntry<bool>>();

	// The copies in the world now, so a changed setting shows straight away
	private static readonly HashSet<SpawnedEffects> s_live = new HashSet<SpawnedEffects>();

	private ConfigEntry<bool> m_setting;
	private ParticleSystem[] m_systems;

	// Set while this copy's particles are stopped by its setting, so only what was stopped here is played again
	private bool m_stopped;

	// Adds the component to the effect prefabs once the game has registered them
	internal static void AddToPrefabs(ZNetScene scene)
	{
		Prefabs["vfx_edge_clouds"] = MainConfig.edgeClouds;
		Prefabs["vfx_ocean_clouds"] = MainConfig.oceanClouds;
		Prefabs["vfx_swamp_mist"] = MainConfig.particles["vfx_swamp_mist"];
		foreach (KeyValuePair<string, ConfigEntry<bool>> pair in Prefabs)
		{
			GameObject prefab = scene.GetPrefab(pair.Key);
			if (prefab == null)
			{
				Jotunn.Logger.LogWarning("[TurnItOff] Could not find the " + pair.Key + " prefab.");
				continue;
			}
			if (prefab.GetComponent<SpawnedEffects>() == null)
			{
				prefab.AddComponent<SpawnedEffects>();
			}
		}
	}

	// Switches every copy in the world to match its setting
	internal static void ApplyAll()
	{
		foreach (SpawnedEffects effect in s_live)
		{
			if (effect != null)
			{
				effect.Apply();
			}
		}
	}

	// Fields set on the prefab are not copied to the copies, so each copy finds its setting from its own name
	private void Awake()
	{
		Prefabs.TryGetValue(Utils.GetPrefabName(gameObject), out m_setting);
	}

	private void OnEnable()
	{
		s_live.Add(this);
		Apply();
	}

	private void OnDisable()
	{
		s_live.Remove(this);
	}

	private void Apply()
	{
		if (m_setting == null)
		{
			return;
		}
		if (m_systems == null)
		{
			m_systems = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		}
		bool stop = !m_setting.Value;
		if (stop == m_stopped)
		{
			return;
		}
		m_stopped = stop;
		foreach (ParticleSystem system in m_systems)
		{
			if (system == null)
			{
				continue;
			}
			if (stop)
			{
				system.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			else
			{
				system.Play(withChildren: false);
			}
		}
	}
}
