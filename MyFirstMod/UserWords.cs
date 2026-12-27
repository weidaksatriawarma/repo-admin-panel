using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BepInEx;
using Newtonsoft.Json;
using UnityEngine;

namespace MyFirstMod;

// The player's own words, kept as JSON files that can be passed on to friends.
public static class UserWords
{
	public class Word
	{
		public string zh = "", pinyin = "", en = "", id = "";
	}

	public class Topic
	{
		public string topic = "My words", wheel = "Life";

		public List<Word> phrases = new List<Word>();
	}

	public class Pack
	{
		public string format = "dewata-lingo-words";

		public int version = 1;

		public List<Topic> topics = new List<Topic>();
	}

	// A file from a stranger must not be able to stall the game or draw giant text.
	private const int MostBytes = 1024 * 1024, MostWords = 2000, MostTopics = 20, MostLetters = 120;

	public static string Home => Path.Combine(Paths.ConfigPath, "DewataLingo");

	public static string Folder => Path.Combine(Home, "words");

	internal static string Clean(string text)
	{
		text = new string((text ?? "").Where(c => c != '<' && c != '>' && !char.IsControl(c)).ToArray()).Trim();
		return text.Length > MostLetters ? text.Substring(0, MostLetters) : text;
	}

	// Null if the text is not in the format. Tidies what it reads and fills what was left out.
	public static List<Topic> Parse(string json)
	{
		if (string.IsNullOrWhiteSpace(json) || json.Length > MostBytes)
		{
			return null;
		}
		Pack pack;
		try
		{
			pack = JsonConvert.DeserializeObject<Pack>(json.Trim());
		}
		catch (Exception error) when (error is JsonException || error is ArgumentException)
		{
			Plugin.Logger.LogWarning("Words not read: " + error.Message);
			return null;
		}
		var topics = new List<Topic>();
		foreach (Topic topic in pack?.topics ?? new List<Topic>())
		{
			var words = new List<Word>();
			foreach (Word word in topic?.phrases ?? new List<Word>())
			{
				string zh = Clean(word?.zh);
				if (zh.Length == 0)
				{
					continue;
				}
				string pinyin = Clean(word.pinyin), en = Clean(word.en), id = Clean(word.id);
				en = en.Length > 0 ? en : id.Length > 0 ? id : zh;
				words.Add(new Word { zh = zh, pinyin = pinyin.Length > 0 ? pinyin : Pinyin.Read(zh), en = en, id = id.Length > 0 ? id : en });
			}
			if (words.Count > 0)
			{
				string name = Clean(topic.topic);
				topics.Add(new Topic { topic = name.Length > 0 ? name : "My words", wheel = Clean(topic.wheel), phrases = words });
			}
		}
		return topics.Count > 0 ? topics : null;
	}

	// Every file in the folder, in name order.
	public static List<Topic> Load()
	{
		var topics = new List<Topic>();
		try
		{
			if (!Directory.Exists(Folder))
			{
				return topics;
			}
			foreach (string file in Directory.GetFiles(Folder, "*.json").OrderBy(name => name))
			{
				if (new FileInfo(file).Length <= MostBytes && Parse(File.ReadAllText(file, Encoding.UTF8)) is List<Topic> found)
				{
					topics.AddRange(found);
				}
				else
				{
					Plugin.Logger.LogWarning("Not a word file: " + Path.GetFileName(file));
				}
			}
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
		{
			Plugin.Logger.LogWarning("Words not read: " + error.Message);
		}
		// One list per topic, and no more than the limits.
		var merged = new List<Topic>();
		int left = MostWords;
		foreach (Topic topic in topics)
		{
			Topic into = merged.Find(other => other.topic == topic.topic);
			if (into == null)
			{
				if (merged.Count >= MostTopics)
				{
					continue;
				}
				merged.Add(into = new Topic { topic = topic.topic, wheel = topic.wheel });
			}
			var more = topic.phrases.Take(left).ToList();
			into.phrases.AddRange(more);
			left -= more.Count;
		}
		return merged;
	}

	public static string Write(List<Topic> topics) => JsonConvert.SerializeObject(new Pack { topics = topics }, Formatting.Indented);

	// Saved under its own name, so a second press does not double it.
	public static void Save(string name, List<Topic> topics)
	{
		Directory.CreateDirectory(Folder);
		File.WriteAllText(Path.Combine(Folder, name), Write(topics), Encoding.UTF8);
	}

	public static List<Topic> ReadFile(string name)
	{
		string path = Path.Combine(Folder, name);
		return (File.Exists(path) ? Parse(File.ReadAllText(path, Encoding.UTF8)) : null) ?? new List<Topic>();
	}

	public static List<Topic> Starter()
	{
		using Stream stream = typeof(UserWords).Assembly.GetManifestResourceStream("MyFirstMod.pack.hsk1.json");
		using var reader = new StreamReader(stream, Encoding.UTF8);
		return Parse(reader.ReadToEnd());
	}

	public static string Example => Write(new List<Topic>
	{
		new Topic { topic = "My words", wheel = "Game", phrases = new List<Word> { new Word { zh = "带我一个", pinyin = "dài wǒ yí ge", en = "Count me in", id = "Ajak gw dong" } } },
	});
}

public partial class AdminPanel
{
	private string wordsNote = "";

