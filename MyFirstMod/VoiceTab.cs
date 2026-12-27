namespace MyFirstMod;

// Its own tab: the transcripts first, with the settings one button away.
public partial class AdminPanel
{
	private bool voiceSettings;

	private void DrawVoiceTab()
	{
		// Without a key there is nothing to read yet, so it opens where one is added.
		bool setUp = voiceSettings || SavedKey().Length == 0;
		Grid(2, new (string, System.Action)[]
		{
			("Transcripts", () => voiceSettings = false),
			("Voice settings", () => voiceSettings = true),
		}, "selected.", null, setUp ? 1 : 0);
		if (setUp)
		{
			DrawVoice();
		}
		else
		{
			DrawVoiceSwitch();
			DrawHeard();
		}
	}
}
