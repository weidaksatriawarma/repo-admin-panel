using HarmonyLib;
using UnityEngine;

namespace MyFirstMod;

// Healing a teammate is the normal grab held on their health port, so "locking" it means
// keeping that grab held after the button is released.
[HarmonyPatch]
public static class HealLock
{
	private static Harmony harmony;

	// True while the current grab was started by the mod, not by the player.
	private static bool auto;

	public static bool Lock = true;

	public static bool AutoHeal = true;

	// Set while you are riding as a backpack.
	public static bool Hanging;

	// Set while riding upright.
	public static bool Curled;

	private const string SavedSpeed = "MyFirstMod.HealSpeed";

	// Above 5 the healer starts losing health before the other side reports it is full.
	public static int Speed = Mathf.Clamp(PlayerPrefs.GetInt(SavedSpeed, 3), 1, 5);

	public static void SetSpeed(int speed)
	{
		if (speed != Speed)
		{
			Speed = speed;
			PlayerPrefs.SetInt(SavedSpeed, speed);
		}
	}

	// The host times every heal (10 health a second), so only the host can make it faster.
	[HarmonyPrefix]
	[HarmonyPatch(typeof(PlayerHealthGrab), "Update")]
	private static void HealFaster(PlayerHealthGrab __instance)
	{
		if (Speed > 1 && SemiFunc.IsMasterClientOrSingleplayer() && (bool)__instance.staticGrabObject && __instance.staticGrabObject.playerGrabbing.Count > 0)
		{
			__instance.grabbingTimer += Time.deltaTime * (Speed - 1);
		}
	}

	// The game only lets you crouch on the ground, so in the air you would look like you are
	// standing and floating. Keep the crawl pose while riding.
	[HarmonyPostfix]
	[HarmonyPatch(typeof(PlayerController), "FixedUpdate")]
	private static void CurlUp(PlayerController __instance)
	{
		if (Curled)
		{
			__instance.Crouching = true;
			__instance.Crawling = true;
			__instance.sprinting = false;
			__instance.CrouchActiveTimer = 0.2f;
		}
	}

	// Going limp locks your hands for a second, which would drop what you hold.
	[HarmonyPrefix]
	[HarmonyPatch(typeof(PhysGrabber), "Update")]
	private static void KeepHandsFree(PhysGrabber __instance)
	{
		if (Hanging && __instance.isLocal && (bool)PlayerController.instance)
		{
			PlayerController.instance.tumbleInputDisableTimer = 0f;
		}
	}

	public static void Load()
	{
		harmony = new Harmony("MyFirstMod.HealLock");
		harmony.CreateClassProcessor(typeof(HealLock)).Patch();
	}

	public static void Remove()
	{
		harmony?.UnpatchSelf();
		harmony = null;
	}

	private static bool Healing(PhysGrabber grabber)
	{
		return grabber.grabbed && (bool)grabber.grabbedStaticGrabObject && (bool)grabber.grabbedStaticGrabObject.GetComponent<PlayerHealthGrab>();
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(PhysGrabber), "GrabInputActiveGet")]
	private static void KeepHolding(PhysGrabber __instance, bool grabPressed, ref bool __result)
	{
		if (!__instance.isLocal || !Healing(__instance) || !(Lock || auto))
		{
			return;
		}
		if (grabPressed)
		{
			// A second tap lets go.
			__instance.toggleGrab = false;
			__instance.ReleaseObject(-1, auto ? 0.1f : 0.5f);
			__result = false;
			auto = false;
			return;
		}
		__instance.toggleGrab = true;
		__result = true;
	}

	// Grabs the followed friend's health port when they are hurt, and lets go when they are full.
	public static void Tick(PlayerAvatar me, PlayerAvatar buddy)
	{
		PhysGrabber grabber = me ? me.physGrabber : null;
		if (!grabber)
		{
			return;
		}
		bool wanted = AutoHeal && (bool)buddy && !buddy.deadSet && !me.deadSet && me.playerHealth.health > 10 && buddy.playerHealth.health < buddy.playerHealth.maxHealth;
		if (auto)
		{
			if (!Healing(grabber))
			{
				auto = false;
			}
			else if (!wanted || grabber.grabbedStaticGrabObject.GetComponent<PlayerHealthGrab>().playerAvatar != buddy)
			{
				auto = false;
				grabber.toggleGrab = false;
				grabber.ReleaseObject(-1, 0.5f);
			}
			return;
		}
		if (!wanted || grabber.grabbed || grabber.grabDisableTimer > 0f || SemiFunc.InputHold(InputKey.Grab) || !buddy.healthGrab)
		{
			return;
		}
		Collider port = buddy.healthGrab.GetComponent<Collider>();
		if (!port || !port.enabled)
		{
			return;
		}
		Vector3 eye = grabber.playerAvatar.localCamera.GetOverrideTransform().position;
		Vector3 toPort = port.bounds.center - eye;
		if (toPort.magnitude > grabber.grabRange || !port.Raycast(new Ray(eye, toPort.normalized), out RaycastHit hit, toPort.magnitude + 1f))
		{
			return;
		}
		grabber.StartGrabbingPhysObject(hit, null);
		if (Healing(grabber))
		{
			auto = true;
			grabber.toggleGrab = true;
		}
	}
}
