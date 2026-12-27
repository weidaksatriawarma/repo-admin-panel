using System.Linq;
using System.Text;

namespace MyFirstMod;

// How Japanese kana and Korean hangul sound, in Latin letters: what pinyin is to Chinese.
// Both follow from the letters alone. Kanji would need a dictionary, so it is left as written.
public static class Romaji
{
	private static bool Kana(char c) => c >= '\u3041' && c <= '\u30ff' && c != '\u30fb';

	private static bool Hangul(char c) => c >= '\uac00' && c <= '\ud7a3';

	public static bool Japanese(string text) => text != null && text.Any(c => Kana(c) && c != '\u30fc');

	public static bool Needed(string text) => text != null && (Japanese(text) || text.Any(c => Hangul(c) || Scripts.Any(c)));

	// Hiragana from U+3041, in order. Katakana is the same list 0x60 further on.
	private static readonly string[] Syllables = ("a a i i u u e e o o ka ga ki gi ku gu ke ge ko go sa za shi ji su zu se ze so zo " +
		"ta da chi ji * tsu zu te de to do na ni nu ne no ha ba pa hi bi pi fu bu pu he be pe ho bo po ma mi mu me mo " +
		"ya ya yu yu yo yo ra ri ru re ro wa wa i e o n vu ka ke").Split(' ');

	private static readonly string[] Starts = "g kk n d tt r m b pp s ss - j jj ch k t p h".Split(' ');

	private static readonly string[] Vowels = "a ae ya yae eo e yeo ye o wa wae oe yo u wo we wi yu eu ui i".Split(' ');

	// A syllable's last sound, and what it becomes when the next one starts with a vowel.
	private static readonly string[] Ends = "- k k k n n n t l k m l l l p l m p p t t ng t t k t p t".Split(' ');

	private static readonly string[] Linked = "- g kk ks n nj n d r lg lm lb ls lt lp r m b ps s ss ng j ch k t p _".Split(' ');

	public static string Read(string text)
	{
		var said = new StringBuilder();
		bool doubled = false;
		string carried = "";
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (Hangul(c))
			{
				int code = c - 0xAC00, start = code / 588, vowel = code % 588 / 28, end = code % 28;
				string first = Starts[start] == "-" ? "" : Starts[start];
				said.Append(carried.Length > 0 ? carried : first).Append(Vowels[vowel]);
				carried = "";
				if (end > 0)
				{
					int next = i + 1 < text.Length && Hangul(text[i + 1]) ? (text[i + 1] - 0xAC00) / 588 : -1;
					if (next == 11 && Linked[end] != "-")
					{
						// The sound moves over to the vowel that follows.
						carried = Linked[end];
						// An h at the end is not heard before a vowel, and t or d before i turns into ch or j.
						int after = (text[i + 1] - 0xAC00) % 588 / 28;
						carried = carried == "_" ? "" : after == 20 && carried == "t" ? "ch" : after == 20 && carried == "d" ? "j" : carried;
					}
					else
					{
						string last = Ends[end];
						// Before n or m, a stopped sound is said through the nose: hapnida is hamnida.
						if (next == 2 || next == 6)
						{
							last = last == "k" ? "ng" : last == "t" ? "n" : last == "p" ? "m" : last;
						}
						said.Append(last);
					}
				}
				continue;
			}
			if (Kana(c))
			{
				if (c == '\u30fc')
				{
					// A long mark holds the vowel before it.
					if (said.Length > 0)
					{
						said.Append(said[said.Length - 1]);
					}
					continue;
				}
				char plain = c >= '\u30a1' && c <= '\u30f6' ? (char)(c - 0x60) : c;
				int at = plain - '\u3041';
				if (at < 0 || at >= Syllables.Length)
				{
					said.Append(c);
					continue;
				}
				string sound = Syllables[at];
				if (sound == "*")
				{
					doubled = true;
					continue;
				}
				bool small = plain == 'ゃ' || plain == 'ゅ' || plain == 'ょ';
				if (small && said.Length > 1 && said[said.Length - 1] == 'i')
				{
					// き and ゃ together are kya; し and ゃ are sha.
					said.Length--;
					if (said.ToString().EndsWith("sh") || said.ToString().EndsWith("ch") || said[said.Length - 1] == 'j')
					{
						sound = sound.Substring(1);
					}
				}
				else if ((plain == 'ぁ' || plain == 'ぃ' || plain == 'ぅ' || plain == 'ぇ' || plain == 'ぉ') && said.Length > 1 && "aiueo".IndexOf(said[said.Length - 1]) >= 0)
				{
					// ファ is fa: the small vowel takes the place of the one before.
					said.Length--;
				}
				if (doubled)
				{
					said.Append(sound.StartsWith("ch") ? "t" : sound.Substring(0, 1));
					doubled = false;
				}
				said.Append(sound);
				continue;
			}
			doubled = false;
			said.Append(c == '。' ? "." : c == '、' ? "," : c == '！' ? "!" : c == '？' ? "?" : c.ToString());
		}
		return Scripts.Read(said.ToString());
	}

	// The reading of a line in whichever of the three it is, or nothing.
	public static string Of(string text) => Needed(text) ? Read(text) : text != null && text.Any(Pinyin.IsHanzi) ? Pinyin.Read(text) : "";
}
