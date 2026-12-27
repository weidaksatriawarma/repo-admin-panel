using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace MyFirstMod;

// So the AI is never left on by accident: a sign on screen while it is, and one key that ends it.
public partial class AdminPanel
{
	// Requests on their way, so they can be cancelled.
	private readonly HashSet<UnityWebRequest> inflight = new HashSet<UnityWebRequest>();

	// Goes up at every stop. Work started before a stop is thrown away.
	private int stops;

	private float stoppedUntil;

	private void StopVoice()
	{
		stops++;
		Settings.VoiceOn.Value = false;
		listening = translating = toggled = false;
		lock (talking)
		{
			talking.Clear();
			spoken.Clear();
		}
		foreach (UnityWebRequest request in inflight)
		{
			request.Abort();
		}
		inflight.Clear();
		lastVoice = null;
		alertUntil = 0f;
		stoppedUntil = Time.unscaledTime + 5f;
		Plugin.Logger.LogInfo("Voice subtitles: stopped by the player.");
	}

	// What the AI is doing right now, and the colour that goes with it.
	private (string text, Color colour) VoiceState()
	{
		if (!Settings.VoiceOn.Value)
		{
			return (Lang.T("AI voice is OFF"), new Color(0.12f, 0.35f, 0.16f, 0.9f));
		}
		var red = new Color(0.62f, 0.08f, 0.06f, 0.92f);
		var amber = new Color(0.55f, 0.32f, 0.03f, 0.9f);
		string name = Providers[Settings.VoiceProvider.Value];
		if (sending > 0)
		{
			return ($"● {Lang.T("AI voice: SENDING")} · {name}", red);
		}
		// The sign names the mode, and what the key does in it.
		int when = Settings.VoiceWhen.Value;
		string key = Hotkeys.Name(Hotkeys.Listen);
		if (translating)
		{
			string how = when == HoldKey ? Lang.F("HOLD mode: let go of {0} to stop", key) :
				when == ToggleKey ? Lang.F("ON/OFF mode: press {0} to stop", key) : Lang.T("ALWAYS mode");
			return ($"● {Lang.T("AI voice: LISTENING")} · {how} · {name}", red);
		}
		return ($"● {(listening ? Lang.F(when == ToggleKey ? "ON/OFF mode: press {0} to start" : "HOLD mode: hold {0} to translate", key) : Lang.T("AI voice ON · not listening now"))} · {name}", amber);
	}

	private void DrawVoiceBadge()
	{
		if (cardsOpen || open || (!Settings.VoiceOn.Value && Time.unscaledTime >= stoppedUntil))
		{
			return;
		}
		LearnStyles();
		if (studySmall == null)
		{
			studyLine = new GUIStyle(meaning) { fontSize = 16, wordWrap = true };
			studySmall = new GUIStyle(meaning) { fontSize = 13, wordWrap = true };
		}
		var (text, colour) = VoiceState();
		if (Settings.VoiceOn.Value)
		{
			text += "  ·  " + Lang.F("{0}: stop", Hotkeys.Name(Hotkeys.StopVoice));
		}
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		var content = new GUIContent(text);
		Rect box = new Rect(14f, 626f, studySmall.CalcSize(content).x + 20f, 26f);
		Box(box, colour, 8f);
		GUI.Label(new Rect(box.x + 10f, box.y + 4f, box.width - 12f, 20f), content, studySmall);
		GUI.matrix = old;
	}

	// The same sign in the panel, with a button to end it.
	private void DrawVoiceSwitch()
	{
		GUILayout.Label(VoiceState().text);
		if (Settings.VoiceOn.Value && GUILayout.Button(Lang.F("Stop AI voice now ({0})", Hotkeys.Name(Hotkeys.StopVoice))))
		{
			StopVoice();
		}
	}
}
