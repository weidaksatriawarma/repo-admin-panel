using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HarmonyLib;
using TMPro;

namespace MyFirstMod;

// Other players' names. Pinyin in place of a name made it too long to read, so a name stays as
// it is, with its pinyin and a word for word meaning under it. Both come from lists in the mod;
// nothing is sent anywhere.
public static class PlayerNames
{
	private static readonly AccessTools.FieldRef<PlayerAvatar, string> nameOf = AccessTools.FieldRefAccess<PlayerAvatar, string>("playerName");

	private static Dictionary<string, string> meanings;

	public static bool Is(TMP_Text text, string value)
	{
		if (InList(text))
		{
			return true;
		}
		// Elsewhere, such as above their head, the text is exactly the name.
		if (!GameDirector.instance)
		{
			return false;
		}
		foreach (PlayerAvatar player in SemiFunc.PlayerGetList())
		{
			if (player && nameOf(player) == value)
			{
				return true;
			}
		}
		return false;
	}

	public static string Show(TMP_Text text, string name)
	{
		// Their own angle brackets must not act as formatting.
		string safe = name.Replace('<', '\u2039');
		// The game turns formatting off for names; it is safe back on once the brackets are swapped.
		if (!text.richText)
		{
			Plugin.Logger.LogInfo($"Name row had formatting off, turned on: {safe}");
			text.richText = true;
		}
		// Each syllable takes the colour of its hanzi.
		string hanzi = string.Concat(name.Where(Pinyin.IsHanzi));
		int[] colours = Enumerable.Range(0, hanzi.Length).ToArray();
		int count = 0;
		string painted = string.Concat(safe.Select(c => Pinyin.IsHanzi(c) ? Pinyin.Paint(c.ToString(), count++) : c.ToString()));
		// A Japanese or Korean name gets its sound; the pinyin of its kanji would be the wrong language.
		bool other = Romaji.Needed(name);
		string under = other ? Romaji.Read(safe) : Pinyin.Read(hanzi, colours);
		string meaning = other ? null : Meaning(name) ?? Literal(name);
		if (meaning != null)
		{
			under += "<color=#C9CEDA> · " + meaning + "</color>";
		}
		string shown = Pinyin.Spaced(text, painted, "<size=72%>" + under + "</size>",
			// A name above a head has room to breathe; a row in a list has not.
			InList(text) ? 0.8f : 1.25f);
		// A row in a list is small, so the whole of it shrinks until it fits.
		if (InList(text) && !text.enableAutoSizing)
		{
			text.textWrappingMode = TextWrappingModes.NoWrap;
			text.fontSizeMax = text.fontSize;
			text.fontSizeMin = 6f;
			text.enableAutoSizing = true;
		}
		return shown;
	}

	private static bool InList(TMP_Text text)
	{
		return text.GetComponentInParent<MenuSliderPlayerMicGain>() || text.GetComponentInParent<MenuPlayerListed>() || text.GetComponentInParent<MenuPlayerListedSteam>();
	}

	// The pinyin of a name's hanzi and what they mean, or nothing for a name without hanzi.
	public static string Under(string name)
	{
		if (Romaji.Needed(name))
		{
			return Romaji.Read(name.Replace('<', '\u2039'));
		}
		string hanzi = string.Concat(name.Where(Pinyin.IsHanzi));
		if (hanzi.Length == 0)
		{
			return "";
		}
		string meaning = Meaning(name) ?? Literal(name);
		return Pinyin.Read(hanzi) + (meaning == null ? "" : "  ·  " + meaning);
	}

	// Slang that a dictionary reads word by word and gets wrong.
	private static readonly (string said, string means)[] Slang = { ("林北", "I (cocky)"), ("恁爸", "I (cocky)"), ("老子", "I (cocky)"), ("老娘", "I (cocky, a woman)") };

	// What a line of Chinese roughly says: a sentence from the mod's own lists, or else each word's
	// first meaning in the dictionary, marked as rough. Null when there is nothing to explain.
	public static string Literal(string chinese)
	{
		static string Bare(string text) => new string(text.Where(char.IsLetterOrDigit).ToArray());
		string bare = Bare(chinese);
		foreach (Phrase phrase in Phrases.All.SelectMany(list => list))
		{
			if (Bare(phrase.Chinese) == bare)
			{
				return phrase.English;
			}
		}
		var words = new List<string>();
		string rest = chinese;
		foreach (var (said, means) in Slang)
		{
			if (rest.Contains(said))
			{
				words.Add(means);
				rest = rest.Replace(said, " ");
			}
		}
		foreach (string entry in Cedict.Gloss(rest, 6))
		{
			// "word pinyin: first meaning; second meaning (a note)"
			int colon = entry.IndexOf(": ", System.StringComparison.Ordinal);
			string first = entry.Substring(colon + 2).Split(';', '/').Select(sense => sense.Split('(')[0].Trim())
				.FirstOrDefault(sense => sense.Length > 0 && !sense.StartsWith("surname "));
			if (colon >= 0 && first != null)
			{
				words.Add(first.Length > 24 ? first.Substring(0, 24) : first);
			}
		}
		return words.Count == 0 ? null : "≈ " + string.Join(" · ", words).Replace('<', '\u2039');
	}

	// Null unless every character is known; half a meaning would mislead.
	private static string Meaning(string name)
	{
		Load();
		var words = new List<string>();
		for (int i = 0; i < name.Length; )
		{
			if (!Pinyin.IsHanzi(name[i]))
			{
				i++;
				continue;
			}
			int length = System.Math.Min(4, name.Length - i);
			string found = null;
			while (length > 0 && !meanings.TryGetValue(name.Substring(i, length), out found))
			{
				length--;
			}
			if (length == 0)
			{
				return null;
			}
			// A dash marks a character that adds nothing to the meaning.
			if (found != "-")
			{
				words.Add(found);
			}
			i += length;
		}
		return words.Count == 0 ? null : string.Join(" ", words);
	}

	private static void Load()
	{
		if (meanings != null)
		{
			return;
		}
		meanings = new Dictionary<string, string>();
		using Stream stream = typeof(PlayerNames).Assembly.GetManifestResourceStream("MyFirstMod.names.txt");
		using var reader = new StreamReader(stream, Encoding.UTF8);
		string line;
		while ((line = reader.ReadLine()) != null)
		{
			string[] parts = line.Split('\t');
			if (parts.Length == 2)
			{
				meanings[parts[0]] = parts[1];
			}
		}
	}
}
