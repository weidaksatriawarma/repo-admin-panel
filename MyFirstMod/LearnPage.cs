using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MyFirstMod;

// The Learn tab, and the word shown on screen while you play.
public partial class AdminPanel
{
	private const float WordSeconds = 20f;

	private int group;

	private int learnPage;

	// Cards opened while the quiz is on.
	private readonly HashSet<string> revealed = new HashSet<string>();

	private GUIStyle hanzi;

	private GUIStyle pinyin;

	private GUIStyle meaning;

	private GUIStyle longTop, longReading;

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
		longTop = new GUIStyle(hanzi) { wordWrap = true };
		longReading = new GUIStyle(pinyin) { wordWrap = true };
	}

	private void DrawLearn()
	{
		LearnStyles();
		Section("I am learning", "book");
		Grid(2, Targets.Select((name, i) => (name, (System.Action)(() => Learn(i)))).ToArray(), "selected.", new[] { "flag-zh", "flag-en", "flag-id", "star", "book" }, Settings.Target.Value);
		GUILayout.Label(Lang.F("Now: {0}", Lang.T(Targets[Settings.Target.Value])), muted);
		Section("In the game's menus", "globe");
		string[] modes = { "Off", "Pinyin and hanzi", "Pinyin only", "English first", "Indonesian first" };
		GUILayout.Label(Lang.F("Now: {0}", Lang.T(modes[Settings.GamePinyin.Value])), muted);
		Grid(2, modes.Select((name, i) => (name, (System.Action)(() => Pinyin.SetMode(i)))).ToArray(), "selected.", new[] { "eye", "flag-zh", "flag-zh", "flag-en", "flag-id" }, Settings.GamePinyin.Value);
		DrawColouring();
		bool english = Switch("Show the English too", Settings.GameEnglish.Value);
		if (english != Settings.GameEnglish.Value)
		{
			Settings.GameEnglish.Value = english;
			Pinyin.Refresh();
		}
		GUILayout.Label(Lang.T("Set the game language to Chinese: game Settings, Language, 简体中文."), muted);
		// A button, because the game's own settings are hard to find once they are in Chinese.
		// The game has no Indonesian of its own, so that one is the Chinese game with
		// Indonesian written in its menus.
		bool indonesian = Settings.GamePinyin.Value == Pinyin.IndonesianFirst;
		int playing = GameIs("zh-CN") ? (indonesian ? 2 : 0) : GameIs("en-US") ? 1 : -1;
		Grid(3, new (string, System.Action)[]
		{
			("Game in Chinese", () =>
			{
				if (indonesian)
				{
					Pinyin.SetMode(Pinyin.Beside);
				}
				GameLanguage("zh-CN");
			}),
			("Game in English", () => GameLanguage("en-US")),
			("Game in Indonesian", () =>
			{
				Pinyin.SetMode(Pinyin.IndonesianFirst);
				GameLanguage("zh-CN");
			})
		}, "selected.", new[] { "flag-zh", "flag-en", "flag-id" }, playing);
		Section("Learn Chinese and English", "star");
		bool quiz = Switch("Hide meanings (quiz)", Settings.Quiz.Value);
		if (quiz != Settings.Quiz.Value)
		{
			Settings.Quiz.Value = quiz;
			revealed.Clear();
		}
		Settings.ItemNames.Value = Switch("Show item names", Settings.ItemNames.Value);
		Settings.WordOnScreen.Value = Switch("Show a word on screen", Settings.WordOnScreen.Value);
		Settings.Goals.Value = Switch("5 words to try each level", Settings.Goals.Value);
		GUILayout.Label(Lang.T("Hold F2 while playing for the word wheel."), muted);
		GUILayout.Label(Lang.T("Joining a Chinese room? Press Home to say you are learning."), muted);
		GUILayout.Space(6f);
		DrawLessons();
		GUILayout.Space(6f);
		if (!simpleMode)
		{
			DrawMyWords();
		}
		if (group >= Phrases.Groups.Length)
		{
			Show(0);
		}
		Grid(4, Phrases.Wheels.Select((name, i) => (name, (System.Action)(() => Show(Phrases.Topics(i)[0])))).ToArray(), "selected.", WheelIcons, Phrases.WheelOf[group]);
		GUILayout.Space(6f);
		int[] topics = Phrases.Topics(Phrases.WheelOf[group]);
		Grid(3, topics.Select(i => (Phrases.Groups[i], (System.Action)(() => Show(i)))).ToArray(), "selected.", topics.Select(TopicIcon).ToArray(), System.Array.IndexOf(topics, group));
		bool wanted = !HiddenTopics.Contains(Phrases.Groups[group]);
		bool show = Switch("Show this topic in the word wheel", wanted);
		if (show != wanted)
		{
			ShowInWheel(Phrases.Groups[group], show);
		}
		GUILayout.Space(6f);
		if (quiz)
		{
			GUILayout.Label(Lang.T("Click a card to see the meaning."), muted);
		}
		float full = window.width - SideWidth;
		// A page at a time: some topics are long, and every card is drawn many times a second.
		if (quiz && GUILayout.Button(reviewing ? Lang.T("Back to all words") : Lang.F("Review missed words: {0}", MissedWords().Length)))
		{
			reviewing = !reviewing;
			learnPage = 0;
			revealed.Clear();
		}
		reviewing &= quiz;
		Phrase[] words = reviewing ? MissedWords() : Phrases.All[group];
		int pages = (words.Length + PageSize - 1) / PageSize;
		learnPage = Mathf.Clamp(learnPage, 0, Mathf.Max(0, pages - 1));
		if (pages > 1)
		{
			Grid(2, new (string, System.Action)[] { ("Previous", () => learnPage = (learnPage + pages - 1) % pages), ("Next", () => learnPage = (learnPage + 1) % pages) }, "selected.");
			GUILayout.Label($"{learnPage + 1} / {pages}", muted);
		}
		foreach (Phrase phrase in words.Skip(learnPage * PageSize).Take(PageSize))
		{
			bool hidden = quiz && !revealed.Contains(phrase.Chinese);
			GUILayout.BeginVertical(card, GUILayout.Width(full));
			var (top, reading, rest) = CardText(phrase);
			// Long sentences go on to a second line here, so none is cut off.
			if (Settings.Target.Value == AksaraTarget)
			{
				Headline(GUILayoutUtility.GetRect(full - 24f, 34f), top, hanzi, phrase.English);
			}
			else
			{
				GUILayout.Label(top, longTop, GUILayout.Width(full - 24f));
			}
			// In the quiz only the language being learnt stays in sight.
			bool showReading = !hidden || Settings.Target.Value == 0;
			GUILayout.Label(showReading ? reading : "• • •", longReading, GUILayout.Width(full - 24f));
			GUILayout.Label(hidden ? "• • •" : rest, meaning);
			if (quiz && !hidden)
			{
				GUILayout.BeginHorizontal();
				bool wrong = Missed.Contains(phrase.Chinese);
				if (GUILayout.Button(Lang.T("I knew it")))
				{
					Mark(phrase, true);
					revealed.Remove(phrase.Chinese);
				}
				if (GUILayout.Button(Lang.T(wrong ? "Saved to review" : "I missed it")))
				{
					Mark(phrase, false);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
			if (hidden && GUI.Button(GUILayoutUtility.GetLastRect(), GUIContent.none, GUIStyle.none))
			{
				revealed.Add(phrase.Chinese);
			}
		}
	}

	private void DrawColouring()
	{
		GUILayout.Label(Lang.T("Colours"), muted);
		string[] how = { "Same colour, same word", "Same colour, same character", "Hanzi one colour, pinyin another", "No colours" };
		Grid(2, how.Select((name, i) => (name, (System.Action)(() =>
		{
			Settings.Colouring.Value = i;
			Pinyin.Refresh();
		}))).ToArray(), "selected.", null, Settings.Colouring.Value);
		// What the choice looks like.
		var (top, reading, rest) = CardText(new Phrase("房间已关闭", "fáng jiān yǐ guān bì", "Lobby closed", "Room ditutup"));
		GUILayout.Label(top, longTop);
		GUILayout.Label(reading, longReading);
		GUILayout.Label(rest, meaning);
		GUILayout.Label(Lang.T("Meanings of chat messages (dictionary)"), muted);
		string[] books = { "Automatic", "English", "Indonesian", "Russian", "French" };
		Grid(3, books.Select((name, i) => (name, (System.Action)(() => Settings.Dictionary.Value = i))).ToArray(), "selected.", null, Settings.Dictionary.Value);
	}

	private bool reviewing;

	// Hanzi, pinyin and English in matching colours, as the colour setting says. Without a
	// pinyin of its own, such as something a player said, it is worked out from the hanzi.
	private static (string hanzi, string pinyin, string english) Painted(string chinese, string reading, string english)
	{
		var found = new System.Collections.Generic.List<(int colour, string[] english)>();
		int[] colours = Glossary.Colour(string.Concat(chinese.Where(Pinyin.IsHanzi)), found);
		return (Coloured(chinese, colours),
			reading == null ? Pinyin.Read(chinese, colours) : Syllables(chinese, reading, colours),
			english.Length > 0 ? Glossary.Highlight(english, found, colours) : "");
	}

	private void Show(int topic)
	{
		group = topic;
		reviewing = false;
		learnPage = 0;
	}

	// The same colouring as the game's menus, so a colour means the same thing everywhere.
	private static string Coloured(string chinese, int[] colours)
	{
		int count = 0;
		return string.Concat(chinese.Select(c => Pinyin.IsHanzi(c) && count < colours.Length ? Pinyin.Paint(c.ToString(), colours[count++]) : c.ToString()));
	}

	// Each word of the pinyin is mostly one syllable. Where they do not line up, such as "bàba",
	// the pinyin is worked out from the hanzi so the colours still match.
	private static string Syllables(string chinese, string reading, int[] colours)
	{
		string[] said = reading.Split(' ');
		return said.Length == colours.Length ? string.Join(" ", said.Select((part, i) => Pinyin.Paint(part, colours[i]))) : Pinyin.Read(chinese, colours);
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
		var (hanziLine, said, english) = Painted(phrase.Chinese, phrase.Pinyin, phrase.English);
		string chinese = hanziLine + "    " + said;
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
			return (hanziLine, said, $"EN  {english}      ID  {phrase.Indonesian}");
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

	private static bool GameIs(string code)
	{
		LocalizationManager manager = LocalizationManager.instance;
		return (bool)manager && manager.Locales.TryGetValue(code, out LocaleAsset locale) && manager.ActiveLocale == locale;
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

	// A new word every few seconds, at the side of the screen.
	// Every phrase in one list, made once instead of several times a frame.
	private static Phrase[] everyWord;

	private static int everyVersion;

	private static Phrase[] EveryWord
	{
		get
		{
			if (everyVersion != Phrases.Version)
			{
				everyWord = Phrases.All.SelectMany(list => list).ToArray();
				everyVersion = Phrases.Version;
			}
			return everyWord;
		}
	}

	private void DrawWord()
	{
		if (!Settings.WordOnScreen.Value)
		{
			return;
		}
		LearnStyles();
		Phrase phrase = EveryWord[(int)(Time.unscaledTime / WordSeconds) % EveryWord.Length];
		// Rude words are never put on screen unasked.
		int rude = System.Array.IndexOf(Phrases.Wheels, "Rude");
		if (Phrases.Topics(rude).Any(topic => System.Array.IndexOf(Phrases.All[topic], phrase) >= 0))
		{
			return;
		}
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		// At the left, under the goals: the top of the screen is where the game counts the money.
		var (top, reading, rest) = CardText(phrase);
		// As tall as the meaning needs: two languages often take two lines.
		GUIStyle below = new GUIStyle(meaning) { wordWrap = true, alignment = TextAnchor.UpperLeft, clipping = TextClipping.Overflow };
		float tall = Mathf.Max(18f, below.CalcHeight(new GUIContent(rest), 372f));
		Rect box = new Rect(14f, 660f, 400f, 68f + tall);
		Box(box, new Color(0.08f, 0.09f, 0.11f, 0.82f), 12f);
		Headline(new Rect(box.x + 14f, box.y + 6f, 372f, 30f), top, hanzi, phrase.English);
		GUI.Label(new Rect(box.x + 14f, box.y + 36f, 372f, 18f), reading, pinyin);
		GUI.Label(new Rect(box.x + 14f, box.y + 61f, 372f, tall), rest, below);
		GUI.matrix = old;
	}
}
