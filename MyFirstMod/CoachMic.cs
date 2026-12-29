using System;
using System.Runtime.InteropServices;
using HarmonyLib;

namespace MyFirstMod;

// While the player asks the Dewata Lingo desktop app how to say something, the game stops sending
// their voice, so the others do not hear the question. The app holds a named Windows event for as
// long as it records; Windows drops it if the app closes, so the microphone cannot stay stuck off.
[HarmonyPatch]
public static class CoachMic
{
	private const string Recording = "Local\\DewataLingo.CoachMic"; // made by the app
	private const string Present = "Local\\DewataLingo.RepoMod"; // tells the app it will be heard
	private const string Listening = "Local\\DewataLingo.Listening"; // made by the app
	private const uint Synchronize = 0x00100000;

	private static Harmony harmony;

	private static IntPtr present;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr OpenEvent(uint access, bool inherit, string name);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr CreateEvent(IntPtr security, bool manualReset, bool initialState, string name);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(IntPtr handle);

	public static void Load()
	{
		harmony = new Harmony("MyFirstMod.CoachMic");
		harmony.CreateClassProcessor(typeof(CoachMic)).Patch();
		present = CreateEvent(IntPtr.Zero, true, false, Present);
	}

	public static void Remove()
	{
		harmony?.UnpatchSelf();
		harmony = null;
		if (present != IntPtr.Zero)
		{
			CloseHandle(present);
			present = IntPtr.Zero;
		}
	}

	// While the desktop app listens it shows the subtitles, so the mod does not send the same voices too.
	public static bool AppIsListening() => Exists(Listening);

	private static bool AppIsRecording() => Exists(Recording);

	private static bool Exists(string name)
	{
		IntPtr handle = OpenEvent(Synchronize, false, name);
		if (handle == IntPtr.Zero)
		{
			return false;
		}
		CloseHandle(handle);
		return true;
	}

	// The game decides here whether to transmit. With the microphone reported as off for this one
	// call, it decides not to, and its own mute setting is left as the player had it.
	[HarmonyPrefix]
	[HarmonyPatch(typeof(PlayerVoiceChat), "TransmitEnabledTick")]
	private static void Before(PlayerVoiceChat __instance, out bool __state)
	{
		__state = __instance.microphoneEnabled;
		if (__state && __instance.MicrophoneOwnerIsLocal() && AppIsRecording())
		{
			__instance.microphoneEnabled = false;
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(PlayerVoiceChat), "TransmitEnabledTick")]
	private static void After(PlayerVoiceChat __instance, bool __state)
	{
		__instance.microphoneEnabled = __state;
	}
}
