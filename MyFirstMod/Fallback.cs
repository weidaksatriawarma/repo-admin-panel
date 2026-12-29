using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MyFirstMod;

// Several services can have a key at once. This says which one is in use and how each is
// doing, and moves to the next one when the one in use cannot go on.
public partial class AdminPanel
{
	// The recommended order for each choice of priority, best first.
	private static readonly string[] PlanNames = { "Paid + free", "Paid only", "Free only", "China", "My order" };

	private static readonly int[][] Plans =
	{
		new[] { Tencent, Alibaba, Groq, DeepSeek, OpenAI, Google, AlibabaCn, SiliconFlow, Zhipu, StepFun, OpenRouter, Cloudflare, Deepgram, Azure, Assembly, Baidu },
		new[] { Tencent, Alibaba, DeepSeek, OpenAI, AlibabaCn, StepFun, OpenRouter },
		new[] { Groq, Google, SiliconFlow, Cloudflare, Azure },
		// Reachable from mainland China without a VPN.
		new[] { AlibabaCn, DeepSeek, SiliconFlow, Zhipu, StepFun, Baidu },
	};

	// Why each service sits where it does, in the order of the numbers in the settings file.
	private static readonly string[] Reasons =
	{
		"Paid. Made for Chinese, one key for everything.",
		"Paid. The most expensive here.",
		"Free plan. Weaker on Chinese, and limited per minute.",
		"Paid. The cheapest, but no free plan.",
		"Free plan. Google may use the voices to improve its products.",
		"China. Paid, made for Chinese. Needs a key from the China site.",
		"China. Free models for speech and translation.",
		"China. Free translation model; speech is paid.",
		"China. Cheap speech to text.",
		"Paid. One key for many models. Not tested in the game yet.",
		"Free daily allowance. Needs your account ID. Not tested in the game yet.",
		"Free starting credit, then paid. Speech only. Not tested in the game yet.",
		"Free hours each month. Speech only. Not tested in the game yet.",
		"Free starting credit, then paid. Speech only. Not tested in the game yet.",
		"China. Speech only, Mandarin or English. Needs two keys. Not tested in the game yet.",
		"Made for Chinese dialects. Free calls each month. Not tested in the game yet.",
	};

	private const int MyPlan = 4;

	// The player's own order. Services missing from it, such as new ones, go at the end.
	private static int[] MyOrder() => Settings.VoiceOrder.Value.Split(',')
		.Select(part => int.TryParse(part, out int provider) ? provider : -1)
		.Where(provider => provider >= 0 && provider < Providers.Length)
		.Concat(Plans[0]).Distinct().ToArray();

	private static int[] Order(int plan) => plan == MyPlan ? MyOrder() : Plans[plan];

	// A change to the list waits for the next layout, so the page is not rebuilt halfway.
	private int[] wantedOrder;

	private int dragged = -1;

	// Saves the list as the player's own and starts using the best one that can be used.
	private void UseOrder(int[] order)
	{
		Settings.VoiceOrder.Value = string.Join(",", order);
		Settings.VoicePlan.Value = MyPlan;
		UseFirst(order);
	}

	private void UseFirst(int[] order)
	{
		int first = order.Where(provider => HasKey(provider) && !Blocked(provider)).DefaultIfEmpty(-1).First();
		if (first >= 0 && first != Settings.VoiceProvider.Value)
		{
			Settings.VoiceProvider.Value = first;
			failures = 0;
			pausedUntil = 0f;
			keyWorks = false;
		}
	}

	// The list with one service moved to another place. The others keep their order.
	private static int[] Moved(int[] order, int from, int to)
	{
		var list = order.ToList();
		int provider = list[from];
		list.RemoveAt(from);
		list.Insert(to, provider);
		// A shorter list, as some choices are, is filled up so none of the services is lost.
		return list.Concat(Plans[0]).Distinct().ToArray();
	}

