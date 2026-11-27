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

	// Whether each particle system was emitting before its setting turned it off, so only those emit again
	private bool[] m_emitting;

	// Set while this copy's particles are turned off by its setting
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

	// Child particle systems start playing on awake after this component's OnEnable, and a prewarmed one starts already
	// full, so what shows is cleared again once the whole copy has started
	private void Start()
	{
		if (m_stopped)
		{
			ClearAll();
		}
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
			m_emitting = new bool[m_systems.Length];
			for (int i = 0; i < m_systems.Length; i++)
			{
				m_emitting[i] = m_systems[i].emission.enabled;
			}
		}
		bool stop = !m_setting.Value;
		if (stop == m_stopped)
		{
			return;
		}
		m_stopped = stop;
		// Emission is switched rather than the system stopped, so playing on awake or being played again by the game
		// does not bring the particles back while the setting is off
		for (int i = 0; i < m_systems.Length; i++)
		{
			ParticleSystem system = m_systems[i];
			if (system == null)
			{
				continue;
			}
			ParticleSystem.EmissionModule emission = system.emission;
			emission.enabled = !stop && m_emitting[i];
			if (stop)
			{
				system.Clear(withChildren: false);
			}
			else if (!system.isPlaying)
			{
				system.Play(withChildren: false);
			}
		}
	}

	private void ClearAll()
	{
		foreach (ParticleSystem system in m_systems)
		{
			if (system != null)
			{
				system.Clear(withChildren: false);
			}
		}
	}
}
