using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace MyFirstMod;

// Adds pinyin to the game's own text while the game is set to Chinese. Only your screen changes.
public static class Pinyin
{
	public const int Off = 0, Beside = 1, Only = 2, EnglishFirst = 3, IndonesianFirst = 4;

	// Starts the hanzi part; also how finished text is recognised.
	private const string Mark = " <size=74%>";

	// Starts a line that was made smaller to fit a list row.
	private const string Small = "<size=68%>";

	// A number and its unit, such as a ping, is clearer left as it is.
	private static readonly Regex Measure = new Regex(@"^\s*>?\s*\d+\s*\p{IsCJKUnifiedIdeographs}{1,2}\s*$");

	// A syllable and its hanzi share a colour, taking turns through these.
	private static readonly string[] Colours = { "#FFD047", "#6CC4FF", "#7BE08A", "#FF8FB0", "#FF9F5A", "#C9A0FF" };

	// Rich text tags and {placeholders} are never touched.
	private static readonly Regex Protected = new Regex(@"(<[^<>]*>|\{[^{}]*\})");

	private static Dictionary<string, string> table;

	private static Harmony harmony;

	// What each piece of text said before, so it can be put back.
	private static readonly ConditionalWeakTable<TMP_Text, Change> changes = new ConditionalWeakTable<TMP_Text, Change>();

	// The game writes some text every frame; convert each one only once.
	private static readonly Dictionary<(string, int, TMP_FontAsset), string> made = new Dictionary<(string, int, TMP_FontAsset), string>();

	private static float nextSweep;

	private sealed class Change
	{
		public string Original, Shown;
	}

	public static void Load()
	{
		harmony = new Harmony("MyFirstMod.Pinyin");
		harmony.PatchAll(typeof(Pinyin));
	}

	public static void Remove()
	{
		Restore();
		harmony?.UnpatchSelf();
		harmony = null;
	}

	public static void SetMode(int mode)
	{
		Restore();
		Settings.GamePinyin.Value = mode;
		nextSweep = 0f;
	}

