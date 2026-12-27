using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace MyFirstMod;

// Finds the game's own English for a piece of its simplified Chinese text.
public static class English
{
	// {0}, {name} and [key] are filled in by the game while it runs.
	private static readonly Regex Slot = new Regex(@"\{[A-Za-z0-9_]*\}|\[[A-Za-z0-9_]+\]");

	private static readonly Regex Tag = new Regex(@"<[^<>]*>");

	private static readonly Dictionary<string, string> exact = new Dictionary<string, string>();

	private static readonly List<(Regex pattern, string[] slots, string english)> templates = new List<(Regex, string[], string)>();

	// Filled as each language arrives, keyed by table and entry.
	private static Dictionary<(string, long), string> chinese, english;

	private static bool started;

	public static bool Ready { get; private set; }

	// Call every so often until it returns true: the tables load in the background.
	public static bool Load()
	{
		if (Ready || !LocalizationManager.instance)
		{
			return false;
		}
		if (!started)
		{
			if (!LocalizationManager.instance.Locales.TryGetValue("zh-CN", out LocaleAsset zh) ||
				!LocalizationManager.instance.Locales.TryGetValue("en-US", out LocaleAsset en))
			{
				return false;
			}
			started = true;
			Fetch(zh, strings => chinese = strings);
			Fetch(en, strings => english = strings);
		}
		if (chinese == null || english == null)
		{
			return false;
		}
		Ready = true;
		Index();
		Plugin.Logger.LogInfo($"English ready for {exact.Count} lines and {templates.Count} templates.");
		return true;
	}

	// The game releases the tables soon after this, so the strings are copied at once.
	private static void Fetch(LocaleAsset locale, Action<Dictionary<(string, long), string>> done)
	{
		LocalizationSettings.StringDatabase.GetAllTables(locale.LocaleReference).Completed += handle =>
		{
			var strings = new Dictionary<(string, long), string>();
			if (handle.Status == AsyncOperationStatus.Succeeded)
			{
				foreach (StringTable table in handle.Result)
				{
					foreach (StringTableEntry entry in table.Values)
					{
						strings[(table.TableCollectionName, entry.KeyId)] = entry.Value;
					}
				}
			}
			else
			{
				Plugin.Logger.LogWarning("Could not load the game's text for " + locale.LocaleReference.Identifier.Code);
			}
			done(strings);
		};
	}

	private static void Index()
	{
		foreach (var pair in chinese)
		{
			string key = Plain(pair.Value);
			if (!english.TryGetValue(pair.Key, out string said) || string.IsNullOrEmpty(key) || string.IsNullOrEmpty(said) || !key.Any(Pinyin.IsHanzi))
			{
				continue;
			}
			said = Plain(said);
			string[] slots = Slot.Matches(key).Cast<Match>().Select(match => match.Value).ToArray();
			if (slots.Length == 0)
			{
				exact[key] = said;
				continue;
			}
			string pattern = "^" + string.Join("(.+?)", Slot.Split(key).Select(Regex.Escape)) + "$";
			templates.Add((new Regex(pattern, RegexOptions.Singleline), slots, said));
		}
		chinese = english = null;
	}

	private static string Plain(string text)
	{
		return text == null ? "" : Tag.Replace(text, "").Trim();
	}

	public static string Find(string shownChinese)
	{
		string key = Plain(shownChinese);
		if (exact.TryGetValue(key, out string said))
		{
			return said;
		}
		foreach (var (pattern, slots, english) in templates)
		{
			Match match = pattern.Match(key);
			if (!match.Success)
			{
				continue;
			}
			string filled = english;
			for (int i = 0; i < slots.Length; i++)
			{
				filled = filled.Replace(slots[i], match.Groups[i + 1].Value);
			}
			return filled;
		}
		if (key == "手柄")
		{
			return "Gamepad";
		}
		// Words of the disconnect message, in case the game's tables lack them.
		if (key == "原因：" || key == "原因:")
		{
			return "Cause:";
		}
		if (key == "房主断开连接")
		{
			return "Host disconnected";
		}
		// A message of several lines, such as why the game disconnected, is looked up line by line.
		if (key.IndexOf('\n') >= 0)
		{
			string[] found = key.Split('\n').Select(line => Find(line)).Where(line => !string.IsNullOrEmpty(line)).ToArray();
			return found.Length > 0 ? string.Join("\n", found) : null;
		}
		// "Goal > do this": the two halves are translated apart.
		int arrow = key.LastIndexOf('>');
		if (arrow > 0 && arrow < key.Length - 1)
		{
			string rest = Find(key.Substring(arrow + 1));
			if (rest != null)
			{
				return (Find(key.Substring(0, arrow)) ?? "Goal") + " > " + rest;
			}
		}
		return null;
	}
}
