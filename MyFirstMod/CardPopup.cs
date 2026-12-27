using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

namespace MyFirstMod;

// The word wheel: hold F2, point at a topic on the circle, then click a word to say it in chat.
public partial class AdminPanel
{
	private bool cardsOpen;

	private int cardGroup;

	// The word under the mouse, or -1.
	private int cardIndex = -1;

	private float nextSay;

	// A picture for each topic, in the order of Phrases.Groups.
	private static readonly string[] TopicIcons = { "people", "backpack", "shield", "up", "crosshair", "eye", "person", "heart", "box", "info", "pin", "book", "keyboard", "globe", "code",
		"save", "heart", "eye", "info", "crosshair", "people", "globe", "code", "save", "up", "keyboard", "box", "eye", "up", "eye", "book", "people", "person", "flag-zh", "shield", "globe", "heart", "eye", "shield", "book", "crosshair", "up", "heart" };

	private static readonly string[] WheelIcons = { "crosshair", "people", "backpack", "heart", "shield" };

	// Topics the player does not want in the wheel. They stay on the Learn page.
	private const string HiddenKey = "MyFirstMod.HiddenTopics";

	private HashSet<string> hiddenTopics;

	private HashSet<string> HiddenTopics => hiddenTopics ??= new HashSet<string>(PlayerPrefs.GetString(HiddenKey, "").Split('\n').Where(name => name.Length > 0));

	private void ShowInWheel(string topic, bool show)
	{
		if (show ? HiddenTopics.Remove(topic) : HiddenTopics.Add(topic))
		{
			PlayerPrefs.SetString(HiddenKey, string.Join("\n", HiddenTopics));
		}
	}

	// A set with every topic hidden still shows them all, so the wheel is never empty.
	private int[] WheelTopics(int set)
	{
		int[] all = Phrases.Topics(set);
		int[] wanted = all.Where(topic => !HiddenTopics.Contains(Phrases.Groups[topic])).ToArray();
		return wanted.Length > 0 ? wanted : all;
	}

	// Cards on one page of the Learn tab.
	private const int PageSize = 20;

	private int wheelSet, wheelPage, pagedTopic;

	// Starts on the greeting.
	private bool wheelOpened;

	private GUIStyle wheelTopicOn, wheelTabOn;

	// The topic number that stands for the player's own words.
	private const int Favorites = -1;

	// What to answer the last thing someone said.
	private const int ReplyTopic = -2;

	// As many as the panel has room for.
	private const int MostFavorites = 20;

	private const string FavoritesKey = "MyFirstMod.Favorites";

	// Kept by their Chinese, so they stay right if words are added to a topic.
	private List<string> favorites;

	private Phrase[] shownWords = new Phrase[0];

	private void LoadFavorites()
	{
		if (favorites == null)
		{
			favorites = PlayerPrefs.GetString(FavoritesKey, "").Split('\n').Where(word => word.Length > 0).ToList();
		}
	}

	private Phrase[] FavoriteWords()
	{
		var every = Phrases.All.SelectMany(topic => topic).ToArray();
		return favorites.Select(word => every.Where(phrase => phrase.Chinese == word).Take(1)).SelectMany(found => found).ToArray();
	}

	private void ToggleFavorite(Phrase phrase)
	{
		if (!favorites.Remove(phrase.Chinese))
		{
			if (favorites.Count >= MostFavorites)
			{
				return;
			}
			favorites.Add(phrase.Chinese);
		}
		PlayerPrefs.SetString(FavoritesKey, string.Join("\n", favorites));
		PlayerPrefs.Save();
	}

	private GUIStyle wheelTopic, wheelTop, wheelReading, wheelEnglish, wheelDetail;

