using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace MyFirstMod;

// Hindi, Bengali, Arabic, Urdu and Russian in Latin letters, the way people type them in chat.
public static class Scripts
{
	public static bool Hindi(char c) => (c >= '\u0904' && c <= '\u0939') || (c >= '\u0958' && c <= '\u0961');

	public static bool Arabic(char c) => (c >= '\u0621' && c <= '\u064a' && c != '\u0640') || (c >= '\u0679' && c <= '\u06d3');

	public static bool Bengali(char c) => (c >= '\u0985' && c <= '\u09b9') || (c >= '\u09dc' && c <= '\u09e1');

	public static bool Cyrillic(char c) => c >= '\u0400' && c <= '\u04ff';

	public static bool Any(char c) => Hindi(c) || Bengali(c) || Arabic(c) || Cyrillic(c);

	private static readonly Regex HindiWord = new Regex("[\u0900-\u0963]+");

	private static readonly Regex ArabicWord = new Regex("[\u0621-\u0652\u0670\u0671\u0679-\u06d3]+");

	private static readonly Regex BengaliWord = new Regex("[\u0981-\u09e1]+");

	private static readonly Dictionary<char, string> BengaliConsonants = Table(
		"কখগঘঙচছজঝঞটঠডঢণতথদধনপফবভমযরলশষসহ\u09dc\u09dd\u09df",
		"k kh g gh ng ch chh j jh n t th d dh n t th d dh n p f b bh m j r l sh sh s h r rh y");

	private static readonly Dictionary<char, string> BengaliVowels = Table("অআইঈউঊঋএঐওঔ", "o a i i u u ri e oi o ou");

	private static readonly Dictionary<char, string> BengaliSigns = Table("ািীুূৃেৈোৌ", "a i i u u ri e oi o ou");

	private static readonly string[] Russian = "a b v g d e zh z i y k l m n o p r s t u f kh ts ch sh shch - y - e yu ya".Split(' ');

	private static Dictionary<char, string> Table(string letters, string sounds)
	{
		string[] said = sounds.Split(' ');
		return letters.Select((c, i) => (c, said[i])).ToDictionary(p => p.c, p => p.Item2);
	}

	private static readonly Dictionary<char, string> Consonants = Table(
		"कखगघङचछजझञटठडढणतथदधनपफबभमयरलळवशषसह",
		"k kh g gh n ch chh j jh n t th d dh n t th d dh n p ph b bh m y r l l v sh sh s h");

	private static readonly Dictionary<char, string> Vowels = Table("अआइईउऊऋएऐओऔऑ", "a aa i ee u oo ri e ai o au o");

	private static readonly Dictionary<char, string> Signs = Table("ािीुूृेैोौॉॅ", "aa i ee u oo ri e ai o au o e");

	private static readonly Dictionary<char, string> Arab = Table(
		"ءآأؤإئابةتثجحخدذرزسشصضطظعغفقكلمنهوىيپٹچڈڑژکگںھہۂۃیےۓ",
		"' aa a u i i a b a t th j h kh d dh r z s sh s d t z ' gh f q k l m n h w a y p t ch d r zh k g n h h h h y e e");

	private sealed class Syllable
	{
		public string Start = "", Vowel = "", End = "";
		public bool Unwritten;
	}

