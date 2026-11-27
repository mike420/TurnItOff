using UnityEngine;

namespace TurnItOff;

internal static class Particles
{
	internal static bool IsDisabled(string name)
	{
		return MainConfig.particles.TryGetValue(name, out var entry) && !entry.Value;
	}

	// Stops the turned off particle systems under these weather objects, and clears the particles they already show
	internal static void HideDisabled(GameObject[] psystems)
	{
		foreach (GameObject gameObject in psystems)
		{
			if (gameObject == null)
			{
				continue;
			}
			foreach (ParticleSystem particleSystem in gameObject.GetComponentsInChildren<ParticleSystem>())
			{
				if (IsDisabled(particleSystem.name))
				{
					ParticleSystem.EmissionModule emission = particleSystem.emission;
					emission.enabled = false;
					particleSystem.Clear();
				}
			}
		}
	}

	// The wind specks and lines are on all the time and are not part of any weather, so the game never switches them.
	// Only these are switched here: other particles outside the weathers, like the invasion snow, are run by game code
	private const string GlobalWindParticles = "FollowPlayer/GlobalWindParticles";

	// Switches the wind particles to match their setting
	internal static void ApplyAlwaysOn(EnvMan envMan)
	{
		Transform windParticles = envMan.transform.Find(GlobalWindParticles);
		if (windParticles == null)
		{
			return;
		}
		foreach (ParticleSystem particleSystem in windParticles.GetComponentsInChildren<ParticleSystem>(includeInactive: true))
		{
			if (!MainConfig.particles.TryGetValue(particleSystem.name, out var entry))
			{
				continue;
			}
			ParticleSystem.EmissionModule emission = particleSystem.emission;
			emission.enabled = entry.Value;
			if (!entry.Value)
			{
				particleSystem.Clear();
			}
		}
	}

	// Switches the weather showing now on again through the game, so a changed setting shows straight away
	internal static void Apply()
	{
		EnvMan envMan = EnvMan.instance;
		if (envMan == null)
		{
			return;
		}
		ApplyAlwaysOn(envMan);
		Misc.ApplyClouds(envMan);
		SpawnedEffects.ApplyAll();
		if (envMan.m_currentPSystems != null)
		{
			envMan.SetParticleArrayEnabled(envMan.m_currentPSystems, enabled: true);
		}
	}
}