	private void DrawPlan()
	{
		Event now = Event.current;
		if (now.type == EventType.Layout && wantedOrder != null)
		{
			UseOrder(wantedOrder);
			wantedOrder = null;
		}
		int plan = Settings.VoicePlan.Value;
		GUILayout.Label(Lang.T("Which should be used first?"), muted);
		Grid(5, PlanNames.Select((name, i) => (name, (System.Action)(() =>
		{
			Settings.VoicePlan.Value = i;
			UseFirst(Order(i));
		}))).ToArray(), "selected.", null, plan);
		GUILayout.Label(Lang.T("Drag a line, or press the arrows, to change the order."), muted);
		int[] order = Order(plan);
		int list = GUIUtility.GetControlID(FocusType.Passive);
		for (int i = 0; i < order.Length; i++)
		{
			int provider = order[i];
			Rect row = GUILayoutUtility.GetRect(10f, 38f, GUILayout.ExpandWidth(true));
			Rect up = new Rect(row.xMax - 68f, row.y + 6f, 32f, 26f), down = new Rect(row.xMax - 34f, row.y + 6f, 32f, 26f);
			Box(new Rect(row.x, row.y + 2f, row.width, row.height - 4f), dragged == provider ? new Color(Accent.r, Accent.g, Accent.b, 0.45f) : new Color(1f, 1f, 1f, 0.07f), 6f);
			GUI.Label(new Rect(row.x + 10f, row.y + 9f, 18f, 22f), "≡", muted);
			// Each company's own mark; a globe for those we have none for yet.
			Texture2D mark = IconPicture(ProviderLogos[provider]);
			if ((bool)mark)
			{
				GUI.DrawTexture(new Rect(row.x + 32f, row.y + 9f, 20f, 20f), mark, ScaleMode.ScaleToFit);
			}
			GUI.Label(new Rect(row.x + 60f, row.y + 9f, row.width - 132f, 22f), $"{i + 1}. {Providers[provider]}  [{State(provider)}]", muted);
			if (i > 0 && GUI.Button(up, "▲"))
			{
				wantedOrder = Moved(order, i, i - 1);
			}
			if (i < order.Length - 1 && GUI.Button(down, "▼"))
			{
				wantedOrder = Moved(order, i, i + 1);
			}
			if (now.type == EventType.MouseDown && now.button == 0 && row.Contains(now.mousePosition))
			{
				GUIUtility.hotControl = list;
				dragged = provider;
				now.Use();
			}
			else if (now.type == EventType.MouseDrag && GUIUtility.hotControl == list && row.Contains(now.mousePosition) && dragged != provider)
			{
				int from = System.Array.IndexOf(order, dragged);
				if (from >= 0)
				{
					wantedOrder = Moved(order, from, i);
				}
				now.Use();
			}
		}
		if (now.rawType == EventType.MouseUp && GUIUtility.hotControl == list)
		{
			GUIUtility.hotControl = 0;
			dragged = -1;
		}
		if (order.Length > 0)
		{
			// What the one in use is good for, without nine lines of reasons.
			GUILayout.Label($"{Providers[Settings.VoiceProvider.Value]}: {Lang.T(Reasons[Settings.VoiceProvider.Value])}", muted);
		}
		if (plan == 2 || Settings.VoiceProvider.Value == Groq || Settings.VoiceProvider.Value == Google || Settings.VoiceProvider.Value == SiliconFlow || Settings.VoiceProvider.Value == Cloudflare || Settings.VoiceProvider.Value == Azure)
		{
			GUILayout.Label($"<color=#FFB347><b>{Lang.T("Warning: free plans often fail and can be slow, because they have small limits. For smooth subtitles use a paid service.")}</b></color>", muted);
		}
		if (plan == 2)
		{
			GUILayout.Label(Lang.T("These cost nothing only while your account stays on their free plan."), muted);
		}
	}

	// Services that cannot be used for now, why, and until when.
	private readonly Dictionary<int, (string why, float until)> blocked = new Dictionary<int, (string, float)>();

	// Services that answered properly since the game started.
	private readonly HashSet<int> working = new HashSet<int>();

	// Looked up once, not every frame.
	private readonly Dictionary<int, bool> keys = new Dictionary<int, bool>();

	private bool HasKey(int provider)
	{
		if (!keys.TryGetValue(provider, out bool has))
		{
			keys[provider] = has = ApiKeys.Load(KeyNames[provider]).Length > 0;
		}
		return has;
	}