	private void UpdateCards()
	{
		Keyboard keys = Keyboard.current;
		// Without opening anything, for a room where nobody knows you yet. Always in Chinese.
		if (!open && Hotkeys.Pressed(Hotkeys.Hello))
		{
			Send(Phrases.All[HelloTopic][0].Chinese, "zh-CN");
		}
		bool was = cardsOpen;
		cardsOpen = keys != null && Hotkeys.Held(Hotkeys.Wheel) && !open;
		// Just after someone spoke, the wheel opens on the answers.
		if (cardsOpen && !was && HeardLately)
		{
			cardGroup = ReplyTopic;
			wheelOpened = true;
		}
		else if (cardsOpen && !was && cardGroup == ReplyTopic)
		{
			cardGroup = HelloTopic;
		}
		if (!cardsOpen)
		{
			return;
		}
		// The mouse points at the wheel instead of turning the view. Walking still works.
		SemiFunc.CursorUnlock(0.1f);
		SemiFunc.InputDisableAiming();
		float turn = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
		if (turn != 0f)
		{
			wheelPage += turn < 0f ? 1 : -1;
		}
		if (Hotkeys.Pressed(Hotkeys.Learn))
		{
			Learn((Settings.Target.Value + 1) % Targets.Length);
		}
		if (Hotkeys.Pressed(Hotkeys.Say) && cardIndex >= 0)
		{
			if (cardIndex < shownWords.Length)
			{
				SayCard(shownWords[cardIndex]);
			}
		}
	}

	private void SayCard(Phrase chosen)
	{
		// Say it in the language being learnt. What a newcomer says is meant for Chinese speakers.
		// A reply goes in Chinese, or in English for someone learning English.
		int target = cardGroup == ReplyTopic ? (LearningEnglish ? 1 : 0) : NewcomerWords.Contains(chosen.Chinese) ? 0 : Settings.Target.Value;
		Send(target == 0 ? chosen.Chinese : target == 1 ? chosen.English : target >= 3 ? Balinese(chosen.English) ?? chosen.Indonesian : chosen.Indonesian, target == 0 ? "zh-CN" : "en-US");
	}

	private static readonly int HelloTopic = System.Array.IndexOf(Phrases.Groups, Phrases.Hello);

	private static readonly HashSet<string> NewcomerWords = new HashSet<string>(
		Phrases.All[HelloTopic].Concat(Phrases.All[System.Array.IndexOf(Phrases.Groups, Phrases.Lost)]).Select(word => word.Chinese));

	private void Send(string message, string voice)
	{
		PlayerAvatar me = PlayerAvatar.instance;
		// The lobby is a menu too, and that is where newcomers get asked who they are.
		if (!me || (SemiFunc.MenuLevel() && !SemiFunc.IsMultiplayer()) || Time.unscaledTime < nextSay)
		{
			return;
		}
		// A pause between messages, so the chat is not flooded.
		nextSay = Time.unscaledTime + 2f;
		me.ChatMessageSend(message, voice);
	}

	// Where a word sits on its page.
	private struct Place
	{
		public int word, column, row;
		public bool wide;
	}

	// Rows of words on one page of the wheel.
	private const int PageRows = 7;

	private List<List<Place>> wheelLayout;

	private (int, int, int, int, int) laidOut;

	// A word too long for half the panel takes a whole row, so that none is cut off. A short
	// word after it still fills the half that was left open.
	private List<List<Place>> Layout(Phrase[] words)
	{
		var key = (cardGroup, Settings.Target.Value, Settings.Language.Value, favorites.Count, Phrases.Version + heardCount * 1000);
		if (wheelLayout != null && key.Equals(laidOut))
		{
			return wheelLayout;
		}
		laidOut = key;
		var places = new List<Place>();
		int rows = 0, open = -1;
		for (int i = 0; i < words.Length; i++)
		{
			var (top, reading, _) = CardText(words[i]);
			bool wide = Wide(wheelTop, top) > 258f || Wide(wheelReading, reading) > 278f || Wide(wheelEnglish, words[i].English) > 278f;
			if (wide)
			{
				places.Add(new Place { word = i, row = rows++, wide = true });
			}
			else if (open >= 0)
			{
				places.Add(new Place { word = i, row = open, column = 1 });
				open = -1;
			}
			else
			{
				open = rows;
				places.Add(new Place { word = i, row = rows++ });
			}
		}
		wheelLayout = places.GroupBy(place => place.row / PageRows)
			.Select(page => page.Select(place => { place.row %= PageRows; return place; }).ToList())
			.ToList();
		if (wheelLayout.Count == 0)
		{
			wheelLayout.Add(new List<Place>());
		}
		return wheelLayout;
	}

