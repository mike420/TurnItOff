using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using BepInEx.Configuration;
using Jotunn.Extensions;

namespace TurnItOff;

internal static class MainConfig
{
	/// <summary>A setting for one weather particle effect: its name in the config, and the names the game gives its particle systems.</summary>
	private class Particle
	{
		public string Key, Description;
		public string[] Names;

		public Particle(string key, string description, params string[] names)
		{
			Key = key;
			Description = description;
			Names = names;
		}
	}

	/// <summary>A config section and the particle settings in it.</summary>
	private class Section
	{
		public string Name;
		public Particle[] Particles;

		public Section(string name, params Particle[] particles)
		{
			Name = name;
			Particles = particles;
		}
	}

	// The config sections, in order, and the particles in each
	private static readonly Section[] Sections =
	{
		new Section("Fog and Clouds",
			new Particle("Fog Clouds", "Fog clouds around you. Meadows, Black Forest, Plains, Ocean, Ashlands. Also Jotun invasions, and the Eikthyr, Elder, Yagluth and Fader fights.", "FogClouds"),
			new Particle("Cloud Puffs", "Cloud puffs in fog and mist. Meadows, Black Forest, Plains, Ocean, Ashlands. Also Jotun invasions, and the Eikthyr, Elder, Yagluth and Fader fights.", "cloud"),
			new Particle("Cloud Puffs (2)", "A second layer of cloud puffs in misty weather. Meadows, Black Forest, Plains, Ocean.", "cloud (1)"),
			new Particle("Low Fog", "Low fog over the ground while it snows. Mountain, Deep North. Also Jotun invasions.", "vfx_ground_fog"),
			new Particle("Ground Fog", "Fog rolling over the ground in snow, and in rain in the Mistlands and mist in the Ashlands. Mountain, Deep North, Mistlands, Ashlands. Also Jotun invasions.", "fog_ball")
		),
		new Section("Snow",
			new Particle("Falling Snow", "Falling snow. Mountain, Deep North. Also the Darklands, Morkhalla, Jotun invasions, and the snow showing the way to a world event. The snow in snow storms is the Snow Storm setting.", "snow"),
			new Particle("Blowing Snow", "Blowing snow in the Moder fight.", "snow (1)"),
			new Particle("Distant Snow", "Snow in the distance in the Moder fight.", "distant snow"),
			new Particle("Snow Storm", "The snow in snow storms. Mountain, Deep North. Other snow is the Falling Snow setting.", "Snow")
		),
		new Section("Rain",
			new Particle("Rain Splashes", "Makes the rain splashes on the ground; turning off this or Rain Splashes (2) stops them. Meadows, Black Forest, Swamp, Plains, Ocean, Mistlands. Also the Bonemass fight.", "splash spawner"),
			new Particle("Rain Splashes (2)", "Rain splashes on the ground. Meadows, Black Forest, Swamp, Plains, Ocean, Mistlands. Also the Bonemass fight.", "splash"),
			new Particle("Heavy Rain", "Heavy rain. Meadows, Black Forest, Ocean, Mistlands. Also the Bonemass fight.", "RainTest"),
			new Particle("Light Rain", "Light rain. Meadows, Swamp, Plains, Ocean.", "Rain"),
			new Particle("Distant Rain", "Rain in the distance in heavy rain and thunderstorms. Meadows, Black Forest, Ocean.", "distant_rain")
		),
		new Section("Mist",
			new Particle("Mistlands Mist", "The mist all around you. Mistlands.", "Mistlands_Globalmist"),
			new Particle("Mist", "Mist. Ashlands, and snow storms in the Mountain and the Deep North. Also mountain caves, Hildir's cave and crypts, and the Fader fight.", "mist"),
			new Particle("Wet Mist", "Fast moving mist in rain and thunderstorms. Meadows, Black Forest, Ocean. Also the Eikthyr and Yagluth fights.", "fastmoving_wetmist"),
			new Particle("Swamp Mist", "Patches of mist drifting low over the ground. Swamp.", "vfx_swamp_mist")
		),
		new Section("Dust",
			new Particle("Air Dust", "Dust floating in the air. Mistlands. Also the infected mines and Jotun invasions.", "air dust"),
			new Particle("Dust Particles", "Dust in mountain caves, and Hildir's cave and crypts.", "dust particles"),
			new Particle("Interior Dust", "Dust inside burial chambers, sunken crypts and Morkhalla.", "InteriorDust"),
			new Particle("Interior Dust (2)", "Dust inside burial chambers, sunken crypts, Morkhalla and the Deep North boss room.", "interior_dust (1)")
		),
		new Section("Ash",
			new Particle("Falling Ash", "Falling ash. Ashlands. Also the Fader fight.", "ash"),
			new Particle("Ash Storm", "Ash in the Ashlands storm.", "ash (particle container)"),
			new Particle("Falling Embers", "Falling embers. Ashlands. Also the Fader fight.", "falling embers"),
			new Particle("Falling Embers (2)", "Fast falling embers in the cinder rain. Ashlands.", "falling embers fast"),
			new Particle("Ember Rain", "Ember rain. Ashlands. Also the Fader fight.", "fx_ember_rain")
		),
		new Section("Other",
			new Particle("Infected Mine", "The particles in the Mistlands' infected mines.", "InfectedMine"),
			new Particle("Glowing Balls", "Glowing balls in the Yagluth fight.", "balls"),
			new Particle("Ashland Embers", "Embers. Ashlands. Also the Yagluth and Fader fights.", "zinder"),
			new Particle("Whirlwind", "The whirlwind in the Moder fight.", "Whirl"),
			new Particle("Blowing Smoke", "Blowing smoke in storms. Mountain, Deep North, Ashlands.", "smoke"),
			new Particle("Heat Shimmer", "Heat shimmer. Ashlands. Also the Fader fight.", "vfx_Ashlands_HeatDistortion"),
			new Particle("Sparkles", "Sparkles in the Deep North boss room.", "sparkle01", "sparkle02", "sparkle03", "sparkle04"),
			new Particle("Wind Specks", "Small specks blowing in the wind.", "particles_pixel"),
			new Particle("Wind Lines", "Lines showing the wind.", "particles_windlines"),
			new Particle("Green Sky", "The green glow in the sky in the Fader fight.", "GreenSky")
		)
	};

