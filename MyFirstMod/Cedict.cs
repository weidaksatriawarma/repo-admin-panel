using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MyFirstMod;

// Chinese words with their pinyin and English, from CC-CEDICT (CC BY-SA 4.0, see the notices).
// The lines are sorted and searched where they lie, which costs far less memory than a table of
// 120,000 strings. Nothing is loaded until the first Chinese message.
public static class Cedict
{
	// The longest word kept when the file was made.
	private const int Longest = 8;

	// One file of sorted "word, pinyin, meaning" lines.
	private sealed class Table
	{
		public byte[] data;

		public int[] starts;
	}

	private static readonly Dictionary<string, Table> tables = new Dictionary<string, Table>();

	private static Table Load(string name)
	{
		if (tables.TryGetValue(name, out Table table))
		{
			return table;
		}
		byte[] data;
		var lines = new List<int>();
		using (Stream packed = Assembly.GetExecutingAssembly().GetManifestResourceStream("MyFirstMod." + name + ".gz"))
		using (var unpacked = new GZipStream(packed, CompressionMode.Decompress))
		using (var all = new MemoryStream(7 * 1024 * 1024))
		{
			unpacked.CopyTo(all);
			data = all.ToArray();
		}
		for (int at = 0; at < data.Length; at++)
		{
			if (at == 0 || data[at - 1] == '\n')
			{
				lines.Add(at);
			}
		}
		return tables[name] = new Table { data = data, starts = lines.ToArray() };
	}

	// Below zero if the key sorts before the word starting at this byte, zero if it is that word.
	private static int Compare(byte[] data, byte[] key, int at)
	{
		foreach (byte part in key)
		{
			byte other = data[at++];
			if (other == '\t')
			{
				return 1;
			}
			if (part != other)
			{
				return part - other;
			}
		}
		return data[at] == '\t' ? 0 : -1;
	}

	private static bool Find(Table table, string word, out string pinyin, out string meaning)
	{
		byte[] data = table.data;
		int[] starts = table.starts;
		byte[] key = Encoding.UTF8.GetBytes(word);
		int low = 0, high = starts.Length - 1;
		while (low <= high)
		{
			int middle = (low + high) / 2;
			int order = Compare(data, key, starts[middle]);
			if (order < 0)
			{
				high = middle - 1;
			}
			else if (order > 0)
			{
				low = middle + 1;
			}
			else
			{
				int end = Array.IndexOf(data, (byte)'\n', starts[middle]);
				string[] parts = Encoding.UTF8.GetString(data, starts[middle], end - starts[middle]).Split('\t');
				pinyin = parts[1];
				meaning = parts[2];
				return true;
			}
		}
		pinyin = meaning = null;
		return false;
	}

	private static bool Hanzi(char c) => c >= 0x4E00 && c <= 0x9FFF;

	// The words of a sentence, the longest match first, each as "word pinyin: meaning".
	// "en" is the whole dictionary; "fr", "ru" and "id" are smaller, and a word they lack is
	// explained in English.
	public static List<string> Gloss(string text, int most, string language = "en")
	{
		Table english = Load("cedict-en");
		Table other = language == "en" ? null : Load("dict-" + language);
		var words = new List<string>();
		var seen = new HashSet<string>();
		for (int i = 0; i < text.Length && words.Count < most; )
		{
			if (!Hanzi(text[i]))
			{
				i++;
				continue;
			}
			int length = 0;
			while (length < Longest && i + length < text.Length && Hanzi(text[i + length]))
			{
				length++;
			}
			for (; length > 0; length--)
			{
				string word = text.Substring(i, length);
				if (Find(english, word, out string pinyin, out string meaning))
				{
					// The Indonesian and Russian files are often wrong about a lone character.
					if (other != null && (word.Length > 1 || language == "fr") && Find(other, word, out _, out string said))
					{
						meaning = said;
					}
					if (seen.Add(word))
					{
						words.Add($"{word} {pinyin}: {meaning}");
					}
					break;
				}
			}
			i += Math.Max(1, length);
		}
		return words;
	}
}
