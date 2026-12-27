using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace MyFirstMod;

// The LateJoinNow mod writes the room's details at the bottom left in Chinese only, out of
// reach of the menu pinyin. Pinyin and English are added to those words.
public static class LateJoinHud
{
	private static Harmony harmony;

	public static void Load()
	{
		var type = AccessTools.TypeByName("Zichen_LateJoinNow.Plugin");
		if (type == null)
		{
			return;
		}
		harmony = new Harmony("MyFirstMod.LateJoinHud");
		foreach (string name in new[] { "GetRoomTypeText", "GetRoomNameText" })
		{
			MethodInfo target = AccessTools.Method(type, name);
			// Left alone if a later version of that mod is made differently.
			if (target != null && target.ReturnType == typeof(string) && target.GetParameters().Any(p => p.Name == "cn"))
			{
				harmony.Patch(target, postfix: new HarmonyMethod(typeof(LateJoinHud), nameof(Add)));
			}
		}
	}

	public static void Remove()
	{
		harmony?.UnpatchSelf();
	}

	private static void Add(MethodBase __originalMethod, object[] __args, ref string __result)
	{
		int cn = System.Array.FindIndex(__originalMethod.GetParameters(), p => p.Name == "cn");
		if (!(__args[cn] is true) || Settings.GamePinyin.Value == Pinyin.Off || string.IsNullOrEmpty(__result) || !__result.Any(c => c >= '\u4e00' && c <= '\u9fff'))
		{
			return;
		}
		// The same words asked for in English, from that mod itself.
		object[] english = (object[])__args.Clone();
		english[cn] = false;
		string meaning = __originalMethod.Invoke(null, english) as string;
		__result = $"{__result}   <color=#FFD666>{Pinyin.Read(__result)}</color>   {meaning}";
	}
}
