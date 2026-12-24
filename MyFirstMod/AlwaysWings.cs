using HarmonyLib;
using UnityEngine;

namespace MyFirstMod;

// Keeps the game's own Tumble Wings out while you are on your feet.
// As host everyone sees them; as a guest only your screen does, because the host owns that state.
[HarmonyPatch]
public static class AlwaysWings
{
	private const string Saved = "MyFirstMod.AlwaysWings";

	private static Harmony harmony;

	// True while the mod, not the game, is showing the wings on this screen.
	private static bool forced;

	public static bool On = PlayerPrefs.GetInt(Saved, 0) == 1;

	public static void Set(bool on)
	{
		On = on;
		PlayerPrefs.SetInt(Saved, on ? 1 : 0);
	}

	public static void Load()
	{
		harmony = new Harmony("MyFirstMod.AlwaysWings");
		harmony.CreateClassProcessor(typeof(AlwaysWings)).Patch();
	}

	public static void Remove(PlayerAvatar me)
	{
		Release(me);
		harmony?.UnpatchSelf();
		harmony = null;
	}

	public static void Tick(PlayerAvatar me)
	{
		if (!me || SemiFunc.MenuLevel())
		{
			forced = false;
			return;
		}
		ItemUpgradePlayerTumbleWingsLogic wings = me.upgradeTumbleWingsLogic;
		// While tumbling the game runs the wings itself, including how long you can fly.
		if (!On || !wings || me.upgradeTumbleWings <= 0f || me.deadSet || me.isDisabled || me.isTumbling)
		{
			Release(me);
			return;
		}
		forced = true;
		// Showing the wings must not use up flying time.
		wings.tumbleWingTimer = 1f;
		if (SemiFunc.IsMasterClientOrSingleplayer())
		{
			me.OverrideTumbleWings(pink: false, 0.1f);
		}
		else
		{
			me.upgradeTumbleWingsVisualsActive = true;
		}
	}

	private static void Release(PlayerAvatar me)
	{
		if (forced && (bool)me && !SemiFunc.IsMasterClientOrSingleplayer())
		{
			me.upgradeTumbleWingsVisualsActive = false;
		}
		forced = false;
	}

	// The flapping sound would otherwise never stop.
	[HarmonyPrefix]
	[HarmonyPatch(typeof(ItemUpgradePlayerTumbleWingsLogic), "LoopSound")]
	private static bool Quiet(ItemUpgradePlayerTumbleWingsLogic __instance)
	{
		if (!forced || !__instance.playerAvatar || !__instance.playerAvatar.isLocal || __instance.soundWingsLoop == null || !__instance.soundWingsLoop.Source)
		{
			return true;
		}
		__instance.soundWingsLoop.PlayLoop(playing: false, 2f, 2f, 1f);
		return false;
	}
}
