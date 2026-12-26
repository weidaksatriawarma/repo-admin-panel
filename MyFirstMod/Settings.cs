using BepInEx.Configuration;
using UnityEngine;

namespace MyFirstMod;

// Saved in BepInEx/config/MyFirstMod.cfg, so it can also be edited from a mod manager.
// Choices made before this file existed are read from PlayerPrefs once, as the starting value.
public static class Settings
{
	public static ConfigEntry<bool> God;

	public static ConfigEntry<bool> Stamina;

	public static ConfigEntry<int> HealSpeed;

	public static ConfigEntry<int> Language;

	public static ConfigEntry<bool> Daylight;

	public static ConfigEntry<float> Brightness;

	public static ConfigEntry<bool> Quiz;

	public static ConfigEntry<int> GamePinyin;

	public static ConfigEntry<bool> GameEnglish;

	public static ConfigEntry<bool> StatusBoxes;

	public static ConfigEntry<int> Target;

	public static ConfigEntry<bool> ItemNames;

	public static ConfigEntry<bool> WordOnScreen;

	public static void Bind(ConfigFile file, int systemLanguage)
	{
		God = file.Bind("Cheats", "GodMode", true, "Take no damage.");
		Stamina = file.Bind("Cheats", "InfiniteStamina", true, "Stamina never runs out.");
		HealSpeed = file.Bind("Healing", "HealSpeed", PlayerPrefs.GetInt("MyFirstMod.HealSpeed", 3),
			new ConfigDescription("How much faster healing is when you host (1 is the normal game).", new AcceptableValueRange<int>(1, 5)));
		Language = file.Bind("General", "Language", PlayerPrefs.GetInt("MyFirstMod.Language", systemLanguage),
			new ConfigDescription("0 English, 1 Bahasa Indonesia, 2 Simplified Chinese.", new AcceptableValueRange<int>(0, 2)));
		Daylight = file.Bind("View", "Daylight", PlayerPrefs.GetInt("MyFirstMod.Daylight", 1) == 1, "Morning light and no fog, on your screen only.");
		Brightness = file.Bind("View", "DaylightBrightness", PlayerPrefs.GetFloat("MyFirstMod.DaylightLevel", 1f),
			new ConfigDescription("Strength of the daylight.", new AcceptableValueRange<float>(0.4f, 2f)));
		GamePinyin = file.Bind("Learn", "GamePinyin", systemLanguage == 2 ? 3 : 1,
			new ConfigDescription("Pinyin in the game's Chinese text: 0 off, 1 pinyin and hanzi, 2 pinyin only, 3 English first, 4 Indonesian first (Chinese beside it).", new AcceptableValueRange<int>(0, 4)));
		GameEnglish = file.Bind("Learn", "GameEnglish", true, "Also show the game's English after its Chinese text.");
		StatusBoxes = file.Bind("View", "StatusBoxes", true, "Show the friend and team boxes on the left (F6).");
		Target = file.Bind("Learn", "Learning", systemLanguage == 2 ? 1 : 0,
			new ConfigDescription("The language you are learning: 0 Chinese, 1 English, 2 Indonesian, 3 Balinese, 4 Balinese in aksara.", new AcceptableValueRange<int>(0, 4)));
		ItemNames = file.Bind("Learn", "ItemNames", true, "Show the name of the valuable you look at or hold.");
		Quiz = file.Bind("Learn", "Quiz", false, "Hide the meanings on the Learn page until you click.");
		WordOnScreen = file.Bind("Learn", "WordOnScreen", false, "Show a Chinese word with pinyin at the top of the screen.");
	}
}
