using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace MyFirstMod;

// Words that come back on later days, and the three to use today.
public static class Lessons
{
	public class Card
	{
		public string zh = "", pinyin = "", meaning = "", due = "";

		public int box;
	}

	public class Book
	{
		public List<Card> cards = new List<Card>();

		public string day = "";

		public List<string> done = new List<string>();
	}

	// Days until a word comes back, each time it is remembered.
	private static readonly int[] Days = { 1, 3, 7, 14, 30 };

	private const int Most = 500;

	private static Book book;

	private static string Current => Path.Combine(UserWords.Home, "lessons.json");

	public static string Today => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	private static string In(int days) => DateTime.Now.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	public static Book All
	{
		get
		{
			if (book == null)
			{
				try
				{
					if (File.Exists(Current) && new FileInfo(Current).Length <= 1024 * 1024)
					{
						book = JsonConvert.DeserializeObject<Book>(File.ReadAllText(Current, Encoding.UTF8));
					}
				}
				catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is JsonException)
				{
					Plugin.Logger.LogWarning("Lessons not read: " + error.Message);
				}
				book ??= new Book();
				book.cards = (book.cards ?? new List<Card>()).Where(card => card != null && !string.IsNullOrEmpty(card.zh)).ToList();
				book.done ??= new List<string>();
			}
			return book;
		}
	}

	public static void Save()
	{
		try
		{
			Directory.CreateDirectory(UserWords.Home);
			File.WriteAllText(Current, JsonConvert.SerializeObject(All, Formatting.Indented), Encoding.UTF8);
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
		{
			Plugin.Logger.LogWarning("Lessons not saved: " + error.Message);
		}
	}

	public static bool Has(string zh) => All.cards.Any(card => card.zh == zh);

	// First asked again tomorrow.
	public static void Add(string zh, string pinyin, string meaning)
	{
		zh = UserWords.Clean(zh);
		if (zh.Length == 0 || Has(zh))
		{
			return;
		}
		All.cards.Add(new Card { zh = zh, pinyin = UserWords.Clean(pinyin), meaning = UserWords.Clean(meaning), due = In(Days[0]) });
		// The best known go first when there is no more room.
		if (All.cards.Count > Most)
		{
			All.cards.Remove(All.cards.OrderByDescending(card => card.box).First());
		}
		Save();
	}

	public static List<Card> Due() => All.cards.Where(card => string.CompareOrdinal(card.due, Today) <= 0).ToList();

	public static string Next() => All.cards.Select(card => card.due).OrderBy(day => day, StringComparer.Ordinal).FirstOrDefault();

	public static void Answer(Card card, bool knew)
	{
		card.box = knew ? Math.Min(card.box + 1, Days.Length - 1) : 0;
		card.due = In(Days[card.box]);
		Save();
	}
}

public partial class AdminPanel
{
	private const int RoundWords = 5, MissionWords = 3;

	private const float SummaryFor = 25f;

	// Chinese words heard since the last summary, with how often.
	private static readonly Dictionary<string, (string pinyin, string meaning, int times)> roundWords = new Dictionary<string, (string, string, int)>();

	private List<(string zh, string pinyin, string meaning)> summary = new List<(string, string, string)>();

	private LevelGenerator lessonLevel;

	private float summaryUntil, missionUntil, missionCheck;

	private Phrase[] mission;

	private string missionDay = "", shownCard = "";

	// "word pinyin: meaning", as the dictionary gives it.
	private static (string zh, string pinyin, string meaning) Parts(string line)
	{
		int space = line.IndexOf(' '), colon = line.IndexOf(": ", StringComparison.Ordinal);
		return space > 0 && colon > space
			? (line.Substring(0, space), line.Substring(space + 1, colon - space - 1), line.Substring(colon + 2))
			: (line, "", "");
	}

	private static void Gather(string text)
	{
		if (LearningEnglish || !HasChinese(text))
		{
			return;
		}
		foreach (var (zh, pinyin, meaning) in Cedict.Gloss(text, 12, DictionaryCode).Select(Parts))
		{
			// A lone character is mostly 我, 的 and the like.
			if (zh.Length < 2)
			{
				continue;
			}
			roundWords.TryGetValue(zh, out var seen);
			roundWords[zh] = (pinyin, meaning, seen.times + 1);
		}
	}

	private Phrase[] Mission()
	{
		if (missionDay == Lessons.Today && mission != null)
		{
			return mission;
		}
		missionDay = Lessons.Today;
		int game = Array.IndexOf(Phrases.Wheels, "Game");
		var words = Phrases.Topics(game).Where(topic => Phrases.Groups[topic] != "Strong swearing" && Phrases.Groups[topic] != "Salty slang" && Phrases.Groups[topic] != "Gamer quotes")
			.SelectMany(topic => Phrases.All[topic]).Where(word => word.Chinese.Length <= 6).ToList();
		// The same three all day, whenever the game is started.
		var random = new System.Random(int.Parse(missionDay.Replace("-", ""), CultureInfo.InvariantCulture));
		mission = words.OrderBy(_ => random.Next()).Take(MissionWords).ToArray();
		if (Lessons.All.day != missionDay)
		{
			Lessons.All.day = missionDay;
			Lessons.All.done.Clear();
		}
		return mission;
	}