	/// <summary>A setting for one kind of ground clutter or one piece's smoke, and the names of the game prefabs it covers.</summary>
	private class PrefabItem
	{
		public string Key, Description;
		public string[] Prefabs;

		public PrefabItem(string key, string description, params string[] prefabs)
		{
			Key = key;
			Description = description;
			Prefabs = prefabs;
		}
	}

	// The game's ground clutter
	private static readonly PrefabItem[] ClutterItems =
	{
		new PrefabItem("Meadows Grass", "Tall grass. Meadows.", "instanced_meadows_grass"),
		new PrefabItem("Meadows Grass (Short)", "Short grass. Meadows.", "instanced_meadows_grass_short"),
		new PrefabItem("Black Forest Ground Cover", "Green ground cover. Black Forest.", "instanced_forest_groundcover"),
		new PrefabItem("Black Forest Ground Cover (Brown)", "Brown ground cover. Black Forest.", "instanced_forest_groundcover_brown"),
		new PrefabItem("Swamp Grass", "Grass. Swamp.", "instanced_swamp_grass"),
		new PrefabItem("Plains Grass", "Heath grass. Plains.", "instanced_heathgrass"),
		new PrefabItem("Mistlands Grass", "Short grass. Mistlands.", "instanced_mistlands_grass_short"),
		new PrefabItem("Ashlands Grass", "Tall grass. Ashlands.", "instanced_ashlands_grass_long"),
		new PrefabItem("Ashlands Grass (Short)", "Short grass. Ashlands.", "instanced_ashlands_grass_short"),
		new PrefabItem("Deep North Ground Cover", "Snowy ground cover. Deep North.", "instanced_forest_groundcover_snow"),
		new PrefabItem("Plains Flowers", "Heath flowers. Plains.", "instanced_heathflowers"),
		new PrefabItem("Meadows Shrubs", "Small shrubs. Meadows.", "instanced_shrub"),
		new PrefabItem("Ferns", "Ferns. Meadows, Black Forest.", "instanced_ormbunke"),
		new PrefabItem("Swamp Ferns", "Yellow ferns. Swamp.", "instanced_swamp_ormbunke"),
		new PrefabItem("Reeds", "Reeds by the water. Meadows, Black Forest, Swamp, Mountain, Plains, Ocean.", "instanced_vass"),
		new PrefabItem("Water Lilies", "Water lilies. Meadows, Black Forest.", "instanced_waterlilies"),
		new PrefabItem("Pebbles", "Small rocks on the ground. All biomes.", "instanced_small_rock1"),
		new PrefabItem("Mistlands Rock Plants", "Plants growing on the rocks. Mistlands.", "instanced_mistlands_rockplant")
	};

