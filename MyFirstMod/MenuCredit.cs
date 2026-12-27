using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyFirstMod;

// The mod's credit on the game's main page and pause menu, drawn with the game's own font.
public partial class AdminPanel
{
	private const string Orange = "#FF9914";

	// The community, linked from the menus, the About page and the panel.
	private const string Discord = "https://discord.gg/6n8pZJzQEd";

	private const string WhatsApp = "https://wa.me/6285179755016";

	// WeChat finds people by phone number; it cannot search for an ID that starts with wxid_.
	private const string WeChatNumber = "+6285179755016";

	private bool weChatCopied;

	private GameObject creditCanvas;

	private RectTransform pointer;

	private Texture2D pointerPicture;

	// Where the game's own picture sits from the tip, once it has been copied.
	private Vector2 pointerOffset;

	private bool pointerCopied, pointerLogged;

	private RectTransform creditRoot, creditBox;

	private TextMeshProUGUI companyLink, profileLink, discordLink;

	private float nextWords;

	// The language of the credit and the rest of the mod, changed right here.
	private readonly TextMeshProUGUI[] languageNames = new TextMeshProUGUI[3];

	private readonly Rect[] languageAreas = new Rect[3];

	private Rect companyCode, profileCode;

	private TextMeshProUGUI creditTitle, tagline, companyCaption, profileCaption, madeIn;

	// In the player's own language, or English if the game's font lacks its letters.
	private string Said(string english)
	{
		string words = Lang.T(english);
		return creditTitle.font.HasCharacters(words, out _, searchFallbacks: true, tryAddCharacter: true) ? words : english;
	}

	private static void Show(TextMeshProUGUI text, string words)
	{
		if (text.text != words)
		{
			text.text = words;
		}
	}

	// Where the links are, in the same 1080-high units as the box.
	private Rect companyArea, profileArea, discordArea;

	private static float CreditScale => (float)Screen.height / 1080f;

	// Called every frame: shows the box only on the two menu pages that have room for it.
	private void UpdateMenuCredit()
	{
		MenuManager menu = MenuManager.instance;
		bool there = !open && menu && (bool)menu.currentMenuPage;
		bool main = there && menu.currentMenuPageIndex == MenuPageIndex.Main && SemiFunc.MenuLevel();
		bool paused = there && menu.currentMenuPageIndex == MenuPageIndex.Escape;
		if (!main && !paused)
		{
			if (creditCanvas)
			{
				creditCanvas.SetActive(false);
			}
			return;
		}
		if (!creditCanvas && !BuildMenuCredit(menu.currentMenuPage))
		{
			return;
		}
		bool shownNow = !creditCanvas.activeSelf;
		creditCanvas.SetActive(true);
		float scale = CreditScale;
		float width = (float)Screen.width / scale;
		// Above the "new video" box on the main page; in the empty top corner when paused.
		Vector2 corner = paused ? new Vector2(width - 490f, 40f) : new Vector2(width - 518f, 120f);
		creditRoot.localScale = new Vector3(scale, scale, 1f);
		creditBox.anchoredPosition = new Vector2(corner.x, -corner.y);
		ShowPointer(new Rect(corner.x, corner.y, 460f, 530f), scale);
		companyCode = new Rect(corner.x + 37f, corner.y + 160f, 160f, 160f);
		profileCode = new Rect(corner.x + 263f, corner.y + 160f, 160f, 160f);
		// The words only change with the language, so twice a second is plenty.
		if (!shownNow && Time.unscaledTime < nextWords)
		{
			return;
		}
		nextWords = Time.unscaledTime + 0.5f;
		companyArea = new Rect(corner.x + 22f, corner.y + 356f, 416f, 40f);
		profileArea = new Rect(corner.x + 22f, corner.y + 399f, 416f, 40f);
		discordArea = new Rect(corner.x + 22f, corner.y + 442f, 416f, 40f);
		for (int i = 0; i < languageNames.Length; i++)
		{
			languageAreas[i] = new Rect(corner.x + 268f + i * 58f, corner.y + 70f, 54f, 34f);
			string name = i == 2 && !creditTitle.font.HasCharacters(Lang.Names[i], out _, searchFallbacks: true, tryAddCharacter: true) ? "ZH" : Lang.Names[i];
			Show(languageNames[i], i == Lang.Current ? $"<color={Orange}><u>{name}</u></color>" : name);
		}
		Show(creditTitle, Said("MOD BY WEIDA"));
		Show(madeIn, Said("Made in Bali, Indonesia"));
		Show(tagline, Said("Learn languages while you play · F8"));
		Show(companyCaption, Said("SCAN: COMPANY"));
		Show(profileCaption, Said("SCAN: PROFILE"));
	}

