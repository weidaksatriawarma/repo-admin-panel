using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MyFirstMod;

// Tells the Dewata Lingo desktop app who is talking right now, so it can put a name on each line it
// hears. The names go to one small file on this PC and nowhere else.
public static class CoachTalkers
{
	private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DewataLingo");

	private static string written = "";

	private static float next;

	private static float rewrite;

	public static void Tick()
	{
		if (Time.unscaledTime < next || !GameDirector.instance)
		{
			return;
		}
		next = Time.unscaledTime + 0.05f;
		List<string> names = new List<string>();
		foreach (PlayerAvatar player in GameDirector.instance.PlayerList)
		{
			if (player && !player.isLocal && player.voiceChat && player.voiceChat.isTalking)
			{
				names.Add(player.playerName.Replace('\n', ' '));
			}
		}
		string now = string.Join("\n", names);
		// Written again while someone goes on talking, so the app can tell it is still true.
		if (now == written && (now.Length == 0 || Time.unscaledTime < rewrite))
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Folder);
			File.WriteAllText(Path.Combine(Folder, "talking.txt"), now);
			written = now;
			rewrite = Time.unscaledTime + 0.5f;
		}
		catch (IOException)
		{
			// The app is reading it; the next tick tries again.
		}
	}
}
