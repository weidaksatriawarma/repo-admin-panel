using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace MyFirstMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
	internal new static ManualLogSource Logger;

	private void Awake()
	{
		Logger = base.Logger;
		Settings.Bind(Config, Lang.SystemDefault());
		GameObject[] array = Resources.FindObjectsOfTypeAll<GameObject>();
		foreach (GameObject gameObject in array)
		{
			if (gameObject.name == "MyFirstMod.AdminPanel")
			{
				Object.DestroyImmediate(gameObject);
			}
		}
		GameObject gameObject2 = new GameObject("MyFirstMod.AdminPanel")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		Object.DontDestroyOnLoad(gameObject2);
		gameObject2.AddComponent<AdminPanel>();
		Logger.LogInfo("Dewata Lingo loaded. Press F8 in game. Made in Bali, Indonesia by PT DEWATA ARTIFICIAL INTELLIGENCE.");
	}
}
