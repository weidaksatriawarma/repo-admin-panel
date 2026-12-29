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

	private static float nextSweep, settled;

	private static MenuPage sweptPage;

	private static readonly List<TMP_Text> pageTexts = new List<TMP_Text>();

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

	// Page titles that were kept to one line, and how each one was set before.
	private static readonly Dictionary<TMP_Text, (float size, bool auto, float min, float max, TextWrappingModes wrap)> fitted =
		new Dictionary<TMP_Text, (float, bool, float, float, TextWrappingModes)>();

	private static float nextTitleLook;

	// A title that wraps lands on the card under it, or off the top of the screen if it is
	// moved up, so it is made small enough for one line instead.
	private static void FitTitle()
	{
		MenuManager menu = MenuManager.instance;
		MenuPage page = menu ? menu.currentMenuPage : null;
		if (!page || Settings.GamePinyin.Value == Off || Time.unscaledTime < nextTitleLook)
		{
			return;
		}
		nextTitleLook = Time.unscaledTime + 0.5f;
		// The same list is filled each time, so looking leaves nothing behind.
		page.GetComponentsInChildren(pageTexts);
		foreach (TMP_Text text in pageTexts)
		{
			// Big text that wrapped by itself; list rows and buttons are smaller.
			if (text.fontSize >= 30f && text.textInfo != null && text.textInfo.lineCount > 1 && !text.text.Contains("\n") && !fitted.ContainsKey(text))
			{
				fitted[text] = (text.fontSize, text.enableAutoSizing, text.fontSizeMin, text.fontSizeMax, text.textWrappingMode);
				text.textWrappingMode = TextWrappingModes.NoWrap;
				text.fontSizeMin = 12f;
				text.fontSizeMax = text.fontSize;
				text.enableAutoSizing = true;
			}
		}
	}

	// Catches text that was already on screen, such as the first menu when the game starts.
	public static void Tick()
	{
		if (harmony != null)
		{
			FitTitle();
		}
		if (harmony == null || Settings.GamePinyin.Value == Off || Time.unscaledTime < nextSweep)
		{
			return;
		}
		// Looking through every text costs time and memory, so it is done often only just after
		// a page or level changes, which is when unwritten text appears.
		MenuManager menu = MenuManager.instance;
		MenuPage page = menu ? menu.currentMenuPage : null;
		if (page != sweptPage)
		{
			sweptPage = page;
			settled = Time.unscaledTime + 5f;
		}
		nextSweep = Time.unscaledTime + (Time.unscaledTime < settled ? 1.5f : 6f);
		// Nothing below is needed, and the game's text tables are not loaded, unless it is in Chinese.
		if (!GameInChinese())
		{
			return;
		}
		if ((Settings.GameEnglish.Value || Settings.GamePinyin.Value >= EnglishFirst) && English.Load())
		{
			// Do what is on screen again, now with English.
			Refresh();
		}
		foreach (TMP_Text text in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
		{
			string value = text.text;
			if (!string.IsNullOrEmpty(value) && (value.Any(IsHanzi) || Untranslated(value)) && !Done(value) && !Measure.IsMatch(value) && !AdminPanel.IsCredit(text) && !Written(text, value))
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
		foreach (var title in fitted)
		{
			TMP_Text text = title.Key;
			if (text)
			{
				(text.fontSize, text.enableAutoSizing, text.fontSizeMin, text.fontSizeMax, text.textWrappingMode) = title.Value;
			}
		}
		fitted.Clear();
	}

	private static bool GameInKanaOrHangul()
	{
		if (!LocalizationManager.instance)
		{
			return false;
		}
		string code = SemiFunc.LocaleGetCode() ?? "";
		return code.StartsWith("ja", StringComparison.OrdinalIgnoreCase) || code.StartsWith("ko", StringComparison.OrdinalIgnoreCase) ||
			new[] { "hi", "ar", "bn", "ur", "ru", "uk" }.Any(own => code.StartsWith(own, StringComparison.OrdinalIgnoreCase));
	}

	private static void Sound(TMP_Text text, ref string value)
	{
		string shown;
		if (PlayerNames.Is(text, value))
		{
			shown = PlayerNames.Show(text, value);
		}
		else
		{
			if (Written(text, value) || !text.richText || (bool)text.GetComponentInParent<TMP_InputField>())
			{
				return;
			}
			shown = value + Mark + "<color=#C9CEDA>" + Romaji.Read(Protected.Replace(value, "")) + "</color></size>";
		}
		changes.Remove(text);
		changes.Add(text, new Change { Original = value, Shown = shown });
		value = shown;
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
			__result = meaning == null ? __result : OneRow(meaning + Mark + painted + "</size>", null);
			return;
		}
		string reading = (mode == Only ? "" : painted) + Mark + Read(__result, colours);
		bool translated = meaning != null && (mode == Only || Settings.GameEnglish.Value);
		__result = translated ? OneRow(reading + " · " + meaning + "</size>", reading + "</size>") : OneRow(reading + "</size>", null);
	}

	private static readonly Dictionary<(string, float), string> rows = new Dictionary<(string, float), string>();

	// An upgrade that wraps pushes the list down over the goal and away from its numbers, so
	// it is made smaller, and loses its translation if that is still not enough.
	private static string OneRow(string full, string shorter)
	{
		TMP_Text list = StatsUI.instance ? StatsUI.instance.GetComponent<TMP_Text>() : null;
		float room = list ? list.rectTransform.rect.width - list.margin.x - list.margin.z : 0f;
		if (room <= 0f)
		{
			return full;
		}
		if (rows.TryGetValue((full, room), out string row))
		{
			return row;
		}
		string text = full;
		float fit = room / list.GetPreferredValues(text).x;
		if (fit < 0.7f && shorter != null)
		{
			text = shorter;
			fit = room / list.GetPreferredValues(text).x;
		}
		// The space at full size keeps every row as tall as the numbers beside it.
		row = fit >= 1f ? text : "<nobr>\u00a0<size=" + (int)(Mathf.Max(0.55f, fit * 0.95f) * 100f) + "%>" + text.Replace("<size=74%>", "<size=" + (int)(Mathf.Max(0.55f, fit * 0.95f) * 74f) + "%>") + "</size></nobr>";
		// It must still carry the mark, or the whole list would be annotated again.
		if (!row.Contains(Mark))
		{
			row += Mark + "</size>";
		}
		if (rows.Count > 500)
		{
			rows.Clear();
		}
		return rows[(full, room)] = row;
	}

	private static bool Untranslated(string value) => string.Equals(value, "Gamepad", StringComparison.OrdinalIgnoreCase);

	private static float waitedSince = -1f;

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
		// The game leaves this one button in English, so it gets its Chinese here.
		if (mode != Off && Untranslated(value) && GameInChinese())
		{
			value = "手柄";
		}
		// Japanese and Korean get their sound under them, in names and in what players write. A game
		// set to one of those languages is left alone, or every menu would be doubled.
		if (mode != Off && !string.IsNullOrEmpty(value) && Romaji.Needed(value) && !Done(value) && !GameInKanaOrHangul())
		{
			Sound(__instance, ref value);
			return;
		}
		if (mode == Off || string.IsNullOrEmpty(value) || !value.Any(IsHanzi) || Done(value) || Measure.IsMatch(value) || AdminPanel.IsCredit(__instance))
		{
			return;
		}
		// A player's name is left as they wrote it, with its meaning after it.
		if (PlayerNames.Is(__instance, value))
		{
			if (GameInChinese())
			{
				string named = PlayerNames.Show(__instance, value);
				changes.Remove(__instance);
				// Kept with the brackets swapped too, as formatting stays on if this is undone.
				changes.Add(__instance, new Change { Original = value.Replace('<', '\u2039'), Shown = named });
				value = named;
			}
			return;
		}
		// Without formatting the result carries no mark, so it has to be remembered, or
		// pinyin is added to it again and again until the memory is full.
		if (Written(__instance, value))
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
		// The saved game panel has no room for a second writing beside its numbers and icons, or
		// beside the hint in its title, so those stay as the game wrote them.
		if ((value.Contains("<sprite") || value.Contains("重命名")) &&
			((bool)__instance.GetComponentInParent<MenuPageSaves>() || (bool)__instance.GetComponentInParent<MenuElementSaveFile>()))
		{
			return;
		}
		// Written before the game's English has loaded, a line would be marked as done without it.
		// The sweep comes back to it. If it never loads, give up waiting and do without.
		if ((Settings.GameEnglish.Value || mode >= EnglishFirst) && !English.Ready)
		{
			waitedSince = waitedSince < 0f ? Time.unscaledTime : waitedSince;
			if (Time.unscaledTime - waitedSince < 30f)
			{
				return;
			}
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
			if (made.Count > 2000)
			{
				made.Clear();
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
			// What players type floats above their heads, and the game has no English for that.
			if (said == null && Settings.GameEnglish.Value && __instance.GetComponent<WorldSpaceUITTS>())
			{
				said = PlayerNames.Literal(value);
			}
			if (said != null)
			{
				// The game's own two texts, noted so missing colour matches can be added to Glossary.
				// Left out of the released package.
#if !PACKAGE
				Plugin.Logger.LogInfo($"Menu text: {value.Replace('\n', ' ')} = {said.Replace('\n', ' ')}");
#endif
				string gap = value.Contains("\n") ? "\n" : " ";
				shown += gap + (rich ? "<size=65%><color=#C9CEDA>" + (mode == Beside ? Glossary.Highlight(said, found, Glossary.Colour(hanzi, new List<(int, string[])>())) : said) + "</color></size>" : "(" + said + ")");
			}
			if (made.Count > 2000)
			{
				made.Clear();
			}
			made[key] = shown;
		}
		// A back button sits beside the page's title: one arrow is enough, and smaller letters.
		if (__instance.richText && value.StartsWith("< ", StringComparison.Ordinal))
		{
			shown = Small + "< " + shown.Replace("< ", "") + "</size>";
		}
		// List rows and pause menu buttons have little room, so they need to be narrower.
		if (__instance.richText && ((bool)__instance.GetComponentInParent<MenuElementRegion>() || (bool)__instance.GetComponentInParent<MenuElementServer>() ||
			((bool)__instance.GetComponentInParent<MenuPageEsc>() && (bool)__instance.GetComponentInParent<MenuButton>())))
		{
			shown = Small + shown.Replace("<size=74%>", "<size=50%>").Replace("<size=65%>", "<size=45%>") + "</size>";
			if ((bool)__instance.GetComponentInParent<MenuElementRegion>())
			{
				shown = OneLine(__instance, shown);
			}
		}
		changes.Remove(__instance);
		changes.Add(__instance, new Change { Original = value, Shown = shown });
		value = shown;
	}

	// A row too long for the list gets its last part on a second line, spaced so the two
	// never touch. Only a line that is still too long after that is made smaller.
	private static string OneLine(TMP_Text text, string shown)
	{
		// The region list's visible width. The game resizes the row to fit its text, so
		// the row's own width says nothing. Rows are 32 apart in the same units.
		const float room = 250f;
		if (shown.Contains("\n") || text.GetPreferredValues(shown).x <= room)
		{
			return shown;
		}
		// The translation is last; without one, the hanzi are.
		int cut = shown.LastIndexOf(" <size=45%>", StringComparison.Ordinal);
		if (cut < 0)
		{
			cut = shown.LastIndexOf(" <size=50%>", StringComparison.Ordinal);
		}
		if (cut >= 0)
		{
			// It must still start with Small, which is how finished text is recognised.
			shown = Spaced(text, shown.Substring(Small.Length, cut - Small.Length), shown.Substring(cut + 1));
		}
		float need = text.GetPreferredValues(shown).x;
		if (need <= room)
		{
			return shown;
		}
		float fit = room / need * 0.97f;
		string Size(int percent) => "<size=" + (int)(percent * fit) + "%>";
		return Small + Size(68) + shown.Substring(Small.Length).Replace("<size=50%>", Size(50)).Replace("<size=45%>", Size(45));
	}

	// Two lines a fixed distance apart. The game's own line spacing is negative and would
	// stack them, so the height they really take is measured and then corrected.
	public static string Spaced(TMP_Text text, string top, string bottom, float apart = 0.8f)
	{
		float em = text.fontSize * 0.68f;
		float height = 1f;
		string Build() => Small + "<line-height=" + height.ToString("0.00", CultureInfo.InvariantCulture) + "em>" + top + "\n" + bottom;
		float one = text.GetPreferredValues(Small + top).y;
		float gap = text.GetPreferredValues(Build()).y - one;
		height += (apart * em - gap) / em;
		return Build();
	}

	// Pop-ups turn formatting off only after their text is written, which leaves the pinyin's
	// colour tags on screen. This runs right after that.
	[HarmonyPostfix]
	[HarmonyPatch(typeof(MenuPagePopUp), "Start")]
	private static void PopUpText(MenuPagePopUp __instance)
	{
		KeepFormatting(__instance.bodyTextMesh);
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(MenuPageTwoOptions), "Start")]
	private static void TwoOptionsText(MenuPageTwoOptions __instance)
	{
		KeepFormatting(__instance.bodyTextMesh);
	}

	private static void KeepFormatting(TMP_Text body)
	{
		if (!body || body.richText || !changes.TryGetValue(body, out Change change) || body.text != change.Shown)
		{
			return;
		}
		body.richText = true;
		// The game turns formatting off because the text can hold other people's words, such
		// as a server's name. Their angle brackets are swapped so they cannot act as tags.
		if (change.Original.IndexOf('<') >= 0)
		{
			body.text = change.Original.Replace('<', '\u2039');
		}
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

	private static bool Written(TMP_Text text, string value)
	{
		return changes.TryGetValue(text, out Change change) && change.Shown == value;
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
		int how = Settings.Colouring.Value;
		if (how == Settings.NoColour)
		{
			return text;
		}
		// Told apart by what they are: hanzi in the first colour, pinyin in the second.
		if (how == Settings.ByPart)
		{
			index = text.Any(IsHanzi) ? 0 : 1;
		}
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
