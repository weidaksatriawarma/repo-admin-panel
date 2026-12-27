using UnityEngine;

namespace MyFirstMod;

// How the panel looks and what it shows. None of this changes what the mod can do: it only
// keeps the screen as plain as the player wants it.
public partial class AdminPanel
{
	// One bit for each tab the player chose to hide. Settings and About are always shown.
	private int hiddenTabs = PlayerPrefs.GetInt("MyFirstMod.HiddenTabs", PlayerPrefs.GetInt("MyFirstMod.FocusMode", 0) == 1 ? AdminTabs : 0);

	// The first eight tabs are the ones that act on the game.
	private const int AdminTabs = 0xFF;

	// Fewer settings on the voice and learning pages.
	private bool simpleMode = PlayerPrefs.GetInt("MyFirstMod.SimpleMode", 0) == 1;

	private bool Hidden(int index) => index != SettingsTab && index != AboutTab && (hiddenTabs & (1 << index)) != 0;

	// World and Guns are still being worked on.
	private static bool Beta(int index) => index == 6 || index == 7;

	private void BetaNote()
	{
		GUILayout.Label($"<color=#FFB347><b>{Lang.T("BETA, still in development. Some things may not work well.")}</b></color>", muted);
	}

	private void Show(int hidden, bool simple)
	{
		hiddenTabs = hidden;
		simpleMode = simple;
		PlayerPrefs.SetInt("MyFirstMod.HiddenTabs", hidden);
		PlayerPrefs.SetInt("MyFirstMod.SimpleMode", simple ? 1 : 0);
	}

	private static int Bits(params int[] tabs)
	{
		int bits = 0;
		foreach (int index in tabs)
		{
			bits |= 1 << index;
		}
		return bits;
	}

	private void DrawSettings()
	{
		Section("Presets", "star");
		int learning = AdminTabs, friends = Bits(1, 3, 5, 6, 7), calm = Bits(6, 7);
		int[] presets = { 0, learning, friends, calm };
		Grid(2, new (string, System.Action)[]
		{
			("Full admin", () => Show(0, false)),
			("Focus on learning", () => Show(learning, true)),
			("Learn and help friends", () => Show(friends, simpleMode)),
			("Admin without beta", () => Show(calm, simpleMode)),
		}, "selected.", new[] { "shield", "book", "people", "star" }, System.Array.IndexOf(presets, hiddenTabs));
		GUILayout.Space(6f);
		Section("Choose your own tabs", "eye");
		for (int index = 0; index <= VoiceTab; index++)
		{
			if (index == AboutTab)
			{
				continue;
			}
			string name = index < Tabs.Length ? Tabs[index] : index == LearnTab ? "Learn" : "Voice";
			bool shown = !Hidden(index);
			if (Switch(Beta(index) ? Lang.T(name) + " (beta)" : name, shown) != shown)
			{
				Show(hiddenTabs ^ (1 << index), simpleMode);
			}
		}
		GUILayout.Label(Lang.T("Hiding a tab only tidies the panel. Keys and learning keep working."), muted);
		GUILayout.Space(6f);
		Grid(2, new (string, System.Action)[]
		{
			("Simple", () => Show(hiddenTabs, true)),
			("Advanced", () => Show(hiddenTabs, false)),
		}, "selected.", null, simpleMode ? 0 : 1);
		GUILayout.Label(Lang.T(simpleMode ? "Only what is needed to start." : "Every setting, including usage, priority and your own words."), muted);
		GUILayout.Space(6f);
		DrawShortcutsAndLook();
	}

	// The same sizes the corner gives when dragged, for those who would rather slide.
	private Vector2 sliding;

	private void SizeSliders()
	{
		float scale = Mathf.Min(Mathf.Max(1f, (float)Screen.height / 1080f), (float)Screen.height / 540f);
		Vector2 largest = new Vector2(Mathf.Max(SmallestPanel.x, Screen.width / scale), Mathf.Max(SmallestPanel.y, Screen.height / scale));
		if (sliding == Vector2.zero || Event.current.rawType == EventType.MouseUp)
		{
			// Applied on letting go: a panel that moves under the mouse cannot be aimed.
			if (sliding != Vector2.zero && sliding != panelSize)
			{
				panelSize = sliding;
				PlayerPrefs.SetFloat("MyFirstMod.PanelWidth", panelSize.x);
				PlayerPrefs.SetFloat("MyFirstMod.PanelHeight", panelSize.y);
			}
			sliding = panelSize;
		}
		GUILayout.Label(Lang.F("Panel width: {0}", Mathf.RoundToInt(sliding.x)), muted);
		sliding.x = GUILayout.HorizontalSlider(sliding.x, SmallestPanel.x, largest.x);
		GUILayout.Label(Lang.F("Panel height: {0}", Mathf.RoundToInt(sliding.y)), muted);
		sliding.y = GUILayout.HorizontalSlider(sliding.y, SmallestPanel.y, largest.y);
	}