	private static float Wide(GUIStyle style, string text)
	{
		return style.CalcSize(new GUIContent(text)).x;
	}

	private readonly Dictionary<(GUIStyle, int), GUIStyle> fitted = new Dictionary<(GUIStyle, int), GUIStyle>();

	// For the rare line that is too long even for a whole row: smaller, rather than cut.
	private GUIStyle Fit(GUIStyle style, string text, float room)
	{
		float width = Wide(style, text);
		if (width <= room)
		{
			return style;
		}
		int size = Mathf.FloorToInt(style.fontSize * room / width);
		if (!fitted.TryGetValue((style, size), out GUIStyle smaller))
		{
			fitted[(style, size)] = smaller = new GUIStyle(style) { fontSize = size };
		}
		return smaller;
	}

	// Square and dark like the rest, in place of Unity's own button.
	private bool PageButton(Rect area, string arrow, Vector2 mouse, Color lit)
	{
		Box(area, area.Contains(mouse) ? lit : Card, 0f);
		GUI.Label(area, arrow, wheelDetail);
		return GUI.Button(area, GUIContent.none, GUIStyle.none);
	}

	// The player's own topics come after the built-in ones and get the star.
	private static string TopicIcon(int topic) => topic < TopicIcons.Length ? TopicIcons[topic] : "star";

	private void TopicPicture(int topic, Rect area)
	{
		Texture2D icon = topic >= 0 ? IconPicture(TopicIcon(topic)) : null;
		if (icon)
		{
			GUI.DrawTexture(area, icon, ScaleMode.ScaleToFit);
		}
	}

