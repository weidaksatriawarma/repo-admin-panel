using System;
using System.Collections.Generic;
using System.Globalization;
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

		// The first time it was heard, the language spoken, the one translated into, and the AI used.
		public string first = "", language = "", into = "", ai = "";

		// What the player says is right, when the AI got the words or the translation wrong.
		public string rightSaid = "", rightMeaning = "";

		public int times = 1;
	}

	public class Book
	{
		public string format = "dewata-lingo-heard";

		public int version = 1;

		// When the file was written.
		public string exported = "";

		public List<Line> lines = new List<Line>();
	}

	private const int Most = 5000, MostBytes = 8 * 1024 * 1024;

	private static List<Line> lines;

	private static string Current => Path.Combine(UserWords.Home, "voice-history.json");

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
			// Lines saved before this was noted, and heard only once, were first heard when last heard.
			first = UserWords.Clean(line.first).Length > 0 ? UserWords.Clean(line.first) : line.times <= 1 ? UserWords.Clean(line.when) : "",
			language = UserWords.Clean(line.language),
			into = UserWords.Clean(line.into),
			ai = UserWords.Clean(line.ai),
			rightSaid = UserWords.Clean(line.rightSaid),
			rightMeaning = UserWords.Clean(line.rightMeaning),
			times = Mathf.Clamp(line.times, 1, 9999),
		}).Where(line => line.said.Length > 0).Take(Most).ToList();
	}

	private static string Write(Formatting layout = Formatting.None) => JsonConvert.SerializeObject(new Book { lines = Lines, exported = Now() }, layout);

	// The same shape on every PC, whatever its calendar and date settings.
	private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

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
	public static void Add(string said, string reading, string meaning, string language, string into, string ai)
	{
		said = UserWords.Clean(said);
		if (said.Length == 0)
		{
			return;
		}
		Line line = Lines.Find(other => other.said == said);
		if (line == null)
		{
			line = new Line { said = said, first = Now() };
		}
		else
		{
			Lines.Remove(line);
			line.times++;
		}
		line.reading = UserWords.Clean(reading);
		line.meaning = UserWords.Clean(meaning).Length > 0 ? UserWords.Clean(meaning) : line.meaning;
		line.when = Now();
		line.language = language.Length > 0 ? UserWords.Clean(language) : line.language;
		// Kept as it was when nothing was translated this time.
		if (UserWords.Clean(meaning).Length > 0)
		{
			line.into = UserWords.Clean(into);
			line.ai = UserWords.Clean(ai);
		}
		Lines.Insert(0, line);
		if (Lines.Count > Most)
		{
			// The oldest goes first, but a line the player corrected is worth more than one they did not.
			int oldest = Lines.FindLastIndex(other => other.rightSaid.Length == 0 && other.rightMeaning.Length == 0);
			Lines.RemoveAt(oldest > 0 ? oldest : Lines.Count - 1);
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

	public static void Correct(Line line, string said, string meaning)
	{
		said = UserWords.Clean(said);
		meaning = UserWords.Clean(meaning);
		// Left as it was is not a correction.
		line.rightSaid = said == line.said ? "" : said;
		line.rightMeaning = meaning == line.meaning ? "" : meaning;
		Save();
	}

	public static string Export(string name, out string json)
	{
		json = Write(Formatting.Indented);
		return Put(Path.Combine(UserWords.Home, name), json);
	}

	// The same lines as a table, for a spreadsheet. Null if it was written.
	public static string ExportTable(string name)
	{
		// A cell starting like a formula would be run by a spreadsheet, and other players choose these words.
		string Cell(string text) => "\"" + (text.Length > 0 && "=+-@".IndexOf(text[0]) >= 0 ? "'" : "") + text.Replace("\"", "\"\"") + "\"";
		var table = new StringBuilder("date first heard,date last heard,times,language,heard,pinyin,translation,translated into,AI,correct words,correct translation\r\n");
		foreach (Line line in Lines)
		{
			table.Append(string.Join(",", Cell(line.first), Cell(line.when), line.times.ToString(), Cell(line.language), Cell(line.said), Cell(line.reading), Cell(line.meaning), Cell(line.into), Cell(line.ai), Cell(line.rightSaid), Cell(line.rightMeaning))).Append("\r\n");
		}
		return Put(Path.Combine(UserWords.Home, name), table.ToString());
	}

	// From the newest export in the folder: your own, or one a friend sent that was put there.
	public static int ImportFile()
	{
		try
		{
			// A file copied in keeps its old changed time, so the time it arrived counts too.
			FileInfo newest = Directory.Exists(UserWords.Home) ? new DirectoryInfo(UserWords.Home).GetFiles("voice-history-export*.json")
				.OrderByDescending(file => file.CreationTimeUtc > file.LastWriteTimeUtc ? file.CreationTimeUtc : file.LastWriteTimeUtc).FirstOrDefault() : null;
			return newest != null && newest.Length <= MostBytes ? Import(File.ReadAllText(newest.FullName, Encoding.UTF8)) : -1;
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
		{
			return -1;
		}
	}

	// Adds what is not there yet, and corrections for lines that have none. The number of lines
	// added or corrected, or -1 if the text is not a history.
	public static int Import(string json)
	{
		List<Line> found = Parse(json);
		if (found == null)
		{
			return -1;
		}
		var known = new Dictionary<string, Line>();
		foreach (Line line in Lines)
		{
			known[line.said] = line;
		}
		int changed = 0;
		foreach (Line line in found)
		{
			if (!known.TryGetValue(line.said, out Line mine))
			{
				if (Lines.Count < Most)
				{
					Lines.Add(line);
					known[line.said] = line;
					changed++;
				}
			}
			else if (mine.rightSaid.Length == 0 && mine.rightMeaning.Length == 0 && line.rightSaid.Length + line.rightMeaning.Length > 0)
			{
				mine.rightSaid = line.rightSaid;
				mine.rightMeaning = line.rightMeaning;
				changed++;
			}
		}
		Save();
		return changed;
	}
}

public partial class AdminPanel
{
	private const int HeardPage = 6;

	private string heardNote = "";

	private bool heardOften;

	private int heardFrom;

	private float clearAsked;

	// The line being corrected, and what is in its two boxes.
	private Heard.Line correcting;

	private string draftSaid = "", draftMeaning = "";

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
				string name = ExportName("voice-history-export", ".json");
				string problem = Heard.Export(name, out string json);
				GUIUtility.systemCopyBuffer = json;
				heardNote = problem ?? Lang.F("Copied, and saved as {0}.", name);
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
		Grid(2, new (string, System.Action)[]
		{
			("Export as a table", () =>
			{
				string name = ExportName("voice-history-export", ".csv");
				heardNote = Heard.ExportTable(name) ?? Lang.F("Saved as {0}. It opens in Excel.", name);
			}),
			("Import from the file", () =>
			{
				int added = Heard.ImportFile();
				heardNote = added < 0 ? Lang.T("No readable voice history export was found.") : Lang.F("Lines added: {0}", added);
			}),
			("Open the folder", () => Application.OpenURL(new System.Uri(UserWords.Home).AbsoluteUri)),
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
			GUILayout.Label($"<color=#FFB347><b>{Lang.T("THEY SAID")}</b></color>  ×{line.times}  <color=#9AA0AE>{line.when} {line.language}</color>\n{line.said}");
			if (line.reading.Length > 0)
			{
				GUILayout.Label(line.reading, muted);
			}
			if (line.meaning.Length > 0)
			{
				GUILayout.Label($"<color=#7FD4FF><b>{Lang.T("TRANSLATION")}</b></color>\n{line.meaning}", muted);
			}
			if (line.rightSaid.Length > 0)
			{
				GUILayout.Label($"<color=#8CE99A><b>{Lang.T("Correct words")}</b></color>  {line.rightSaid}", muted);
			}
			if (line.rightMeaning.Length > 0)
			{
				GUILayout.Label($"<color=#8CE99A><b>{Lang.T("Correct translation")}</b></color>  {line.rightMeaning}", muted);
			}
			if (correcting == line)
			{
				GUILayout.Label(Lang.T("Correct words"), muted);
				draftSaid = GUILayout.TextField(draftSaid, 120);
				GUILayout.Label(Lang.T("Correct translation"), muted);
				draftMeaning = GUILayout.TextField(draftMeaning, 120);
				Grid(2, new (string, System.Action)[]
				{
					("Save the correction", () =>
					{
						Heard.Correct(line, draftSaid, draftMeaning);
						correcting = null;
					}),
					("Cancel", () => correcting = null),
				}, "selected.");
				continue;
			}
			Grid(3, new (string, System.Action)[]
			{
				("Wrong", () =>
				{
					correcting = line;
					draftSaid = line.rightSaid.Length > 0 ? line.rightSaid : line.said;
					draftMeaning = line.rightMeaning.Length > 0 ? line.rightMeaning : line.meaning;
				}),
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
		// A corrected line is learned as corrected.
		string said = line.rightSaid.Length > 0 ? line.rightSaid : line.said, meant = line.rightMeaning.Length > 0 ? line.rightMeaning : line.meaning;
		bool chinese = HasChinese(said);
		string zh = chinese ? said : meant, other = chinese ? meant : said;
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
