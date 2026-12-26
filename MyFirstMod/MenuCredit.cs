using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyFirstMod;

// The mod's credit on the game's main page and pause menu, drawn with the game's own font.
public partial class AdminPanel
{
	private const string Orange = "#FF9914";

	private GameObject creditCanvas;

	private RectTransform creditRoot, creditBox;

	private TextMeshProUGUI companyLink, profileLink;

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
	private Rect companyArea, profileArea;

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
		creditCanvas.SetActive(true);
		float scale = CreditScale;
		float width = (float)Screen.width / scale;
		// Above the "new video" box on the main page; in the empty top corner when paused.
		Vector2 corner = paused ? new Vector2(width - 400f, 40f) : new Vector2(width - 518f, 270f);
		creditRoot.localScale = new Vector3(scale, scale, 1f);
		creditBox.anchoredPosition = new Vector2(corner.x, -corner.y);
		companyCode = new Rect(corner.x + 22f, corner.y + 160f, 150f, 150f);
		profileCode = new Rect(corner.x + 198f, corner.y + 160f, 150f, 150f);
		Show(creditTitle, Said("MOD BY WEIDA"));
		Show(madeIn, Said("Made in Bali, Indonesia"));
		Show(tagline, Said("Learn languages while you play · F8"));
		Show(companyCaption, Said("SCAN: COMPANY"));
		Show(profileCaption, Said("SCAN: PROFILE"));
		companyArea = new Rect(corner.x + 22f, corner.y + 346f, 340f, 40f);
		profileArea = new Rect(corner.x + 22f, corner.y + 390f, 340f, 40f);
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
		creditBox = Area(creditRoot, 0f, 0f, 370f, 486f);
		Fill(creditBox, 0f, 0f, 370f, 486f, new Color(0.05f, 0.05f, 0.05f, 0.85f));
		Fill(creditBox, 0f, 0f, 5f, 486f, new Color(1f, 0.6f, 0.08f));
		TMP_FontAsset font = sample.font;
		Words(font, 8f, 62f, 62f, $"<color={Orange}>DEWATA LINGO</color>");
		creditTitle = Words(font, 70f, 36f, 36f, "");
		tagline = Words(font, 106f, 28f, 26f, "");
		Words(font, 134f, 22f, 22f, "PT DEWATA ARTIFICIAL INTELLIGENCE");
		// Scan with a phone to reach the company or the maker, for help and updates.
		qr = qr ? qr : LoadCode("MyFirstMod.qr.png");
		personalQr = personalQr ? personalQr : LoadCode("MyFirstMod.qr-personal.png");
		companyCaption = Code(qr, 22f);
		profileCaption = Code(personalQr, 198f);
		companyLink = Words(font, 346f, 40f, 34f, "");
		profileLink = Words(font, 390f, 40f, 34f, "");
		RawImage flag = Area(creditBox, 22f, 442f, 40f, 27f).gameObject.AddComponent<RawImage>();
		flag.texture = IconPicture("flag-id");
		flag.raycastTarget = false;
		madeIn = Words(font, 440f, 32f, 28f, "");
		madeIn.rectTransform.anchoredPosition = new Vector2(74f, -440f);
		madeIn.rectTransform.sizeDelta = new Vector2(288f, 32f);
		return true;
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
		TextMeshProUGUI text = Area(creditBox, 22f, y, 340f, height).gameObject.AddComponent<TextMeshProUGUI>();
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
		RawImage image = Area(creditBox, x, 160f, 150f, 150f).gameObject.AddComponent<RawImage>();
		image.texture = code;
		image.raycastTarget = false;
		TextMeshProUGUI text = Words(creditTitle.font, 312f, 28f, 26f, "");
		text.rectTransform.anchoredPosition = new Vector2(x, -312f);
		text.rectTransform.sizeDelta = new Vector2(150f, 28f);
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
		CreditLink(companyArea, companyLink, Said("COMPANY:"), "DEWATATECH.COM", Site);
		CreditLink(profileArea, profileLink, Said("PROFILE:"), "AGUNGWEIDA.COM", Personal);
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
		return text.transform.root.name == "Mod credit" || (bool)text.GetComponent<WorldSpaceUIValue>();
	}

	private void RemoveMenuCredit()
	{
		if (creditCanvas)
		{
			Destroy(creditCanvas);
		}
	}
}
