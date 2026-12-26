using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MyFirstMod;

// The Learn tab, and the word shown on screen while you play.
public partial class AdminPanel
{
	private const float WordSeconds = 20f;

	private int group;

	// Cards opened while the quiz is on.
	private readonly HashSet<string> revealed = new HashSet<string>();

	private GUIStyle hanzi;

	private GUIStyle pinyin;

	private GUIStyle meaning;

	private void LearnStyles()
	{
		if (hanzi != null)
		{
			return;
		}
		if (!chineseFont)
		{
			chineseFont = ChineseFont();
		}
		hanzi = new GUIStyle { font = chineseFont, fontSize = 22, alignment = TextAnchor.MiddleLeft };
		hanzi.normal.textColor = Color.white;
		pinyin = new GUIStyle(hanzi) { fontSize = 14 };
		pinyin.normal.textColor = new Color(1f, 0.81f, 0.28f);
		meaning = new GUIStyle(hanzi) { fontSize = 12, wordWrap = true };
		meaning.normal.textColor = new Color(0.72f, 0.75f, 0.82f);
		hanzi.richText = pinyin.richText = true;
	}

	private void DrawLearn()
	{
		LearnStyles();
		Section("I am learning", "book");
		Grid(2, Targets.Select((name, i) => (name, (System.Action)(() => Learn(i)))).ToArray(), "selected.");
		GUILayout.Label(Lang.F("Now: {0}", Lang.T(Targets[Settings.Target.Value])), muted);
		Section("In the game's menus", "book");
		string[] modes = { "Off", "Pinyin and hanzi", "Pinyin only", "English first", "Indonesian first" };
		GUILayout.Label(Lang.F("Now: {0}", Lang.T(modes[Settings.GamePinyin.Value])), muted);
		Grid(2, modes.Select((name, i) => (name, (System.Action)(() => Pinyin.SetMode(i)))).ToArray(), "selected.");
		bool english = Switch("Show the English too", Settings.GameEnglish.Value);
		if (english != Settings.GameEnglish.Value)
		{
			Settings.GameEnglish.Value = english;
			Pinyin.Refresh();
		}
		GUILayout.Label(Lang.T("Set the game language to Chinese: game Settings, Language, 简体中文."), muted);
		// A button, because the game's own settings are hard to find once they are in Chinese.
		Grid(2, new (string, System.Action)[]
		{
			("Game in Chinese", () => GameLanguage("zh-CN")),
			("Game in English", () => GameLanguage("en-US"))
		}, "selected.");
		Section("Learn Chinese and English", "book");
		bool quiz = Switch("Hide meanings (quiz)", Settings.Quiz.Value);
		if (quiz != Settings.Quiz.Value)
		{
			Settings.Quiz.Value = quiz;
			revealed.Clear();
		}
		Settings.ItemNames.Value = Switch("Show item names", Settings.ItemNames.Value);
		Settings.WordOnScreen.Value = Switch("Show a word on screen", Settings.WordOnScreen.Value);
		GUILayout.Label(Lang.T("Hold F2 while playing for the word wheel."), muted);
		GUILayout.Space(6f);
		Grid(3, Phrases.Groups.Select((name, i) => (name, (System.Action)(() => group = i))).ToArray(), "selected.");
		GUILayout.Space(6f);
		if (quiz)
		{
			GUILayout.Label(Lang.T("Click a card to see the meaning."), muted);
		}
		float full = window.width - 174f;
		foreach (Phrase phrase in Phrases.All[group])
		{
			bool hidden = quiz && !revealed.Contains(phrase.Chinese);
			GUILayout.BeginVertical(card, GUILayout.Width(full));
			var (top, reading, rest) = CardText(phrase);
			Headline(GUILayoutUtility.GetRect(full - 24f, 34f), top, hanzi, phrase.English);
			// In the quiz only the language being learnt stays in sight.
			bool showReading = !hidden || Settings.Target.Value == 0;
			GUILayout.Label(showReading ? reading : "• • •", pinyin);
			GUILayout.Label(hidden ? "• • •" : rest, meaning);
			GUILayout.EndVertical();
			if (hidden && GUI.Button(GUILayoutUtility.GetLastRect(), GUIContent.none, GUIStyle.none))
			{
				revealed.Add(phrase.Chinese);
			}
		}
	}

	private static string Coloured(string chinese)
	{
		int count = 0;
		return string.Concat(chinese.Select(c => (c >= '\u4e00' && c <= '\u9fff') ? Pinyin.Paint(c.ToString(), count++) : c.ToString()));
	}

	// Each word of the pinyin is one syllable; its ending punctuation is coloured with it.
	private static string Syllables(string reading)
	{
		return string.Join(" ", reading.Split(' ').Select(Pinyin.Paint));
	}

	private static readonly string[] Targets = { "Chinese", "English", "Indonesian", "Balinese", "Aksara Bali" };

