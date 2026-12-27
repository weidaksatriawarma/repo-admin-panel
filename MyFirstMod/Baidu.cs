using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace MyFirstMod;

// Baidu gives two keys, which are traded for a token that lasts some weeks. Only HTTPS is used,
// and the two keys are only ever sent to the address that makes the token.
public partial class AdminPanel
{
	private string baiduFor = "", baiduToken = "";

	private float baiduUntil;

	private IEnumerator BaiduSignIn()
	{
		// Both keys are saved as one line, API Key:Secret Key.
		string keys = Settings.VoiceProvider.Value == Baidu ? SavedKey() : ApiKeys.Load(KeyNames[Baidu]);
		if (keys == baiduFor && baiduToken.Length > 0 && Time.unscaledTime < baiduUntil)
		{
			yield break;
		}
		baiduToken = "";
		string[] pair = keys.Split(':');
		if (pair.Length != 2)
		{
			yield break;
		}
		var form = new WWWForm();
		form.AddField("grant_type", "client_credentials");
		form.AddField("client_id", pair[0]);
		form.AddField("client_secret", pair[1]);
		using UnityWebRequest ask = UnityWebRequest.Post("https://aip.baidubce.com/oauth/2.0/token", form);
		ask.redirectLimit = 0;
		ask.timeout = 20;
		yield return ask.SendWebRequest();
		if (ask.result == UnityWebRequest.Result.Success)
		{
			try
			{
				JObject answer = JObject.Parse(ask.downloadHandler.text);
				baiduToken = (string)answer["access_token"] ?? "";
				baiduFor = keys;
				// Asked for again well before it runs out.
				baiduUntil = Time.unscaledTime + 86400f;
			}
			catch (Exception error) when (error is JsonException || error is ArgumentException)
			{
			}
		}
		if (baiduToken.Length == 0)
		{
			// Only the status is logged: the answer and the request both hold secrets.
			Plugin.Logger.LogWarning($"Voice subtitles: Baidu refused the keys ({ask.responseCode}).");
		}
	}

	private UnityWebRequest BaiduListening(byte[] wav)
	{
		// 1537 is Mandarin and 1737 is English: the two this service is used for here.
		var body = new Dictionary<string, object>
		{
			{ "format", "wav" }, { "rate", SendRate }, { "channel", 1 }, { "cuid", "dewata-lingo" }, { "token", baiduToken },
			{ "dev_pid", Spoke == "en" ? 1737 : 1537 }, { "speech", Convert.ToBase64String(wav) }, { "len", wav.Length },
		};
		return PostJson("/server_api", body, Baidu);
	}

	// Baidu reports its problems inside a successful answer. Silence or noise is not one.
	private bool BaiduFailed(UnityWebRequest ask)
	{
		if (ask.result != UnityWebRequest.Result.Success)
		{
			return false;
		}
		try
		{
			int code = (int?)JObject.Parse(ask.downloadHandler.text)["err_no"] ?? 0;
			if (code == 0 || code == 3301)
			{
				return false;
			}
			failures++;
			baiduToken = "";
			Plugin.Logger.LogWarning($"Voice subtitles: Baidu answered error {code}.");
			voiceNote = Lang.F("The service did not answer ({0}).", code);
			Alert(voiceNote);
			return true;
		}
		catch (Exception error) when (error is JsonException || error is ArgumentException || error is FormatException)
		{
			return false;
		}
	}
}