	// An empty account stays empty after the game is closed, so that is remembered.
	private static string NoCreditKey(int provider) => "MyFirstMod.NoCredit." + KeyNames[provider];

	private static bool Empty(int provider) => PlayerPrefs.GetInt(NoCreditKey(provider), 0) == 1;

	private bool Blocked(int provider) => Empty(provider) || (blocked.TryGetValue(provider, out var stop) && Time.unscaledTime < stop.until);

	// Stops using a service for a while and picks the next one with a key, best first. False if
	// there is none, or the player wants to stay.
	private bool SwitchFrom(int provider, string why, float seconds)
	{
		blocked[provider] = (why, seconds > 0f ? Time.unscaledTime + seconds : float.PositiveInfinity);
		working.Remove(provider);
		if (!Settings.VoiceFallback.Value)
		{
			return false;
		}
		int next = Order(Settings.VoicePlan.Value).Where(other => other != provider && HasKey(other) && !Blocked(other)).DefaultIfEmpty(-1).First();
		if (next < 0)
		{
			return false;
		}
		Settings.VoiceProvider.Value = next;
		failures = 0;
		pausedUntil = 0f;
		keyWorks = false;
		Plugin.Logger.LogInfo($"Voice subtitles: switched from {Providers[provider]} to {Providers[next]}.");
		voiceNote = Lang.F("{0}: {1}. Switched to {2}.", Providers[provider], Lang.T(why), Providers[next]);
		alert = voiceNote;
		alertUntil = Time.unscaledTime + AlertFor;
		return true;
	}

	private string State(int provider)
	{
		if (!HasKey(provider))
		{
			return Lang.T("no key");
		}
		if (Blocked(provider))
		{
			var stop = !Empty(provider) && blocked.TryGetValue(provider, out var found) ? found : (why: "no credit", until: float.PositiveInfinity);
			return "✗ " + Lang.T(stop.why) + (float.IsPositiveInfinity(stop.until) ? "" : $" ({Mathf.CeilToInt(stop.until - Time.unscaledTime)} s)");
		}
		return working.Contains(provider) ? "✓ " + Lang.T("connected") : Lang.T("key saved, not tested");
	}

	// The key asked to be removed, until it is pressed again.
	private int removing = -1;

	private float removeAsked;

	// Deletes the saved key, so the mod has no way to use that service again.
	private void RemoveKey(int provider)
	{
		ApiKeys.Remove(KeyNames[provider]);
		if (provider == Tencent)
		{
			ApiKeys.Remove(TencentHubName);
			tencentHub = null;
		}
		keys.Clear();
		keyOf = -1;
		blocked.Remove(provider);
		working.Remove(provider);
		PlayerPrefs.DeleteKey(NoCreditKey(provider));
		removing = -1;
		keyWorks = false;
		voiceNote = HasKey(provider) ? Lang.T("The key could not be removed.") : Lang.F("{0}: key removed.", Providers[provider]);
	}

	private void DrawKeys()
	{
		foreach (int provider in ProviderOrder.Where(HasKey).ToList())
		{
			bool sure = removing == provider && Time.unscaledTime - removeAsked < 4f;
			if (GUILayout.Button(Lang.F(sure ? "Press again to remove the {0} key" : "Remove the {0} key", Providers[provider])))
			{
				if (sure)
				{
					RemoveKey(provider);
				}
				else
				{
					removing = provider;
					removeAsked = Time.unscaledTime;
				}
			}
		}
	}

	private void DrawConnection()
	{
		int current = Settings.VoiceProvider.Value;
		GUILayout.Label($"● {Lang.F("In use: {0}", Providers[current])}  —  {State(current)}");
		foreach (int other in ProviderOrder.Where(other => other != current && HasKey(other)))
		{
			GUILayout.Label($"○ {Providers[other]}  —  {State(other)}", muted);
		}
		DrawKeys();
		Settings.VoiceFallback.Value = Switch("Switch to another saved key when one runs out", Settings.VoiceFallback.Value);
		GUILayout.Label(Lang.T("Add more than one: choose a service below and paste its key. Voices then go to whichever is in use, and paid ones cost money."), muted);
	}
}