	private void DrawMyWords()
	{
		Section("My own words", "star");
		GUILayout.Label(Lang.T("Copy words in the format below, then press Import. Only the Chinese is required."), muted);
		Grid(2, new (string, System.Action)[]
		{
			("Import from clipboard", ImportWords),
			("Export my words", ExportWords),
			("Copy an example", () =>
			{
				GUIUtility.systemCopyBuffer = UserWords.Example;
				wordsNote = Lang.T("Example copied. Paste it in a text editor or a chat to fill it in.");
			}),
			("Add HSK 1 starter words", () => Keep("hsk1.json", UserWords.Starter())),
			("Share on Discord", () =>
			{
				ExportWords();
				Application.OpenURL(Discord);
			}),
			("Reload files", ReloadWords),
			("Open folder", () =>
			{
				System.IO.Directory.CreateDirectory(UserWords.Folder);
				Application.OpenURL(new System.Uri(UserWords.Folder).AbsoluteUri);
			}),
		}, "selected.");
		if (wordsNote.Length > 0)
		{
			GUILayout.Label(wordsNote, muted);
		}
		DrawAddWord();
	}

	private void ReloadWords()
	{
		Phrases.Load();
		wordsNote = Lang.F("Your own words: {0}", Phrases.Own);
	}

	private void ImportWords()
	{
		var topics = UserWords.Parse(GUIUtility.systemCopyBuffer);
		if (topics == null)
		{
			wordsNote = Lang.T("The clipboard holds no words in this format.");
			return;
		}
		Keep($"words-{System.DateTime.Now:yyyyMMdd-HHmmss}.json", topics);
	}

	private bool Keep(string name, System.Collections.Generic.List<UserWords.Topic> topics)
	{
		try
		{
			UserWords.Save(name, topics);
		}
		catch (System.Exception error) when (error is System.IO.IOException || error is System.UnauthorizedAccessException)
		{
			wordsNote = error.Message;
			return false;
		}
		ReloadWords();
		return true;
	}

	private string newTopic = "My words", newZh = "", newPinyin = "", newEn = "", newId = "";

	private int newWheel = 1;

	private string Field(string label, string value)
	{
		GUILayout.Label(Lang.T(label), muted);
		return GUILayout.TextField(value, 120);
	}

	private void DrawAddWord()
	{
		Section("Add a word", "book");
		newZh = Field("Chinese (paste with Ctrl+V if you cannot type it)", newZh);
		newPinyin = Field("Pinyin (empty: filled in for you)", newPinyin);
		newEn = Field("English", newEn);
		newId = Field("Indonesian", newId);
		newTopic = Field("Topic", newTopic);
		Grid(4, Phrases.Wheels.Select((name, i) => (name, (System.Action)(() => newWheel = i))).ToArray(), "selected.", WheelIcons, newWheel);
		if (!GUILayout.Button(Lang.T("Add this word")))
		{
			return;
		}
		GUIUtility.keyboardControl = 0;
		string zh = newZh.Trim();
		if (!zh.Any(c => c >= 0x4E00 && c <= 0x9FFF))
		{
			wordsNote = Lang.T("Write the Chinese first.");
			return;
		}
		if (EveryWord.Any(word => word.Chinese == zh))
		{
			wordsNote = Lang.T("That word is already there.");
			return;
		}
		var topics = UserWords.ReadFile("added.json");
		topics.Add(new UserWords.Topic
		{
			topic = newTopic,
			wheel = Phrases.Wheels[newWheel],
			phrases = new System.Collections.Generic.List<UserWords.Word> { new UserWords.Word { zh = zh, pinyin = newPinyin.Trim().Length > 0 ? newPinyin : Pinyin.Read(zh), en = newEn, id = newId } },
		});
		if (Keep("added.json", topics))
		{
			newZh = newPinyin = newEn = newId = "";
		}
	}

	// A new name each time, with the date and time, so an earlier export is never written over.
	private static string ExportName(string start, string end)
	{
		string stamp = start + "-" + System.DateTime.Now.ToString("yyyy-MM-dd_HHmmss", System.Globalization.CultureInfo.InvariantCulture);
		string name = stamp + end;
		for (int i = 2; System.IO.File.Exists(System.IO.Path.Combine(UserWords.Home, name)); i++)
		{
			name = stamp + "-" + i + end;
		}
		return name;
	}

	private void ExportWords()
	{
		var topics = UserWords.Load();
		if (topics.Count == 0)
		{
			wordsNote = Lang.T("You have no words of your own yet.");
			return;
		}
		string json = UserWords.Write(topics);
		GUIUtility.systemCopyBuffer = json;
		string name = ExportName("my-words-export", ".json");
		try
		{
			System.IO.File.WriteAllText(System.IO.Path.Combine(UserWords.Home, name), json);
		}
		catch (System.Exception error) when (error is System.IO.IOException || error is System.UnauthorizedAccessException)
		{
			wordsNote = error.Message;
			return;
		}
		wordsNote = Lang.F("Copied, and saved as {0}. Send it to a friend.", name);
	}
}