	private bool BuildMenuCredit(MenuPage page)
	{
		TMP_Text sample = page.GetComponentInChildren<TMP_Text>();
		if (!sample)
		{
			return false;
		}
		creditCanvas = new GameObject("Mod credit", typeof(Canvas));
		Canvas canvas = creditCanvas.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 100;
		creditRoot = Area(creditCanvas.transform, 0f, 0f, 1f, 1f);
		creditBox = Area(creditRoot, 0f, 0f, 460f, 530f);
		Fill(creditBox, 0f, 0f, 460f, 530f, new Color(0f, 0f, 0f, 0.4f));
		TMP_FontAsset font = sample.font;
		Words(font, 8f, 62f, 62f, $"<color={Orange}>DEWATA LINGO</color> <size=55%>BETA</size>");
		creditTitle = Words(font, 70f, 36f, 36f, "");
		for (int i = 0; i < languageNames.Length; i++)
		{
			languageNames[i] = Words(font, 70f, 34f, 28f, "");
			languageNames[i].rectTransform.anchoredPosition = new Vector2(268f + i * 58f, -70f);
			languageNames[i].rectTransform.sizeDelta = new Vector2(54f, 34f);
			languageNames[i].alignment = TextAlignmentOptions.Center;
		}
		creditTitle.rectTransform.sizeDelta = new Vector2(240f, 36f);
		tagline = Words(font, 106f, 28f, 26f, "");
		Words(font, 134f, 22f, 22f, "PT DEWATA ARTIFICIAL INTELLIGENCE  ·  OPEN SOURCE");
		// Scan with a phone to reach the company or the maker, for help and updates.
		qr = qr ? qr : LoadCode("MyFirstMod.qr.png");
		personalQr = personalQr ? personalQr : LoadCode("MyFirstMod.qr-personal.png");
		companyCaption = Code(qr, 37f);
		profileCaption = Code(personalQr, 263f);
		companyLink = Words(font, 356f, 40f, 34f, "");
		profileLink = Words(font, 399f, 40f, 34f, "");
		discordLink = Words(font, 442f, 40f, 34f, "");
		RawImage flag = Area(creditBox, 22f, 490f, 40f, 27f).gameObject.AddComponent<RawImage>();
		flag.texture = IconPicture("flag-id");
		flag.raycastTarget = false;
		madeIn = Words(font, 488f, 32f, 28f, "");
		madeIn.rectTransform.anchoredPosition = new Vector2(74f, -488f);
		madeIn.rectTransform.sizeDelta = new Vector2(364f, 32f);
		// Made last, so it is drawn over everything else in the box.
		pointer = Area(creditRoot, 0f, 0f, CursorSize, CursorSize);
		RawImage arrow = pointer.gameObject.AddComponent<RawImage>();
		arrow.texture = pointerPicture = pointerPicture ? pointerPicture : Arrow();
		arrow.raycastTarget = false;
		pointerOffset = Vector2.zero;
		pointerCopied = false;
		return true;
	}

	// The game draws its cursor under any overlay, so over the box a copy is drawn on top.
	private void ShowPointer(Rect box, float scale)
	{
		var mouse = UnityEngine.InputSystem.Mouse.current;
		Vector2 at = Vector2.zero;
		if (mouse != null)
		{
			Vector2 screen = mouse.position.ReadValue();
			at = new Vector2(screen.x, Screen.height - screen.y) / scale;
		}
		bool over = mouse != null && Cursor.lockState != CursorLockMode.Locked && box.Contains(at);
		pointer.gameObject.SetActive(over);
		if (over)
		{
			CopyCursor();
			// Only one arrow: the game's would show through the box beside the copy.
			if (pointerCopied && MenuCursor.instance)
			{
				MenuCursor.instance.OverrideHide();
			}
			pointer.anchoredPosition = new Vector2(at.x, -at.y) + pointerOffset;
		}
	}

