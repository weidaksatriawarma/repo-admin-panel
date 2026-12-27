using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace MyFirstMod;

// The game's valuables have no names, so the one you look at or hold is named here.
public partial class AdminPanel
{
	private const float ItemReach = 6f;

	private static Dictionary<string, Phrase> items;

	private Phrase? item;

	private float nextLook;

	// The item whose price the game is showing right now.
	private static Phrase? priced;

	private static float pricedUntil;

	private static readonly HashSet<string> reported = new HashSet<string>();

	private static Harmony itemHarmony;

	private static void LoadItemNames()
	{
		itemHarmony = Harmony.CreateAndPatchAll(typeof(PriceLabel), "MyFirstMod.ItemNames");
	}

	private static void RemoveItemNames()
	{
		itemHarmony?.UnpatchSelf();
		itemHarmony = null;
	}

	private static Phrase? NameOf(Component thing)
	{
		// Valuables, or equipment such as guns and upgrades.
		Component valuable = thing ? thing.GetComponent<ValuableObject>() : null;
		if (!valuable && thing)
		{
			valuable = thing.GetComponent<ItemAttributes>();
		}
		if (!valuable)
		{
			return null;
		}
		LoadItems();
		string prefab = valuable.name.Replace("(Clone)", "").Trim();
		bool known = items.TryGetValue(prefab, out Phrase found);
		if (reported.Add(prefab))
		{
			Plugin.Logger.LogInfo($"Item {prefab}: {(known ? found.Chinese : "no name")}");
		}
		return known ? found : (Phrase?)null;
	}

	// Writes the name under the price the game shows on the item.
	private static class PriceLabel
	{
		[HarmonyPostfix]
		[HarmonyPatch(typeof(WorldSpaceUIValue), nameof(WorldSpaceUIValue.Show), typeof(PhysGrabObject), typeof(int), typeof(bool), typeof(Vector3))]
		private static void Named(WorldSpaceUIValue __instance, PhysGrabObject _grabObject, bool _cost)
		{
			// The game ignores a second item while one price is up.
			if (_cost || !Settings.ItemNames.Value || __instance.currentPhysGrabObject != _grabObject)
			{
				return;
			}
			Phrase? named = NameOf(_grabObject);
			if (named == null)
			{
				return;
			}
			priced = named;
			pricedUntil = Time.unscaledTime + 0.3f;
			var (top, reading, rest) = CardText(named.Value);
			TextMeshProUGUI text = __instance.text;
			// A game font without Chinese letters would show empty boxes.
			if (!text.font.HasCharacters(named.Value.Chinese, out _, searchFallbacks: true, tryAddCharacter: true))
			{
				top = named.Value.English;
				reading = named.Value.Indonesian;
				rest = "";
			}
			// The price is game text, which cannot hold the aksara picture: the Latin spelling is enough.
			if (top == reading)
			{
				reading = rest;
				rest = "";
			}
			text.text += $"\n<nobr><size=75%><color=#FFFFFF>{top}</color></size></nobr>\n<nobr><size=60%><color=#FFFFFF>{reading}</color></size></nobr>\n<nobr><size=50%><color=#C9CEDA>{rest}</color></size></nobr>";
		}
	}

	// items.txt: prefab name, Chinese, pinyin, English, Indonesian.
	private static void LoadItems()
	{
		if (items != null)
		{
			return;
		}
		// The game is not consistent with capitals, such as "Item Leaf blower".
		items = new Dictionary<string, Phrase>(System.StringComparer.OrdinalIgnoreCase);
		using Stream stream = typeof(AdminPanel).Assembly.GetManifestResourceStream("MyFirstMod.items.txt");
		if (stream == null)
		{
			return;
		}
		using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
		string line;
		while ((line = reader.ReadLine()) != null)
		{
			string[] parts = line.Split('\t');
			if (parts.Length == 5)
			{
				items[parts[0]] = new Phrase(parts[1], parts[2], parts[3], parts[4]);
			}
		}
	}

	private void UpdateItemName()
	{
		if (Time.unscaledTime < nextLook)
		{
			return;
		}
		nextLook = Time.unscaledTime + 0.1f;
		item = null;
		// A price on screen says which item it is, better than any guess.
		if (Settings.ItemNames.Value && Time.unscaledTime < pricedUntil)
		{
			item = priced;
			return;
		}
		PhysGrabber grabber = PhysGrabber.instance;
		if (!Settings.ItemNames.Value || !grabber || !grabber.playerCamera || SemiFunc.MenuLevel())
		{
			return;
		}
		if (grabber.grabbed && (bool)grabber.grabbedPhysGrabObject)
		{
			PhysGrabObject held = grabber.grabbedPhysGrabObject;
			// Doors and furniture can be pulled too.
			item = NameOf(held) ?? (IsPlayer(held) ? null : ThingNamed(held.transform));
			return;
		}
		Transform eye = grabber.playerCamera.transform;
		Collider seen = LookedAt(eye, out float distance);
		Component valuable = seen ? seen.GetComponentInParent<ValuableObject>() : null;
		if (!valuable && seen)
		{
			valuable = seen.GetComponentInParent<ItemAttributes>();
		}
		if (valuable)
		{
			item = NameOf(valuable);
			return;
		}
		ReadLevel();
		// Candles, plates and the like often have nothing solid, so go by what is drawn.
		item = SmallThingAhead(eye, distance);
		if (item != null)
		{
			return;
		}
		// Hanging bulbs have nothing solid to hit, so look for a lamp along the way first.
		if (LampAhead(eye, distance))
		{
			LoadThings();
			item = ThingWord("lamp");
			return;
		}
		if (seen)
		{
			item = ThingNamed(seen.transform);
		}
	}

