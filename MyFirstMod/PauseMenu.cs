using UnityEngine;

namespace MyFirstMod;

// Pinyin, hanzi and English need more room than the pause menu's panel has.
public partial class AdminPanel
{
	// In the menu's own units; the screen is 720 wide and the robot starts at about 424.
	private const float ExtraWidth = 52f;

	private RectTransform pausePanel;

	private float panelRight;

	private void WidenPauseMenu()
	{
		MenuPageEsc page = MenuPageEsc.instance;
		if (!page)
		{
			return;
		}
		if (!pausePanel || pausePanel.parent != page.transform)
		{
			pausePanel = page.transform.Find("Panel") as RectTransform;
			if (!pausePanel)
			{
				return;
			}
			panelRight = pausePanel.offsetMax.x;
		}
		bool longer = Settings.GamePinyin.Value != Pinyin.Off && (SemiFunc.LocaleGetCode() ?? "").StartsWith("zh");
		float right = panelRight + (longer ? ExtraWidth : 0f);
		if (pausePanel.offsetMax.x != right)
		{
			pausePanel.offsetMax = new Vector2(right, pausePanel.offsetMax.y);
		}
	}

	private void RestorePauseMenu()
	{
		if (pausePanel)
		{
			pausePanel.offsetMax = new Vector2(panelRight, pausePanel.offsetMax.y);
		}
	}
}
