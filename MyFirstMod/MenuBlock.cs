using HarmonyLib;

namespace MyFirstMod;

// The game finds its menu buttons under the mouse by itself, so a click on the panel would also
// press whatever button is behind it. While the mouse is over the panel, nothing is.
public static class MenuBlock
{
	public static bool Over;

	private static Harmony harmony;

	public static void Load() => harmony = Harmony.CreateAndPatchAll(typeof(MenuBlock), "MyFirstMod.MenuBlock");

	public static void Remove()
	{
		Over = false;
		harmony?.UnpatchSelf();
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(SemiFunc), nameof(SemiFunc.UIMouseHover))]
	private static void Hover(ref bool __result)
	{
		__result &= !Over;
	}
}