	// The game's own cursor picture, at the size it is on screen. The drawn one stays if the
	// game's cannot be read.
	private void CopyCursor()
	{
		MenuCursor cursor = MenuCursor.instance;
		// It grows from nothing when shown, and cannot be measured until it is full size.
		if (pointerCopied || !cursor || cursor.transform.localScale.x < 0.99f)
		{
			return;
		}
		Graphic picture = cursor.GetComponentInChildren<Graphic>();
		if (!pointerLogged)
		{
			pointerLogged = true;
			Plugin.Logger.LogInfo("Menu cursor parts: " + string.Join(", ", cursor.GetComponentsInChildren<Component>(true).Select(part => $"{part.name}:{part.GetType().Name}")));
		}
		pointerCopied = true;
		Texture texture = picture is Image image && image.sprite ? image.sprite.texture : picture is RawImage raw ? raw.texture : null;
		if (!texture || !HUDCanvas.instance || !RenderTextureMain.instance)
		{
			return;
		}
		RectTransform from = picture.rectTransform;
		// The same size as on screen: the game's menus are a picture stretched over it.
		var corners = new Vector3[4];
		RenderTextureMain.instance.overlayRawImage.rectTransform.GetWorldCorners(corners);
		float k = (corners[2].y - corners[0].y) / HUDCanvas.instance.rect.rect.height / CreditScale;
		RawImage mine = pointer.GetComponent<RawImage>();
		mine.texture = texture;
		mine.color = picture.color;
		if (picture is RawImage whole)
		{
			mine.uvRect = whole.uvRect;
		}
		if (picture is Image part)
		{
			Rect cut = part.sprite.textureRect;
			mine.uvRect = new Rect(cut.x / texture.width, cut.y / texture.height, cut.width / texture.width, cut.height / texture.height);
		}
		pointer.pivot = from.pivot;
		// Measured from the corners, which includes any shrinking the game applies to the picture.
		var drawn = new Vector3[4];
		from.GetWorldCorners(drawn);
		for (int i = 0; i < 4; i++)
		{
			drawn[i] = cursor.transform.InverseTransformPoint(drawn[i]);
		}
		pointer.sizeDelta = new Vector2(Vector3.Distance(drawn[0], drawn[3]), Vector3.Distance(drawn[0], drawn[1])) * k;
		Plugin.Logger.LogInfo($"Menu cursor copied: rect {from.rect.size}, scale {from.localScale}, ratio {k:0.000}, shown at {pointer.sizeDelta} of 1080.");
		pointer.localRotation = Quaternion.Inverse(cursor.transform.rotation) * from.rotation;
		pointerOffset = (Vector2)cursor.transform.InverseTransformPoint(from.position) * k;
	}

	private const float CursorSize = 50f;

	// An orange arrow like the game's, its tip in the top left corner.
	private static Texture2D Arrow()
	{
		const int size = 64;
		Vector2[] corners = { new Vector2(1f, 1f), new Vector2(63f, 27f), new Vector2(34f, 35f), new Vector2(25f, 63f) };
		bool Inside(Vector2 p)
		{
			bool inside = false;
			for (int i = 0, j = corners.Length - 1; i < corners.Length; j = i++)
			{
				Vector2 a = corners[i], b = corners[j];
				if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
				{
					inside = !inside;
				}
			}
			return inside;
		}
		float Edge(Vector2 p)
		{
			float nearest = float.MaxValue;
			for (int i = 0, j = corners.Length - 1; i < corners.Length; j = i++)
			{
				Vector2 a = corners[i], line = corners[j] - a;
				nearest = Mathf.Min(nearest, Vector2.Distance(p, a + line * Mathf.Clamp01(Vector2.Dot(p - a, line) / line.sqrMagnitude)));
			}
			return nearest;
		}
		var picture = new Texture2D(size, size, TextureFormat.RGBA32, mipChain: false);
		for (int x = 0; x < size; x++)
		{
			for (int y = 0; y < size; y++)
			{
				var p = new Vector2(x + 0.5f, y + 0.5f);
				float edge = Edge(p);
				bool inside = Inside(p);
				Color colour = edge < 3f ? new Color(0.62f, 0.32f, 0.02f) : new Color(1f, 0.6f, 0.08f);
				// Softened along the outline.
				colour.a = inside ? 1f : Mathf.Clamp01(1f - edge);
				// A texture starts at its bottom row.
				picture.SetPixel(x, size - 1 - y, colour);
			}
		}
		picture.Apply();
		return picture;
	}

