using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace MyFirstMod;

// Tencent takes two kinds of key. Speech is signed with a SecretId and SecretKey (TC3-HMAC-SHA256,
// so the SecretKey itself is never sent). Translation is TokenHub, with a key of its own.
public partial class AdminPanel
{
	private const string TencentHost = "asr.intl.tencentcloudapi.com", TencentHubName = "tencent-hub";

	// Read once, then kept: asked for with every sentence.
	private string tencentHub;

	private string TencentHubKey => tencentHub ??= ApiKeys.Load(TencentHubName);

	// Each language has its own engine. Chinese gets the one made for dialects.
	private static string TencentEngine(string code) => code switch
	{
		"zh" => Settings.TencentListen.Value,
		"en" => "16k_en",
		"id" => "16k_id",
		"ja" => "16k_ja",
		"ko" => "16k_ko",
		"hi" => "16k_hi",
		"ar" => "16k_ar",
		_ => Settings.TencentListen.Value,
	};

	private static bool TencentDeaf(string code) => code == "ru" || code == "bn" || code == "ur";

	private static byte[] Hmac(byte[] key, string text)
	{
		using var mac = new HMACSHA256(key);
		return mac.ComputeHash(Encoding.UTF8.GetBytes(text));
	}

	private static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();

	private static string Sha256(string text)
	{
		using SHA256 hash = SHA256.Create();
		return Hex(hash.ComputeHash(Encoding.UTF8.GetBytes(text)));
	}

	private UnityWebRequest TencentListening(byte[] wav)
	{
		// Both keys are saved as one line, SecretId:SecretKey.
		string[] pair = (Settings.VoiceProvider.Value == Tencent ? SavedKey() : ApiKeys.Load(KeyNames[Tencent])).Split(':');
		string id = pair.Length == 2 ? pair[0] : "", secret = pair.Length == 2 ? pair[1] : "";
		string body = JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			{ "EngSerViceType", TencentEngine(Spoke) }, { "SourceType", 1 }, { "VoiceFormat", "wav" },
			{ "Data", Convert.ToBase64String(wav) }, { "DataLen", wav.Length },
		});
		const string type = "application/json; charset=utf-8", action = "SentenceRecognition";
		DateTimeOffset now = DateTimeOffset.UtcNow;
		string stamp = now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
		string date = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), scope = date + "/asr/tc3_request";
		string canonical = $"POST\n/\n\ncontent-type:{type}\nhost:{TencentHost}\nx-tc-action:{action.ToLowerInvariant()}\n\ncontent-type;host;x-tc-action\n{Sha256(body)}";
		byte[] signing = Hmac(Hmac(Hmac(Encoding.UTF8.GetBytes("TC3" + secret), date), "asr"), "tc3_request");
		string signature = Hex(Hmac(signing, $"TC3-HMAC-SHA256\n{stamp}\n{scope}\n{Sha256(canonical)}"));
		var request = new UnityWebRequest("https://" + TencentHost, "POST")
		{
			uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body)),
			downloadHandler = new DownloadHandlerBuffer(),
			timeout = 20,
			redirectLimit = 0,
		};
		Count(Tencent, 1, 0f);
		request.SetRequestHeader("Content-Type", type);
		request.SetRequestHeader("X-TC-Action", action);
		request.SetRequestHeader("X-TC-Version", "2019-06-14");
		request.SetRequestHeader("X-TC-Timestamp", stamp);
		request.SetRequestHeader("Authorization", $"TC3-HMAC-SHA256 Credential={id}/{scope}, SignedHeaders=content-type;host;x-tc-action, Signature={signature}");
		inflight.Add(request);
		return request;
	}

	// Tencent reports its problems inside a successful answer.
	private bool TencentFailed(UnityWebRequest ask)
	{
		if (ask.result != UnityWebRequest.Result.Success)
		{
			return false;
		}
		try
		{
			string code = (string)JObject.Parse(ask.downloadHandler.text).SelectToken("Response.Error.Code") ?? "";
			if (code.Length == 0)
			{
				return false;
			}
			// Only the short name of the error is shown: the message beside it can quote the request.
			code = code.Length <= 60 && System.Linq.Enumerable.All(code, c => char.IsLetterOrDigit(c) || c == '.') ? code : "?";
			failures = code.StartsWith("AuthFailure", StringComparison.Ordinal) ? 3 : failures + 1;
			Plugin.Logger.LogWarning($"Voice subtitles: Tencent answered {code}.");
			voiceNote = Lang.F("The service did not answer ({0}).", code);
			Alert(voiceNote);
			return true;
		}
		catch (Exception error) when (error is JsonException || error is ArgumentException)
		{
			return false;
		}
	}

	// The second key, for translation. Without it another saved service translates.
	private void DrawTencentHub()
	{
		GUILayout.Label(Lang.T(TencentHubKey.Length > 0 ? "TokenHub key saved: Tencent also translates." : "For translation by Tencent too, make a TokenHub key, copy it and press below."), muted);
		if (GUILayout.Button(Lang.T("Paste and save TokenHub key")))
		{
			string key = (GUIUtility.systemCopyBuffer ?? "").Trim();
			if (key.Length < 16 || key.Length > 300 || key.Contains(":") || System.Linq.Enumerable.Any(key, c => c <= ' ' || c > '~'))
			{
				voiceNote = Lang.T("That does not look like an API key.");
			}
			else if (!ApiKeys.Save(TencentHubName, key))
			{
				voiceNote = Lang.T("The key could not be saved.");
			}
			else
			{
				tencentHub = null;
				GUIUtility.systemCopyBuffer = "";
				voiceNote = Lang.T("Key saved, encrypted, on this PC only.");
			}
		}
		if (GUILayout.Button(Lang.T("Open the TokenHub guide")))
		{
			Application.OpenURL("https://www.tencentcloud.com/document/product/1300/78941");
		}
	}
}
