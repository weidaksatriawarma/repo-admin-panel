using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace MyFirstMod;

[BepInPlugin("MyFirstMod", "My first plugin", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
	internal new static ManualLogSource Logger;

	private void Awake()
	{
		Logger = base.Logger;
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
		Logger.LogInfo("Admin panel loaded. Press F8 in game. Made in Bali, Indonesia by PT DEWATA ARTIFICIAL INTELLIGENCE.");
	}
}