	// The pieces that make smoke (every buildable piece with a SmokeSpawner), by the piece prefabs that share a setting
	private static readonly PrefabItem[] SmokeItems =
	{
		new PrefabItem("Campfire", "Smoke from the campfire.", "fire_pit"),
		new PrefabItem("Bonfire", "Smoke from the bonfire.", "bonfire"),
		new PrefabItem("Hearth", "Smoke from the hearth.", "hearth"),
		new PrefabItem("Standing Brazier", "Smoke from the standing braziers.", "piece_brazierfloor01", "piece_brazierfloor02"),
		new PrefabItem("Hanging Brazier", "Smoke from the hanging brazier.", "piece_brazierceiling01"),
		new PrefabItem("Smelter", "Smoke from the smelter.", "smelter"),
		new PrefabItem("Oven", "Smoke from the stone oven.", "piece_oven"),
		new PrefabItem("Iron Fire Pit", "Smoke from the iron fire pit.", "fire_pit_iron"),
		new PrefabItem("Hot Tub", "Smoke from the hot tub's fire.", "piece_bathtub"),
		new PrefabItem("Forge", "Smoke from the forge.", "forge"),
		new PrefabItem("Black Forge", "Smoke from the black forge.", "blackforge"),
		new PrefabItem("Charcoal Kiln", "Smoke from the charcoal kiln.", "charcoal_kiln"),
		new PrefabItem("Blast Furnace", "Smoke from the blast furnace.", "blastfurnace"),
		new PrefabItem("Frigid Kiln", "Smoke from the frigid kiln.", "piece_FrostKiln")
	};

	public static ConfigEntry<bool> modEnabled;

	// Clouds: the game's cloud layers and spawned cloud effects, which are not weather particles
	public static ConfigEntry<bool> clouds, distantClouds, horizonClouds, edgeClouds, oceanClouds;

	// Smoke settings, by piece prefab name
	public static readonly Dictionary<string, ConfigEntry<bool>> smoke = new Dictionary<string, ConfigEntry<bool>>();

	// Ground clutter settings, by prefab name
	public static readonly Dictionary<string, ConfigEntry<bool>> clutter = new Dictionary<string, ConfigEntry<bool>>();

	// Particles, by particle system name. Names that share a setting share its entry
	public static readonly Dictionary<string, ConfigEntry<bool>> particles = new Dictionary<string, ConfigEntry<bool>>();

