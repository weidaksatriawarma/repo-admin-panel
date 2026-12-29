using BepInEx.Configuration;
using UnityEngine;

namespace MyFirstMod;

// Saved in BepInEx/config/MyFirstMod.cfg, so it can also be edited from a mod manager.
// Choices made before this file existed are read from PlayerPrefs once, as the starting value.
public static class Settings
{
	public static ConfigEntry<bool> God, FpsBoost, ChatAI, ReplyBox;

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

	public static ConfigEntry<bool> VoiceOn, VoiceFallback, VoiceHistory, WordByWord, RoundSummary, Mission;

	public static ConfigEntry<bool> ChineseFirst;
	public static ConfigEntry<string> TencentListen, TencentTranslate, AlibabaListen;
	public static ConfigEntry<int> Mode, VoiceProvider, VoiceMinutes, VoiceInto, VoiceFrom, VoiceWhen, Dictionary, VoicePlan;

	public static ConfigEntry<string> VoiceWorkspace, CloudflareAccount, CloudflareTranslate, AzureRegion, AlibabaChat, AlibabaSmart, OpenRouterListen, OpenRouterTranslate, OpenAIListen, OpenAITranslate, GroqListen, GroqTranslate, DeepSeekTranslate, GeminiModel, SiliconListen, SiliconTranslate, ZhipuListen, ZhipuTranslate, StepListen, StepTranslate, VoiceOrder, AlibabaTranslate;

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
		VoicePlan = file.Bind("Voice", "Priority", 0, new ConfigDescription("Which services to move between: 0 paid and free, 1 paid only, 2 free plans only, 3 services in China, 4 your own order.", new AcceptableValueRange<int>(0, 4)));
		VoiceOrder = file.Bind("Voice", "MyOrder", "", "Your own order of services, as their numbers, first one first. Set it in the panel.");
		VoiceFallback = file.Bind("Voice", "SwitchWhenOut", true, "Move to another service with a saved key when one has no credit, refuses the key or is at its limit.");
		WordByWord = file.Bind("Learning", "WordByWord", true, "Show each word and its meaning under a voice subtitle.");
		RoundSummary = file.Bind("Learning", "RoundSummary", true, "After a round, show up to 5 new words that were heard, and ask them again later.");
		Mission = file.Bind("Learning", "DailyMission", true, "Three words to use in the game chat each day.");
		VoiceHistory = file.Bind("Voice", "SaveHistory", true, "Keep what was heard on this PC, without names, to review later.");
		VoiceProvider = file.Bind("Voice", "Provider", 0, new ConfigDescription("0 Alibaba, 1 OpenAI, 2 Groq (has a free plan), 3 DeepSeek, 4 Google Gemini (has a free plan), 5 Alibaba China, 6 SiliconFlow, 7 Zhipu, 8 StepFun, 9 OpenRouter, 10 Cloudflare, 11 Deepgram, 12 Azure, 13 AssemblyAI, 14 Baidu, 15 Tencent.", new AcceptableValueRange<int>(0, 15)));
		VoiceInto = file.Bind("Voice", "TranslateInto", 0, new ConfigDescription("0 automatic (English or Chinese), 1 Russian, 2 French, 3 Chinese, 4 English, 5 Indonesian.", new AcceptableValueRange<int>(0, 5)));
		Dictionary = file.Bind("Learn", "Dictionary", 0, new ConfigDescription("Meanings of chat messages: 0 automatic, 1 English, 2 Indonesian, 3 Russian, 4 French.", new AcceptableValueRange<int>(0, 4)));
		TencentListen = file.Bind("Voice", "TencentSpeechEngine", "16k_zh_dialect", "Tencent engine for Chinese: 16k_zh_dialect for dialects, 16k_zh for Mandarin, 16k_zh-PY for Mandarin, Cantonese and English.");
		TencentTranslate = file.Bind("Voice", "TencentTranslateModel", "hy-mt2-plus", "Tencent TokenHub translation model.");
		AlibabaListen = file.Bind("Voice", "AlibabaSpeechModel", "qwen3-asr-flash", "Alibaba speech to text: qwen3-asr-flash, or qwen-audio-3.1-asr-flash for many more Chinese dialects.");
		ChineseFirst = file.Bind("Voice", "AlwaysHearChinese", true, "While learning Chinese with OthersSpeak automatic, tell the service the speech is Chinese, so dialects are not taken for English.");
		VoiceFrom = file.Bind("Voice", "OthersSpeak", 0, new ConfigDescription("0 automatic, 1 Chinese, 2 English, 3 Indonesian, 4 Japanese, 5 Korean, 6 Hindi, 7 Arabic, 8 Russian, 9 Bengali, 10 Urdu.", new AcceptableValueRange<int>(0, 10)));
		VoiceWhen = file.Bind("Voice", "WhenToTranslate", 0, new ConfigDescription("0 only while the key is held, 1 the key turns it on and off, 2 always (costs the most).", new AcceptableValueRange<int>(0, 2)));
		VoiceMinutes = file.Bind("Voice", "MinutesPerSession", 30, new ConfigDescription("Most speech sent each time the game runs.", new AcceptableValueRange<int>(1, 240)));
		VoiceWorkspace = file.Bind("Voice", "AlibabaWorkspace", "", "Workspace ID from Alibaba Model Studio. Not a key. API keys are never kept in this file.");
		OpenRouterListen = file.Bind("Voice", "OpenRouterTranscribeModel", "qwen/qwen3-asr-1.7b", "OpenRouter speech to text model. The list is at openrouter.ai/models?output_modalities=transcription");
		OpenRouterTranslate = file.Bind("Voice", "OpenRouterTranslateModel", "deepseek/deepseek-v4.1-flash", "OpenRouter translation model.");
		CloudflareAccount = file.Bind("Voice", "CloudflareAccount", "", "Cloudflare account ID. Not a key.");
		CloudflareTranslate = file.Bind("Voice", "CloudflareTranslateModel", "@cf/qwen/qwen3-30b-a3b-fp8", "Cloudflare translation model.");
		AzureRegion = file.Bind("Voice", "AzureRegion", "southeastasia", "Region of your Azure Speech resource.");
		ChatAI = file.Bind("Voice", "AIReplies", false, "Translate what others type, and suggest replies, with your AI service. Sends their message to that service.");
		AlibabaChat = file.Bind("Voice", "AlibabaChatModel", "qwen-flash", "Alibaba model for typed chat and reply suggestions.");
		ReplyBox = file.Bind("Voice", "ReplyIdeasOnScreen", true, "Show the suggested replies on screen, with pinyin and meaning.");
		Mode = file.Bind("Voice", "Mode", 1, new ConfigDescription("How much the AI is asked: 0 save money, 1 balanced, 2 smart.", new AcceptableValueRange<int>(0, 2)));
		AlibabaSmart = file.Bind("Voice", "AlibabaSmartModel", "qwen-plus", "Alibaba model for typed chat and replies in the smart mode.");
		OpenAIListen = file.Bind("Voice", "OpenAITranscribeModel", "gpt-transcribe", "OpenAI speech to text model.");
		// OpenAI switches the old default off on 26 February 2027.
		if (OpenAIListen.Value == "gpt-4o-mini-transcribe")
		{
			OpenAIListen.Value = "gpt-transcribe";
		}
		GroqListen = file.Bind("Voice", "GroqTranscribeModel", "whisper-large-v3", "Groq speech to text model.");
		GroqTranslate = file.Bind("Voice", "GroqTranslateModel", "openai/gpt-oss-120b", "Groq translation model.");
		// The first, faster models misheard too much Chinese.
		if (GroqListen.Value == "whisper-large-v3-turbo")
		{
			GroqListen.Value = "whisper-large-v3";
		}
		if (GroqTranslate.Value == "openai/gpt-oss-20b")
		{
			GroqTranslate.Value = "openai/gpt-oss-120b";
		}
		SiliconListen = file.Bind("Voice", "SiliconFlowTranscribeModel", "FunAudioLLM/SenseVoiceSmall", "SiliconFlow speech to text model.");
		SiliconTranslate = file.Bind("Voice", "SiliconFlowTranslateModel", "tencent/Hunyuan-MT-7B", "SiliconFlow translation model.");
		ZhipuListen = file.Bind("Voice", "ZhipuTranscribeModel", "glm-asr-2512", "Zhipu speech to text model.");
		ZhipuTranslate = file.Bind("Voice", "ZhipuTranslateModel", "glm-4.7-flash", "Zhipu translation model.");
		StepListen = file.Bind("Voice", "StepFunTranscribeModel", "stepaudio-2.5-asr", "StepFun speech to text model.");
		StepTranslate = file.Bind("Voice", "StepFunTranslateModel", "step-3.5-flash", "StepFun translation model.");
		AlibabaTranslate = file.Bind("Voice", "AlibabaTranslateModel", "qwen-mt-flash", "Alibaba translation model: qwen-mt-lite (cheapest), qwen-mt-flash, or qwen-mt-plus (best, about 15 times the price of flash).");
		DeepSeekTranslate = file.Bind("Voice", "DeepSeekTranslateModel", "deepseek-flash", "DeepSeek translation model.");
		GeminiModel = file.Bind("Voice", "GeminiModel", "gemini-3.5-flash-lite", "Google Gemini model, for speech to text and translation.");
		OpenAITranslate = file.Bind("Voice", "OpenAITranslateModel", "gpt-5.4-mini", "OpenAI translation model.");
		Colouring = file.Bind("Learn", "Colouring", ByWord, new ConfigDescription("0 one colour per word, 1 one per character, 2 one for hanzi and one for pinyin, 3 none.", new AcceptableValueRange<int>(0, 3)));
		Goals = file.Bind("Learn", "Goals", true, "Show five words to try in each level and how many you used.");
		FpsBoost = file.Bind("Performance", "FpsBoost", false, "Lower shadows, lights and textures on your screen for more frames a second.");
		FrameLimit = file.Bind("Performance", "FrameLimit", 0, "Highest frames a second. 0 leaves the game's own setting.");
		WordOnScreen = file.Bind("Learn", "WordOnScreen", false, "Show a Chinese word with pinyin at the top of the screen.");
	}
}
