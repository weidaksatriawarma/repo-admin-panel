using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BepInEx;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace MyFirstMod;

// How much of the voice service has been used: counted here, and what the service itself reports.
public partial class AdminPanel
{
	private class Spent
	{
		public string Day = "";
		public int Requests;
		public float Seconds;
	}

	private Dictionary<string, Spent> used;

	// What is left, as the service last said it. Only some services say.
	private readonly Dictionary<string, (long left, long limit, string reset)> limits = new Dictionary<string, (long, long, string)>();

	private string balance = "";

	private static string UsagePath => Path.Combine(Paths.ConfigPath, "DewataLingo", "usage.json");

	// Today's count for a service. A new day starts from nothing.
	private Spent Today(int provider)
	{
		if (used == null)
		{
			try
			{
				used = File.Exists(UsagePath) ? JsonConvert.DeserializeObject<Dictionary<string, Spent>>(File.ReadAllText(UsagePath)) : null;
			}
			catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is JsonException)
			{
				Plugin.Logger.LogWarning("The usage count was not read: " + error.GetType().Name);
			}
			used = used ?? new Dictionary<string, Spent>();
		}
		string day = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		if (!used.TryGetValue(KeyNames[provider], out Spent count) || count == null || count.Day != day)
		{
			used[KeyNames[provider]] = count = new Spent { Day = day };
		}
		return count;
	}

	// This month's count. A month first seen starts with what is already counted today.
	private Spent Month(int provider)
	{
		Spent today = Today(provider);
		string month = DateTime.Now.ToString("yyyy-MM", CultureInfo.InvariantCulture), name = KeyNames[provider] + "|month";
		if (!used.TryGetValue(name, out Spent count) || count == null || count.Day != month)
		{
			used[name] = count = new Spent { Day = month, Requests = today.Requests, Seconds = today.Seconds };
		}
		return count;
	}

	// Alibaba's Singapore price for speech to text, plus a guess for translating it, in US dollars.
	private static float AlibabaCost(float seconds) => seconds * (0.000035f +
		(Settings.AlibabaTranslate.Value == "qwen-mt-plus" ? 0.006f : Settings.AlibabaTranslate.Value == "qwen-mt-lite" ? 0.0003f : 0.0004f) / 60f);

	private void Count(int provider, int requests, float seconds)
	{
		Spent month = Month(provider);
		month.Requests += requests;
		month.Seconds += seconds;
		Spent count = Today(provider);
		count.Requests += requests;
		count.Seconds += seconds;
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(UsagePath));
			File.WriteAllText(UsagePath, JsonConvert.SerializeObject(used));
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
		{
			Plugin.Logger.LogWarning("The usage count was not saved: " + error.GetType().Name);
		}
	}

	// Groq and OpenAI say in every answer how many requests are left. Speech and translation
	// are different models, so they have their own numbers.
	private void ReadLimits(UnityWebRequest request, int provider)
	{
		if (long.TryParse(request.GetResponseHeader("x-ratelimit-limit-requests"), out long limit) && limit > 0 &&
			long.TryParse(request.GetResponseHeader("x-ratelimit-remaining-requests"), out long left))
		{
			string kind = request.url.Contains("/audio/") ? "Speech to text" : "Translation";
			string reset = request.GetResponseHeader("x-ratelimit-reset-requests") ?? "";
			limits[provider + "|" + kind] = (left, limit, reset.Length > 20 ? "" : reset);
		}
	}

	private static void Bar(float part)
	{
		Rect area = GUILayoutUtility.GetRect(10f, 10f, GUILayout.ExpandWidth(true));
		Color old = GUI.color;
		GUI.color = new Color(1f, 1f, 1f, 0.15f);
		GUI.DrawTexture(area, Texture2D.whiteTexture);
		GUI.color = part >= 0.9f ? new Color(0.9f, 0.25f, 0.2f) : new Color(1f, 0.6f, 0.08f);
		GUI.DrawTexture(new Rect(area.x, area.y, area.width * Mathf.Clamp01(part), area.height), Texture2D.whiteTexture);
		GUI.color = old;
	}

	private void DrawUsage()
	{
		int provider = Settings.VoiceProvider.Value;
		Spent today = Today(provider);
		Section("Usage", "info");
		GUILayout.Label(Lang.F("Sent this session: {0:0.0} of {1} minutes", sentSeconds / 60f, Settings.VoiceMinutes.Value), muted);
		Bar(sentSeconds / (Settings.VoiceMinutes.Value * 60f));
		GUILayout.Label(Lang.F("Today on this PC: {0} requests, {1:0.0} minutes of speech", today.Requests, today.Seconds / 60f), muted);
		Spent month = Month(provider);
		GUILayout.Label(Lang.F("This month on this PC: {0} requests, {1:0.0} minutes of speech", month.Requests, month.Seconds / 60f), muted);
		if (provider == Alibaba)
		{
			GUILayout.Label($"<b>{Lang.F("Estimated cost: today US${0:0.000}, this month US${1:0.00}", AlibabaCost(today.Seconds), AlibabaCost(month.Seconds))}</b>");
			// The monthly budget the player means to keep to.
			Bar(AlibabaCost(month.Seconds) / 10f);
			GUILayout.Label(Lang.T("The bar is US$10. This is an estimate from this PC; Alibaba's own page has the real amount."), muted);
			if (GUILayout.Button(Lang.T("See what Alibaba charged")))
			{
				Application.OpenURL("https://modelstudio.console.alibabacloud.com/ap-southeast-1/costing-balance/overview");
			}
			if (GUILayout.Button(Lang.T("Set a monthly spending limit")))
			{
				Application.OpenURL("https://modelstudio.console.alibabacloud.com/costing-balance/budget");
			}
			return;
		}
		bool reported = false;
		foreach (string kind in new[] { "Speech to text", "Translation" })
		{
			if (limits.TryGetValue(provider + "|" + kind, out var limit))
			{
				reported = true;
				long spent = Math.Max(0, limit.limit - limit.left);
				GUILayout.Label($"{Lang.T(kind)}: " + Lang.F("{0} of {1} requests used", spent, limit.limit) + (limit.reset.Length > 0 ? "  ·  " + Lang.F("resets in {0}", limit.reset) : ""), muted);
				Bar((float)spent / limit.limit);
			}
		}
		if (!reported)
		{
			GUILayout.Label(Lang.T(provider == Groq || provider == OpenAI ? "Press Test to see what is left." : "This service does not tell the mod its limit. See its website."), muted);
		}
		if (provider == DeepSeek)
		{
			if (GUILayout.Button(Lang.T("Check balance")) && SavedKey().Length > 0)
			{
				StartCoroutine(CheckBalance());
			}
			if (balance.Length > 0)
			{
				GUILayout.Label(balance, muted);
			}
		}
		else if (GUILayout.Button(Lang.T(MoreLabels[provider])))
		{
			Application.OpenURL(MorePages[provider]);
		}
	}

	private IEnumerator CheckBalance()
	{
		balance = Lang.T("Testing…");
		using var ask = new UnityWebRequest(Base(DeepSeek) + "/user/balance", "GET")
		{
			downloadHandler = new DownloadHandlerBuffer(),
			timeout = 20,
			redirectLimit = 0,
		};
		ask.SetRequestHeader("Authorization", "Bearer " + ApiKeys.Load(KeyNames[DeepSeek]));
		yield return ask.SendWebRequest();
		balance = Lang.T("The balance could not be read.");
		if (ask.result != UnityWebRequest.Result.Success)
		{
			yield break;
		}
		try
		{
			var first = JObject.Parse(ask.downloadHandler.text).SelectToken("balance_infos[0]");
			// Only a number and a currency are shown, whatever else the answer holds.
			string currency = (string)first?["currency"];
			if (decimal.TryParse((string)first?["total_balance"], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal total) && (currency == "USD" || currency == "CNY"))
			{
				balance = Lang.F("Balance: {0} {1}", total.ToString("0.00", CultureInfo.InvariantCulture), currency);
			}
		}
		catch (JsonException)
		{
		}
	}
}