	// A rectangle placed from its parent's top left corner.
	private static RectTransform Area(Transform parent, float x, float y, float width, float height)
	{
		RectTransform area = new GameObject("Part", typeof(RectTransform)).GetComponent<RectTransform>();
		area.SetParent(parent, worldPositionStays: false);
		area.anchorMin = area.anchorMax = area.pivot = new Vector2(0f, 1f);
		area.anchoredPosition = new Vector2(x, -y);
		area.sizeDelta = new Vector2(width, height);
		return area;
	}

	private static void Fill(Transform parent, float x, float y, float width, float height, Color color)
	{
		Image image = Area(parent, x, y, width, height).gameObject.AddComponent<Image>();
		image.color = color;
		image.raycastTarget = false;
	}

	private TextMeshProUGUI Words(TMP_FontAsset font, float y, float height, float size, string words)
	{
		TextMeshProUGUI text = Area(creditBox, 22f, y, 416f, height).gameObject.AddComponent<TextMeshProUGUI>();
		text.font = font;
		text.enableAutoSizing = true;
		text.fontSizeMin = 12f;
		text.fontSizeMax = size;
		text.alignment = TextAlignmentOptions.MidlineLeft;
		text.raycastTarget = false;
		text.text = words;
		return text;
	}

	private TextMeshProUGUI Code(Texture2D code, float x)
	{
		RawImage image = Area(creditBox, x, 160f, 160f, 160f).gameObject.AddComponent<RawImage>();
		image.texture = code;
		image.raycastTarget = false;
		TextMeshProUGUI text = Words(creditTitle.font, 322f, 28f, 26f, "");
		text.rectTransform.anchoredPosition = new Vector2(x, -322f);
		text.rectTransform.sizeDelta = new Vector2(160f, 28f);
		text.alignment = TextAlignmentOptions.Center;
		return text;
	}

	// The links are pictures on the game's side, so the clicking is done here.
	private void DrawMenuCredit()
	{
		if (!creditCanvas || !creditCanvas.activeSelf)
		{
			return;
		}
		Matrix4x4 old = GUI.matrix;
		GUI.matrix = Matrix4x4.Scale(new Vector3(CreditScale, CreditScale, 1f));
		if (GUI.Button(companyCode, GUIContent.none, GUIStyle.none))
		{
			OpenSite(Site);
		}
		if (GUI.Button(profileCode, GUIContent.none, GUIStyle.none))
		{
			OpenSite(Personal);
		}
		for (int i = 0; i < languageAreas.Length; i++)
		{
			if (GUI.Button(languageAreas[i], GUIContent.none, GUIStyle.none))
			{
				Lang.Current = i;
				nextWords = 0f;
			}
		}
		CreditLink(companyArea, companyLink, Said("COMPANY:"), "DEWATATECH.COM", Site);
		CreditLink(profileArea, profileLink, Said("PROFILE:"), "AGUNGWEIDA.COM", Personal);
		// Not the address: invite codes mind capitals, and the game writes everything in capitals.
		CreditLink(discordArea, discordLink, "DISCORD:", Said("FEEDBACK & COMMUNITY"), Discord);
		GUI.matrix = old;
	}

	private void CreditLink(Rect area, TextMeshProUGUI text, string what, string address, string url)
	{
		string colour = area.Contains(Event.current.mousePosition) ? Orange : "#FFFFFF";
		string words = $"<color={Orange}>{what}</color> <color={colour}><u>{address}</u></color>";
		if (text.text != words)
		{
			text.text = words;
		}
		if (GUI.Button(area, GUIContent.none, GUIStyle.none))
		{
			OpenSite(url);
		}
	}

	// The credit is already in the right language, so the pinyin must leave it alone.
	public static bool IsCredit(TMP_Text text)
	{
		return text.transform.root.name == "Mod credit" || (bool)text.GetComponent<WorldSpaceUIValue>()
			// The shop list on the map screen has narrow columns: it stays in the game's own hanzi.
			|| (bool)text.GetComponentInParent<MapShopScreen>();
	}

	private void RemoveMenuCredit()
	{
		if (creditCanvas)
		{
			Destroy(creditCanvas);
		}
	}
}