	private void DrawCards()
	{
		if (!cardsOpen || open)
		{
			return;
		}
		LearnStyles();
		BuildTheme();
		LoadFavorites();
		if (!wheelOpened)
		{
			wheelOpened = true;
			cardGroup = HelloTopic;
		}
		if (wheelTopic == null)
		{
			wheelTopic = new GUIStyle(meaning) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
			wheelTopic.alignment = TextAnchor.MiddleLeft;
			wheelTopicOn = new GUIStyle(wheelTopic) { fontStyle = FontStyle.Bold };
			wheelTopicOn.normal.textColor = wheelTopicOn.hover.textColor = Ink;
			wheelTop = new GUIStyle(hanzi) { fontSize = 19, wordWrap = false, clipping = TextClipping.Clip };
			wheelReading = new GUIStyle(pinyin) { fontSize = 13, wordWrap = false, clipping = TextClipping.Clip };
			wheelEnglish = new GUIStyle(meaning) { fontSize = 12, wordWrap = false, clipping = TextClipping.Clip };
			wheelDetail = new GUIStyle(meaning) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
			wheelTabOn = new GUIStyle(wheelDetail) { fontStyle = FontStyle.Bold };
			wheelTabOn.normal.textColor = wheelTabOn.hover.textColor = Ink;
		}
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Min((float)Screen.width / 1430f, (float)Screen.height / 960f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		Vector2 centre = new Vector2((float)Screen.width / scale / 2f, (float)Screen.height / scale / 2f);
		Vector2 mouse = Event.current.mousePosition;
		Color idle = new Color(0f, 0f, 0f, 0.72f);
		Color lit = new Color(Accent.r, Accent.g, Accent.b, 0.3f);

		// The panel keeps one size, so nothing moves about while you point. Topics stand in a
		// column on each side of it, where they cannot run into it however many words it has.
		const float wide = 640f, tall = 760f, step = 80f, side = 236f, gap = 14f;
		Rect box = new Rect(centre.x - wide / 2f, centre.y - tall / 2f + 24f, wide, tall);

		// Sets of topics. These are clicked, so passing over one does not change the wheel.
		// The sets, then Favorites. Clicked, so the choice stays.
		int tabs = Phrases.Wheels.Length + 1;
		float each = (wide - 4f * (tabs - 1)) / tabs;
		for (int set = 0; set < tabs; set++)
		{
			bool starred = set == Phrases.Wheels.Length;
			Rect tab = new Rect(box.x + set * (each + 4f), box.y - 46f, each, 42f);
			bool on = starred ? cardGroup == Favorites : cardGroup != Favorites && set == wheelSet;
			Box(tab, on ? Accent : tab.Contains(mouse) ? lit : idle, 0f);
			string label = starred ? $"{Lang.T("Favorites")} {favorites.Count}" : Lang.T(Phrases.Wheels[set]);
			GUIStyle style = on ? wheelTabOn : wheelDetail;
			// The picture and the name are centred as one, and shrink together to stay inside the tab.
			Texture2D picture = IconPicture(starred ? "star" : WheelIcons[set]);
			float icon = picture ? 20f : 0f, space = picture ? 6f : 0f;
			GUIStyle fitted = Fit(style, label, tab.width - icon - space - 12f);
			float text = Mathf.Min(fitted.CalcSize(new GUIContent(label)).x, tab.width - icon - space - 12f);
			float left = tab.center.x - (icon + space + text) / 2f;
			if (picture)
			{
				GUI.DrawTexture(new Rect(left, tab.center.y - icon / 2f, icon, icon), picture, ScaleMode.ScaleToFit);
			}
			GUI.Label(new Rect(left + icon + space, tab.y, text + 2f, tab.height), label, fitted);
			if (GUI.Button(tab, GUIContent.none, GUIStyle.none) && (starred || WheelTopics(set).Length > 0))
			{
				wheelSet = starred ? wheelSet : set;
				cardGroup = starred ? Favorites : WheelTopics(set)[0];
			}
		}

		// A topic of the player's own may be gone after a reload.
		if (cardGroup >= Phrases.Groups.Length)
		{
			cardGroup = HelloTopic;
		}
		int[] topics = WheelTopics(wheelSet);
		if (cardGroup >= 0 && Phrases.WheelOf[cardGroup] != wheelSet)
		{
			cardGroup = topics[0];
		}
		int half = (topics.Length + 1) / 2;
		// Closer together when there are too many to fit beside the words.
		float apart = Mathf.Min(58f, box.height / half);
		for (int spotIndex = 0; spotIndex < topics.Length && cardGroup != Favorites; spotIndex++)
		{
			int i = topics[spotIndex];
			bool left = spotIndex < half;
			Rect spot = new Rect(left ? box.x - gap - side : box.xMax + gap, box.y + (spotIndex % half) * apart, side, apart - 4f);
			if (spot.Contains(mouse))
			{
				cardGroup = i;
			}
			bool chosen = i == cardGroup;
			Box(spot, chosen ? Accent : idle, 0f);
			// Dark behind the picture, so it shows on the orange too.
			Box(new Rect(spot.x + 6f, spot.y + 6f, 42f, 42f), new Color(0f, 0f, 0f, chosen ? 0.75f : 0.45f), 0f);
			TopicPicture(i, new Rect(spot.x + 13f, spot.y + 13f, 28f, 28f));
			GUI.Label(new Rect(spot.x + 56f, spot.y, spot.width - 60f, spot.height), Lang.T(Phrases.Groups[i]), chosen ? wheelTopicOn : wheelTopic);
		}

		// The words of the topic, in two columns in the middle.
		Phrase[] list = shownWords = cardGroup == ReplyTopic ? CurrentReplies() : cardGroup == Favorites ? FavoriteWords() : Phrases.All[cardGroup];
		if (cardGroup != pagedTopic)
		{
			pagedTopic = cardGroup;
			wheelPage = 0;
		}
		List<List<Place>> layout = Layout(list);
		int pages = layout.Count;
		wheelPage = Mathf.Clamp(wheelPage, 0, pages - 1);
		List<Place> places = layout[wheelPage];
		// What is on show, which is also what the say key points into.
		list = shownWords = places.Select(place => list[place.word]).ToArray();
		int rows = PageRows;
		Box(box, idle, 14f);
		GUI.Label(new Rect(box.x + 12f, box.y + 8f, wide - 24f, 28f), $"{(cardGroup == ReplyTopic ? Lang.F("Reply to {0}", heard.name) : Lang.T(cardGroup == Favorites ? "Favorites" : Phrases.Groups[cardGroup]))}   ·   {Lang.T(Targets[Settings.Target.Value])}", wheelDetail);
		Texture2D star = IconPicture("star");
		if (list.Length == 0)
		{
			GUI.Label(new Rect(box.x + 12f, box.y + 46f, wide - 24f, 50f), Lang.T("Click the star on a word to keep it here."), wheelDetail);
		}
		TopicPicture(cardGroup, new Rect(box.x + 14f, box.y + 9f, 26f, 26f));
		Box(new Rect(box.x, box.y, box.width, 3f), Accent, 0f);
		if (pages > 1)
		{
			float y = box.y + 46f + rows * step;
			if (PageButton(new Rect(centre.x - 130f, y, 70f, 30f), "<", mouse, lit))
			{
				wheelPage = (wheelPage + pages - 1) % pages;
			}
			GUI.Label(new Rect(centre.x - 55f, y, 110f, 30f), $"{wheelPage + 1} / {pages}", wheelDetail);
			if (PageButton(new Rect(centre.x + 60f, y, 70f, 30f), ">", mouse, lit))
			{
				wheelPage = (wheelPage + 1) % pages;
			}
		}
		cardIndex = -1;
		for (int i = 0; i < list.Length; i++)
		{
			Rect card = new Rect(box.x + 8f + places[i].column * 318f, box.y + 46f + places[i].row * step, places[i].wide ? 624f : 306f, step - 10f);
			bool over = card.Contains(mouse);
			Box(card, over ? lit : Card, 0f);
			if (over)
			{
				Box(new Rect(card.x, card.y, 4f, card.height), Accent, 0f);
			}
			var (top, reading, _) = CardText(list[i]);
			// The star comes first, so a click on it does not also say the word.
			Rect keep = new Rect(card.xMax - 32f, card.y + 8f, 26f, 26f);
			bool kept = favorites.Contains(list[i].Chinese);
			if (GUI.Button(keep, GUIContent.none, GUIStyle.none))
			{
				ToggleFavorite(list[i]);
			}
			if (star && (kept || over))
			{
				Color tint = GUI.color;
				GUI.color = kept ? Color.white : new Color(1f, 1f, 1f, 0.35f);
				GUI.DrawTexture(new Rect(keep.x + 4f, keep.y + 4f, 18f, 18f), star, ScaleMode.ScaleToFit);
				GUI.color = tint;
			}
			Headline(new Rect(card.x + 14f, card.y + 7f, card.width - 48f, 24f), top, Fit(wheelTop, top, card.width - 48f), list[i].English);
			GUI.Label(new Rect(card.x + 14f, card.y + 32f, card.width - 28f, 17f), reading, Fit(wheelReading, reading, card.width - 28f));
			// Not repeated when the card already shows the English.
			if (top != list[i].English && !reading.StartsWith("EN "))
			{
				GUI.Label(new Rect(card.x + 14f, card.y + 50f, card.width - 28f, 17f), list[i].English, Fit(wheelEnglish, list[i].English, card.width - 28f));
			}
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
		if (cardIndex >= 0 && cardIndex < list.Length)
		{
			var (top, reading, rest) = CardText(list[cardIndex]);
			GUI.Label(new Rect(box.x + 12f, box.yMax - 108f, wide - 24f, 72f), top == reading ? $"{reading}\n{rest}" : $"{top}   {reading}\n{rest}", wheelDetail);
		}
		GUI.Label(new Rect(box.x + 12f, box.yMax - 30f, wide - 24f, 24f), Lang.T("Hold F2 · point at a topic · click a word to say it · F5 language"), wheelDetail);
		GUI.matrix = old;
	}
}
