using UnityEngine;
using UnityEngine.InputSystem;

namespace MyFirstMod;

// The word wheel: hold F2, point at a topic on the circle, then click a word to say it in chat.
public partial class AdminPanel
{
	private bool cardsOpen;

	private int cardGroup;

	// The word under the mouse, or -1.
	private int cardIndex = -1;

	private float nextSay;

	private GUIStyle wheelTopic, wheelTop, wheelReading, wheelDetail;

	private void UpdateCards()
	{
		Keyboard keys = Keyboard.current;
		cardsOpen = keys != null && keys.f2Key.isPressed && !open;
		if (!cardsOpen)
		{
			return;
		}
		// The mouse points at the wheel instead of turning the view. Walking still works.
		SemiFunc.CursorUnlock(0.1f);
		SemiFunc.InputDisableAiming();
		if (keys.f5Key.wasPressedThisFrame)
		{
			Learn((Settings.Target.Value + 1) % Targets.Length);
		}
		if (keys.f1Key.wasPressedThisFrame && cardIndex >= 0)
		{
			SayCard(Phrases.All[cardGroup][cardIndex]);
		}
	}

	private void SayCard(Phrase chosen)
	{
		PlayerAvatar me = PlayerAvatar.instance;
		if (!me || SemiFunc.MenuLevel() || Time.unscaledTime < nextSay)
		{
			return;
		}
		// A pause between messages, so the chat is not flooded.
		nextSay = Time.unscaledTime + 2f;
		// Say it in the language being learnt.
		int target = Settings.Target.Value;
		me.ChatMessageSend(target == 0 ? chosen.Chinese : target == 1 ? chosen.English : target >= 3 ? Balinese(chosen.English) ?? chosen.Indonesian : chosen.Indonesian, target == 0 ? "zh-CN" : "en-US");
	}

	private void DrawCards()
	{
		if (!cardsOpen || open)
		{
			return;
		}
		LearnStyles();
		BuildTheme();
		if (wheelTopic == null)
		{
			wheelTopic = new GUIStyle(meaning) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
			wheelTop = new GUIStyle(hanzi) { fontSize = 19, wordWrap = false, clipping = TextClipping.Clip };
			wheelReading = new GUIStyle(pinyin) { fontSize = 13, wordWrap = false, clipping = TextClipping.Clip };
			wheelDetail = new GUIStyle(meaning) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
		}
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Min((float)Screen.width / 1400f, (float)Screen.height / 960f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		Vector2 centre = new Vector2((float)Screen.width / scale / 2f, (float)Screen.height / scale / 2f);
		Vector2 mouse = Event.current.mousePosition;
		Color idle = new Color(0.08f, 0.09f, 0.11f, 0.92f);
		Color lit = new Color(0.24f, 0.3f, 0.46f, 1f);

		// Topics, clockwise from the top.
		int groups = Phrases.All.Length;
		for (int i = 0; i < groups; i++)
		{
			float angle = i * Mathf.PI * 2f / groups;
			Rect spot = new Rect(centre.x + Mathf.Sin(angle) * 570f - 105f, centre.y - Mathf.Cos(angle) * 435f - 27f, 210f, 54f);
			if (spot.Contains(mouse))
			{
				cardGroup = i;
			}
			Box(spot, i == cardGroup ? lit : idle, 16f);
			GUI.Label(spot, Lang.T(Phrases.Groups[i]), wheelTopic);
		}

		// The words of the topic, in two columns in the middle.
		Phrase[] list = Phrases.All[cardGroup];
		Rect box = new Rect(centre.x - 260f, centre.y - 325f, 520f, 650f);
		Box(box, idle, 14f);
		GUI.Label(new Rect(box.x + 12f, box.y + 8f, 496f, 28f), $"{Lang.T(Phrases.Groups[cardGroup])}   ·   {Lang.T(Targets[Settings.Target.Value])}", wheelDetail);
		int rows = (list.Length + 1) / 2;
		cardIndex = -1;
		for (int i = 0; i < list.Length; i++)
		{
			Rect card = new Rect(box.x + 8f + (i / rows) * 254f, box.y + 42f + (i % rows) * 51f, 250f, 48f);
			bool over = card.Contains(mouse);
			Box(card, over ? lit : new Color(0.13f, 0.14f, 0.18f, 1f), 8f);
			var (top, reading, _) = CardText(list[i]);
			Headline(new Rect(card.x + 8f, card.y + 2f, 236f, 26f), top, wheelTop, list[i].English);
			GUI.Label(new Rect(card.x + 8f, card.y + 28f, 236f, 18f), reading, wheelReading);
			if (over)
			{
				cardIndex = i;
			}
			if (GUI.Button(card, GUIContent.none, GUIStyle.none))
			{
				SayCard(list[i]);
			}
		}

		// The whole of the pointed word, which may not fit its button.
		if (cardIndex >= 0)
		{
			var (top, reading, rest) = CardText(list[cardIndex]);
			GUI.Label(new Rect(box.x + 12f, box.yMax - 86f, 496f, 52f), top == reading ? $"{reading}\n{rest}" : $"{top}   {reading}\n{rest}", wheelDetail);
		}
		GUI.Label(new Rect(box.x + 12f, box.yMax - 30f, 496f, 24f), Lang.T("Hold F2 · point at a topic · click a word to say it · F5 language"), wheelDetail);
		GUI.matrix = old;
	}
}
