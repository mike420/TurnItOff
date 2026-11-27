using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Managers;
using Jotunn.Utils;

namespace TurnItOff;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency("com.jotunn.jotunn", BepInDependency.DependencyFlags.HardDependency)]
// These mods change or remove the same smoke, dust and weather effects in their own way, so the settings here would not work
// alongside them. NoSmokeSimplified also turns smoke spawners off, which changes fires and smelters
[BepInIncompatibility("TastyChickenLegs.NoSmokeSimplified")]
[BepInIncompatibility("digi.valheim.smokereducer")]
[BepInIncompatibility("digi.valheim.world")]
[BepInIncompatibility("RandomSteve.BreatheEasy")]
[NetworkCompatibility(CompatibilityLevel.NotEnforced, VersionStrictness.None)]
public class TurnItOffPlugin : BaseUnityPlugin
{
	public const string PluginName = "TurnItOff";
	public const string PluginVersion = "1.0.0";
	public const string PluginAuthor = "MagicMike";
	internal const string PluginGUID = "MagicMike.TurnItOff";
	internal const string PluginCopy = "Copyright © MagicMike 2026";
	public const string PluginLink = "https://discord.gg/mnr36G6J4x";

	public static TurnItOffPlugin plugininstance;

	internal static ConfigFile ConfigFile;
	internal static ConfigFileWatcher ConfigFileWatcher;

	private Harmony harmony;

	public void Awake()
	{
		plugininstance = this;
		ConfigFile = Config;
		ConfigFileWatcher = new ConfigFileWatcher(Config, 1000L);
		Config.SaveOnConfigSet = false;
		MainConfig.InitConfigs(Config);

		MagicMike.ModSettings.ModSettings.Init(this);

		UpdatePlugin();

		if (MainConfig.modEnabled.Value)
		{
			harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGUID);

			ConfigFileWatcher.OnConfigFileReloaded += delegate
			{
				UpdatePlugin(saveConfig: false);
			};
			SynchronizationManager.OnConfigurationWindowClosed += delegate
			{
				UpdatePlugin();
			};
			Config.SettingChanged += delegate
			{
				Particles.Apply();
			};
			foreach (ConfigEntry<bool> entry in new HashSet<ConfigEntry<bool>>(MainConfig.clutter.Values))
			{
				entry.SettingChanged += delegate
				{
					Misc.ApplyClutter();
				};
			}

			Game.isModded = true;
		}
	}

	private void OnDestroy()
	{
		harmony?.UnpatchSelf();
	}

	private void UpdatePlugin(bool saveConfig = true)
	{
		if (saveConfig)
		{
			base.Config.Save();
		}
		Particles.Apply();
	}
}
