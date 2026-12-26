using System.Collections.Generic;
using UnityEngine;

namespace MyFirstMod;

// Aksara Bali is shown as pictures drawn ahead of time (tools/aksara.py): the game cannot arrange the script.
public partial class AdminPanel
{
	private const int AksaraTarget = 4;

	private static readonly Dictionary<int, Texture2D> aksara = new Dictionary<int, Texture2D>();

	// The first line of a card: the aksara picture when that is being learnt, otherwise the text.
	private static void Headline(Rect area, string text, GUIStyle style, string english)
	{
		Texture2D picture = Settings.Target.Value == AksaraTarget ? AksaraPicture(english) : null;
		if (!picture)
		{
			GUI.Label(area, text, style);
			return;
		}
		// The picture has room above and below the letters, so it may be a little taller than the line.
		float height = area.height + 10f;
		float width = height * picture.width / picture.height;
		if (width > area.width)
		{
			height *= area.width / width;
			width = area.width;
		}
		GUI.DrawTexture(new Rect(area.x, area.center.y - height / 2f, width, height), picture, ScaleMode.StretchToFill);
	}

	private static Texture2D AksaraPicture(string english)
	{
		if (Balinese(english) == null || !balineseLines.TryGetValue(english, out int line))
		{
			return null;
		}
		if (!aksara.TryGetValue(line, out Texture2D picture))
		{
			picture = aksara[line] = LoadPicture($"MyFirstMod.aksara.{line}.png");
		}
		return picture;
	}

	private static void RemoveAksara()
	{
		foreach (Texture2D picture in aksara.Values)
		{
			if (picture)
			{
				Object.Destroy(picture);
			}
		}
		aksara.Clear();
	}
}
