using UnityEngine;
using UnityEngine.Rendering;

namespace MyFirstMod;

// Morning light, only on your screen. Everything is changed just while the camera draws and put
// back straight after, so the game's own lighting and fog settings are never overwritten.
public static class Daylight
{
	public static bool On => Settings.Daylight.Value;

	public static float Brightness => Settings.Brightness.Value;

	private static GameObject suns;

	private static Camera drawing;

	private static bool fog;

	private static float far;

	private static AmbientMode mode;

	private static Color ambient;

	public static void Set(bool on, float brightness)
	{
		Settings.Daylight.Value = on;
		Settings.Brightness.Value = brightness;
	}

	public static void Load()
	{
		Camera.onPreCull += Brighten;
		Camera.onPostRender += Restore;
	}

	public static void Remove()
	{
		Camera.onPreCull -= Brighten;
		Camera.onPostRender -= Restore;
		if ((bool)suns)
		{
			Object.Destroy(suns);
		}
	}

	private static void Brighten(Camera camera)
	{
		Camera main = Camera.main;
		if (!On || SemiFunc.MenuLevel() || !main || (camera != main && camera.transform.parent != main.transform))
		{
			return;
		}
		if (!suns)
		{
			Make();
		}
		drawing = camera;
		fog = RenderSettings.fog;
		mode = RenderSettings.ambientMode;
		ambient = RenderSettings.ambientLight;
		far = camera.farClipPlane;
		RenderSettings.fog = false;
		RenderSettings.ambientMode = AmbientMode.Flat;
		RenderSettings.ambientLight = new Color(0.62f, 0.6f, 0.56f) * Brightness;
		camera.farClipPlane = Mathf.Max(far, 200f);
		foreach (Light sun in suns.GetComponentsInChildren<Light>(includeInactive: true))
		{
			sun.intensity = 0.55f * Brightness;
		}
		suns.SetActive(value: true);
	}

	private static void Restore(Camera camera)
	{
		if (!drawing || camera != drawing)
		{
			return;
		}
		drawing = null;
		RenderSettings.fog = fog;
		RenderSettings.ambientMode = mode;
		RenderSettings.ambientLight = ambient;
		camera.farClipPlane = far;
		if ((bool)suns)
		{
			suns.SetActive(value: false);
		}
	}

	// Two shadowless suns from opposite sides, so walls facing either way are lit.
	private static void Make()
	{
		suns = new GameObject("MyFirstMod daylight");
		suns.hideFlags = HideFlags.HideAndDontSave;
		foreach (Vector3 angle in new[] { new Vector3(50f, 30f, 0f), new Vector3(35f, 210f, 0f) })
		{
			GameObject holder = new GameObject("sun");
			holder.transform.SetParent(suns.transform);
			holder.transform.rotation = Quaternion.Euler(angle);
			Light sun = holder.AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.color = new Color(1f, 0.95f, 0.84f);
			sun.shadows = LightShadows.None;
		}
		suns.SetActive(value: false);
	}
}