	private void DrawShortcutsAndLook()
	{
		if (!qr)
		{
			qr = LoadCode("MyFirstMod.qr.png");
			personalQr = LoadCode("MyFirstMod.qr-personal.png");
		}
		if (middle == null)
		{
			middle = new GUIStyle(muted) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
			middleBold = new GUIStyle(rowText) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
		}
		// Room for the page, less the scroll bar.
		float full = window.width - SideWidth;
		float half = (full - 6f) / 2f;

		GUILayout.BeginVertical(card, GUILayout.Width(full));
		GUILayout.Space(4f);
		if ((bool)logo)
		{
			Rect area = GUILayoutUtility.GetRect(full - 24f, 40f);
			GUI.DrawTexture(area, logo, ScaleMode.ScaleToFit);
		}
		GUILayout.Label(Lang.F("Dewata Lingo  ·  version {0}", MyPluginInfo.PLUGIN_VERSION), middleBold);
		GUILayout.Label(Lang.T("Made by Weida at PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia"), middle);
		GUILayout.Label(Lang.T("Coded with an AI code assistant, Claude Code"), middle);
		GUILayout.Space(4f);
		GUILayout.EndVertical();

				Section("Panel look", "eye");
		GUILayout.Label(Lang.F("Background opacity: {0}%", Mathf.RoundToInt(panelOpacity * 100f)), muted);
		float opacity = GUILayout.HorizontalSlider(panelOpacity, Faintest, 1f);
		if (opacity != panelOpacity)
		{
			panelOpacity = opacity;
			PlayerPrefs.SetFloat("MyFirstMod.PanelOpacity", opacity);
		}
		GUILayout.Space(6f);
		bool badge = Switch("Show the host's name on screen", hostOnScreen);
		if (badge != hostOnScreen)
		{
			hostOnScreen = badge;
			PlayerPrefs.SetInt("MyFirstMod.HostOnScreen", badge ? 1 : 0);
		}
		GUILayout.Space(6f);
		SizeSliders();
		GUILayout.Space(6f);
		Section("Keyboard shortcuts", "keyboard");
		GUILayout.BeginVertical(card, GUILayout.Width(full));
		GUILayout.Label(Lang.T("Click a key, then press the new one, or a side button of the mouse. Esc cancels."), middle);
		string[] keys = { "Open or close panel", "Fly", "Show or hide status boxes", "Change view", "Flashcards", "Say the card", "Watch mode", "Stop following", "Teleport to where you aim", "Change learning language", "Say hello in Chinese", "Translate voices", "Replay the last voice", "Stop AI voice" };
		for (int k = 0; k < keys.Length; k += 2)
		{
			GUILayout.BeginHorizontal();
			for (int column = k; column < k + 2; column++)
			{
				Rect cell = GUILayoutUtility.GetRect(half - 16f, 28f, GUILayout.Width(half - 16f));
				if (column < keys.Length)
				{
					Rect key = new Rect(cell.x, cell.y + 3f, 56f, 22f);
					Box(key, Hover, 6f);
					if (GUI.Button(key, GUIContent.none, GUIStyle.none))
					{
						Hotkeys.Waiting = column;
					}
					GUI.Label(key, Hotkeys.Waiting == column ? "..." : Hotkeys.Name(column), hostBadge);
					GUI.Label(new Rect(key.xMax + 10f, cell.y, cell.width - 66f, 28f), Lang.T(keys[column]), rowStatus);
				}
			}
			GUILayout.EndHorizontal();
		}
		if (GUILayout.Button(Lang.T("Reset keys"), small))
		{
			Hotkeys.Reset();
		}
		GUILayout.EndVertical();
	}
}
