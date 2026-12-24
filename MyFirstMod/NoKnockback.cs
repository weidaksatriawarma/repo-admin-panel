using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace MyFirstMod;

[HarmonyPatch]
public static class NoKnockback
{
	private const string Saved = "MyFirstMod.NoKnockback";

	private static Harmony harmony;

	private static float nextCartCheck;

	private static float nextPlayerCheck;

	private static float nextGetUp;

	public static bool Enabled { get; private set; }

	[HarmonyPrefix]
	[HarmonyPatch(typeof(PlayerController), "ForceImpulse")]
	private static bool BlockPush()
	{
		return !Enabled;
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(PlayerTumble), "TumbleRequest")]
	private static bool BlockKnockDown(PlayerTumble __instance, bool _isTumbling, bool _playerInput)
	{
		return !Enabled || !_isTumbling || _playerInput || !__instance.playerAvatar || !__instance.playerAvatar.isLocal;
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(HurtCollider), "PlayerHurt")]
	private static bool BlockCartHit(HurtCollider __instance, PlayerAvatar _player)
	{
		if (!Enabled || !_player || !_player.isLocal)
		{
			return true;
		}
		// Another player's limp body, for example someone riding as a backpack.
		PlayerAvatar thrower = __instance.playerCausingHurtOverride;
		if ((bool)thrower && thrower != _player && (bool)thrower.tumble && thrower.tumble.hurtCollider == __instance)
		{
			return false;
		}
		if (!__instance.GetComponentInParent<PhysGrabCart>(includeInactive: true))
		{
			return true;
		}
		Plugin.Logger.LogInfo("Blocked a cart hit.");
		return false;
	}

	public static void Load()
	{
		Apply(PlayerPrefs.GetInt("MyFirstMod.NoKnockback", 0) == 1);
	}

	public static void Set(bool on)
	{
		PlayerPrefs.SetInt("MyFirstMod.NoKnockback", on ? 1 : 0);
		Apply(on);
		Plugin.Logger.LogInfo($"No knockback: {on}");
	}

	private static void Apply(bool on)
	{
		Enabled = on;
		if (on && harmony == null)
		{
			harmony = new Harmony("MyFirstMod.NoKnockback");
			harmony.CreateClassProcessor(typeof(NoKnockback)).Patch();
		}
		if (!on)
		{
			SetCartCollision(collide: true);
			SetPlayerCollision(collide: true);
		}
		nextCartCheck = 0f;
	}

	public static void Tick(PlayerAvatar me)
	{
		if (Enabled)
		{
			if (Time.time >= nextCartCheck)
			{
				nextCartCheck = Time.time + 1f;
				SetCartCollision(collide: false);
			}
			// Checked often: the game forgets ignored collisions when a body is switched off and on.
			if (Time.time >= nextPlayerCheck)
			{
				nextPlayerCheck = Time.time + 0.25f;
				SetPlayerCollision(collide: false);
			}
			if ((bool)me && (bool)me.tumble && me.tumble.isTumbling && !me.tumble.isPlayerInputTriggered && Time.time >= nextGetUp)
			{
				nextGetUp = Time.time + 0.2f;
				me.tumble.TumbleRequest(_isTumbling: false, _playerInput: true);
			}
		}
	}

	private static void SetCartCollision(bool collide)
	{
		PlayerController instance = PlayerController.instance;
		if (!instance || !instance.rb)
		{
			return;
		}
		Collider[] componentsInChildren = instance.rb.GetComponentsInChildren<Collider>(includeInactive: true);
		PhysGrabCart[] array = Object.FindObjectsByType<PhysGrabCart>(FindObjectsSortMode.None);
		foreach (PhysGrabCart physGrabCart in array)
		{
			Collider[] componentsInChildren2 = physGrabCart.GetComponentsInChildren<Collider>(includeInactive: true);
			foreach (Collider collider in componentsInChildren2)
			{
				Collider[] array2 = componentsInChildren;
				foreach (Collider collider2 in array2)
				{
					Physics.IgnoreCollision(collider2, collider, !collide);
				}
				if ((bool)instance.col)
				{
					Physics.IgnoreCollision(instance.col, collider, !collide);
				}
			}
		}
	}

	// Other players' limp bodies, such as a backpack rider, would otherwise shove you around.
	private static void SetPlayerCollision(bool collide)
	{
		PlayerController instance = PlayerController.instance;
		if (!instance || !instance.rb || SemiFunc.MenuLevel())
		{
			return;
		}
		List<Collider> mine = instance.rb.GetComponentsInChildren<Collider>(includeInactive: true).ToList();
		if ((bool)instance.col)
		{
			mine.Add(instance.col);
		}
		foreach (PlayerAvatar player in SemiFunc.PlayerGetList())
		{
			if (!player || player.isLocal || !player.tumble)
			{
				continue;
			}
			Quiet(player.tumble, quiet: !collide);
			foreach (Collider theirs in player.tumble.GetComponentsInChildren<Collider>(includeInactive: true))
			{
				foreach (Collider own in mine)
				{
					Physics.IgnoreCollision(own, theirs, !collide);
				}
			}
		}
	}

	// Their limp body also stops thudding and whooshing on this computer.
	private static void Quiet(PlayerTumble tumble, bool quiet)
	{
		if (quiet)
		{
			tumble.tumbleMoveSoundDisableTimer = 0.5f;
		}
		PhysGrabObjectImpactDetector impacts = tumble.physGrabObject ? tumble.physGrabObject.impactDetector : null;
		if (!impacts)
		{
			return;
		}
		if (quiet)
		{
			impacts.OverrideImpactAudioDisable(0.5f);
		}
		else
		{
			// A guest's game never counts the mute down, so clear it by hand.
			impacts.impactAudioOverrideDisableTimer = 0f;
		}
	}

	public static void Remove()
	{
		Apply(on: false);
		harmony?.UnpatchSelf();
		harmony = null;
	}
}
