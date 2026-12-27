using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;

namespace MyFirstMod;

// Learning while playing: what others say, replies, goals for each level and words to review.
public partial class AdminPanel
{
	private const float IncomingFor = 20f, GoalsFor = 20f;

	private const int GoalCount = 5;

	// What a person said, kept until the screen has shown it.
	private static (string name, string message, float at) heard = ("", "", -100f);

	private static readonly HashSet<string> said = new HashSet<string>();

	private static int heardCount;

	// Spoken, so the subtitle already shows it and the chat box is not needed.
	private static bool heardByVoice;

	private static Harmony studyHarmony;

	private static class Listener
	{
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Photon.Voice.Unity.Speaker), "OnAudioFrame")]
		private static void Voice(Photon.Voice.Unity.Speaker __instance, Photon.Voice.FrameOut<float> frame) => HearVoice(__instance, frame);

		[HarmonyPostfix]
		[HarmonyPatch(typeof(PlayerAvatar), "ChatMessageSpeak")]
		private static void Heard(PlayerAvatar __instance, string _message)
		{
			if (__instance == PlayerAvatar.instance)
			{
				said.Add(Plain(_message));
			}
			else if (HasChinese(_message) || ((LearningEnglish || Settings.ChatAI.Value) && _message.Any(char.IsLetter)))
			{
				heard = (Safe(__instance.playerName), Safe(_message), Time.unscaledTime);
				heardCount++;
				heardByVoice = false;
				Gather(_message);
			}
		}
	}

	// Japanese borrows the same characters, so kana anywhere means it is not Chinese.
	private static bool HasChinese(string text) => text.Any(c => c >= 0x4E00 && c <= 0x9FFF) && !Romaji.Japanese(text);

	private static bool LearningEnglish => Settings.Target.Value == 1;

	private static string Safe(string text) => (text ?? "").Replace('<', '‹');

	// Letters and digits only, so punctuation and spaces make no difference.
	private static string Plain(string text) => new string((text ?? "").Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

	private static void StartStudy() => studyHarmony = Harmony.CreateAndPatchAll(typeof(Listener), "MyFirstMod.Study");

	private static void StopStudy()
	{
		studyHarmony?.UnpatchSelf();
		studyHarmony = null;
	}

	private static bool HeardLately => Time.unscaledTime - heard.at < IncomingFor;

	private static readonly (Regex when, Phrase[] replies)[] Rules =
	{
		(new Regex(@"中国人|哪里人|哪国|哪个国家|老外|什么人|你是谁|(?i:where are you|who are you)"), new[] { new Phrase("我是外国人，在学中文。", "wǒ shì wài guó rén, zài xué zhōng wén.", "I'm a foreigner learning Chinese.", "Aku orang asing, lagi belajar Mandarin."), new Phrase("我是印尼人。", "wǒ shì yìn ní rén.", "I'm Indonesian.", "Aku orang Indonesia."), new Phrase("请别踢我，谢谢！", "qǐng bié tī wǒ, xiè xie!", "Please don't kick me, thanks!", "Tolong jangan kick aku, makasih!") }),
		(new Regex(@"听得懂|看得懂|会说|会中文|懂中文|能听懂|(?i:do you understand|do you speak)"), new[] { new Phrase("我听不懂。", "wǒ tīng bù dǒng.", "I don't understand.", "Aku nggak ngerti."), new Phrase("只懂一点点。", "zhǐ dǒng yì diǎn diǎn.", "Only a little.", "Cuma ngerti dikit."), new Phrase("请说慢一点。", "qǐng shuō màn yì diǎn.", "Please speak slower.", "Tolong ngomongnya pelan.") }),
		(new Regex(@"你好|大家好|哈喽|嗨|晚上好|早上好|(?i:\b(hi|hello|hey)\b)"), new[] { new Phrase("你好！", "nǐ hǎo!", "Hello!", "Halo!"), new Phrase("大家好！", "dà jiā hǎo!", "Hi everyone!", "Halo semua!"), new Phrase("很高兴认识你。", "hěn gāo xìng rèn shi nǐ.", "Nice to meet you.", "Senang kenal kamu.") }),
		(new Regex(@"谢|(?i:thank)"), new[] { new Phrase("不客气。", "bú kè qi.", "You're welcome.", "Sama-sama."), new Phrase("没事。", "méi shì.", "No problem.", "Santai."), new Phrase("我也谢谢你。", "wǒ yě xiè xie nǐ.", "Thank you too.", "Makasih juga.") }),
		(new Regex(@"对不起|抱歉|不好意思|(?i:sorry)"), new[] { new Phrase("没关系。", "méi guān xi.", "It's okay.", "Nggak apa-apa."), new Phrase("没事。", "méi shì.", "No problem.", "Santai."), new Phrase("下次小心。", "xià cì xiǎo xīn.", "Careful next time.", "Lain kali hati-hati.") }),
		(new Regex(@"救|帮|死了|(?i:\b(help|dead|died)\b)"), new[] { new Phrase("我来了！", "wǒ lái le!", "I'm coming!", "Aku datang!"), new Phrase("等我一下！", "děng wǒ yí xià!", "Wait for me!", "Tungguin!"), new Phrase("你在哪儿？", "nǐ zài nǎr?", "Where are you?", "Kamu di mana?") }),
		(new Regex(@"来|走|快|跟|过来|拿|(?i:\b(come|go|follow|wait)\b)"), new[] { new Phrase("好的。", "hǎo de.", "Okay.", "Oke."), new Phrase("等一下。", "děng yí xià.", "Wait a moment.", "Tunggu sebentar."), new Phrase("我来了！", "wǒ lái le!", "I'm coming!", "Aku datang!") }),
		(new Regex(@"[吗？?]|什么|怎么"), new[] { new Phrase("是的。", "shì de.", "Yes.", "Iya."), new Phrase("不是。", "bú shì.", "No.", "Bukan."), new Phrase("我不知道。", "wǒ bù zhī dào.", "I don't know.", "Aku nggak tahu.") }),
		(new Regex(@"."), new[] { new Phrase("我听不懂。", "wǒ tīng bù dǒng.", "I don't understand.", "Aku nggak ngerti."), new Phrase("我在学中文。", "wǒ zài xué zhōng wén.", "I'm learning Chinese.", "Aku lagi belajar Mandarin."), new Phrase("可以打字吗？", "kě yǐ dǎ zì ma?", "Can you type it?", "Bisa diketik?") }),
	};

	private static Phrase[] Replies() => Rules.First(rule => rule.when.IsMatch(heard.message.Length > 0 ? heard.message : ".")).replies;

	private int meantFor = -1;

	private string heardReading = "", heardMeaning = "";

	// The whole message if it is in the phrasebook, or else the longest phrase inside it.
	private void Explain()
	{
		meantFor = heardCount;
		string plain = Plain(heard.message);
		bool chinese = HasChinese(heard.message);
		Phrase? found = null;
		int length = 0;
		foreach (Phrase phrase in EveryWord.Concat(Rules.SelectMany(rule => rule.replies)))
		{
			string key = Plain(chinese ? phrase.Chinese : phrase.English);
			if (key == plain)
			{
				found = phrase;
				length = int.MaxValue;
				break;
			}
			// A short piece of English turns up inside unrelated words, so it has to be longer.
			if (key.Length > length && key.Length >= (chinese ? 2 : 6) && plain.Contains(key))
			{
				found = phrase;
				length = key.Length;
			}
		}
		heardReading = chinese ? Pinyin.Read(heard.message) : "";
		// Not a sentence we know whole: explain it word by word from the dictionary.
		if (chinese && !LearningEnglish && length != int.MaxValue)
		{
			List<string> words = Cedict.Gloss(heard.message, 8, DictionaryCode);
			if (words.Count > 0)
			{
				heardMeaning = Safe(string.Join("\n", words));
				return;
			}
		}
		if (found == null)
		{
			heardMeaning = Lang.T("Meaning not in the word list.");
			return;
		}
		// Chinese is explained in English, English in Chinese.
		string part = length == int.MaxValue ? "" : (chinese ? found.Value.Chinese : found.Value.English) + " = ";
		string other = chinese ? found.Value.English : found.Value.Chinese;
		heardMeaning = part + (Settings.Language.Value == 1 ? other + "  ·  " + found.Value.Indonesian : other);
	}

	private static readonly string[] DictionaryCodes = { "en", "id", "ru", "fr" };

	// Automatic follows the mod's own language.
	private static string DictionaryCode => Settings.Dictionary.Value == 0 ? (Settings.Language.Value == 1 ? "id" : "en") : DictionaryCodes[Settings.Dictionary.Value - 1];

	// Words to try in this level, those missed in the quiz first.
	private List<Phrase> goals = new List<Phrase>();

	private LevelGenerator goalLevel;

	private float goalsUntil, recapUntil;

	private void UpdateStudy()
	{
		if (!Settings.Goals.Value)
		{
			goals.Clear();
			return;
		}
		LevelGenerator level = LevelGenerator.Instance;
		if (!level || !level.Generated || level == goalLevel || SemiFunc.MenuLevel())
		{
			return;
		}
		goalLevel = level;
		if (SemiFunc.RunIsLevel())
		{
			int game = System.Array.IndexOf(Phrases.Wheels, "Game");
			var fresh = Phrases.Topics(game).Where(topic => Phrases.Groups[topic] != "Strong swearing" && Phrases.Groups[topic] != "Salty slang" && Phrases.Groups[topic] != "Gamer quotes").SelectMany(topic => Phrases.All[topic]).OrderBy(_ => Random.value);
			goals = MissedWords().OrderBy(_ => Random.value).Take(GoalCount).Concat(fresh)
				.GroupBy(word => word.Chinese).Select(same => same.First()).Take(GoalCount).ToList();
			said.Clear();
			goalsUntil = Time.unscaledTime + GoalsFor;
		}
		else if (goals.Count > 0 && goalsUntil > 0f)
		{
			goalsUntil = 0f;
			recapUntil = Time.unscaledTime + GoalsFor;
		}
	}

	private static bool Used(Phrase word) => said.Contains(Plain(word.Chinese)) || said.Contains(Plain(word.English)) || said.Contains(Plain(word.Indonesian));

	private GUIStyle studyLine, studySmall;

	private void DrawStudy()
	{
		if (cardsOpen || open)
		{
			return;
		}
		// Speech already has its subtitle, so for it this box only shows the reply ideas.
		bool ideas = Settings.ReplyBox.Value;
		bool hearing = HeardLately && (!heardByVoice || (ideas && HasIdeas));
		bool recap = Time.unscaledTime < recapUntil;
		bool listing = Time.unscaledTime < goalsUntil && goals.Count > 0;
		if (!hearing && !recap && !listing)
		{
			return;
		}
		LearnStyles();
		if (studyLine == null)
		{
			studyLine = new GUIStyle(meaning) { fontSize = 16, wordWrap = true };
			studySmall = new GUIStyle(meaning) { fontSize = 13, wordWrap = true };
		}
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		Color dark = new Color(0f, 0f, 0f, 0.75f);
		if (hearing)
		{
			if (meantFor != heardCount)
			{
				Explain();
			}
			var lines = new List<(string text, GUIStyle style)>();
			if (!heardByVoice)
			{
				lines.Add(($"{heard.name}: {(HasChinese(heard.message) ? Painted(heard.message, null, "").hanzi : heard.message)}", studyLine));
				lines.Add((heardReading.Length > 0 ? Painted(heard.message, null, "").pinyin + "\n" + heardMeaning : heardMeaning, studySmall));
			}
			if (ideas)
			{
				lines.AddRange(ReplyLines());
			}
			else
			{
				lines.Add((Lang.F("Hold {0} for suggested replies", Hotkeys.Name(Hotkeys.Wheel)), studySmall));
			}
			Lines(new Vector2((float)Screen.width / scale / 2f - 260f, 100f), 520f, lines.ToArray(), dark);
		}
		if (recap || listing)
		{
			var lines = new List<(string, GUIStyle)>
			{
				(recap ? Lang.F("You used {0} of these words", goals.Count(Used) + "/" + goals.Count) : Lang.T("Words to try this level"), studyLine),
			};
			// The language being learnt first, its meaning under it.
			lines.AddRange(goals.Select(word =>
			{
				var (hanzi, said, english) = Painted(word.Chinese, word.Pinyin, word.English);
				return ((Used(word) ? "✓ " : "·  ") + (LearningEnglish
					? $"{english}\n     {hanzi}"
					: $"{hanzi}  {said}\n     {(Settings.Language.Value == 1 ? word.Indonesian : english)}"), studySmall);
			}));
			Lines(new Vector2(14f, 330f), 300f, lines.ToArray(), dark);
		}
		GUI.matrix = old;
	}

	// A dark box as tall as its lines need.
	private void Lines(Vector2 corner, float width, (string text, GUIStyle style)[] lines, Color dark)
	{
		float[] heights = lines.Select(line => line.style.CalcHeight(new GUIContent(line.text), width - 24f)).ToArray();
		Box(new Rect(corner.x, corner.y, width, heights.Sum() + 16f), dark, 0f);
		float y = corner.y + 8f;
		for (int i = 0; i < lines.Length; i++)
		{
			GUI.Label(new Rect(corner.x + 12f, y, width - 24f, heights[i]), lines[i].text, lines[i].style);
			y += heights[i];
		}
	}

	// Words marked as missed in the quiz, kept by their Chinese.
	private const string MissedKey = "MyFirstMod.Missed";

	private List<string> missed;

	private List<string> Missed => missed ??= PlayerPrefs.GetString(MissedKey, "").Split('\n').Where(word => word.Length > 0).ToList();

	private Phrase[] MissedWords()
	{
		var every = EveryWord;
		return Missed.SelectMany(word => every.Where(phrase => phrase.Chinese == word).Take(1)).ToArray();
	}

	private void Mark(Phrase word, bool knew)
	{
		Missed.Remove(word.Chinese);
		if (!knew)
		{
			Missed.Add(word.Chinese);
			Lessons.Add(word.Chinese, word.Pinyin, Settings.Language.Value == 1 ? word.Indonesian : word.English);
		}
		PlayerPrefs.SetString(MissedKey, string.Join("\n", Missed));
		PlayerPrefs.Save();
	}
}
