using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

namespace MyFirstMod;

// A small always-on-top window that keeps your friend in view while you work elsewhere.
public static class WatchMode
{
	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

	[DllImport("user32.dll")]
	private static extern bool MessageBeep(uint type);

	private const uint NoSize = 0x1, NoMove = 0x2, NoActivate = 0x10;

	private const int Width = 640, Height = 360;

	private static int oldWidth, oldHeight;

	private static FullScreenMode oldMode;

	private static bool oldMute;

	private static float placeUntil, nextPlace, nextLimit, nextBeep;

	private static int lastHealth;

	private static bool wasDead, buddyWasDead, wasInGame;

	public static bool On { get; private set; }

	public static void Start()
	{
		if (On)
		{
			return;
		}
		On = true;
		oldWidth = Screen.width;
		oldHeight = Screen.height;
		oldMode = Screen.fullScreenMode;
		oldMute = DataDirector.instance.toggleMute;
		Application.runInBackground = true;
		Screen.SetResolution(Width, Height, FullScreenMode.Windowed);
		// Unity resizes a few frames later, so the window is placed after that.
		placeUntil = Time.unscaledTime + 2f;
		nextPlace = Time.unscaledTime + 0.5f;
		lastHealth = 0;
		wasDead = buddyWasDead = wasInGame = false;
		Plugin.Logger.LogInfo("Watch mode on.");
	}

	public static void Stop()
	{
		if (!On)
		{
			return;
		}
		On = false;
		SetWindowPos(Window(), new IntPtr(-2), 0, 0, 0, 0, NoSize | NoMove | NoActivate);
		Screen.SetResolution(oldWidth, oldHeight, oldMode);
		if ((bool)DataDirector.instance)
		{
			DataDirector.instance.toggleMute = oldMute;
		}
		if ((bool)GraphicsManager.instance)
		{
			GraphicsManager.instance.UpdateMaxFPS();
			GraphicsManager.instance.UpdateVsync();
		}
		Plugin.Logger.LogInfo("Watch mode off.");
	}

	private static IntPtr Window()
	{
		using Process process = Process.GetCurrentProcess();
		return process.MainWindowHandle;
	}

	public static void Tick(PlayerAvatar me, PlayerAvatar buddy)
	{
		if (!On)
		{
			return;
		}
		float now = Time.unscaledTime;
		if (now < placeUntil && now >= nextPlace)
		{
			nextPlace = now + 0.5f;
			// Bottom right corner, above the taskbar, kept on top of other windows.
			SetWindowPos(Window(), new IntPtr(-1), Display.main.systemWidth - Width - 20, Display.main.systemHeight - Height - 100, 0, 0, NoSize | NoActivate);
		}
		if (now >= nextLimit)
		{
			nextLimit = now + 1f;
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = 30;
		}
		if ((bool)DataDirector.instance)
		{
			DataDirector.instance.toggleMute = true;
		}
		Alerts(me, buddy);
	}

	private static void Alerts(PlayerAvatar me, PlayerAvatar buddy)
	{
		bool inGame = (bool)me && !SemiFunc.MenuLevel();
		if (!inGame)
		{
			// Back in the menu means you were disconnected or the game ended.
			if (wasInGame && SemiFunc.MenuLevel())
			{
				Beep("Left the game.");
				wasInGame = false;
			}
			lastHealth = 0;
			return;
		}
		wasInGame = true;
		int health = me.playerHealth.health;
		if (me.deadSet && !wasDead)
		{
			Beep("You died.");
		}
		else if (!me.deadSet && lastHealth - health >= 20)
		{
			Beep("You are taking damage.");
		}
		if ((bool)buddy && buddy.deadSet && !buddyWasDead)
		{
			Beep(buddy.playerName + " died.");
		}
		wasDead = me.deadSet;
		buddyWasDead = (bool)buddy && buddy.deadSet;
		lastHealth = health;
	}

	private static void Beep(string why)
	{
		if (Time.unscaledTime < nextBeep)
		{
			return;
		}
		nextBeep = Time.unscaledTime + 3f;
		MessageBeep(0x30);
		Plugin.Logger.LogInfo("Watch mode alert: " + why);
	}
}
