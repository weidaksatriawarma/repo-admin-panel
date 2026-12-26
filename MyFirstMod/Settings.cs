using BepInEx.Configuration;
using UnityEngine;

namespace MyFirstMod;

// Saved in BepInEx/config/MyFirstMod.cfg, so it can also be edited from a mod manager.
// Choices made before this file existed are read from PlayerPrefs once, as the starting value.
public static class Settings
{
	public static ConfigEntry<bool> God, FpsBoost;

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

	public static ConfigEntry<int> FrameLimit;

	public static ConfigEntry<bool> Goals;

	public const int ByWord = 0, ByCharacter = 1, ByPart = 2, NoColour = 3;

	public static ConfigEntry<int> Colouring;

	public static ConfigEntry<bool> VoiceOn;

	public static ConfigEntry<int> VoiceProvider, VoiceMinutes, VoiceInto, VoiceFrom, Dictionary;

	public static ConfigEntry<string> VoiceWorkspace, OpenAIListen, OpenAITranslate;

	public static void Bind(ConfigFile file, int systemLanguage)
	{
		Hotkeys.Bind(file);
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
		VoiceOn = file.Bind("Voice", "Subtitles", false, "Send other players' voices to the chosen service and show the text and a translation.");
		VoiceProvider = file.Bind("Voice", "Provider", 0, new ConfigDescription("0 Alibaba, 1 OpenAI.", new AcceptableValueRange<int>(0, 1)));
		VoiceInto = file.Bind("Voice", "TranslateInto", 0, new ConfigDescription("0 automatic (English or Chinese), 1 Russian, 2 French, 3 Chinese, 4 English, 5 Indonesian.", new AcceptableValueRange<int>(0, 5)));
		Dictionary = file.Bind("Learn", "Dictionary", 0, new ConfigDescription("Meanings of chat messages: 0 automatic, 1 English, 2 Indonesian, 3 Russian, 4 French.", new AcceptableValueRange<int>(0, 4)));
		VoiceFrom = file.Bind("Voice", "OthersSpeak", 0, new ConfigDescription("0 automatic, 1 Chinese, 2 English, 3 Indonesian.", new AcceptableValueRange<int>(0, 3)));
		VoiceMinutes = file.Bind("Voice", "MinutesPerSession", 30, new ConfigDescription("Most speech sent each time the game runs.", new AcceptableValueRange<int>(1, 240)));
		VoiceWorkspace = file.Bind("Voice", "AlibabaWorkspace", "", "Workspace ID from Alibaba Model Studio. Not a key. API keys are never kept in this file.");
		OpenAIListen = file.Bind("Voice", "OpenAITranscribeModel", "gpt-4o-mini-transcribe", "OpenAI speech to text model.");
		OpenAITranslate = file.Bind("Voice", "OpenAITranslateModel", "gpt-5.4-mini", "OpenAI translation model.");
		Colouring = file.Bind("Learn", "Colouring", ByWord, new ConfigDescription("0 one colour per word, 1 one per character, 2 one for hanzi and one for pinyin, 3 none.", new AcceptableValueRange<int>(0, 3)));
		Goals = file.Bind("Learn", "Goals", true, "Show five words to try in each level and how many you used.");
		FpsBoost = file.Bind("Performance", "FpsBoost", false, "Lower shadows, lights and textures on your screen for more frames a second.");
		FrameLimit = file.Bind("Performance", "FrameLimit", 0, "Highest frames a second. 0 leaves the game's own setting.");
		WordOnScreen = file.Bind("Learn", "WordOnScreen", false, "Show a Chinese word with pinyin at the top of the screen.");
	}
}
