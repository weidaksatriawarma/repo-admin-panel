using System.Linq;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using UnityEngine;

namespace MyFirstMod;

// Frame limit, upscaling and the mod's own extras, in one place.
public partial class AdminPanel
{
	private const string Fidelity = "Vippy.REPOFidelity";

	// Render scale in percent: what DLSS calls Quality, Balanced and Performance.
	private static readonly (string name, int percent)[] Scales = { ("Quality (sharper)", 67), ("Balanced", 58), ("Performance (faster)", 50) };

	private float nextCap, frameTime, nextBoost;

	// What the graphics were before the boost, to put back exactly.
	private (ShadowQuality shadows, float shadowDistance, int lights, bool soft, AnisotropicFiltering filtering, float detail, int textures)? before;

	// Only on this screen. The game sets some of these again when its settings are touched, so
	// this is repeated.
	private void KeepBoost()
	{
		if (!Settings.FpsBoost.Value)
		{
			EndBoost();
			return;
		}
		if (Time.unscaledTime < nextBoost)
		{
			return;
		}
		nextBoost = Time.unscaledTime + 1f;
		if (before == null)
		{
			before = (QualitySettings.shadows, QualitySettings.shadowDistance, QualitySettings.pixelLightCount, QualitySettings.softParticles,
				QualitySettings.anisotropicFiltering, QualitySettings.lodBias, QualitySettings.globalTextureMipmapLimit);
		}
		var was = before.Value;
		QualitySettings.shadows = ShadowQuality.Disable;
		QualitySettings.shadowDistance = 0f;
		QualitySettings.pixelLightCount = Mathf.Min(was.lights, 2);
		QualitySettings.softParticles = false;
		QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
		QualitySettings.lodBias = was.detail * 0.7f;
		// Half-size textures.
		QualitySettings.globalTextureMipmapLimit = Mathf.Max(was.textures, 1);
	}

	private void EndBoost()
	{
		if (before == null)
		{
			return;
		}
		var was = before.Value;
		(QualitySettings.shadows, QualitySettings.shadowDistance, QualitySettings.pixelLightCount, QualitySettings.softParticles,
			QualitySettings.anisotropicFiltering, QualitySettings.lodBias, QualitySettings.globalTextureMipmapLimit) =
			(was.shadows, was.shadowDistance, was.lights, was.soft, was.filtering, was.detail, was.textures);
		before = null;
		if (GraphicsManager.instance)
		{
			// The game's own choice, in case it was changed while the boost was on.
			GraphicsManager.instance.UpdateShadowDistance();
		}
	}

	private static int ScreenRate => Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);

	// The game sets its own limit again whenever its settings are touched, so this is repeated.
	private void KeepFrameLimit()
	{
		frameTime = Mathf.Lerp(frameTime, Time.unscaledDeltaTime, 0.05f);
		KeepBoost();
		if (Time.unscaledTime < nextCap)
		{
			return;
		}
		nextCap = Time.unscaledTime + 1f;
		int cap = Settings.FrameLimit.Value;
		if (cap > 0 && (Application.targetFrameRate != cap || QualitySettings.vSyncCount != 0))
		{
			// V-sync would ignore the limit.
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = cap;
		}
	}

	private static void LimitFrames(int cap)
	{
		Settings.FrameLimit.Value = cap;
		if (cap == 0 && GraphicsManager.instance)
		{
			// Back to what the game's own settings say.
			GraphicsManager.instance.UpdateMaxFPS();
			GraphicsManager.instance.UpdateVsync();
		}
		else if (cap > 0)
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = cap;
		}
	}

	// The upscaling mod applies a change to its settings at once.
	private static ConfigEntry<int> RenderScale()
	{
		if (!Chainloader.PluginInfos.TryGetValue(Fidelity, out var plugin) || !plugin.Instance)
		{
			return null;
		}
		return plugin.Instance.Config.TryGetEntry(new ConfigDefinition("Upscaling", "Render Scale"), out ConfigEntry<int> entry) ? entry : null;
	}

	private void DrawPerformance()
	{
		Section("Performance", "up");
		GUILayout.Label(Lang.F("Now: {0}", Mathf.RoundToInt(1f / Mathf.Max(0.001f, frameTime)) + " FPS"), muted);
		GUILayout.Label(Lang.T("Frame limit"), muted);
		int[] caps = new[] { 0, 60, 90, 120, ScreenRate }.Distinct().ToArray();
		Grid(caps.Length, caps.Select(cap => (cap == 0 ? "Game's own" : cap.ToString(), (System.Action)(() => LimitFrames(cap)))).ToArray(), "selected.", null, System.Array.IndexOf(caps, Settings.FrameLimit.Value));
		ConfigEntry<int> scale = RenderScale();
		if (scale == null)
		{
			GUILayout.Label(Lang.T("Install REPO Fidelity to choose DLSS or FSR quality here."), muted);
		}
		else
		{
			GUILayout.Label(Lang.F("Upscaling (REPO Fidelity): {0}% of the screen", scale.Value), muted);
			Grid(3, Scales.Select(s => (s.name, (System.Action)(() => scale.Value = s.percent))).ToArray(), "selected.", null, System.Array.FindIndex(Scales, s => s.percent == scale.Value));
		}
		bool boost = Switch("FPS boost: no shadows, fewer lights, smaller textures", Settings.FpsBoost.Value);
		if (boost != Settings.FpsBoost.Value)
		{
			Settings.FpsBoost.Value = boost;
			nextBoost = 0f;
		}
		bool extras = Settings.ItemNames.Value || Settings.WordOnScreen.Value;
		bool wanted = Switch("Mod extras: item names and word on screen", extras);
		if (wanted != extras)
		{
			Settings.ItemNames.Value = wanted;
			Settings.WordOnScreen.Value = wanted && Settings.WordOnScreen.Value;
		}
		GUILayout.Space(8f);
	}
}