	private static string IndicSaid(string word, Dictionary<char, string> consonants, Dictionary<char, string> vowels, Dictionary<char, string> signs, bool hindi)
	{
		string unwritten = hindi ? "a" : "o";
		var parts = new List<Syllable>();
		foreach (char c in word)
		{
			Syllable last = parts.Count > 0 ? parts[parts.Count - 1] : null;
			if (consonants.TryGetValue(c, out string consonant))
			{
				// Bengali writes a doubled sound with a ya after the joining mark.
				if (c == 'য' && parts.Count > 1 && last.Vowel.Length == 0 && !last.Unwritten)
				{
					consonant = last.Start;
				}
				parts.Add(new Syllable { Start = consonant, Vowel = unwritten, Unwritten = true });
			}
			else if (vowels.TryGetValue(c, out string vowel))
			{
				parts.Add(new Syllable { Vowel = vowel });
			}
			else if (last == null)
			{
				continue;
			}
			else if (signs.TryGetValue(c, out string sign))
			{
				last.Vowel = sign;
				last.Unwritten = false;
			}
			else if (c == '\u094d' || c == '\u09cd')
			{
				last.Vowel = "";
				last.Unwritten = false;
			}
			else if (c == 'ं' || c == 'ँ' || c == 'ঁ')
			{
				last.End = "n";
			}
			else if (c == 'ং')
			{
				last.End = "ng";
			}
			else if (c == 'ः' || c == 'ঃ')
			{
				last.End = "h";
			}
			else if (c == '\u093c' || c == '\u09bc')
			{
				// The dot under a letter borrows a sound from another language.
				last.Start = !hindi ? (last.Start == "j" ? "y" : last.Start == "d" ? "r" : last.Start) : last.Start == "j" ? "z" : last.Start == "ph" ? "f" : last.Start == "d" ? "r" : last.Start;
			}
		}
		// Hindi leaves out many of the unwritten a: at the end of a word, and between two sounded syllables.
		for (int i = parts.Count - 1; i > 0; i--)
		{
			Syllable part = parts[i];
			bool atEnd = i == parts.Count - 1;
			bool heard = atEnd ? parts[i - 1].Vowel.Length > 0 || (part.Start != "y" && part.Start != "r" && part.Start != "v") :
				hindi && parts[i - 1].Vowel.Length > 0 && parts[i + 1].Start.Length > 0 && parts[i + 1].Vowel.Length > 0;
			if (part.Unwritten && part.End.Length == 0 && heard)
			{
				part.Vowel = "";
			}
		}
		if (hindi && parts.Count > 1)
		{
			Syllable last = parts[parts.Count - 1];
			last.Vowel = last.Vowel == "aa" ? "a" : last.Vowel == "ee" && last.End.Length == 0 ? "i" : last.Vowel == "oo" ? "u" : last.Vowel;
		}
		return string.Concat(parts.Select(p => p.Start + p.Vowel + p.End));
	}

	// Arabic leaves short vowels unwritten, so most words come out as their consonants and long vowels.
	private static string ArabicSaid(string word)
	{
		var said = new StringBuilder();
		if (word.Length > 2 && word.StartsWith("ال"))
		{
			said.Append("al-");
			word = word.Substring(2);
		}
		for (int i = 0; i < word.Length; i++)
		{
			char c = word[i];
			if (c == '\u064e') said.Append('a');
			else if (c == '\u064f') said.Append('u');
			else if (c == '\u0650') said.Append('i');
			else if (c == '\u064b') said.Append("an");
			else if (c == '\u064c') said.Append("un");
			else if (c == '\u064d') said.Append("in");
			else if (c == '\u0651' && said.Length > 0)
			{
				// Doubles the letter before, which may already have its vowel written after it.
				int at = said.Length - 1;
				if (at > 0 && "aiu".IndexOf(said[at]) >= 0) at--;
				said.Insert(at, said[at]);
			}
			else if (c == 'و' && i > 0) said.Append('u');
			else if ((c == 'ي' || c == 'ی') && i > 0) said.Append('i');
			else if (c == 'ا' && said.Length > 0 && said[said.Length - 1] == 'a') continue;
			else if (Arab.TryGetValue(c, out string sound)) said.Append(sound);
		}
		return said.ToString();
	}

	public static string Read(string text)
	{
		text = HindiWord.Replace(text, match => IndicSaid(match.Value, Consonants, Vowels, Signs, true));
		text = BengaliWord.Replace(text, match => IndicSaid(match.Value, BengaliConsonants, BengaliVowels, BengaliSigns, false));
		text = ArabicWord.Replace(text, match => ArabicSaid(match.Value));
		text = CyrillicSaid(text);
		return text.Replace('।', '.').Replace('؟', '?').Replace('،', ',').Replace('۔', '.');
	}

	private static string CyrillicSaid(string text)
	{
		if (!text.Any(Cyrillic))
		{
			return text;
		}
		var said = new StringBuilder();
		foreach (char c in text)
		{
			char small = char.ToLowerInvariant(c);
			string sound = small == 'ё' ? "yo" : small >= 'а' && small <= 'я' ? Russian[small - 'а'].Replace("-", "") : c.ToString();
			said.Append(small != c && sound.Length > 0 ? char.ToUpperInvariant(sound[0]) + sound.Substring(1) : sound);
		}
		return said.ToString();
	}
}
