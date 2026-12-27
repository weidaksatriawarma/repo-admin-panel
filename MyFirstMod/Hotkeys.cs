using System.Collections.Generic;
using System.Text.RegularExpressions;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace MyFirstMod;

// The mod's shortcut keys, which the player can change on the About page.
public static class Hotkeys
{
	// In the order the About page lists them.
	public const int Panel = 0, Fly = 1, Status = 2, View = 3, Wheel = 4, Say = 5, Watch = 6, Stop = 7, Teleport = 8, Learn = 9, Hello = 10, Listen = 11, Again = 12, StopVoice = 13;

	private static readonly (string name, Key key)[] Defaults =
	{
		("Panel", Key.F8), ("Fly", Key.F4), ("StatusBoxes", Key.F6), ("View", Key.F7), ("WordWheel", Key.F2),
		("SayWord", Key.F1), ("Watch", Key.F9), ("StopFollowing", Key.F10), ("Teleport", Key.F3), ("LearnLanguage", Key.F5), ("SayHello", Key.Home), ("ListenForSubtitles", Key.L), ("ReplayVoice", Key.K), ("StopAiVoice", Key.End)
	};

	private static readonly ConfigEntry<Key>[] entries = new ConfigEntry<Key>[14];

	// A mouse button used in place of the key: 0 none, 3 the wheel, 4 and 5 the ones on the side.
	private static readonly ConfigEntry<int>[] mice = new ConfigEntry<int>[14];

	// The one waiting for a new key, or -1.
	public static int Waiting = -1;

	// A text field of the panel has the keyboard.
	public static bool Typing;

	// The key that was just chosen must not also do its job.
	private static int chosenFrame = -1;

	private static readonly Regex Named = new Regex(@"\bF(1[01]|[1-9])\b");

	private static readonly Dictionary<string, string> renamed = new Dictionary<string, string>();

	private static bool changed;

	private static readonly AccessTools.FieldRef<ChatManager, bool> chatting = AccessTools.FieldRefAccess<ChatManager, bool>("chatActive");

	public static void Bind(ConfigFile file)
	{
		for (int i = 0; i < Defaults.Length; i++)
		{
			entries[i] = file.Bind("Keys", Defaults[i].name, Defaults[i].key, "Shortcut key.");
			mice[i] = file.Bind("Keys", Defaults[i].name + "Mouse", 0, new ConfigDescription("Mouse button used instead of the key: 0 none, 3 middle, 4 side back, 5 side forward.", new AcceptableValueRange<int>(0, 5)));
		}
		Recheck();
	}

	public static string Name(int action)
	{
		int button = mice[action].Value;
		if (button > 0)
		{
			return button == 3 ? "Mouse 3" : "Mouse " + button;
		}
		return entries[action].Value.ToString().Replace("Digit", "").Replace("Numpad", "Num ");
	}

	public static bool Pressed(int action)
	{
		var key = Control(action);
		return key != null && key.wasPressedThisFrame;
	}

	public static bool Held(int action)
	{
		var key = Control(action);
		return key != null && key.isPressed;
	}

	private static ButtonControl Control(int action)
	{
		Keyboard keys = Keyboard.current;
		Key key = entries[action].Value;
		if (Waiting >= 0 || Typing || Time.frameCount == chosenFrame)
		{
			return null;
		}
		if (mice[action].Value > 0)
		{
			return MouseButton(mice[action].Value);
		}
		if (keys == null || key == Key.None)
		{
			return null;
		}
		// A letter typed into the chat is not a shortcut.
		if ((key < Key.F1 || key > Key.F12) && (bool)ChatManager.instance && chatting(ChatManager.instance))
		{
			return null;
		}
		return keys[key];
	}

	private static ButtonControl MouseButton(int button)
	{
		Mouse mouse = Mouse.current;
		return mouse == null ? null : button == 3 ? mouse.middleButton : button == 4 ? mouse.backButton : button == 5 ? mouse.forwardButton : null;
	}

	// Takes the next key or side button pressed. True once something was chosen.
	public static bool Capture()
	{
		Keyboard keys = Keyboard.current;
		if (Waiting < 0 || keys == null)
		{
			return false;
		}
		// Left and right are needed to play and to click here, so only the other three.
		for (int button = 3; button <= 5; button++)
		{
			if (MouseButton(button)?.wasPressedThisFrame != true)
			{
				continue;
			}
			for (int i = 0; i < mice.Length; i++)
			{
				if (mice[i].Value == button)
				{
					mice[i].Value = mice[Waiting].Value;
				}
			}
			mice[Waiting].Value = button;
			Recheck();
			Waiting = -1;
			chosenFrame = Time.frameCount;
			return true;
		}
		foreach (var control in keys.allKeys)
		{
			if (control == null || !control.wasPressedThisFrame)
			{
				continue;
			}
			Key key = control.keyCode;
			// The game cannot be played without these.
			if (key == Key.W || key == Key.A || key == Key.S || key == Key.D || key == Key.Space || key == Key.Enter)
			{
				continue;
			}
			if (key != Key.Escape)
			{
				// Two jobs on one key would both happen, so they swap.
				foreach (var other in entries)
				{
					if (other.Value == key)
					{
						other.Value = entries[Waiting].Value;
					}
				}
				entries[Waiting].Value = key;
				mice[Waiting].Value = 0;
				Recheck();
			}
			Waiting = -1;
			chosenFrame = Time.frameCount;
			return true;
		}
		return false;
	}

	public static void Reset()
	{
		for (int i = 0; i < Defaults.Length; i++)
		{
			entries[i].Value = Defaults[i].key;
			mice[i].Value = 0;
		}
		Waiting = -1;
		Recheck();
	}

	private static void Recheck()
	{
		changed = false;
		for (int i = 0; i < Defaults.Length; i++)
		{
			changed |= entries[i].Value != Defaults[i].key || mice[i].Value != 0;
		}
		renamed.Clear();
	}

	// Sentences are written with the usual keys; this puts in the ones chosen.
	public static string Rename(string text)
	{
		if (!changed || text == null || text.IndexOf('F') < 0)
		{
			return text;
		}
		if (!renamed.TryGetValue(text, out string said))
		{
			renamed[text] = said = Named.Replace(text, found =>
			{
				for (int i = 0; i < Defaults.Length; i++)
				{
					if (Defaults[i].key.ToString() == found.Value)
					{
						return Name(i);
					}
				}
				return found.Value;
			});
		}
		return said;
	}
}
