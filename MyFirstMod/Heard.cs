using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace MyFirstMod;

// What was heard through voice subtitles, kept on this PC to study later. Never who said it.
public static class Heard
{
	public class Line
	{
		public string said = "", reading = "", meaning = "", when = "";

		public int times = 1;
	}

	public class Book
	{
		public string format = "dewata-lingo-heard";

		public int version = 1;

		public List<Line> lines = new List<Line>();
	}

	private const int Most = 500, MostBytes = 1024 * 1024;

	private static List<Line> lines;

	private static string Current => Path.Combine(UserWords.Home, "voice-history.json");

	private static string Exported => Path.Combine(UserWords.Home, "voice-history-export.json");

	// Newest first.
	public static List<Line> Lines
	{
		get
		{
			if (lines == null)
			{
				lines = new List<Line>();
				try
				{
					if (File.Exists(Current) && new FileInfo(Current).Length <= MostBytes)
					{
						lines = Parse(File.ReadAllText(Current, Encoding.UTF8)) ?? lines;
					}
				}
				catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
				{
					Plugin.Logger.LogWarning("Voice history not read: " + error.Message);
				}
			}
			return lines;
		}
	}

	// Null if the text is not a history.
	private static List<Line> Parse(string json)
	{
		if (string.IsNullOrWhiteSpace(json) || json.Length > MostBytes)
		{
			return null;
		}
		Book book;
		try
		{
			book = JsonConvert.DeserializeObject<Book>(json.Trim());
		}
		catch (Exception error) when (error is JsonException || error is ArgumentException)
		{
			return null;
		}
		if (book?.format != "dewata-lingo-heard" || book.lines == null)
		{
			return null;
		}
		return book.lines.Where(line => line != null).Select(line => new Line
		{
			said = UserWords.Clean(line.said),
			reading = UserWords.Clean(line.reading),
			meaning = UserWords.Clean(line.meaning),
			when = UserWords.Clean(line.when),
			times = Mathf.Clamp(line.times, 1, 9999),
		}).Where(line => line.said.Length > 0).Take(Most).ToList();
	}

	private static string Write() => JsonConvert.SerializeObject(new Book { lines = Lines }, Formatting.Indented);

	// Null if it was written, else what went wrong.
	private static string Put(string path, string text)
	{
		try
		{
			Directory.CreateDirectory(UserWords.Home);
			File.WriteAllText(path, text, Encoding.UTF8);
			return null;
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
		{
			return error.Message;
		}
	}

	private static void Save()
	{
		if (Put(Current, Write()) is string problem)
		{
			Plugin.Logger.LogWarning("Voice history not saved: " + problem);
		}
	}

	// Something heard again moves to the top and is counted: those are the ones worth learning.
	public static void Add(string said, string reading, string meaning)
	{
		said = UserWords.Clean(said);
		if (said.Length == 0)
		{
			return;
		}
		Line line = Lines.Find(other => other.said == said);
		if (line == null)
		{
			line = new Line { said = said };
		}
		else
		{
			Lines.Remove(line);
			line.times++;
		}
		line.reading = UserWords.Clean(reading);
		line.meaning = UserWords.Clean(meaning).Length > 0 ? UserWords.Clean(meaning) : line.meaning;
		line.when = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
		Lines.Insert(0, line);
		if (Lines.Count > Most)
		{
			Lines.RemoveRange(Most, Lines.Count - Most);
		}
		Save();
	}

	public static void Remove(Line line)
	{
		Lines.Remove(line);
		Save();
	}

	public static void Clear()
	{
		Lines.Clear();
		Save();
	}

	public static string Export(out string json)
	{
		json = Write();
		return Put(Exported, json);
	}

	// Adds what is not there yet. The number added, or -1 if the text is not a history.
	public static int Import(string json)
	{
		List<Line> found = Parse(json);
		if (found == null)
		{
			return -1;
		}
		var known = new HashSet<string>(Lines.Select(line => line.said));
		var more = found.Where(line => known.Add(line.said)).Take(Most - Lines.Count).ToList();
		Lines.AddRange(more);
		Save();
		return more.Count;
	}
}

public partial class AdminPanel
{
	private const int HeardPage = 6;