	// Picking what to learn also sets how the game's menus are written.
	private static void Learn(int target)
	{
		Settings.Target.Value = target;
		Pinyin.SetMode(target == 0 ? Pinyin.Beside : target == 1 ? Pinyin.EnglishFirst : Pinyin.IndonesianFirst);
		// Indonesian and Balinese share a menu mode, so what was written before has to go.
		Pinyin.Refresh();
		// The game has no Balinese, so its menus explain in Indonesian.
	}

	// The language being learnt comes first; the others explain it.
	private static (string top, string reading, string rest) CardText(Phrase phrase)
	{
		string hanziLine = Coloured(phrase.Chinese);
		string chinese = hanziLine + "    " + Syllables(phrase.Pinyin);
		switch (Settings.Target.Value)
		{
		case 1:
			return (phrase.English, chinese, "ID  " + phrase.Indonesian);
		case 2:
			return Lang.Chinese ? (phrase.Indonesian, hanziLine, "EN  " + phrase.English) : (phrase.Indonesian, "EN  " + phrase.English, chinese);
		case 3:
		case AksaraTarget:
			// A card without a Balinese line yet shows the Indonesian and says so.
			string balinese = Balinese(phrase.English);
			if (balinese != null && Settings.Target.Value == AksaraTarget)
			{
				// The Latin spelling sits under the aksara, to read it by.
				return (balinese, balinese, $"ID  {phrase.Indonesian}      EN  {phrase.English}");
			}
			return (balinese ?? phrase.Indonesian, balinese != null ? "ID  " + phrase.Indonesian : "(Basa Bali: durung wenten)", $"EN  {phrase.English}      {hanziLine}");
		default:
			return (hanziLine, Syllables(phrase.Pinyin), $"EN  {phrase.English}      ID  {phrase.Indonesian}");
		}
	}

	private static Dictionary<string, string> balineseWords;

	// The line each word is on, which numbers its aksara picture.
	private static readonly Dictionary<string, int> balineseLines = new Dictionary<string, int>(System.StringComparer.OrdinalIgnoreCase);

	// balinese.txt: English, then the Balinese in Latin letters. Null where there is none yet.
	private static string Balinese(string english)
	{
		if (balineseWords == null)
		{
			balineseWords = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);
			using System.IO.Stream stream = typeof(AdminPanel).Assembly.GetManifestResourceStream("MyFirstMod.balinese.txt");
			if (stream != null)
			{
				using System.IO.StreamReader reader = new System.IO.StreamReader(stream, System.Text.Encoding.UTF8);
				string line;
				int number = 0;
				while ((line = reader.ReadLine()) != null)
				{
					string[] parts = line.Split('\t');
					if (parts.Length == 2)
					{
						balineseLines[parts[0]] = number++;
						balineseWords[parts[0]] = parts[1];
					}
				}
			}
		}
		return balineseWords.TryGetValue(english, out string found) ? found : null;
	}

	// The word that leads in the menus when Indonesian or Balinese is being learnt.
	public static string MenuWord(string english)
	{
		string indonesian = Indonesian.For(english);
		if (Settings.Target.Value < 3 || english == null)
		{
			return indonesian;
		}
		string balinese = Balinese(english.Trim());
		if (balinese == null)
		{
			return indonesian;
		}
		// Then the language you speak, as picked by the flags on the panel. Chinese is already there.
		string spoken = Settings.Language.Value == 0 ? english.Trim() : Settings.Language.Value == 1 ? indonesian : null;
		return spoken == null || string.Equals(spoken, balinese, System.StringComparison.OrdinalIgnoreCase) ? balinese : $"{balinese} · {spoken}";
	}

	private void GameLanguage(string code)
	{
		LocalizationManager manager = LocalizationManager.instance;
		if ((bool)manager && manager.Locales.TryGetValue(code, out LocaleAsset locale))
		{
			manager.SwitchLocale(locale);
		}
		else
		{
			Say("That language is not available in this game.");
		}
	}

	// A new word every few seconds, at the top of the screen.
	// Every phrase in one list, made once instead of several times a frame.
	private static readonly Phrase[] EveryWord = Phrases.All.SelectMany(list => list).ToArray();

	private void DrawWord()
	{
		if (!Settings.WordOnScreen.Value)
		{
			return;
		}
		LearnStyles();
		Phrase phrase = EveryWord[(int)(Time.unscaledTime / WordSeconds) % EveryWord.Length];
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		Rect box = new Rect((float)Screen.width / scale / 2f - 200f, 10f, 400f, 78f);
		Box(box, new Color(0.08f, 0.09f, 0.11f, 0.82f), 12f);
		var (top, reading, rest) = CardText(phrase);
		Headline(new Rect(box.x + 14f, box.y + 6f, 372f, 30f), top, hanzi, phrase.English);
		GUI.Label(new Rect(box.x + 14f, box.y + 36f, 372f, 18f), reading, pinyin);
		GUI.Label(new Rect(box.x + 14f, box.y + 55f, 372f, 18f), rest, meaning);
		GUI.matrix = old;
	}
}