	public static void InitConfigs(ConfigFile config)
	{
		modEnabled = config.BindConfigInOrder("General Settings", "Enable Plugin", defaultValue: true, "Enable plugin.\n(Restart required. It is read before connecting to a server, so it is a local setting).\n", synced: false, sectionOrder: true, settingOrder: true);

		foreach (Section section in Sections)
		{
			foreach (Particle particle in section.Particles)
			{
				ConfigEntry<bool> entry = config.BindConfigInOrder(section.Name, particle.Key, defaultValue: true, particle.Description + " On: shows as normal. Off: stops, and does not start again while it is off.", synced: false, sectionOrder: true, settingOrder: true);
				foreach (string name in particle.Names)
				{
					particles[name] = entry;
				}
			}
		}

		foreach (PrefabItem item in SmokeItems)
		{
			ConfigEntry<bool> entry = config.BindConfigInOrder("Smoke", item.Key, defaultValue: true, item.Description + " On: smokes as normal. Off: no smoke. A blocked chimney still stops the piece as normal.", synced: false, sectionOrder: true, settingOrder: true);
			foreach (string prefab in item.Prefabs)
			{
				smoke[prefab] = entry;
			}
		}

		const string CloudsSection = "Clouds";
		const string OnOff = " On: shows as normal. Off: hidden while it is off.";
		clouds = config.BindConfigInOrder(CloudsSection, "Main Clouds", defaultValue: true, "The layer of clouds overhead, which darkens in rain and storms." + OnOff, synced: false, sectionOrder: true, settingOrder: true);
		distantClouds = config.BindConfigInOrder(CloudsSection, "Distant Clouds", defaultValue: true, "The wall of clouds around the horizon." + OnOff, synced: false, sectionOrder: true, settingOrder: true);
		horizonClouds = config.BindConfigInOrder(CloudsSection, "Horizon Clouds", defaultValue: true, "Puffs of cloud the game keeps placing in the distance, over mountains, land and sea." + OnOff, synced: false, sectionOrder: true, settingOrder: true);
		edgeClouds = config.BindConfigInOrder(CloudsSection, "Edge Clouds", defaultValue: true, "Low clouds the game places out at sea toward the edge of the world." + OnOff, synced: false, sectionOrder: true, settingOrder: true);
		oceanClouds = config.BindConfigInOrder(CloudsSection, "Ocean Clouds", defaultValue: true, "Low clouds the game places drifting over the ocean." + OnOff, synced: false, sectionOrder: true, settingOrder: true);

		foreach (PrefabItem item in ClutterItems)
		{
			ConfigEntry<bool> entry = config.BindConfigInOrder("Ground Clutter", item.Key, defaultValue: true, item.Description + " On: grows as normal. Off: none grows while it is off.", synced: false, sectionOrder: true, settingOrder: true);
			foreach (string prefab in item.Prefabs)
			{
				clutter[prefab] = entry;
			}
		}

		CarryOverOldSections(config);

		// Decimal settings rounded (and kept in range) whichever editor sets them
		MagicMike.ModSettings.ConfigRounding.RoundAll(config);
	}

	// Sections that were renamed: new section name -> the names it had before
	private static readonly Dictionary<string, string[]> OldSections = new Dictionary<string, string[]>
	{
	};

	// Gives settings that are still at their default the value left in the config file under an old section name,
	// then drops those old entries from the file
	private static void CarryOverOldSections(ConfigFile config)
	{
		Dictionary<ConfigDefinition, string> orphans;
		try
		{
			PropertyInfo property = typeof(ConfigFile).GetProperty("OrphanedEntries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			orphans = property?.GetValue(config) as Dictionary<ConfigDefinition, string>;
		}
		catch (System.Exception e)
		{
			Jotunn.Logger.LogWarning("[TurnItOff] Could not look for settings under old section names: " + e.Message);
			return;
		}
		if (orphans == null || orphans.Count == 0)
		{
			return;
		}

		int carried = 0, dropped = 0;
		HashSet<ConfigEntryBase> handled = new HashSet<ConfigEntryBase>();
		bool saveOnSet = config.SaveOnConfigSet;
		config.SaveOnConfigSet = false;
		try
		{
			foreach (ConfigDefinition old in orphans.Keys.OrderByDescending(d => SectionNumber(d.Section)).ToList())
			{
				string oldName = SectionName(old.Section);
				ConfigEntryBase entry = ((IDictionary<ConfigDefinition, ConfigEntryBase>)config).Values.FirstOrDefault(e => e.Definition.Key == old.Key && e.Definition.Section != old.Section
					&& (SectionName(e.Definition.Section) == oldName || OldSections.TryGetValue(SectionName(e.Definition.Section), out string[] before) && before.Contains(oldName)));
				if (entry == null)
				{
					continue;
				}
				if (handled.Add(entry) && Equals(entry.BoxedValue, entry.DefaultValue))
				{
					try
					{
						entry.SetSerializedValue(orphans[old]);
						carried++;
					}
					catch (System.Exception e)
					{
						Jotunn.Logger.LogWarning("[TurnItOff] Could not carry over " + old.Section + " / " + old.Key + ": " + e.Message);
					}
				}
				orphans.Remove(old);
				dropped++;
			}
		}
		finally
		{
			config.SaveOnConfigSet = saveOnSet;
		}
		if (dropped > 0)
		{
			config.Save();
			Jotunn.Logger.LogInfo("[TurnItOff] Carried " + carried + " setting(s) over from old section names in the config file.");
		}
	}

	private static string SectionName(string section) => Regex.Replace(section ?? "", @"^\d+\s*-\s*", "");

	private static int SectionNumber(string section)
	{
		Match match = Regex.Match(section ?? "", @"^(\d+)\s*-");
		return match.Success ? int.Parse(match.Groups[1].Value) : -1;
	}
}