	private string heardNote = "";

	private bool heardOften;

	private int heardFrom;

	private float clearAsked;

	private void DrawHeard()
	{
		Section("Heard in game (review)", "book");
		GUILayout.Label(Lang.T("What voice subtitles heard, saved on this PC without names."), muted);
		bool keep = Switch("Save what is heard", Settings.VoiceHistory.Value);
		if (keep != Settings.VoiceHistory.Value)
		{
			Settings.VoiceHistory.Value = keep;
		}
		bool sure = Time.unscaledTime - clearAsked < 4f;
		Grid(2, new (string, System.Action)[]
		{
			("Export history", () =>
			{
				string problem = Heard.Export(out string json);
				GUIUtility.systemCopyBuffer = json;
				heardNote = problem ?? Lang.T("Copied, and saved as voice-history-export.json.");
			}),
			("Import from clipboard", () =>
			{
				int added = Heard.Import(GUIUtility.systemCopyBuffer);
				heardNote = added < 0 ? Lang.T("The clipboard holds no voice history.") : Lang.F("Lines added: {0}", added);
			}),
			(sure ? "Press again to clear" : "Clear history", () =>
			{
				if (sure)
				{
					Heard.Clear();
					heardFrom = 0;
					clearAsked = 0f;
					heardNote = "";
				}
				else
				{
					clearAsked = Time.unscaledTime;
				}
			}),
			(heardOften ? "Showing: most heard" : "Showing: newest", () =>
			{
				heardOften = !heardOften;
				heardFrom = 0;
			}),
		}, "selected.");
		if (heardNote.Length > 0)
		{
			GUILayout.Label(heardNote, muted);
		}
		var all = Heard.Lines;
		if (all.Count == 0)
		{
			GUILayout.Label(Lang.T("Nothing saved yet."), muted);
			return;
		}
		heardFrom = heardFrom < all.Count ? heardFrom : 0;
		var page = (heardOften ? all.OrderByDescending(line => line.times).ToList() : all).Skip(heardFrom).Take(HeardPage).ToList();
		foreach (Heard.Line line in page)
		{
			GUILayout.Label($"<color=#FFB347><b>{Lang.T("THEY SAID")}</b></color>  ×{line.times}\n{line.said}");
			if (line.reading.Length > 0)
			{
				GUILayout.Label(line.reading, muted);
			}
			if (line.meaning.Length > 0)
			{
				GUILayout.Label($"<color=#7FD4FF><b>{Lang.T("TRANSLATION")}</b></color>\n{line.meaning}", muted);
			}
			Grid(2, new (string, System.Action)[]
			{
				("Add to my words", () => Study(line)),
				("Delete", () => Heard.Remove(line)),
			}, "selected.");
		}
		GUILayout.Label($"{heardFrom + 1}-{heardFrom + page.Count} / {all.Count}", muted);
		if (all.Count > HeardPage && GUILayout.Button(Lang.T("Next lines")))
		{
			heardFrom = heardFrom + HeardPage < all.Count ? heardFrom + HeardPage : 0;
		}
	}

	// Into the player's own words, so it comes up in the word wheel, the cards and the quiz.
	private void Study(Heard.Line line)
	{
		bool chinese = HasChinese(line.said);
		string zh = chinese ? line.said : line.meaning, other = chinese ? line.meaning : line.said;
		if (!HasChinese(zh))
		{
			heardNote = Lang.T("This line has no Chinese to learn.");
			return;
		}
		Lessons.Add(zh, Pinyin.Read(zh), other);
		if (EveryWord.Any(word => word.Chinese == zh))
		{
			heardNote = Lang.T("That word is already there.");
			return;
		}
		var topics = UserWords.ReadFile("added.json");
		topics.Add(new UserWords.Topic
		{
			topic = "Heard in game",
			wheel = "Game",
			phrases = new List<UserWords.Word> { new UserWords.Word { zh = zh, pinyin = Pinyin.Read(zh), en = other, id = other } },
		});
		if (Keep("added.json", topics))
		{
			heardNote = Lang.T("Added to your words.");
		}
	}
}