	private void UpdateLessons()
	{
		// Once a second is soon enough, and costs nothing.
		if (Settings.Mission.Value && Time.unscaledTime >= missionCheck)
		{
			missionCheck = Time.unscaledTime + 1f;
			foreach (Phrase word in Mission())
			{
				if (!Lessons.All.done.Contains(word.Chinese) && Used(word))
				{
					Lessons.All.done.Add(word.Chinese);
					Lessons.Save();
					missionUntil = Time.unscaledTime + 8f;
				}
			}
		}
		LevelGenerator level = LevelGenerator.Instance;
		if (!level || !level.Generated || level == lessonLevel)
		{
			return;
		}
		lessonLevel = level;
		// Shown once a round is over: in the shop, the lobby or back at the menu.
		if (SemiFunc.RunIsLevel() || !Settings.RoundSummary.Value)
		{
			return;
		}
		summary = roundWords.Where(word => !Lessons.Has(word.Key)).OrderByDescending(word => word.Value.times).Take(RoundWords)
			.Select(word => (word.Key, word.Value.pinyin, word.Value.meaning)).ToList();
		if (summary.Count == 0)
		{
			return;
		}
		foreach (var (zh, pinyin, meaning) in summary)
		{
			Lessons.Add(zh, pinyin, meaning);
		}
		roundWords.Clear();
		summaryUntil = Time.unscaledTime + SummaryFor;
	}

	private void DrawLessonBoxes()
	{
		bool recap = Time.unscaledTime < summaryUntil, done = Time.unscaledTime < missionUntil;
		if (cardsOpen || open || (!recap && !done))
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
		var lines = new List<(string, GUIStyle)>();
		if (done)
		{
			lines.Add((Lang.F("Daily mission: {0}", $"{Mission().Count(word => Lessons.All.done.Contains(word.Chinese))}/{MissionWords}"), studyLine));
		}
		if (recap)
		{
			lines.Add((Lang.T("New words from this round"), studyLine));
			lines.AddRange(summary.Select(word => ($"{Safe(word.zh)}  {Safe(word.pinyin)}\n     {Safe(word.meaning)}", studySmall)));
		}
		Lines(new Vector2((float)Screen.width / scale - 334f, 330f), 320f, lines.ToArray(), new Color(0f, 0f, 0f, 0.75f));
		GUI.matrix = old;
	}

	private void DrawLessons()
	{
		Section("Today", "star");
		Settings.Mission.Value = Switch("Daily mission: use 3 words", Settings.Mission.Value);
		if (Settings.Mission.Value)
		{
			foreach (Phrase word in Mission())
			{
				GUILayout.Label($"{(Lessons.All.done.Contains(word.Chinese) ? "✓" : "·")}  {word.Chinese}  {word.Pinyin}  ({(Settings.Language.Value == 1 ? word.Indonesian : word.English)})", muted);
			}
			GUILayout.Label(Lang.T("A word counts when you send it in the game chat, for example from the word wheel."), muted);
		}
		Settings.RoundSummary.Value = Switch("5 new words after each round", Settings.RoundSummary.Value);
		var due = Lessons.Due();
		GUILayout.Label(Lang.F("Words to review today: {0}", due.Count), muted);
		if (due.Count == 0)
		{
			string next = Lessons.Next();
			GUILayout.Label(next == null ? Lang.T("Words from your rounds and missed quiz cards will come back here.") : Lang.F("Next review: {0}", next), muted);
			return;
		}
		Lessons.Card card = due[0];
		GUILayout.Label(card.zh);
		if (shownCard != card.zh)
		{
			if (GUILayout.Button(Lang.T("Show the answer")))
			{
				shownCard = card.zh;
			}
			return;
		}
		GUILayout.Label($"{card.pinyin}\n{card.meaning}", muted);
		Grid(2, new (string, System.Action)[]
		{
			("I knew it", () => { Lessons.Answer(card, true); shownCard = ""; }),
			("I missed it", () => { Lessons.Answer(card, false); shownCard = ""; }),
		}, "selected.");
	}

	private AudioSource replayer;

	private AudioClip replayClip;

	// The last sentence that was translated, played back. It is only ever in memory.
	private void Replay()
	{
		if (lastVoice == null || lastVoice.Length <= 46)
		{
			return;
		}
		var samples = new float[(lastVoice.Length - 44) / 2];
		for (int i = 0; i < samples.Length; i++)
		{
			samples[i] = BitConverter.ToInt16(lastVoice, 44 + i * 2) / 32768f;
		}
		if (!replayer)
		{
			var holder = new GameObject("DewataReplay");
			DontDestroyOnLoad(holder);
			replayer = holder.AddComponent<AudioSource>();
			replayer.spatialBlend = 0f;
			replayer.ignoreListenerPause = true;
		}
		replayer.Stop();
		if (replayClip)
		{
			Destroy(replayClip);
		}
		replayClip = AudioClip.Create("heard", samples.Length, 1, SendRate, false);
		replayClip.SetData(samples, 0);
		replayer.clip = replayClip;
		replayer.Play();
	}

	private void EndReplay()
	{
		if (replayClip)
		{
			Destroy(replayClip);
		}
		if (replayer)
		{
			Destroy(replayer.gameObject);
		}
	}
}