	// Catches text that was already on screen, such as the first menu when the game starts.
	public static void Tick()
	{
		if (harmony == null || Settings.GamePinyin.Value == Off || Time.unscaledTime < nextSweep)
		{
			return;
		}
		nextSweep = Time.unscaledTime + 1.5f;
		if ((Settings.GameEnglish.Value || Settings.GamePinyin.Value >= EnglishFirst) && English.Load())
		{
			// Do what is on screen again, now with English.
			Refresh();
		}
		if (!GameInChinese())
		{
			return;
		}
		foreach (TMP_Text text in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
		{
			string value = text.text;
			if (!string.IsNullOrEmpty(value) && value.Any(IsHanzi) && !Done(value) && !Measure.IsMatch(value) && !AdminPanel.IsCredit(text))
			{
				// Writing it again sends it through Annotate.
				text.text = value + "\u200b";
			}
		}
	}

	// Puts the game's words back so the next pass writes them afresh.
	public static void Refresh()
	{
		Restore();
		made.Clear();
		nextSweep = 0f;
	}

	private static void Restore()
	{
		int mode = Settings.GamePinyin.Value;
		Settings.GamePinyin.Value = Off;
		foreach (TMP_Text text in Resources.FindObjectsOfTypeAll<TMP_Text>())
		{
			if (changes.TryGetValue(text, out Change change) && text.text == change.Shown)
			{
				text.text = change.Original;
				changes.Remove(text);
			}
		}
		Settings.GamePinyin.Value = mode;
	}

	private static bool GameInChinese()
	{
		if (!LocalizationManager.instance)
		{
			return false;
		}
		string code = SemiFunc.LocaleGetCode();
		return code != null && code.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
	}

	// The Tab screen's upgrade list is one block with a number beside each line, so each
	// name is translated by itself and must stay on its one line.
	[HarmonyPostfix]
	[HarmonyPatch(typeof(StatsUI), "GetUpgradeDisplayName")]
	private static void UpgradeName(ref string __result)
	{
		int mode = Settings.GamePinyin.Value;
		if (mode == Off || string.IsNullOrEmpty(__result) || !__result.Any(IsHanzi) || !GameInChinese())
		{
			return;
		}
		English.Load();
		string meaning = English.Find(__result);
		if (mode == IndonesianFirst)
		{
			meaning = AdminPanel.MenuWord(meaning);
		}
		var found = new List<(int colour, string[] english)>();
		int[] colours = Glossary.Colour(string.Concat(__result.Where(IsHanzi).Select(c => c.ToString()).ToArray()), found);
		int count = 0;
		string painted = string.Concat(__result.Select(c => IsHanzi(c) ? Paint(c.ToString(), colours[count++]) : c.ToString()).ToArray());
		if (mode >= EnglishFirst)
		{
			__result = meaning == null ? __result : meaning + Mark + painted + "</size>";
			return;
		}
		string after = Read(__result, colours);
		if (meaning != null && (mode == Only || Settings.GameEnglish.Value))
		{
			after += " · " + meaning;
		}
		__result = (mode == Only ? "" : painted) + Mark + after + "</size>";
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.text), MethodType.Setter)]
	private static void Annotate(TMP_Text __instance, ref string value)
	{
		int mode = Settings.GamePinyin.Value;
		// The sweep adds an invisible character to force a rewrite; it must not reach the lookup.
		if (value != null && value.IndexOf('\u200b') >= 0)
		{
			value = value.Replace("\u200b", "");
		}
		if (mode == Off || string.IsNullOrEmpty(value) || !value.Any(IsHanzi) || Done(value) || Measure.IsMatch(value) || AdminPanel.IsCredit(__instance))
		{
			return;
		}
		// Leave typing boxes alone.
		if ((bool)__instance.GetComponentInParent<TMP_InputField>())
		{
			return;
		}
		if (!GameInChinese())
		{
			return;
		}
		var key = (value, mode, __instance.font);
		if (!made.TryGetValue(key, out string shown) && mode >= EnglishFirst)
		{
			string meaning = English.Find(value);
			if (mode == IndonesianFirst)
			{
				meaning = AdminPanel.MenuWord(meaning);
			}
			// Without the game's English, or colour and size tags, the Chinese stays as it is.
			if (meaning == null || !__instance.richText)
			{
				return;
			}
			shown = made[key] = WithEnglishFirst(value, meaning);
		}
		else if (shown == null)
		{
			TMP_FontAsset font = __instance.font;
			bool rich = __instance.richText;
			var found = new List<(int colour, string[] english)>();
			string hanzi = string.Concat(value.Where(IsHanzi).Select(c => c.ToString()).ToArray());
			shown = string.Join("\n", value.Split('\n').Select(line => Line(line, mode, font, rich, found)).ToArray());
			string said = Settings.GameEnglish.Value ? English.Find(value) : null;
			if (said != null)
			{
				string gap = value.Contains("\n") ? "\n" : " ";
				shown += gap + (rich ? "<size=65%><color=#C9CEDA>" + (mode == Beside ? Glossary.Highlight(said, found, Glossary.Colour(hanzi, new List<(int, string[])>())) : said) + "</color></size>" : "(" + said + ")");
			}
			if (made.Count > 2000)
			{
				made.Clear();
			}
			made[key] = shown;
		}
		// List rows and pause menu buttons have little room, so they need to be narrower.
		if (__instance.richText && ((bool)__instance.GetComponentInParent<MenuElementRegion>() || (bool)__instance.GetComponentInParent<MenuElementServer>() ||
			((bool)__instance.GetComponentInParent<MenuPageEsc>() && (bool)__instance.GetComponentInParent<MenuButton>())))
		{
			shown = Small + shown.Replace("<size=74%>", "<size=50%>").Replace("<size=65%>", "<size=45%>") + "</size>";
		}
		changes.Remove(__instance);
		changes.Add(__instance, new Change { Original = value, Shown = shown });
		value = shown;
	}

	// For Chinese speakers: the English or Indonesian large, the Chinese small beneath the same colours, no pinyin.
	private static string WithEnglishFirst(string chinese, string meaning)
	{
		string hanzi = string.Concat(chinese.Where(IsHanzi).Select(c => c.ToString()).ToArray());
		var found = new List<(int colour, string[] english)>();
		int[] colours = Glossary.Colour(hanzi, found);
		int count = 0;
		string painted = string.Concat(chinese.Select(c => IsHanzi(c) ? Paint(c.ToString(), colours[count++]) : c.ToString()).ToArray());
		string gap = chinese.Contains("\n") ? "\n" : "";
		return Glossary.Highlight(meaning, found, colours) + gap + Mark + painted + "</size>";
	}

	private static bool Done(string value)
	{
		return value.Contains(Mark) || value.StartsWith(Small, StringComparison.Ordinal);
	}

	private static string Line(string line, int mode, TMP_FontAsset font, bool rich, List<(int colour, string[] english)> found)
	{
		if (!line.Any(IsHanzi))
		{
			return line;
		}
		string[] parts = Protected.Split(line);
		if (mode == Only)
		{
			// Odd parts are the protected ones.
			return string.Concat(parts.Select((part, i) => (i % 2 == 1) ? part : Fit(Read(part), font)));
		}
		// Key pictures and {values} belong in the pinyin too; styling tags stay with the hanzi.
		string source = string.Concat(parts.Where((part, i) => i % 2 == 0 || part.StartsWith("{") || part.StartsWith("<sprite")));
		if (!rich)
		{
			return Fit(Read(source), font) + "  " + line;
		}
		// One colour for each word, worked out over the whole line.
		int[] colours = Glossary.Colour(string.Concat(parts.Where((_, i) => i % 2 == 0).ToArray()), found);
		// Colours carry on across the pieces, so they stay in step with the hanzi below.
		int seen = 0;
		string reading = string.Concat(Protected.Split(source).Select((part, i) =>
		{
			if (i % 2 == 1)
			{
				return part;
			}
			string said = Fit(Read(part, colours, seen), font);
			seen += part.Count(IsHanzi);
			return said;
		}).ToArray());
		int count = 0;
		string hanzi = string.Concat(parts.Select((part, i) => (i % 2 == 1) ? part
			: string.Concat(part.Select(c => IsHanzi(c) ? Paint(c.ToString(), colours[count++]) : c.ToString()))));
		return reading + Mark + hanzi + "</size>";
	}

	public static string Paint(string text, int index)
	{
		return "<color=" + Colours[index % Colours.Length] + ">" + text + "</color>";
	}

	// Hanzi become syllables with spaces between them; everything else stays.
	// How many hanzi from here belong to one word, going by the pinyin table.
	public static int WordLength(string text, int start)
	{
		LoadTable();
		int length = Math.Min(3, text.Length - start);
		while (length > 1 && !table.ContainsKey(text.Substring(start, length)))
		{
			length--;
		}
		return length;
	}

	public static string Read(string text, int[] colours = null, int first = 0)
	{
		LoadTable();
		StringBuilder result = new StringBuilder();
		bool afterSyllable = false;
		int count = first;
		for (int i = 0; i < text.Length; )
		{
			string reading = null;
			int length = Math.Min(3, text.Length - i);
			while (length > 0 && !table.TryGetValue(text.Substring(i, length), out reading))
			{
				length--;
			}
			if (length > 0)
			{
				foreach (string syllable in reading.Split(' '))
				{
					char last = result.Length > 0 ? result[result.Length - 1] : ' ';
					if (!char.IsWhiteSpace(last) && "([\"'“（".IndexOf(last) < 0)
					{
						result.Append(' ');
					}
					result.Append(colours != null && count < colours.Length ? Paint(syllable, colours[count++]) : syllable);
				}
				afterSyllable = true;
				i += length;
				continue;
			}
			char plain = Ascii(text[i]);
			if (afterSyllable && char.IsLetterOrDigit(plain))
			{
				result.Append(' ');
			}
			result.Append(plain);
			afterSyllable = false;
			i++;
		}
		return result.ToString().TrimEnd();
	}

	// Some game fonts may lack the tone marks; plain letters are better than empty boxes.
	private static string Fit(string reading, TMP_FontAsset font)
	{
		if (!font || reading.All(c => c < 128 || font.HasCharacter(c, searchFallbacks: true, tryAddCharacter: true)))
		{
			return reading;
		}
		return new string(reading.Normalize(NormalizationForm.FormD)
			.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
	}

	public static bool IsHanzi(char c)
	{
		return c >= '\u4e00' && c <= '\u9fff';
	}

	private static char Ascii(char c)
	{
		switch (c)
		{
		case '。': return '.';
		case '、': return ',';
		default:
			// Full width punctuation and letters.
			return (c >= '\uff01' && c <= '\uff5e') ? (char)(c - 0xfee0) : c;
		}
	}

	private static void LoadTable()
	{
		if (table != null)
		{
			return;
		}
		table = new Dictionary<string, string>();
		using Stream stream = typeof(Pinyin).Assembly.GetManifestResourceStream("MyFirstMod.pinyin.txt");
		if (stream == null)
		{
			return;
		}
		using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
		string line;
		while ((line = reader.ReadLine()) != null)
		{
			int tab = line.IndexOf('\t');
			if (tab > 0)
			{
				table[line.Substring(0, tab)] = line.Substring(tab + 1);
			}
		}
	}
}