	private static readonly RaycastHit[] hits = new RaycastHit[32];

	// The nearest solid thing straight ahead that is not a player.
	private static Collider LookedAt(Transform eye, out float distance)
	{
		distance = ItemReach;
		Collider nearest = null;
		int count = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, ItemReach, ~0, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < count; i++)
		{
			RaycastHit hit = hits[i];
			if (hit.distance < distance && !IsPlayer(hit.collider))
			{
				distance = hit.distance;
				nearest = hit.collider;
			}
		}
		return nearest;
	}

	private static bool IsPlayer(Component thing)
	{
		return thing.GetComponentInParent<PlayerAvatar>() || thing.GetComponentInParent<PlayerController>();
	}

	// things.txt: word in the object's name, Chinese, pinyin, English, Indonesian.
	private static List<(Regex word, Phrase name)> things;

	private static void LoadThings()
	{
		if (things != null)
		{
			return;
		}
		things = new List<(Regex, Phrase)>();
		using Stream stream = typeof(AdminPanel).Assembly.GetManifestResourceStream("MyFirstMod.things.txt");
		if (stream == null)
		{
			return;
		}
		using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
		string line;
		while ((line = reader.ReadLine()) != null)
		{
			string[] parts = line.Split('\t');
			if (parts.Length == 5)
			{
				things.Add((new Regex($@"(?<![a-z]){parts[0]}s?(?![a-z])", RegexOptions.IgnoreCase), new Phrase(parts[1], parts[2], parts[3], parts[4])));
			}
		}
	}

	// What in this level has a name and is found by its drawn shape, gathered once per level.
	private static readonly List<(MeshRenderer shape, Phrase name, bool sink)> shapes = new List<(MeshRenderer, Phrase, bool)>();

	private static PropLight[] lamps = new PropLight[0];

	private static LevelGenerator readLevel;

	private static void ReadLevel()
	{
		LevelGenerator level = LevelGenerator.Instance;
		if (!level || !level.Generated || level == readLevel)
		{
			return;
		}
		readLevel = level;
		LoadThings();
		shapes.Clear();
		lamps = UnityEngine.Object.FindObjectsByType<PropLight>(FindObjectsSortMode.None);
		foreach (MeshRenderer shape in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
		{
			Vector3 size = shape.bounds.extents;
			// Big shapes, such as walls, would swallow everything in front of them. Curtains, TVs and
			// sinks are big too, but have nothing solid where they are seen, so they are let through.
			bool big = size.x > 0.6f || size.y > 0.6f || size.z > 0.6f;
			string label = shape.name + "/" + (shape.transform.parent ? shape.transform.parent.name : "");
			bool sink = label.Contains("Bathroom Sink");
			if ((big && !sink && !label.Contains("Curtain/") && !label.EndsWith("Curtain") && !label.Contains("Curtain Closet") && !label.Contains("TV Broken")) ||
				(shape.sharedMaterial && shape.sharedMaterial.name.StartsWith("Dirt Finder")) || IsPlayer(shape))
			{
				continue;
			}
			Phrase? named = ThingNamed(shape.transform, note: false);
			// Walls, floors and ceilings are solid, so pointing at them already names them.
			if (named != null && named.Value.English != "wall" && named.Value.English != "floor" && named.Value.English != "ceiling")
			{
				shapes.Add((shape, named.Value, sink));
			}
		}
		Plugin.Logger.LogInfo($"Names ready for {shapes.Count} things in this level");
	}

	// The nearest small named thing the view passes through, up to whatever is solid behind it.
	private static Phrase? SmallThingAhead(Transform eye, float distance)
	{
		Ray view = new Ray(eye.position, eye.forward);
		Phrase? nearest = null;
		float best = distance + 0.3f;
		foreach (var (shape, name, sink) in shapes)
		{
			if (!shape || !shape.enabled)
			{
				continue;
			}
			Bounds bounds = shape.bounds;
			if (!bounds.IntersectRay(view, out float along) || along < 0.4f || along >= best)
			{
				continue;
			}
			// The mirror is part of the sink's model: the upper half of it.
			nearest = sink && view.GetPoint(Mathf.Max(along, distance)).y > bounds.center.y ? ThingWord("broken mirror") : name;
			best = along;
		}
		return nearest;
	}

	private static bool LampAhead(Transform eye, float distance)
	{
		foreach (PropLight lamp in lamps)
		{
			if (!lamp)
			{
				continue;
			}
			Vector3 to = lamp.transform.position - eye.position;
			float along = Vector3.Dot(to, eye.forward);
			// A little past the hit still counts: ceiling lamps sit close to their ceiling.
			if (along > 0.5f && along < distance + 0.3f && (to - eye.forward * along).magnitude < 0.3f)
			{
				return true;
			}
		}
		return false;
	}

	private static Phrase? ThingWord(string key)
	{
		foreach (var (word, found) in things)
		{
			if (word.IsMatch(key))
			{
				return found;
			}
		}
		return null;
	}

	// Furniture and fittings are named by the game's object names, such as "Bookshelf - Full 01".
	private static Phrase? ThingNamed(Transform thing, bool note = true)
	{
		LoadThings();
		Transform seenAt = thing;
		for (; thing; thing = thing.parent)
		{
			string name = thing.name;
			// Room and level names mention furniture too, so stop before them.
			if (name.StartsWith("Module -") || name.StartsWith("Level") || name.StartsWith("Start Room") || name.StartsWith("----"))
			{
				break;
			}
			// "Semi Box Collider" is a part of nearly everything, not a box.
			if (name.IndexOf("Collider", System.StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			foreach (var (word, found) in things)
			{
				if (word.IsMatch(name))
				{
					return found;
				}
			}
		}
		// Some doors are not called one. Whatever swings on a hinge and has no other name is a door.
		if (seenAt.GetComponentInParent<PhysGrabHinge>())
		{
			return ThingWord("door");
		}
		if (!note)
		{
			return null;
		}
		// Noted once in the log, so a missing word can be added to things.txt.
		string path = seenAt.parent ? seenAt.parent.name + "/" + seenAt.name : seenAt.name;
		if (seenAt.parent && seenAt.parent.parent)
		{
			path = seenAt.parent.parent.name + "/" + path;
		}
		if (reported.Count < 300 && reported.Add(path))
		{
			Plugin.Logger.LogInfo("No word for: " + path);
		}
		return null;
	}

	private static readonly Regex LanguageTag = new Regex("(EN|ID)  ");

	private void Flag(string name, Rect area)
	{
		Texture2D flag = IconPicture(name);
		if (flag)
		{
			GUI.DrawTexture(area, flag, ScaleMode.ScaleToFit);
		}
	}

	// The same line, with "EN" and "ID" drawn as their flags.
	private void FlaggedLine(Rect line, string words, GUIStyle style)
	{
		string[] parts = LanguageTag.Split(words);
		float x = line.x;
		for (int i = 0; i < parts.Length; i++)
		{
			// Odd parts are the language tags.
			if (i % 2 == 1)
			{
				Flag(parts[i] == "EN" ? "flag-en" : "flag-id", new Rect(x, line.y + 4f, 22f, 15f));
				x += 28f;
				continue;
			}
			string part = parts[i].Trim();
			if (part.Length == 0)
			{
				continue;
			}
			GUIContent content = new GUIContent(part);
			float width = style.CalcSize(content).x;
			GUI.Label(new Rect(x, line.y, width + 4f, line.height), content, style);
			x += width + 24f;
		}
	}

	private void DrawItemName()
	{
		if (item == null || open || cardsOpen || (Map.Instance && Map.Instance.Active) || (MenuManager.instance && (bool)MenuManager.instance.currentMenuPage))
		{
			return;
		}
		LearnStyles();
		var (top, reading, rest) = CardText(item.Value);
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		// The game writes held equipment's name and battery just above the hotbar, so stay above those.
		PhysGrabber grabber = PhysGrabber.instance;
		bool gear = grabber && grabber.grabbed && (bool)grabber.grabbedPhysGrabObject && (bool)grabber.grabbedPhysGrabObject.GetComponent<ItemAttributes>();
		Rect box = new Rect((float)Screen.width / scale / 2f - 220f, (float)Screen.height / scale - (gear ? 420f : 290f), 440f, 92f);
		if (subtitleTop > 0f)
		{
			box.y = Mathf.Min(box.y, subtitleTop / scale - box.height - 10f);
		}
		Box(box, new Color(0f, 0f, 0f, 0.4f), 0f);
		// A flag says which language leads.
		int target = Settings.Target.Value;
		float left = box.x + 16f;
		if (target < 3)
		{
			Flag(target == 0 ? "flag-zh" : target == 1 ? "flag-en" : "flag-id", new Rect(left, box.y + 13f, 28f, 19f));
			left += 36f;
		}
		Headline(new Rect(left, box.y + 6f, box.xMax - 16f - left, 32f), top, hanzi, item.Value.English);
		GUI.Label(new Rect(box.x + 16f, box.y + 40f, 408f, 22f), reading, pinyin);
		FlaggedLine(new Rect(box.x + 16f, box.y + 64f, 408f, 22f), rest, meaning);
		GUI.matrix = old;
	}
}
