using System.IO;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MyFirstMod;

public partial class AdminPanel : MonoBehaviour
{
	private bool open;

	private static bool god
	{
		get => Settings.God.Value;
		set => Settings.God.Value = value;
	}

	private static bool stamina
	{
		get => Settings.Stamina.Value;
		set => Settings.Stamina.Value = value;
	}

	private int tab;

	private string search = "";

	private bool endlessHead = true;

	private bool noOvercharge = true;

	private float throwPower = 25f;

	private float speed = 1f;

	private int extraJumps;

	private PlayerAvatar carried;

	// Stored as a Steam ID because every level creates new player objects.
	private string buddyId;

	// Pick whoever is nearest instead of one named player.
	private bool closest;

	private bool backpack;

	// Set while the mod is holding you limp, so it can stand you up again afterwards.
	private bool hanging;

	private float nextHang;

	private PlayerAvatar hangTarget;

	// Your own body, while the mod is drawing it instead of the host.
	private PhysGrabObject pinned;

	private bool watchStartedFollow;

	private bool watchOldThirdPerson;

	private const string Saved = "MyFirstMod.Buddy";

	private string remembered;

	private Vector3 pinPosition;

	private Quaternion pinRotation;

	private int pinFrame;

	private float hangDistance = 0.9f;

	private bool faceBack = true;

	private static readonly string[] Spots = { "On their back", "In front", "On top", "On their left" };

	private int hangSpot;

	// Ride standing up, so there is no limp body to knock the friend over.
	private bool upright;

	private Vector3 ridePosition;

	private bool riding;

	private float frontSide = 0.7f;

	// Where the friend last put you, measured from the way they face.
	private Vector3? placed;

	private bool held;

	// Keeps the screen on the friend's face while you follow or ride.
	private bool faceCam = PlayerPrefs.GetInt("MyFirstMod.FaceCam", 1) == 1;

	// Moves the back and front spots up or down.
	private float heightShift;

	// In front you always go limp; the upright choice is for the other spots.
	private bool StayUpright => upright && hangSpot != 1;

	private bool wasAttached;

	private PhysGrabObjectImpactDetector mutedImpacts;

	private float topHeight = 1.9f;

	private Vector3 buddyTrail;

	private Vector3 buddyLast;

	private bool hasTrail;

	private float nextCarryRefresh;

	private Vector2 scroll;

	private Rect window = new Rect(40f, 40f, 620f, 540f);

	private static readonly string[] Tabs = { "Player", "Move", "Friend", "View", "Team", "Items", "World", "Guns" };

	// Tabs from this one on change the whole game, so only the host gets them.
	private const int HostTabs = 4;

	// Everyone gets this one; its button sits under the others.
	private const int AboutTab = 8;

	private const int LearnTab = 9;

	// What others said, and the voice settings, one click from anywhere.
	private const int VoiceTab = 10;

	private const int SettingsTab = 11;

	// One for each tab, About last.
	private static readonly string[] TabIcons = { "person", "move", "people", "eye", "shield", "box", "globe", "crosshair", "info", "book", "people", "keyboard" };

	private const string Source = "https://github.com/weidaksatriawarma/repo-admin-panel";

	private static readonly Color Back = new Color(0f, 0f, 0f, 0.72f);

	private static readonly Color Header = new Color(0f, 0f, 0f, 0.5f);

	private static readonly Color Card = new Color(1f, 1f, 1f, 0.07f);

	private static readonly Color Hover = new Color(1f, 1f, 1f, 0.16f);

	private static readonly Color Accent = Rgb(255, 153, 20);

	private static readonly Color Red = Rgb(196, 64, 64);

	private static readonly Color Text = Rgb(232, 234, 240);

	private static readonly Color Dim = Rgb(175, 175, 175);

	private static readonly Color Ink = Rgb(24, 20, 12);

	private GUISkin skin;

	private GUIStyle title;

	private GUIStyle muted;

	private GUIStyle rowText;

	private GUIStyle big;

	private GUIStyle small;

	private GUIStyle primary;

	private GUIStyle danger;

	private GUIStyle tabOn;

	private GUIStyle tabOff;

	private GUIStyle card;

	private GUIStyle credit;

	private Texture2D logo;

	private Texture2D qr;

	private Texture2D personalQr, weChatQr;


	private GUIStyle rowButton;

	private GUIStyle rowStatus;

	private GUIStyle hostBadge;

	private GUIStyle guestBadge;

	private GUIStyle switchRow;

	private string message;

	private float messageUntil;

	private bool fly;

	private bool lowGravity;

	private float jumpPower = 1f;

	private float normalJumpForce;

	private bool thirdPerson;

	private bool faceView;

	private Quaternion originalRotation;

	private float cameraDistance = 2.5f;

	private Camera shifted;

	private Vector3 originalPosition;

	private static PlayerAvatar Me => SemiFunc.PlayerAvatarLocal();

	private static bool Ready => !SemiFunc.MenuLevel() && (bool)Me;

	private static bool IsHost => SemiFunc.IsMasterClientOrSingleplayer();

	// The name, with a mark if this player runs the room.
	private static string WithHost(PlayerAvatar player) =>
		SemiFunc.IsMultiplayer() && (bool)player.photonView && player.photonView.Owner != null && player.photonView.Owner.IsMasterClient
			? player.playerName + "  ★ " + Lang.T("HOST") : player.playerName;

	private bool hostOnScreen = PlayerPrefs.GetInt("MyFirstMod.HostOnScreen", 1) == 1;

	// Who runs the room, on screen in the lobby and the levels, so the panel need not be opened.
	private void DrawHostBadge()
	{
		if (!hostOnScreen || cardsOpen || (open && Ready) || !PhotonNetwork.InRoom || !SemiFunc.IsMultiplayer() || PhotonNetwork.MasterClient == null)
		{
			return;
		}
		LearnStyles();
		string text = "★ " + (IsHost ? Lang.T("You are the host of this room.") : Lang.F("Host of this room: {0}", PhotonNetwork.MasterClient.NickName));
		Matrix4x4 old = GUI.matrix;
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		// Above the voice sign, clear of the word cards under it.
		string under = IsHost ? "" : PlayerNames.Under(PhotonNetwork.MasterClient.NickName);
		var content = new GUIContent(text);
		float height = under.Length > 0 ? 52f : 30f;
		float width = Mathf.Max(meaning.CalcSize(content).x, under.Length > 0 ? meaning.CalcSize(new GUIContent(under)).x : 0f);
		Rect box = new Rect(14f, 620f - height, width + 24f, height);
		Box(box, new Color(0f, 0f, 0f, 0.55f), 8f);
		GUI.Label(new Rect(box.x + 10f, box.y + 4f, box.width - 10f, 24f), content, meaning);
		if (under.Length > 0)
		{
			GUI.Label(new Rect(box.x + 10f, box.y + 28f, box.width - 10f, 22f), under, meaning);
		}
		GUI.matrix = old;
	}

	private void DrawHost()
	{
		if (SemiFunc.IsMultiplayer() && PhotonNetwork.MasterClient != null)
		{
			string under = IsHost ? "" : PlayerNames.Under(PhotonNetwork.MasterClient.NickName);
			GUILayout.Label("★ " + (IsHost ? Lang.T("You are the host of this room.") : Lang.F("Host of this room: {0}", PhotonNetwork.MasterClient.NickName)) + (under.Length > 0 ? "  (" + under + ")" : ""), muted);
		}
	}

	private bool UseThirdPerson => thirdPerson && Ready && !Me.deadSet && !MapOpen;

	private static bool MapOpen => (bool)MapToolController.instance && MapToolController.instance.Active;

	private void Start()
	{
		NoKnockback.Load();
		HealLock.Load();
		CoachMic.Load();
		Pinyin.Load();
		LoadItemNames();
		StartStudy();
		Daylight.Load();
		AlwaysWings.Load();
		LateJoinHud.Load();
		MenuBlock.Load();
		Recall();
	}

	private void OnDestroy()
	{
		Unmute();
		EndBoost();
		EndReplay();
		WatchMode.Stop();
		Unpin();
		if ((bool)PlayerController.instance)
		{
			PlayerController.instance.DebugDisableOvercharge = false;
		}
		RestoreMovement();
		NoKnockback.Remove();
		HealLock.Remove();
		CoachMic.Remove();
		Pinyin.Remove();
		RemoveAksara();
		RemoveItemNames();
		listening = false;
		StopStudy();
		RemoveMenuCredit();
		RestorePauseMenu();
		FreeMemory();
		Daylight.Remove();
		AlwaysWings.Remove(Me);
		LateJoinHud.Remove();
		MenuBlock.Remove();
		if (god && (bool)Me)
		{
			Me.playerHealth.godMode = false;
		}
	}

	private void Update()
	{
		// Only the panel needs Unity's layout pass, which costs memory every frame.
		useGUILayout = open;
		CoachTalkers.Tick();
		if (!open)
		{
			Hotkeys.Waiting = -1;
		}
		else if (Hotkeys.Capture())
		{
			Say("Key changed.");
		}
		Pinyin.Tick();
		KeepFrameLimit();
		UpdateMenuCredit();
		HealLock.Hanging = hanging;
		HealLock.Curled = riding && backpack && StayUpright && (buddyId != null || closest) && Ready && !Me.deadSet;
		RideView();
		if (hanging && Ready)
		{
			QuietHanging();
		}
		else
		{
			Unmute();
		}
		AlwaysWings.Tick(Me);
		if (Hotkeys.Pressed(Hotkeys.Stop))
		{
			StopAll();
		}
		Remember();
		PinToBack();
		if (Hotkeys.Pressed(Hotkeys.Watch))
		{
			ToggleWatch();
		}
		WatchMode.Tick(Me, Ready ? Buddy() : null);
		WatchCamera();
		if (Hotkeys.Pressed(Hotkeys.Panel))
		{
			open = !open;
			Plugin.Logger.LogInfo($"F8 pressed, panel open: {open}");
		}
		WidenPauseMenu();
		UpdateItemName();
		UpdateCards();
		UpdateStudy();
		UpdateChatAI();
		UpdateLessons();
		UpdateVoice();
		if (Hotkeys.Pressed(Hotkeys.Status))
		{
			Settings.StatusBoxes.Value = !Settings.StatusBoxes.Value;
		}
		if (Hotkeys.Pressed(Hotkeys.View))
		{
			CycleView();
		}
		ShowOwnBody();
		UpdateMovement();
		NoKnockback.Tick(Me);
		if (Ready)
		{
			HealLock.Tick(Me, Buddy());
		}
		if ((bool)PlayerController.instance)
		{
			PlayerController.instance.DebugDisableOvercharge = noOvercharge;
		}
		if (endlessHead && (bool)SpectateCamera.instance)
		{
			SpectateCamera.instance.headEnergy = 1f;
			SpectateCamera.instance.headEnergyEnough = true;
		}
		if (!open)
		{
			MenuBlock.Over = false;
		}
		if (open)
		{
			SemiFunc.CursorUnlock(0.1f);
			SemiFunc.InputDisableAiming();
			SemiFunc.InputDisableMovement();
		}
		if (Ready)
		{
			if (god)
			{
				Me.playerHealth.godMode = true;
			}
			PlayerController instance = PlayerController.instance;
			if ((bool)instance && speed > 1.05f)
			{
				instance.OverrideSpeed(speed, 0.2f);
			}
			if ((bool)instance && extraJumps > 0)
			{
				int num = BoughtJumps();
				instance.JumpExtra = num + extraJumps;
			}
			if (stamina && (bool)PlayerController.instance)
			{
				PlayerController.instance.EnergyCurrent = PlayerController.instance.EnergyStart;
			}
		}
	}

	private void LateUpdate()
	{
		PinToBack();
		if (open || cardsOpen)
		{
			Cursor.visible = true;
		}
	}

	private void OnGUI()
	{
		DrawStatus();
		DrawWord();
		DrawStudy();
		DrawSubtitles();
		DrawVoiceAlert();
		DrawVoiceBadge();
		DrawHostBadge();
		DrawLessonBoxes();
		DrawCards();
		// Letting go of a text field, so the shortcuts work again.
		Event pressed = Event.current;
		if (!open || (pressed.type == EventType.KeyDown && (pressed.keyCode == KeyCode.Escape || pressed.keyCode == KeyCode.Return)))
		{
			if (Hotkeys.Typing)
			{
				GUIUtility.keyboardControl = 0;
			}
		}
		Hotkeys.Typing = open && GUIUtility.keyboardControl != 0;
		DrawItemName();
		DrawMenuCredit();
		if (open)
		{
			GUISkin gUISkin = GUI.skin;
			Matrix4x4 matrix = GUI.matrix;
			BuildTheme();
			GUI.skin = skin;
			float num = Mathf.Min(Mathf.Max(1f, (float)Screen.height / 1080f), (float)Screen.height / 540f);
			GUI.matrix = Matrix4x4.Scale(new Vector3(num, num, 1f));
			// The chosen size, kept inside the screen. Below the smallest, the tabs and buttons collide.
			window.width = Mathf.Clamp(panelSize.x, SmallestPanel.x, Mathf.Max(SmallestPanel.x, Screen.width / num));
			window.height = Mathf.Clamp(panelSize.y, SmallestPanel.y, Mathf.Max(SmallestPanel.y, Screen.height / num));
			MenuBlock.Over = window.Contains(Event.current.mousePosition);
			window = GUI.Window(7331, window, Draw, GUIContent.none, skin.window);
			GUI.skin = gUISkin;
			GUI.matrix = matrix;
		}
	}

	private static readonly Vector2 SmallestPanel = new Vector2(640f, 620f);

	private Vector2 panelSize = new Vector2(PlayerPrefs.GetFloat("MyFirstMod.PanelWidth", 620f), PlayerPrefs.GetFloat("MyFirstMod.PanelHeight", 580f));

	private Vector2 resizeFrom, sizeFrom;

	// How solid the panel's background is. Low enough to watch the game through it, and no lower,
	// or the words cannot be read.
	private const float Faintest = 0.4f;

	private float panelOpacity = PlayerPrefs.GetFloat("MyFirstMod.PanelOpacity", 0.9f);

	// The corner that is dragged to make the panel bigger or smaller.
	private void ResizeGrip()
	{
		Rect grip = new Rect(window.width - 20f, window.height - 20f, 20f, 20f);
		int control = GUIUtility.GetControlID(FocusType.Passive);
		Event now = Event.current;
		switch (now.GetTypeForControl(control))
		{
		case EventType.MouseDown:
			if (now.button == 0 && grip.Contains(now.mousePosition))
			{
				GUIUtility.hotControl = control;
				resizeFrom = GUIUtility.GUIToScreenPoint(now.mousePosition);
				sizeFrom = window.size;
				now.Use();
			}
			break;
		case EventType.MouseDrag:
			if (GUIUtility.hotControl == control)
			{
				panelSize = Vector2.Max(SmallestPanel, sizeFrom + GUIUtility.GUIToScreenPoint(now.mousePosition) - resizeFrom);
				now.Use();
			}
			break;
		case EventType.MouseUp:
			if (GUIUtility.hotControl == control)
			{
				GUIUtility.hotControl = 0;
				PlayerPrefs.SetFloat("MyFirstMod.PanelWidth", panelSize.x);
				PlayerPrefs.SetFloat("MyFirstMod.PanelHeight", panelSize.y);
				now.Use();
			}
			break;
		case EventType.Repaint:
			// Three steps in the corner.
			for (int i = 0; i < 3; i++)
			{
				Box(new Rect(window.width - 7f - i * 5f, window.height - 7f, 3f, 3f), Accent, 0f);
				Box(new Rect(window.width - 7f, window.height - 7f - i * 5f, 3f, 3f), Accent, 0f);
			}
			break;
		}
	}

	private void Draw(int id)
	{
		Box(new Rect(0f, 0f, window.width, window.height), new Color(0f, 0f, 0f, panelOpacity), 12f);
		ResizeGrip();
		SideGrip();
		DrawNavbar();
		DrawCredit();
		// The menu and the lobby have no character to act on, but voices and words work there.
		{
			int gameTabs = !Ready ? 0 : IsHost ? Tabs.Length : HostTabs;
			if (tab >= gameTabs && tab != AboutTab && tab != LearnTab && tab != VoiceTab && tab != SettingsTab)
			{
				tab = Ready ? 0 : VoiceTab;
			}
			if (Hidden(tab) || (!Ready && tab < AboutTab))
			{
				tab = SettingsTab;
			}
			int shown = 0;
			for (int i = 0; i < gameTabs; i++)
			{
				if (Hidden(i))
				{
					continue;
				}
				if (GUI.Button(new Rect(12f, 62 + shown * TabStep, TabWidth, TabStep - 3f), Beta(i) ? Lang.T(Tabs[i]) + " (beta)" : Lang.T(Tabs[i]), (i == tab) ? tabOn : tabOff))
				{
					tab = i;
					scroll = Vector2.zero;
				}
				TabIcon(i, 62 + shown * TabStep);
				shown++;
			}
			foreach (var (index, name) in new[] { (VoiceTab, "Voice"), (LearnTab, "Learn"), (SettingsTab, "Settings"), (AboutTab, "About") })
			{
				if (!Hidden(index))
				{
					ExtraTab(index, name, 62 + shown++ * TabStep);
				}
			}
			GUILayout.BeginArea(new Rect(TabWidth + 26f, 64f, window.width - TabWidth - 40f, window.height - 112f));
			scroll = GUILayout.BeginScrollView(scroll);
			try
			{
				DrawHost();
				switch (tab)
				{
				case 0: DrawPlayer(); break;
				case 1: DrawMove(); break;
				case 2: DrawBuddy(); break;
				case 3: DrawView(); break;
				case 4: DrawTeam(); break;
				case 5: DrawItems(); break;
				case 6: BetaNote(); DrawWorld(); break;
				case AboutTab: DrawAbout(); break;
				case LearnTab: DrawLearn(); break;
				case VoiceTab: DrawVoiceTab(); break;
				case SettingsTab: DrawSettings(); break;
				default: BetaNote(); DrawGuns(); break;
				}
			}
			catch (Exception ex) when (!(ex is ExitGUIException))
			{
				Plugin.Logger.LogError(ex);
			}
			GUILayout.EndScrollView();
			GUILayout.EndArea();
			// Centred over the line at the bottom of the panel.
			TextAnchor side = muted.alignment;
			muted.alignment = TextAnchor.MiddleCenter;
			GUI.Label(new Rect(TabWidth + 18f, window.height - 42f, window.width - TabWidth - 18f, 24f), (Time.unscaledTime < messageUntil) ? message : Lang.T("Drag the top bar to move, the corner to resize."), muted);
			muted.alignment = side;
		}
		DrawFooter();
		GUI.DragWindow(new Rect(0f, 0f, window.width - 100f, 52f));
	}

	private static readonly string[] Flags = { "flag-en", "flag-id", "flag-zh" };

	private GUIStyle languageOff;

	private GUIStyle languageOn;

	// One rounded strip with a flag for each language; the chosen one is lit.
	private void DrawLanguages(float left)
	{
		if (!chineseFont)
		{
			chineseFont = ChineseFont();
		}
		if (languageOn == null)
		{
			languageOff = new GUIStyle(muted)
			{
				alignment = TextAnchor.MiddleLeft,
				fontStyle = FontStyle.Bold,
				padding = new RectOffset(),
				margin = new RectOffset()
			};
			languageOn = new GUIStyle(languageOff);
			languageOn.normal.textColor = Ink;
		}
		Box(new Rect(left, 10f, 198f, 32f), Card, 16f);
		for (int i = 0; i < Lang.Names.Length; i++)
		{
			Rect segment = new Rect(left + 3f + i * 64f, 13f, 64f, 26f);
			bool chosen = i == Lang.Current;
			if (chosen)
			{
				Box(segment, Accent, 13f);
			}
			else if (segment.Contains(Event.current.mousePosition))
			{
				Box(segment, Hover, 13f);
			}
			Texture2D flag = IconPicture(Flags[i]);
			if ((bool)flag)
			{
				GUI.DrawTexture(new Rect(segment.x + 9f, segment.y + 6f, 21f, 14f), flag);
			}
			GUIStyle style = chosen ? languageOn : languageOff;
			// The Chinese name needs the Chinese font whichever language is chosen.
			style.font = (i == 2) ? chineseFont : null;
			GUI.Label(new Rect(segment.x + 35f, segment.y, 29f, 26f), Lang.Names[i], style);
			if (GUI.Button(segment, GUIContent.none, GUIStyle.none))
			{
				Lang.Current = i;
			}
		}
	}

	private static Font ChineseFont()
	{
		return Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Arial" }, 14);
	}

	// Close enough together that all twelve sit above the Donate button.
	private const int TabStep = 34;

	// Wide enough for the longest name with its icon. Pages get what is left.
	private const float NarrowSide = 140f, WideSide = 260f;

	private float chosenSide = PlayerPrefs.GetFloat("MyFirstMod.SideWidth", NarrowSide);

	// Never so wide that the page beside it has no room.
	private float TabWidth => Mathf.Clamp(chosenSide, NarrowSide, Mathf.Max(NarrowSide, Mathf.Min(WideSide, window.width - 420f)));

	private float SideWidth => TabWidth + 58f;

	private float sideFrom, sideGrabbed;

	// The line between the tabs and the page is dragged to make the tabs wider or narrower.
	private void SideGrip()
	{
		Rect grip = new Rect(TabWidth + 14f, 58f, 10f, window.height - 116f);
		int control = GUIUtility.GetControlID(FocusType.Passive);
		Event now = Event.current;
		bool held = GUIUtility.hotControl == control;
		switch (now.GetTypeForControl(control))
		{
		case EventType.MouseDown:
			if (now.button == 0 && grip.Contains(now.mousePosition))
			{
				GUIUtility.hotControl = control;
				sideFrom = TabWidth;
				sideGrabbed = GUIUtility.GUIToScreenPoint(now.mousePosition).x;
				now.Use();
			}
			break;
		case EventType.MouseDrag:
			if (held)
			{
				// Screen points are bigger than the panel's when it is drawn scaled up.
				chosenSide = Mathf.Clamp(sideFrom + (GUIUtility.GUIToScreenPoint(now.mousePosition).x - sideGrabbed), NarrowSide, WideSide);
				now.Use();
			}
			break;
		case EventType.MouseUp:
			if (held)
			{
				GUIUtility.hotControl = 0;
				PlayerPrefs.SetFloat("MyFirstMod.SideWidth", chosenSide);
				now.Use();
			}
			break;
		case EventType.Repaint:
			bool lit = held || grip.Contains(now.mousePosition);
			Box(new Rect(grip.center.x - 1.5f, grip.center.y - 24f, 3f, 48f), lit ? Accent : new Color(1f, 1f, 1f, 0.25f), 1.5f);
			break;
		}
	}

	// A narrow panel takes fewer buttons to a row, so no name is cut off.
	private int Fit(int columns) => Math.Max(1, Math.Min(columns, (int)((window.width - SideWidth) / 108f)));

	// The tabs everyone has, under the others.
	private void ExtraTab(int index, string name, float top)
	{
		if (GUI.Button(new Rect(12f, top, TabWidth, TabStep - 3f), Lang.T(name), (tab == index) ? tabOn : tabOff))
		{
			tab = index;
			scroll = Vector2.zero;
		}
		TabIcon(index, top);
	}

	private void DrawNavbar()
	{
		Box(new Rect(0f, 0f, window.width, 52f), Header, 12f);
		float x = 18f;
		if ((bool)logo)
		{
			// The D mark is the left 32% of the logo picture.
			const float part = 0.32f;
			float width = 26f * logo.width * part / logo.height;
			GUI.DrawTextureWithTexCoords(new Rect(x, 13f, width, 26f), logo, new Rect(0f, 0f, part, 1f));
			x += width + 12f;
		}
		GUI.Label(new Rect(x, 0f, 200f, 52f), "LINGO BETA", title);
		DrawLanguages(window.width - 374f);
		if (Ready)
		{
			Rect pill = new Rect(window.width - 170f, 14f, 62f, 24f);
			Box(pill, Hover, 12f);
			GUI.Label(pill, Lang.T(IsHost ? "HOST" : "GUEST"), IsHost ? hostBadge : guestBadge);
		}
		// Orange so it is found at once, with its key in a chip of its own.
		Rect close = new Rect(window.width - 104f, 9f, 94f, 34f);
		if (GUI.Button(close, GUIContent.none, primary))
		{
			open = false;
		}
		GUIStyle word = new GUIStyle(rowText) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fixedHeight = 0f, margin = new RectOffset(), padding = new RectOffset() };
		word.normal.textColor = word.hover.textColor = Ink;
		GUI.Label(new Rect(close.x + 6f, close.y, 50f, close.height), Lang.T("Close"), word);
		Rect chip = new Rect(close.xMax - 34f, close.y + 6f, 28f, 22f);
		Box(chip, new Color(0f, 0f, 0f, 0.8f), 0f);
		GUI.Label(chip, Hotkeys.Name(Hotkeys.Panel), hostBadge);
	}

	private const string Site = "https://dewatatech.com";

	private const string Personal = "https://agungweida.com";

	private const string Donate = "https://sociabuzz.com/weida/tribe";

	// Text that opens the company website; it underlines when the mouse is over it.
	private void Link(Rect area, string text, string url = Site)
	{
		if (GUI.Button(area, text, credit))
		{
			OpenSite(url);
		}
		if (area.Contains(Event.current.mousePosition))
		{
			float width = credit.CalcSize(new GUIContent(text)).x;
			GUI.DrawTexture(new Rect(area.center.x - width / 2f, area.yMax - 1f, width, 1f), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, credit.normal.textColor, 0f, 0f);
		}
	}

	private void OpenSite(string url)
	{
		Application.OpenURL(url);
		Say(Lang.F("Opening {0} in your browser.", url.Substring(8)));
	}

	private void DrawFooter()
	{
		const string text = "Made in Bali, Indonesia  ·  PT DEWATA ARTIFICIAL INTELLIGENCE";
		float width = credit.CalcSize(new GUIContent(Lang.T(text))).x;
		float x = TabWidth + 18f + (window.width - TabWidth - 18f - width) / 2f;
		float y = window.height - 18f;
		Link(new Rect(x, y, width, 14f), Lang.T(text));
		// Indonesian flag, red over white.
		GUI.DrawTexture(new Rect(x - 24f, y + 1f, 18f, 6f), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, new Color(0.81f, 0.07f, 0.15f), 0f, 0f);
		GUI.DrawTexture(new Rect(x - 24f, y + 7f, 18f, 6f), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, Color.white, 0f, 0f);
	}

	private GUIStyle communityButton;

	// A button as wide as the column, with its picture on the left.
	private void CommunityButton(float top, string label, string icon, string url)
	{
		Rect area = new Rect(14f, top, TabWidth - 4f, 26f);
		if (communityButton == null || communityButton.normal.background != primary.normal.background)
		{
			communityButton = new GUIStyle(primary) { padding = new RectOffset(22, 4, 0, 0), alignment = TextAnchor.MiddleCenter, fixedHeight = 26f };
		}
		if (GUI.Button(area, label, communityButton))
		{
			OpenSite(url);
		}
		Texture2D picture = IconPicture(icon);
		if (picture)
		{
			// Dark like the lettering.
			GUI.DrawTexture(new Rect(area.x + 8f, area.y + 6f, 14f, 14f), picture, ScaleMode.ScaleToFit, true, 0f, new Color(0.1f, 0.07f, 0.02f), 0f, 0f);
		}
	}

	// Bottom of the tab column. It has to fit under the last tab in the smallest panel.
	private void DrawCredit()
	{
		CommunityButton(window.height - 140f, Lang.T("Donate"), "heart", Donate);
		CommunityButton(window.height - 108f, "Discord", "people", Discord);
		if ((bool)logo)
		{
			Rect mark = new Rect(14f + (TabWidth - 116f) / 2f, window.height - 66f, 112f, 112f * logo.height / logo.width);
			GUI.DrawTexture(mark, logo, ScaleMode.ScaleToFit);
			if (GUI.Button(mark, GUIContent.none, GUIStyle.none))
			{
				OpenSite(Site);
			}
		}
		// One line only, with room around it. The logo leads to the company.
		Link(new Rect(8f, window.height - 24f, TabWidth + 10f, 14f), Lang.T("Mod made by Weida"), Personal);
	}

	private static Texture2D LoadCode(string name)
	{
		Texture2D code = LoadPicture(name);
		if ((bool)code)
		{
			// Keep the squares sharp so a phone can read them.
			code.filterMode = FilterMode.Point;
		}
		return code;
	}

	// The image is packed inside the DLL, so sharing the mod needs no extra file.
	// Every picture the mod made. Unity keeps them until told otherwise, so without this each
	// hot reload would leave another set behind.
	private static readonly List<Texture2D> pictures = new List<Texture2D>();

	private static void FreeMemory()
	{
		foreach (Texture2D picture in pictures)
		{
			if (picture)
			{
				Destroy(picture);
			}
		}
		pictures.Clear();
		// Lets the game take back what the old copy of the mod no longer uses.
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	private static Texture2D LoadLogo()
	{
		return LoadPicture("MyFirstMod.logo.png");
	}

	private static Texture2D LoadPicture(string name)
	{
		using Stream stream = typeof(AdminPanel).Assembly.GetManifestResourceStream(name);
		if (stream == null)
		{
			return null;
		}
		using MemoryStream bytes = new MemoryStream();
		stream.CopyTo(bytes);
		Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		// No second copy in RAM: the mod only draws its pictures, never reads them back.
		texture.LoadImage(bytes.ToArray(), markNonReadable: true);
		pictures.Add(texture);
		return texture;
	}

	private GUIStyle middle;

	private GUIStyle middleBold;

	private void DrawAbout()
	{
		if (!qr)
		{
			qr = LoadCode("MyFirstMod.qr.png");
			personalQr = LoadCode("MyFirstMod.qr-personal.png");
		}
		if (middle == null)
		{
			middle = new GUIStyle(muted) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
			middleBold = new GUIStyle(rowText) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
		}
		// Room for the page, less the scroll bar.
		float full = window.width - SideWidth;
		float half = (full - 6f) / 2f;

		GUILayout.BeginVertical(card, GUILayout.Width(full));
		GUILayout.Space(4f);
		if ((bool)logo)
		{
			Rect area = GUILayoutUtility.GetRect(full - 24f, 40f);
			GUI.DrawTexture(area, logo, ScaleMode.ScaleToFit);
		}
		GUILayout.Label(Lang.F("Dewata Lingo  ·  version {0}", MyPluginInfo.PLUGIN_VERSION), middleBold);
		GUILayout.Label(Lang.T("Made by Weida at PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia"), middle);
		GUILayout.Label(Lang.T("Coded with an AI code assistant, Claude Code"), middle);
		GUILayout.Space(4f);
		GUILayout.EndVertical();

		Section("Why this mod", "code");
		GUILayout.BeginVertical(card, GUILayout.Width(full));
		GUILayout.Label(Lang.T("I made this mod to help myself learn languages. You are welcome to use it and improve it: the code is on GitHub."), middle);
		GUILayout.EndVertical();

		Section("What is inside", "star");
		GUILayout.BeginVertical(card, GUILayout.Width(full));
		foreach (string feature in new[] { "Menus in Chinese with pinyin and English", "Names of the items you look at or hold", "Word wheel and Learn page: Chinese, English, Indonesian, Balinese", "Friend follow and ride, watch mode, third person, daylight", "Cheats and host tools: god mode, stamina, healing, items, levels" })
		{
			GUILayout.Label(Lang.T(feature), middle);
		}
		GUILayout.EndVertical();

		Section("Support the mod", "heart");
		GUILayout.BeginVertical(card, GUILayout.Width(full));
		GUILayout.Label(Lang.T("The mod is free and every feature stays free. A donation is welcome, never required."), middle);
		if (GUILayout.Button(Lang.T("Donate on Sociabuzz"), primary))
		{
			OpenSite(Donate);
		}
		GUILayout.EndVertical();

		Section("Visit us", "globe");
		GUILayout.BeginHorizontal();
		CodeCard(qr, "Company", Site, half);
		CodeCard(personalQr, "Weida", Personal, half);
		GUILayout.EndHorizontal();
		Section("Feedback", "people");
		GUILayout.Label(Lang.T("Found a bug or have an idea? Tell us on Discord, WhatsApp or WeChat. You can also share word files and practise together."), middle);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(Lang.T("Join our Discord"), primary))
		{
			OpenSite(Discord);
		}
		if (GUILayout.Button(Lang.T("Chat on WhatsApp"), primary))
		{
			OpenSite(WhatsApp);
		}
		// WeChat has no web link to open a chat with, so the ID is copied to be searched for.
		if (GUILayout.Button(Lang.T("Copy my WeChat number"), primary))
		{
			GUIUtility.systemCopyBuffer = WeChatNumber;
			weChatCopied = true;
		}
		GUILayout.EndHorizontal();
		GUILayout.Label((weChatCopied ? Lang.T("Copied.") + " " : "") + "WeChat / 微信: " + WeChatNumber, middle);
		if (!weChatQr)
		{
			// Smoothed, not sharp: the picture is larger than it is shown.
			weChatQr = LoadPicture("MyFirstMod.qr-wechat.png");
		}
		if ((bool)weChatQr)
		{
			GUILayout.BeginVertical(card, GUILayout.Width(full));
			GUILayout.Label(Lang.T("Scan in WeChat to add me"), middleBold);
			Rect area = GUILayoutUtility.GetRect(200f, 200f, GUILayout.ExpandWidth(true));
			GUI.DrawTexture(new Rect(area.center.x - 100f, area.y, 200f, 200f), weChatQr, ScaleMode.ScaleToFit);
			GUILayout.EndVertical();
		}

		Section("Open source", "code");
		GUILayout.BeginVertical(card, GUILayout.Width(full));
		GUILayout.Label(Lang.T("MIT License. The Dewata Tech name and logo are not covered."), middle);
		GUILayout.Label(Lang.T("Anyone may use, fork and change it. Keep the credit: Weida and PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia."), middle);
		Rect flag = GUILayoutUtility.GetRect(36f, 24f, GUILayout.ExpandWidth(true));
		GUI.DrawTexture(new Rect(flag.center.x - 18f, flag.y, 36f, 24f), IconPicture("flag-id"), ScaleMode.ScaleToFit);
		GUILayout.Label("dewataai.com  ·  dewatatech.com  ·  agungweida.com", middle);
		if (GUILayout.Button(Lang.T("View the source on GitHub"), primary))
		{
			Application.OpenURL(Source);
			Say("Opening GitHub in your browser.");
		}
		GUILayout.EndVertical();

		GUILayout.Space(8f);
		GUILayout.Label(Lang.T("A fan-made mod, not affiliated with the makers of R.E.P.O.\nUse it with friends who are happy for you to."), middle, GUILayout.Width(full));
	}

	// A code you can scan or click, centred in its own card.
	private void CodeCard(Texture2D code, string name, string url, float width)
	{
		GUILayout.BeginVertical(card, GUILayout.Width(width));
		GUILayout.Label(Lang.T(name), middleBold);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		Rect area = GUILayoutUtility.GetRect(116f, 116f, GUILayout.Width(116f), GUILayout.Height(116f));
		if ((bool)code)
		{
			GUI.DrawTexture(area, code);
			if (GUI.Button(area, GUIContent.none, GUIStyle.none))
			{
				OpenSite(url);
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		if (GUILayout.Button(url.Substring(8), rowButton))
		{
			OpenSite(url);
		}
		GUILayout.EndVertical();
	}

	private void DrawPlayer()
	{
		Section("Healing friends");
		if (IsHost)
		{
			GUILayout.Label(Lang.F("Heal speed: {0}x  ({1} health a second)", HealLock.Speed, HealLock.Speed * 10), muted);
			HealLock.SetSpeed(Mathf.RoundToInt(GUILayout.HorizontalSlider(HealLock.Speed, 1f, 5f)));
			GUILayout.Label(Lang.T("Works for everyone who heals in your game."), muted);
		}
		else
		{
			GUILayout.Label(Lang.T("Faster healing only works when you are the host."), muted);
		}
		GUILayout.Space(8f);
		Section("Cheats");
		bool flag = god;
		god = Switch("God mode", god);
		if (flag && !god)
		{
			Me.playerHealth.godMode = false;
		}
		stamina = Switch("Infinite stamina", stamina);
		bool flag2 = Switch("No knockback", NoKnockback.Enabled);
		if (flag2 != NoKnockback.Enabled)
		{
			NoKnockback.Set(flag2);
		}
		noOvercharge = Switch("Hold monsters with no limit", noOvercharge);
		if (GUILayout.Button(Lang.T("Full heal"), primary))
		{
			Me.playerHealth.Heal(9999);
			Say("Healed.");
		}
		Section("After death");
		endlessHead = Switch("Unlimited head talk (press E)", endlessHead);
		GUILayout.Space(8f);
		if (!IsHost)
		{
			return;
		}
		Section("Upgrades (+1)");
		PunManager pun = PunManager.instance;
		string me = SemiFunc.PlayerGetSteamID(Me);
		Grid(2, new(string, Action)[7]
		{
			("Tumble Wings", delegate
			{
				pun.UpgradePlayerTumbleWings(me);
			}),
			("Health", delegate
			{
				pun.UpgradePlayerHealth(me);
			}),
			("Stamina", delegate
			{
				pun.UpgradePlayerEnergy(me);
			}),
			("Sprint speed", delegate
			{
				pun.UpgradePlayerSprintSpeed(me);
			}),
			("Extra jump", delegate
			{
				pun.UpgradePlayerExtraJump(me);
			}),
			("Grab strength", delegate
			{
				pun.UpgradePlayerGrabStrength(me);
			}),
			("Grab range", delegate
			{
				pun.UpgradePlayerGrabRange(me);
			})
		}, "upgraded.");
		}

	private void DrawMove()
	{
		DrawMovement();
		GUILayout.Space(10f);
		if (GUILayout.Button(Lang.T("Teleport to truck"), primary))
		{
			TeleportToTruck();
		}
		Section(Lang.F("Speed: {0:0.0}x", speed));
		speed = GUILayout.HorizontalSlider(speed, 1f, 100f);
		GUILayout.Space(10f);
		GUILayout.BeginHorizontal();
		float[] array = new float[4] { -5f, -0.5f, 0.5f, 5f };
		for (int i = 0; i < array.Length; i++)
		{
			float num = array[i];
			if (GUILayout.Button(num.ToString("+0.#;-0.#"), small))
			{
				speed = Mathf.Clamp(speed + num, 1f, 100f);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		float[] array2 = new float[5] { 1f, 3f, 10f, 30f, 100f };
		foreach (float num2 in array2)
		{
			if (GUILayout.Button($"{num2}x", small))
			{
				speed = num2;
			}
		}
		GUILayout.EndHorizontal();
		Section(Lang.F("Extra jumps: {0}", extraJumps));
		int num3 = Mathf.RoundToInt(GUILayout.HorizontalSlider(extraJumps, 0f, 100f));
		if (num3 != extraJumps && (bool)PlayerController.instance)
		{
			extraJumps = num3;
			PlayerController.instance.JumpExtra = extraJumps + BoughtJumps();
		}
	}

	private void DrawView()
	{
		DrawPerformance();
		Section("Daylight");
		Settings.StatusBoxes.Value = Switch("Show status boxes (F6)", Settings.StatusBoxes.Value);
		bool day = Switch("Bright like morning, no fog", Daylight.On);
		GUILayout.Label(Lang.F("Brightness: {0:0.0}", Daylight.Brightness), muted);
		float level = GUILayout.HorizontalSlider(Daylight.Brightness, 0.4f, 2f);
		Daylight.Set(day, level);
		GUILayout.Space(8f);
		DrawWatch();
		Section("Looks");
		bool alwaysWings = Switch("Always show Tumble Wings", AlwaysWings.On);
		if (alwaysWings != AlwaysWings.On)
		{
			AlwaysWings.Set(alwaysWings);
		}
		GUILayout.Label(Lang.T("Needs the Tumble Wings upgrade. F7 to see them."), muted);
		Section("Camera");
		thirdPerson = Switch("Third person (F7)", thirdPerson);
		faceView = Switch("Look at my face", faceView);
		GUILayout.Label(Lang.F("Camera distance: {0:0.0}", cameraDistance), muted);
		cameraDistance = GUILayout.HorizontalSlider(cameraDistance, 1f, 6f);
	}

	private void DrawTeam()
	{
		Section(Lang.F("Throw power: {0:0}", throwPower));
		throwPower = GUILayout.HorizontalSlider(throwPower, 5f, 300f);
		GUILayout.Space(12f);
		Section("Players");
		foreach (PlayerAvatar item in SemiFunc.PlayerGetList().ToList())
		{
			GUILayout.BeginHorizontal(card);
			GUILayout.Label(WithHost(item), rowText);
			GUILayout.FlexibleSpace();
			GUILayout.Label(item.deadSet ? Lang.T("Dead") : Lang.F("{0} HP", item.playerHealth.health), rowStatus);
			if (GUILayout.Button(Lang.T(item.deadSet ? "Revive" : "Heal"), rowButton, GUILayout.Width(80f)))
			{
				if (item.deadSet)
				{
					item.Revive();
				}
				else
				{
					item.playerHealth.HealOther(9999, effect: true);
				}
				Say(Lang.F("Done: {0}.", item.playerName));
			}
			if (!item.deadSet && GUILayout.Button(Lang.T("Throw"), rowButton, GUILayout.Width(80f)))
			{
				if (carried == item)
				{
					carried = null;
				}
				Throw(item);
				Say(Lang.F("Threw {0}.", item.playerName));
			}
			if (!item.deadSet && item != Me && GUILayout.Button(Lang.T((carried == item) ? "Drop" : "Carry"), rowButton, GUILayout.Width(80f)))
			{
				carried = ((carried == item) ? null : item);
				nextCarryRefresh = 0f;
				Say(Lang.F(carried ? "Carrying {0}." : "Dropped {0}.", item.playerName));
			}
			GUILayout.EndHorizontal();
		}
	}

	private void ToggleWatch()
	{
		if (WatchMode.On)
		{
			WatchMode.Stop();
			thirdPerson = watchOldThirdPerson;
			if (watchStartedFollow)
			{
				buddyId = null;
				closest = false;
			}
			Say("Watch mode off.");
			return;
		}
		if (!Ready)
		{
			return;
		}
		// Follow the nearest player unless you already picked someone.
		watchStartedFollow = buddyId == null && !closest;
		if (watchStartedFollow)
		{
			closest = true;
			backpack = false;
			hasTrail = false;
		}
		watchOldThirdPerson = thirdPerson;
		open = false;
		WatchMode.Start();
	}

	// Turns your view so the friend stays on screen without touching the mouse.
	private void WatchCamera()
	{
		if (!WatchMode.On || open || !Ready || Me.deadSet || !CameraAim.Instance || !Camera.main)
		{
			return;
		}
		PlayerAvatar buddy = Buddy();
		if (!buddy || buddy.deadSet)
		{
			return;
		}
		Quaternion look;
		if (backpack)
		{
			// Riding along: see where they are going, with both of you in frame.
			thirdPerson = true;
			faceView = false;
			look = Quaternion.Euler(10f, buddy.playerAvatarVisuals.transform.eulerAngles.y + (hangSpot == 1 ? 180f : 0f), 0f);
		}
		else
		{
			Vector3 toBuddy = buddy.transform.position + Vector3.up * 1f - Camera.main.transform.position;
			if (toBuddy.sqrMagnitude < 0.25f)
			{
				return;
			}
			look = Quaternion.LookRotation(toBuddy);
		}
		CameraAim.Instance.SetPlayerAim(look, _setRotation: false);
	}

	private void StopAll()
	{
		if (WatchMode.On)
		{
			ToggleWatch();
		}
		buddyId = null;
		closest = false;
		thirdPerson = false;
		faceView = false;
		Plugin.Logger.LogInfo("Stopped following.");
		Say("Stopped.");
	}

	private void Remember()
	{
		// A follow that only Watch mode started should end with it.
		bool temporary = WatchMode.On && watchStartedFollow;
		string id = (temporary || closest || buddyId == null) ? "" : buddyId;
		string now = string.Join("|", id, !temporary && closest, backpack, hangSpot, faceBack, hangDistance.ToString(CultureInfo.InvariantCulture), topHeight.ToString(CultureInfo.InvariantCulture), upright, heightShift.ToString(CultureInfo.InvariantCulture));
		if (now != remembered)
		{
			remembered = now;
			PlayerPrefs.SetString(Saved, now);
		}
	}

	private void Recall()
	{
		string[] parts = PlayerPrefs.GetString(Saved, "").Split('|');
		if (parts.Length < 6 || parts.Length > 9)
		{
			return;
		}
		buddyId = parts[0] == "" ? null : parts[0];
		bool.TryParse(parts[1], out closest);
		bool.TryParse(parts[2], out backpack);
		// Older saves stored True or False for "in front".
		if (int.TryParse(parts[3], out int spot))
		{
			hangSpot = Mathf.Clamp(spot, 0, 3);
		}
		else
		{
			hangSpot = parts[3] == "True" ? 1 : 0;
		}
		if (parts.Length >= 7 && float.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out float height))
		{
			topHeight = Mathf.Clamp(height, 1.4f, 2.8f);
		}
		bool.TryParse(parts[4], out faceBack);
		if (float.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out float distance))
		{
			hangDistance = Mathf.Clamp(distance, 0.5f, 1.6f);
		}
		if (parts.Length >= 8 && bool.TryParse(parts[7], out bool stand))
		{
			upright = stand;
		}
		if (parts.Length >= 9 && float.TryParse(parts[8], NumberStyles.Float, CultureInfo.InvariantCulture, out float shift))
		{
			heightShift = Mathf.Clamp(shift, -0.8f, 1.8f);
		}
		// Tumbling became the default. Saves from before that are switched over once.
		if (!PlayerPrefs.HasKey("MyFirstMod.LimpDefault"))
		{
			PlayerPrefs.SetInt("MyFirstMod.LimpDefault", 1);
			upright = false;
		}
		if (buddyId != null || closest)
		{
			Application.runInBackground = true;
		}
	}

	private void DrawStatus()
	{
		// Out of the way while one of the game's menus is open.
		bool inMenu = MenuManager.instance && (bool)MenuManager.instance.currentMenuPage;
		if ((buddyId == null && !closest && !WatchMode.On) || !Ready || inMenu || !Settings.StatusBoxes.Value)
		{
			return;
		}
		PlayerAvatar buddy = Buddy();
		BuildTheme();
		Matrix4x4 old = GUI.matrix;
		// Never smaller than three quarters size, so it stays readable in the watch window.
		float scale = Mathf.Max(0.75f, (float)Screen.height / 1080f);
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
		Rect box = new Rect(12f, (float)Screen.height / scale * 0.42f, 250f, 108f);
		Box(box, new Color(0f, 0f, 0f, 0.4f), 10f);
		string name = buddy ? buddy.playerName : Lang.T("Waiting for friend");
		string health = !buddy ? "" : (buddy.deadSet ? Lang.T("Dead") : $"{buddy.playerHealth.health} / {buddy.playerHealth.maxHealth} HP");
		string distance = (!buddy || Me.deadSet) ? "" : $"{Vector3.Distance(Me.transform.position, buddy.transform.position):0} m";
		string state = Lang.T(Me.deadSet ? "You are dead" : (!buddy || buddy.deadSet) ? "Waiting" : !backpack ? "Following" : (!StayUpright && !Me.tumble.isTumbling) ? "Attaching" : Spots[hangSpot]);
		GUI.Label(new Rect(box.x + 12f, box.y + 6f, 230f, 24f), name, rowText);
		GUI.Label(new Rect(box.x + 12f, box.y + 34f, 230f, 24f), $"{health}   {distance}", muted);
		GUI.Label(new Rect(box.x + 12f, box.y + 58f, 230f, 24f), Lang.F("{0}   You: {1} HP", state, Me.playerHealth.health), muted);
		GUI.Label(new Rect(box.x + 12f, box.y + 82f, 230f, 24f), Lang.T("F10 to stop · F6 to hide"), muted);
		DrawProgress(box.x, box.yMax + 8f);
		GUI.matrix = old;
	}

	// The level and everyone on the team, large enough to read at a glance.
	private void DrawProgress(float x, float y)
	{
		RoundDirector round = RoundDirector.instance;
		List<PlayerAvatar> team = SemiFunc.PlayerGetList().Where(p => p && p != Me).ToList();
		Rect box = new Rect(x, y, 250f, 64f + team.Count * 24f);
		Box(box, new Color(0f, 0f, 0f, 0.4f), 10f);
		string level = RunManager.instance ? Lang.F("Level {0}", RunManager.instance.levelsCompleted + 1) : "";
		GUI.Label(new Rect(x + 12f, y + 6f, 230f, 24f), SemiFunc.RunIsShop() ? Lang.T("In the shop") : level, rowText);
		if (round && !SemiFunc.RunIsShop())
		{
			GUI.Label(new Rect(x + 12f, y + 32f, 230f, 24f), Lang.F("Extraction {0} / {1}   ${2:N0} / ${3:N0}", round.extractionPointsCompleted, round.extractionPoints, round.currentHaul, round.extractionHaulGoal), muted);
		}
		for (int i = 0; i < team.Count; i++)
		{
			PlayerAvatar player = team[i];
			GUI.Label(new Rect(x + 12f, y + 58f + i * 24f, 230f, 24f), player.playerName + ": " + (player.deadSet ? Lang.T("Dead") : Lang.F("{0} HP", player.playerHealth.health)), muted);
		}
	}

	private void DrawWatch()
	{
		Section("Watch mode (F9)");
		if (GUILayout.Button(Lang.T(WatchMode.On ? "Stop watching" : "Watch my friend while I work"), WatchMode.On ? danger : primary))
		{
			ToggleWatch();
		}
		GUILayout.Label(Lang.T("Small window on top, 30 FPS, mic muted, beeps if something happens."), muted);
	}

	private const string MyPreset = "MyFirstMod.MyPreset";

	// Position, upright, face view, face backwards, distance, up/down, side, top height.
	private static readonly (string name, string values)[] Presets =
	{
		("Backpack", "0|False|False|True|0.9|0|0.7|1.9"),
		("Face to face", "1|False|True|True|1.4|0|0|1.9"),
		("Left side", "3|False|True|False|1.2|0|0.7|1.9"),
		("On top", "2|False|False|False|0.9|0|0.7|2.4"),
		("Gentle ride", "0|True|False|False|0.9|0|0.7|1.9")
	};

	private void DrawPresets()
	{
		GUILayout.Label(Lang.T("Presets (Gentle ride knocks them least)"), muted);
		Grid(3, Presets.Select(p => (p.name, (Action)(() => ApplyPreset(p.values)))).ToArray(), "selected.", new[] { "backpack", "people", "left", "up", "heart" });
		GUILayout.BeginHorizontal();
		bool starClicked = GUILayout.Button(Lang.T("Use my preset"), small);
		ButtonIcon("star");
		if (starClicked)
		{
			if (PlayerPrefs.HasKey(MyPreset))
			{
				ApplyPreset(PlayerPrefs.GetString(MyPreset));
				Say("Using your preset.");
			}
			else
			{
				Say("Save one first.");
			}
		}
		bool saveClicked = GUILayout.Button(Lang.T("Save current as mine"), small);
		ButtonIcon("save");
		if (saveClicked)
		{
			PlayerPrefs.SetString(MyPreset, string.Join("|", hangSpot, upright, faceCam, faceBack, Number(hangDistance), Number(heightShift), Number(frontSide), Number(topHeight)));
			Say("Saved as your preset.");
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
	}

	private static string Number(float value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	private void ApplyPreset(string values)
	{
		string[] parts = values.Split('|');
		if (parts.Length != 8 || !int.TryParse(parts[0], out int spot))
		{
			return;
		}
		hangSpot = Mathf.Clamp(spot, 0, 3);
		bool.TryParse(parts[1], out upright);
		bool.TryParse(parts[2], out faceCam);
		bool.TryParse(parts[3], out faceBack);
		float.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out hangDistance);
		float.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out heightShift);
		float.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out frontSide);
		float.TryParse(parts[7], NumberStyles.Float, CultureInfo.InvariantCulture, out topHeight);
		PlayerPrefs.SetInt("MyFirstMod.FaceCam", faceCam ? 1 : 0);
		// A preset always means riding; forget any spot your friend dragged you to.
		backpack = true;
		placed = null;
		thirdPerson = true;
	}

	private void DrawBuddy()
	{
		Section("Healing", "heart");
		HealLock.Lock = Switch("Lock heal (tap grab once, tap again to stop)", HealLock.Lock);
		HealLock.AutoHeal = Switch("Auto heal the friend I follow", HealLock.AutoHeal);
		Section("Presets", "star");
		DrawPresets();
		Section("View", "eye");
		bool watchFace = Switch("Always look at their face", faceCam);
		if (watchFace != faceCam)
		{
			faceCam = watchFace;
			PlayerPrefs.SetInt("MyFirstMod.FaceCam", faceCam ? 1 : 0);
			thirdPerson |= faceCam;
		}
		Section("Backpack", "backpack");
		upright = Switch("Stay upright (less knockback)", upright);
		Section(Lang.F("Position: {0}", Lang.T(Spots[hangSpot])), "pin");
		Grid(2, Spots.Select((name, i) => (name, (Action)(() =>
		{
			hangSpot = i;
			placed = null;
		}))).ToArray(), "selected.");
		if (hangSpot == 1)
		{
			GUILayout.Label(Lang.F("Side from their view: {0:0.0} (left - / right +)", frontSide), muted);
			frontSide = GUILayout.HorizontalSlider(frontSide, -1.5f, 1.5f);
			GUILayout.Space(8f);
		}
		if (hangSpot != 2)
		{
			GUILayout.Label(Lang.F("Up / down: {0:+0.0;-0.0;0.0}", heightShift), muted);
			heightShift = GUILayout.HorizontalSlider(heightShift, -0.8f, 1.8f);
			GUILayout.Space(8f);
		}
		if (hangSpot == 1)
		{
			GUILayout.Label(Lang.T("In front you always tumble, even with Stay upright on."), muted);
		}
		if (!StayUpright)
		{
			GUILayout.Label(Lang.T("Your friend can grab you and move you where they like."), muted);
		}
		if (hangSpot == 2)
		{
			GUILayout.Label(Lang.F("Height above them: {0:0.0}", topHeight), muted);
			topHeight = GUILayout.HorizontalSlider(topHeight, 1.4f, 2.8f);
			GUILayout.Space(8f);
		}
		faceBack = Switch("Backpack faces backwards", faceBack);
		GUILayout.Label(Lang.F("Backpack distance: {0:0.00} (further = fewer bumps)", hangDistance), muted);
		hangDistance = GUILayout.HorizontalSlider(hangDistance, 0.5f, 1.6f);
		GUILayout.Space(8f);
		Section("Friends", "people");
		GUILayout.BeginHorizontal(card);
		Icon("people", 22f);
		GUILayout.Label(Lang.T("Closest player"), rowText);
		GUILayout.FlexibleSpace();
		if (closest)
		{
			GUILayout.Label(Lang.T(backpack ? "Backpack" : "Following"), rowStatus);
			if (GUILayout.Button(Lang.T("Stop"), rowButton, GUILayout.Width(80f)))
			{
				buddyId = null;
				closest = false;
				Say("Stopped.");
			}
		}
		else
		{
			bool followNear = GUILayout.Button(Lang.T("Follow"), rowButton, GUILayout.Width(80f));
			bool carryNear = GUILayout.Button(Lang.T("Backpack"), rowButton, GUILayout.Width(80f));
			if (followNear || carryNear)
			{
				buddyId = null;
				closest = true;
				backpack = carryNear;
				hasTrail = false;
				Application.runInBackground = true;
				Say("Using the closest player. Press F8 to close.");
			}
		}
		GUILayout.EndHorizontal();
		bool any = false;
		foreach (PlayerAvatar player in SemiFunc.PlayerGetList().ToList())
		{
			if (player == Me)
			{
				continue;
			}
			any = true;
			string id = SemiFunc.PlayerGetSteamID(player);
			GUILayout.BeginHorizontal(card);
			Icon("person", 22f);
			GUILayout.Label(WithHost(player), rowText);
			GUILayout.FlexibleSpace();
			if (buddyId == id)
			{
				GUILayout.Label(Lang.T(backpack ? "Backpack" : "Following"), rowStatus);
				if (GUILayout.Button(Lang.T("Stop"), rowButton, GUILayout.Width(80f)))
				{
					buddyId = null;
					closest = false;
					Say("Stopped.");
				}
			}
			else
			{
				bool follow = GUILayout.Button(Lang.T("Follow"), rowButton, GUILayout.Width(80f));
				bool carry = GUILayout.Button(Lang.T("Backpack"), rowButton, GUILayout.Width(80f));
				if (follow || carry)
				{
					buddyId = id;
					closest = false;
					backpack = carry;
					hasTrail = false;
					// Keep the game running while you are in another window.
					Application.runInBackground = true;
					Say(Lang.F(carry ? "Hanging on {0}. Press F8 to close." : "Following {0}. Press F8 to close.", player.playerName));
				}
			}
			GUILayout.EndHorizontal();
		}
		if (!any)
		{
			GUILayout.Label(Lang.T("No other players in this game."), muted);
		}
	}

	private bool BuddyAlive()
	{
		if (buddyId == null && !closest)
		{
			return false;
		}
		PlayerAvatar buddy = Buddy();
		return (bool)buddy && !buddy.deadSet;
	}

	private PlayerAvatar Buddy()
	{
		List<PlayerAvatar> players = SemiFunc.PlayerGetList();
		PlayerAvatar buddy = buddyId == null ? null : players.FirstOrDefault(p => p != Me && SemiFunc.PlayerGetSteamID(p) == buddyId);
		// Stick with the same person until they die or leave, so you don't jump between two players.
		if (!closest || ((bool)buddy && !buddy.deadSet))
		{
			return buddy;
		}
		Vector3 from = (Me.deadSet && (bool)Me.playerDeathHead) ? Me.playerDeathHead.transform.position : Me.transform.position;
		buddy = players.Where(p => p && p != Me && !p.deadSet && !p.isDisabled)
			.OrderBy(p => Vector3.Distance(from, p.transform.position))
			.FirstOrDefault();
		buddyId = buddy ? SemiFunc.PlayerGetSteamID(buddy) : null;
		hasTrail = false;
		return buddy;
	}

	private void StayWithBuddy()
	{
		if (!Ready || Me.deadSet)
		{
			hasTrail = false;
			hanging = false;
			hangTarget = null;
			if (Ready)
			{
				WatchBuddy();
			}
			return;
		}
		PlayerAvatar buddy = Buddy();
		if (buddy && !buddy.deadSet && backpack && !StayUpright)
		{
			HangOn(buddy);
			return;
		}
		if (hanging)
		{
			StandUp();
			return;
		}
		if ((bool)buddy && !buddy.deadSet && backpack && StayUpright && !((bool)Me.tumble && Me.tumble.isTumbling))
		{
			RideUpright(buddy);
			return;
		}
		riding = false;
		if (!buddy || buddy.deadSet || ((bool)Me.tumble && Me.tumble.isTumbling))
		{
			// Wait here until they load in or get revived, or until you are back on your feet.
			hasTrail = false;
			return;
		}
		Vector3 at = ((bool)buddy.tumble && buddy.tumble.isTumbling) ? buddy.tumble.physGrabObject.transform.position : buddy.transform.position;
		// Follow only to places the friend has stood, so you never end up inside a wall.
		if (!hasTrail || Vector3.Distance(at, buddyLast) > 8f)
		{
			buddyTrail = buddyLast = at;
			hasTrail = true;
		}
		else if (Vector3.Distance(at, buddyLast) > 1.5f)
		{
			buddyTrail = buddyLast;
			buddyLast = at;
		}
		if (Vector3.Distance(PlayerController.instance.transform.position, at) > 3f)
		{
			MoveMe(buddyTrail + Vector3.up * 0.2f);
		}
	}

	// While dead, keeps your view behind the friend's back. The host can also
	// carry your head there; the game does not let a guest move it.
	private void WatchBuddy()
	{
		SpectateCamera view = SpectateCamera.instance;
		if (!view || !view.CheckState(SpectateCamera.State.Normal))
		{
			return;
		}
		PlayerAvatar buddy = Buddy();
		if (!buddy || buddy.deadSet || buddy.isDisabled)
		{
			return;
		}
		if (view.player != buddy)
		{
			view.playerOverride = buddy;
			view.PlayerSwitch();
		}
		view.normalAimHorizontal = buddy.playerAvatarVisuals.transform.eulerAngles.y;
		view.normalAimVertical = 15f;
		PlayerDeathHead head = Me.playerDeathHead;
		if (backpack && IsHost && head && head.triggered)
		{
			BackPose(buddy, out Vector3 position, out Quaternion rotation);
			head.physGrabObject.Teleport(position, rotation);
			head.physGrabObject.rb.linearVelocity = Vector3.zero;
		}
	}

	// Your own movement is run by your game, so this needs no requests to the host.
	private void RideUpright(PlayerAvatar buddy)
	{
		BackPose(buddy, out Vector3 target, out _);
		if (hangSpot != 2)
		{
			// Your position is measured from your feet, not the middle of your body.
			target += Vector3.down * 0.4f;
		}
		PlayerController controller = PlayerController.instance;
		if (!riding || Vector3.Distance(ridePosition, target) > 4f)
		{
			ridePosition = target;
			riding = true;
		}
		else
		{
			ridePosition = Vector3.Lerp(ridePosition, target, 1f - Mathf.Exp(-18f * Time.fixedDeltaTime));
		}
		MoveMe(ridePosition);
	}

	private bool HeldBy(PlayerAvatar buddy)
	{
		PhysGrabber grabber = buddy ? buddy.physGrabber : null;
		return (bool)grabber && grabber.grabbed && (bool)Me.tumble && grabber.grabbedPhysGrabObject == Me.tumble.physGrabObject;
	}

	private static Vector3 Where(PlayerAvatar buddy)
	{
		return ((bool)buddy.tumble && buddy.tumble.isTumbling) ? buddy.tumble.physGrabObject.transform.position : buddy.transform.position;
	}

	private static Quaternion Facing(PlayerAvatar buddy)
	{
		return Quaternion.Euler(0f, buddy.playerAvatarVisuals.transform.eulerAngles.y, 0f);
	}

	private void HangOn(PlayerAvatar buddy)
	{
		// 20 updates a second is enough to look attached without flooding the network.
		if (Time.time < nextHang)
		{
			return;
		}
		float step = 0.05f;
		nextHang = Time.time + step;
		PlayerTumble tumble = Me.tumble;
		hanging = true;
		if (!tumble.isTumbling)
		{
			// Sent as your own input so that "No knockback" does not block it.
			tumble.TumbleRequest(_isTumbling: true, _playerInput: true);
			return;
		}
		tumble.TumbleOverrideTime(0.5f);
		hangTarget = buddy;
		if (HeldBy(buddy))
		{
			// Let them move you.
			held = true;
			return;
		}
		if (held)
		{
			held = false;
			PhysGrabObject mine = tumble.physGrabObject;
			placed = Vector3.ClampMagnitude(Quaternion.Inverse(Facing(buddy)) * (mine.transform.position - Where(buddy)), 3f);
			// Drop any speed left from being dragged.
			tumble.TumbleForce(-mine.rbVelocity * mine.rb.mass);
		}
		BackPose(buddy, out Vector3 back, out Quaternion turn);
		tumble.physGrabObject.Teleport(back, turn);
		// Teleporting keeps the old speed, so cancel the gravity that would otherwise build up.
		Rigidbody body = tumble.physGrabObject.rb;
		Vector3 gravity = Physics.gravity - Vector3.up * (tumble.customGravity / body.mass);
		tumble.TumbleForce(-gravity * body.mass * step);
	}

	private void BackPose(PlayerAvatar buddy, out Vector3 position, out Quaternion rotation)
	{
		bool limp = (bool)buddy.tumble && buddy.tumble.isTumbling;
		Vector3 at = limp ? buddy.tumble.physGrabObject.transform.position : buddy.transform.position;
		Vector3 facing = Vector3.ProjectOnPlane(buddy.playerAvatarVisuals.transform.forward, Vector3.up).normalized;
		Vector3 back = hangSpot == 2
			? at + Vector3.up * (limp ? topHeight - 0.5f : topHeight)
			: at + Vector3.up * (limp ? 0.5f : 1f) + facing * (hangSpot == 1 ? hangDistance : -hangDistance);
		if (hangSpot == 1)
		{
			// Off to their right so the middle of their view stays clear.
			back += Facing(buddy) * new Vector3(frontSide, -0.2f, 0f);
		}
		if (hangSpot == 3)
		{
			back = at + Vector3.up * (limp ? 0.5f : 1f) + Facing(buddy) * new Vector3(-hangDistance, 0f, 0f);
		}
		if (hangSpot != 2)
		{
			back += Vector3.up * heightShift;
		}
		if (placed.HasValue)
		{
			back = at + Facing(buddy) * placed.Value;
		}
		position = back;
		Vector3 toFriend = Vector3.ProjectOnPlane(at - back, Vector3.up);
		if (faceCam && toFriend.sqrMagnitude > 0.04f)
		{
			rotation = Quaternion.LookRotation(toFriend);
			return;
		}
		Vector3 forward = facing == Vector3.zero ? Vector3.forward : facing;
		rotation = Quaternion.LookRotation(faceBack ? -forward : forward);
	}

	// The host's updates for your own body arrive late, so applying them next to ours makes
	// you jump between two places. While attached, ignore them and glide with the friend.
	private void PinToBack()
	{
		if (!hanging || !Ready || Me.deadSet || !hangTarget || HeldBy(hangTarget) || held || SemiFunc.IsMasterClientOrSingleplayer() || !Me.tumble.isTumbling)
		{
			Unpin();
			return;
		}
		PhysGrabObject body = Me.tumble.physGrabObject;
		BackPose(hangTarget, out Vector3 position, out Quaternion rotation);
		if (pinned != body)
		{
			Unpin();
			pinned = body;
			body.photonTransformView.enabled = false;
			pinPosition = position;
			pinRotation = rotation;
		}
		else if (pinFrame != Time.frameCount)
		{
			// Height is eased more gently than the rest, which hides jumps and head bob.
			if (Vector3.Distance(pinPosition, position) > 4f)
			{
				pinPosition = position;
			}
			else
			{
				float flat = 1f - Mathf.Exp(-18f * Time.deltaTime);
				float height = 1f - Mathf.Exp(-9f * Time.deltaTime);
				pinPosition = new Vector3(Mathf.Lerp(pinPosition.x, position.x, flat), Mathf.Lerp(pinPosition.y, position.y, height), Mathf.Lerp(pinPosition.z, position.z, flat));
			}
			pinRotation = Quaternion.Slerp(pinRotation, rotation, 1f - Mathf.Exp(-10f * Time.deltaTime));
		}
		pinFrame = Time.frameCount;
		body.rb.isKinematic = true;
		body.rb.position = pinPosition;
		body.rb.rotation = pinRotation;
		body.transform.SetPositionAndRotation(pinPosition, pinRotation);
	}

	private void Unpin()
	{
		if ((bool)pinned)
		{
			pinned.photonTransformView.enabled = true;
		}
		pinned = null;
	}

	// The game thinks you are falling while you ride along, so mute the wind and tumbling noises.
	private void QuietHanging()
	{
		PlayerCollisionController falls = PlayerController.instance ? PlayerController.instance.CollisionController : null;
		if ((bool)falls)
		{
			falls.OverrideDisableFallLoop(0.5f);
		}
		if ((bool)Me.tumble)
		{
			Me.tumble.tumbleMoveSoundDisableTimer = 0.5f;
			PhysGrabObject body = Me.tumble.physGrabObject;
			if ((bool)body && (bool)body.impactDetector)
			{
				// Thuds from your body scraping walls and door frames.
				mutedImpacts = body.impactDetector;
				mutedImpacts.OverrideImpactAudioDisable(0.5f);
			}
		}
	}

	// For a guest the game never counts this mute down, so it has to be cleared by hand.
	private void Unmute()
	{
		if ((bool)mutedImpacts)
		{
			mutedImpacts.impactAudioOverrideDisableTimer = 0f;
		}
		mutedImpacts = null;
	}

	// Third person while riding. Only switched at the start and end, so F7 still works in between.
	private void RideView()
	{
		bool attached = backpack && Ready && !Me.deadSet && BuddyAlive() && (hanging || riding);
		if (attached == wasAttached)
		{
			return;
		}
		wasAttached = attached;
		if (attached)
		{
			thirdPerson = true;
			faceView = false;
		}
		else
		{
			// Back to first person, whether you got off or your friend died.
			thirdPerson = false;
			faceView = false;
		}
	}

	private void StandUp()
	{
		hangTarget = null;
		if (!Me.tumble.isTumbling)
		{
			hanging = false;
		}
		else if (Time.time >= nextHang)
		{
			// The host refuses this until the hold set above has run out, so keep asking.
			nextHang = Time.time + 0.25f;
			Me.tumble.TumbleRequest(_isTumbling: false, _playerInput: true);
		}
	}

	private static void MoveMe(Vector3 position)
	{
		Rigidbody rb = PlayerController.instance.rb;
		if ((bool)rb)
		{
			rb.position = position;
			// A frozen body has no speed to clear, and setting one only logs warnings.
			if (!rb.isKinematic)
			{
				rb.linearVelocity = Vector3.zero;
			}
		}
		PlayerController.instance.transform.position = position;
	}

	private void FixedUpdate()
	{
		StayWithBuddy();
		PinToBack();
		if (!carried)
		{
			return;
		}
		if (!Ready || !IsHost || carried.deadSet)
		{
			carried = null;
			return;
		}
		if (Time.time >= nextCarryRefresh)
		{
			nextCarryRefresh = Time.time + 0.25f;
			carried.tumble.TumbleRequest(_isTumbling: true, _playerInput: false);
			carried.tumble.TumbleOverrideTime(0.5f);
		}
		Vector3 normalized = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
		PhysGrabObject physGrabObject = carried.tumble.physGrabObject;
		physGrabObject.Teleport(Me.transform.position + Vector3.up * 1.6f + normalized * 0.6f, physGrabObject.transform.rotation);
		physGrabObject.rb.linearVelocity = Vector3.zero;
	}

	private void Throw(PlayerAvatar player)
	{
		Vector3 normalized = (Camera.main.transform.forward + Vector3.up * 0.6f).normalized;
		player.tumble.TumbleRequest(_isTumbling: true, _playerInput: false);
		player.tumble.TumbleOverrideTime(2f);
		player.tumble.TumbleForce(normalized * throwPower);
	}

	private void DrawItems()
	{
		Section("Spawn item in front of you");
		search = GUILayout.TextField(search);
		(string, Action)[] array = (from i in StatsManager.instance.itemDictionary.Values
			where (bool)i && !i.disabled && i.physicalItem && i.prefab != null && i.prefab.IsValid()
			where i.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
			orderby i.name
			select ((string, Action))(i.name.Replace("Item ", ""), delegate
			{
				Spawn(i);
			})).ToArray();
		if (array.Length == 0)
		{
			GUILayout.Label(Lang.T("No item matches your search."), muted);
		}
		Grid(2, array, "spawned.");
	}

	private void TeleportToTruck()
	{
		TruckSafetySpawnPoint instance = TruckSafetySpawnPoint.instance;
		if (!instance)
		{
			Say("No truck in this level.");
			return;
		}
		if (Me.deadSet || ((bool)Me.tumble && Me.tumble.isTumbling))
		{
			Say("Stand up first.");
			return;
		}
		Vector3 vector = instance.transform.position + Vector3.up * 0.2f;
		Rigidbody rb = PlayerController.instance.rb;
		if ((bool)rb)
		{
			rb.position = vector;
			rb.linearVelocity = Vector3.zero;
		}
		PlayerController.instance.transform.position = vector;
		Plugin.Logger.LogInfo($"Teleported to the truck at {vector}");
		Say("Teleported to the truck.");
	}

	private static int BoughtJumps()
	{
		int value;
		return StatsManager.instance.playerUpgradeExtraJump.TryGetValue(SemiFunc.PlayerGetSteamID(Me), out value) ? value : 0;
	}

	private static void Spawn(Item item, float side = 0f)
	{
		Transform transform = Camera.main.transform;
		Vector3 position = transform.position + transform.forward * 1.5f + transform.right * side;
		if (SemiFunc.IsMultiplayer())
		{
			PhotonNetwork.InstantiateRoomObject(item.prefab.ResourcePath, position, Quaternion.identity, 0);
		}
		else
		{
			UnityEngine.Object.Instantiate(item.prefab.Prefab, position, Quaternion.identity);
		}
	}

	private void DrawGuns()
	{
		Item[] guns = StatsManager.instance.itemDictionary.Values
			.Where(i => i && !i.disabled && i.physicalItem && i.prefab != null && i.prefab.IsValid())
			.Where(i => i.itemType == SemiFunc.itemType.gun || i.itemType == SemiFunc.itemType.launcher)
			.OrderBy(i => i.name)
			.ToArray();
		Section("Spawn a gun in front of you");
		if (guns.Length == 0)
		{
			GUILayout.Label(Lang.T("No guns found in this game version."), muted);
			return;
		}
		Grid(2, guns.Select(i => (i.name.Replace("Item ", ""), (Action)(() => Spawn(i)))).ToArray(), "spawned.");
		GUILayout.Space(10f);
		if (GUILayout.Button(Lang.T("Spawn one of each"), primary))
		{
			// Spread them sideways so their colliders do not overlap and fling them apart.
			for (int n = 0; n < guns.Length; n++)
			{
				Spawn(guns[n], (n - (guns.Length - 1) / 2f) * 0.6f);
			}
			Say(Lang.F("Spawned {0} guns.", guns.Length));
		}
	}

	private void DrawWorld()
	{
		Section("Money");
		GUILayout.Label($"${SemiFunc.StatGetRunCurrency()}K", big);
		Grid(2, new(string, Action)[2]
		{
			("+10K", delegate
			{
				AddMoney(10);
			}),
			("+100K", delegate
			{
				AddMoney(100);
			})
		}, "added.");
		Section("Shop");
		if (!SemiFunc.RunIsShop())
		{
			GUILayout.Label(Lang.T("Go to the shop to use this."), muted);
		}
		else if (GUILayout.Button(Lang.T("Bring all shop items to me"), primary))
		{
			GatherShopItems();
		}
		Section("Loot magnet");
		Grid(2, new(string, Action)[2]
		{
			("Loot to truck", delegate
			{
				PullLoot(TruckSafetySpawnPoint.instance ? TruckSafetySpawnPoint.instance.transform : null);
			}),
			("Loot to me", delegate
			{
				PullLoot(Me.transform);
			})
		}, "done.");
		Section("Enemies");
		if (!GUILayout.Button(Lang.T("Despawn all enemies"), danger))
		{
			return;
		}
		foreach (EnemyParent item in EnemyDirector.instance.enemiesSpawned.ToList())
		{
			if ((bool)item && item.Spawned)
			{
				item.Despawn();
			}
		}
		Say("Enemies despawned.");
	}

	private void GatherShopItems()
	{
		Transform transform = Me.transform;
		Vector3 normalized = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
		Vector3 vector = Vector3.Cross(Vector3.up, normalized);
		ItemAttributes[] array = (from i in UnityEngine.Object.FindObjectsByType<ItemAttributes>(FindObjectsSortMode.None)
			where i.shopItem
			select i).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			PhysGrabObject component = array[num].GetComponent<PhysGrabObject>();
			if ((bool)component)
			{
				Vector3 position = transform.position + normalized * (1f + (float)(num / 4 % 4) * 0.5f) + vector * (((float)(num % 4) - 1.5f) * 0.5f) + Vector3.up * (0.8f + (float)(num / 16) * 0.5f);
				component.Teleport(position, component.transform.rotation);
			}
		}
		Say(Lang.F("Moved {0} shop items to you.", array.Length));
	}

	private static void PullLoot(Transform target)
	{
		if (!target)
		{
			return;
		}
		ValuableObject[] array = UnityEngine.Object.FindObjectsByType<ValuableObject>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			PhysGrabObject component = array[i].GetComponent<PhysGrabObject>();
			if ((bool)component)
			{
				Vector3 vector = new Vector3(((float)(i % 4) - 1.5f) * 0.45f, 1f + (float)(i / 16) * 0.5f, ((float)(i / 4 % 4) - 1.5f) * 0.45f);
				component.Teleport(target.position + vector, component.transform.rotation);
			}
		}
	}

	private static void AddMoney(int amount)
	{
		SemiFunc.StatSetRunCurrency(SemiFunc.StatGetRunCurrency() + amount);
	}

	private static Color Rgb(byte r, byte g, byte b)
	{
		return new Color32(r, g, b, byte.MaxValue);
	}

	private void Say(string text)
	{
		message = Lang.T(text);
		messageUntil = Time.unscaledTime + 2.5f;
	}

	private Font standardFont;

	private Font chineseFont;

	private void BuildTheme()
	{
		if (skin && Lang.Chinese && !chineseFont)
		{
			chineseFont = ChineseFont();
		}
		if (skin)
		{
			skin.font = Lang.Chinese ? chineseFont : standardFont;
		}
		if (!skin)
		{
			skin = UnityEngine.Object.Instantiate(GUI.skin);
			standardFont = skin.font;
			skin.hideFlags = HideFlags.HideAndDontSave;
			GUIStyle gUIStyle = skin.window;
			// Clear: the background is drawn by hand, so its strength can be changed.
		Paint(gUIStyle, Rounded(Color.clear), Text);
			gUIStyle.padding = new RectOffset();
			GUIStyle button = skin.button;
			Paint(button, Rounded(Card), Text);
			GUIStyleState hover = button.hover;
			Texture2D background = (button.active.background = Rounded(Hover));
			hover.background = background;
			button.fontSize = 14;
			button.alignment = TextAnchor.MiddleCenter;
			button.fixedHeight = 34f;
			button.margin = new RectOffset(3, 3, 3, 3);
			small = new GUIStyle(button)
			{
				fontSize = 12,
				fixedHeight = 28f
			};
			primary = Solid(button, Accent, Ink);
			danger = Solid(button, Red, Color.white);
			tabOn = Solid(button, Accent, Ink);
			tabOff = new GUIStyle(button);
			Paint(tabOff, Rounded(Back), Dim);
			tabOff.hover.background = Rounded(Card);
			// Names start after the icon, so the two never touch.
			foreach (GUIStyle side in new[] { tabOn, tabOff })
			{
				side.alignment = TextAnchor.MiddleLeft;
				side.padding = new RectOffset(36, 4, side.padding.top, side.padding.bottom);
			}
			switchRow = new GUIStyle(button)
			{
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(14, 14, 0, 0),
				fixedHeight = 40f
			};
			card = new GUIStyle
			{
				padding = new RectOffset(12, 6, 6, 6),
				margin = new RectOffset(3, 3, 3, 3),
				border = new RectOffset(8, 8, 8, 8)
			};
			card.normal.background = Rounded(Card);
			GUIStyle textField = skin.textField;
			Paint(textField, Rounded(Card), Text);
			textField.fontSize = 14;
			textField.fixedHeight = 32f;
			textField.alignment = TextAnchor.MiddleLeft;
			textField.padding = new RectOffset(10, 10, 0, 0);
			skin.verticalScrollbar = new GUIStyle(skin.verticalScrollbar)
			{
				fixedWidth = 8f
			};
			skin.verticalScrollbar.normal.background = Rounded(Header);
			skin.verticalScrollbar.border = new RectOffset(3, 3, 8, 8);
			skin.verticalScrollbarThumb = new GUIStyle(skin.verticalScrollbarThumb)
			{
				fixedWidth = 8f
			};
			skin.verticalScrollbarThumb.normal.background = Rounded(Hover);
			skin.verticalScrollbarThumb.border = new RectOffset(3, 3, 8, 8);
			// Big sliders: the whole 30 pixel strip can be grabbed, not just the thin line.
			GUIStyle track = new GUIStyle
			{
				fixedHeight = 30f,
				margin = new RectOffset(4, 4, 6, 6),
				border = new RectOffset(6, 6, 0, 0)
			};
			track.normal.background = TrackPicture();
			skin.horizontalSlider = track;
			GUIStyle knob = new GUIStyle
			{
				fixedWidth = 30f,
				fixedHeight = 30f
			};
			Color blue = new Color(0.25f, 0.62f, 1f);
			knob.normal.background = KnobPicture(blue);
			knob.hover.background = knob.active.background = KnobPicture(Color.Lerp(blue, Color.white, 0.35f));
			skin.horizontalSliderThumb = knob;
			credit = Label(10, Dim, FontStyle.Normal);
			credit.alignment = TextAnchor.MiddleCenter;
			logo = LoadLogo();
			title = Label(17, Text, FontStyle.Bold);
			title.alignment = TextAnchor.MiddleLeft;
			muted = Label(12, Dim, FontStyle.Normal);
			rowText = Label(14, Text, FontStyle.Normal);
			rowText.alignment = TextAnchor.MiddleLeft;
			rowText.fixedHeight = 28f;
			rowText.margin = new RectOffset(3, 3, 3, 3);
			rowStatus = new GUIStyle(rowText)
			{
				fontSize = 12
			};
			rowStatus.normal.textColor = Dim;
			rowButton = new GUIStyle(small);
			Paint(rowButton, Rounded(Hover), Text);
			rowButton.hover.background = rowButton.active.background = Rounded(Color.Lerp(Hover, Color.white, 0.15f));
			big = Label(28, Accent, FontStyle.Bold);
			hostBadge = Label(11, Accent, FontStyle.Bold);
			hostBadge.alignment = TextAnchor.MiddleCenter;
			guestBadge = new GUIStyle(hostBadge);
			guestBadge.normal.textColor = Text;
		}
	}

	private GUIStyle Label(int size, Color color, FontStyle style)
	{
		GUIStyle gUIStyle = new GUIStyle(skin.label)
		{
			fontSize = size,
			fontStyle = style,
			wordWrap = false
		};
		gUIStyle.normal.textColor = color;
		return gUIStyle;
	}

	private static GUIStyle Solid(GUIStyle from, Color color, Color text)
	{
		GUIStyle gUIStyle = new GUIStyle(from)
		{
			fontStyle = FontStyle.Bold
		};
		Paint(gUIStyle, Rounded(color), text);
		GUIStyleState hover = gUIStyle.hover;
		Texture2D background = (gUIStyle.active.background = Rounded(Color.Lerp(color, Color.white, 0.15f)));
		hover.background = background;
		return gUIStyle;
	}

	private static void Paint(GUIStyle style, Texture2D background, Color text)
	{
		GUIStyleState[] array = new GUIStyleState[8] { style.normal, style.hover, style.active, style.focused, style.onNormal, style.onHover, style.onActive, style.onFocused };
		foreach (GUIStyleState gUIStyleState in array)
		{
			gUIStyleState.background = background;
			gUIStyleState.textColor = text;
		}
		style.border = new RectOffset(8, 8, 8, 8);
	}

	private static Texture2D Rounded(Color color)
	{
		Texture2D texture2D = new Texture2D(24, 24, TextureFormat.RGBA32, mipChain: false)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 24; j++)
			{
				texture2D.SetPixel(i, j, color);
			}
		}
		texture2D.Apply();
		pictures.Add(texture2D);
		return texture2D;
	}

	// A 10 pixel line in the middle of a 30 pixel tall picture.
	private static Texture2D TrackPicture()
	{
		return Picture(30, 30, (x, y) =>
		{
			float side = Mathf.Max(5f - x, x - 25f, 0f);
			float inside = Mathf.Clamp01(5.5f - Mathf.Sqrt(side * side + (y - 15f) * (y - 15f)));
			return new Color(0.42f, 0.45f, 0.53f, inside);
		});
	}

	// A round knob: a white ring around a coloured middle.
	private static Texture2D KnobPicture(Color middle)
	{
		return Picture(30, 30, (x, y) =>
		{
			float distance = Mathf.Sqrt((x - 15f) * (x - 15f) + (y - 15f) * (y - 15f));
			Color colour = Color.Lerp(middle, Color.white, Mathf.Clamp01(distance - 8.5f));
			colour.a = Mathf.Clamp01(14.5f - distance);
			return colour;
		});
	}

	private static Texture2D Picture(int width, int height, Func<float, float, Color> paint)
	{
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				texture.SetPixel(x, y, paint(x + 0.5f, y + 0.5f));
			}
		}
		texture.Apply();
		pictures.Add(texture);
		return texture;
	}

	private static void Box(Rect rect, Color color, float radius)
	{
		GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, alphaBlend: true, 0f, color, 0f, 0f);
	}

	private readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();

	private Texture2D IconPicture(string name)
	{
		if (!icons.TryGetValue(name, out Texture2D icon) || !icon)
		{
			icons[name] = icon = LoadPicture($"MyFirstMod.icon.{name}.png");
		}
		return icon;
	}

	private void TabIcon(int index, float top)
	{
		Texture2D icon = IconPicture(TabIcons[index]);
		if ((bool)icon)
		{
			GUI.DrawTexture(new Rect(22f, top + 9f, 16f, 16f), icon, ScaleMode.ScaleToFit);
		}
	}

	// Draws a picture at the left of the button that was just laid out.
	private void ButtonIcon(string name)
	{
		Texture2D icon = IconPicture(name);
		Rect button = GUILayoutUtility.GetLastRect();
		if ((bool)icon)
		{
			GUI.DrawTexture(new Rect(button.x + 9f, button.center.y - 10f, 20f, 20f), icon, ScaleMode.ScaleToFit);
		}
	}

	private void Icon(string name, float size)
	{
		Texture2D icon = IconPicture(name);
		Rect area = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
		if ((bool)icon)
		{
			GUI.DrawTexture(area, icon, ScaleMode.ScaleToFit);
		}
	}

	private void Section(string name, string icon)
	{
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal();
		Icon(icon, 20f);
		GUILayout.Space(4f);
		GUILayout.Label(Lang.T(name).ToUpperInvariant(), muted);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
	}

	private void Section(string name)
	{
		Section(name, TabIcons[Mathf.Clamp(tab, 0, TabIcons.Length - 1)]);
	}

	private bool Switch(string name, bool on)
	{
		if (GUILayout.Button(Lang.T(name), switchRow))
		{
			on = !on;
			Say(Lang.F(on ? "{0} on." : "{0} off.", Lang.T(name)));
		}
		Rect lastRect = GUILayoutUtility.GetLastRect();
		Rect rect = new Rect(lastRect.xMax - 54f, lastRect.y + 10f, 40f, 20f);
		Box(rect, on ? Accent : Hover, 10f);
		Box(new Rect(on ? (rect.xMax - 18f) : (rect.x + 2f), rect.y + 2f, 16f, 16f), on ? Back : Color.white, 8f);
		return on;
	}

	private GUIStyle picked;

	private void Grid(int columns, (string name, Action run)[] buttons, string done, string[] pictures = null, int chosen = -1)
	{
		columns = Fit(columns);
		if (picked == null || picked.normal.background != tabOn.normal.background)
		{
			picked = new GUIStyle(tabOn) { alignment = TextAnchor.MiddleCenter, padding = skin.button.padding };
		}
		for (int i = 0; i < buttons.Length; i += columns)
		{
			// Each row fills the panel, also a last row with fewer buttons in it.
			int count = Math.Min(columns, buttons.Length - i);
			float width = (window.width - SideWidth - 3f * (count - 1)) / count;
			GUILayout.BeginHorizontal();
			for (int j = i; j < i + count; j++)
			{
				if (GUILayout.Button(Lang.T(buttons[j].name), j == chosen ? picked : skin.button, GUILayout.Width(width)))
				{
					buttons[j].run();
					Say(Lang.T(buttons[j].name) + " " + Lang.T(done));
				}
				if (pictures != null)
				{
					ButtonIcon(pictures[j]);
				}
			}
			GUILayout.EndHorizontal();
		}
	}

	private void UpdateMovement()
	{
		Keyboard current = Keyboard.current;
		PlayerController instance = PlayerController.instance;
		if (current == null || !Ready || !instance || Me.deadSet)
		{
			return;
		}
		if (Hotkeys.Pressed(Hotkeys.Fly))
		{
			fly = !fly;
			Say(fly ? "Fly on." : "Fly off.");
		}
		if (Hotkeys.Pressed(Hotkeys.Teleport))
		{
			TeleportToAim();
		}
		if (normalJumpForce <= 0f)
		{
			normalJumpForce = instance.JumpForce;
		}
		instance.JumpForce = normalJumpForce * jumpPower;
		if (lowGravity)
		{
			instance.CustomGravity = instance.playerOriginalCustomGravity * 0.25f;
		}
		if (!fly)
		{
			return;
		}
		instance.kinematicTimer = 0.2f;
		if (!open)
		{
			Transform transform = Camera.main.transform;
			Vector3 zero = Vector3.zero;
			if (current.wKey.isPressed)
			{
				zero += transform.forward;
			}
			if (current.sKey.isPressed)
			{
				zero -= transform.forward;
			}
			if (current.dKey.isPressed)
			{
				zero += transform.right;
			}
			if (current.aKey.isPressed)
			{
				zero -= transform.right;
			}
			if (current.spaceKey.isPressed)
			{
				zero += Vector3.up;
			}
			if (current.leftCtrlKey.isPressed)
			{
				zero -= Vector3.up;
			}
			float num = (current.leftShiftKey.isPressed ? 20f : 8f);
			MoveTo(instance.transform.position + zero.normalized * num * Time.deltaTime);
		}
	}

	private void SetLowGravity(bool on)
	{
		lowGravity = on;
		PlayerController instance = PlayerController.instance;
		if (!on && (bool)instance)
		{
			instance.CustomGravity = instance.playerOriginalCustomGravity;
		}
	}

	private void RestoreMovement()
	{
		if (lowGravity)
		{
			SetLowGravity(on: false);
		}
		if (normalJumpForce > 0f && (bool)PlayerController.instance)
		{
			PlayerController.instance.JumpForce = normalJumpForce;
		}
	}

	private static void MoveTo(Vector3 position)
	{
		PlayerController instance = PlayerController.instance;
		if ((bool)instance.rb)
		{
			if (!instance.rb.isKinematic)
			{
				instance.rb.linearVelocity = Vector3.zero;
			}
			instance.rb.position = position;
		}
		instance.transform.position = position;
	}

	private void TeleportToAim()
	{
		Transform transform = Camera.main.transform;
		if (!Physics.Raycast(transform.position, transform.forward, out var hitInfo, 200f, LayerMask.GetMask("Default"), QueryTriggerInteraction.Ignore))
		{
			Say("Look at a floor or wall first.");
			return;
		}
		MoveTo(hitInfo.point + hitInfo.normal * 0.6f);
		Say("Teleported.");
	}

	private void DrawMovement()
	{
		Section("Movement");
		fly = Switch("Fly (F4)", fly);
		if (fly)
		{
			GUILayout.Label(Lang.T("WASD to move, Space up, Ctrl down, Shift faster."), muted);
		}
		bool flag = Switch("Low gravity", lowGravity);
		if (flag != lowGravity)
		{
			SetLowGravity(flag);
		}
		GUILayout.Label(Lang.F("Jump power: {0:0.0}x", jumpPower), muted);
		jumpPower = GUILayout.HorizontalSlider(jumpPower, 1f, 5f);
		GUILayout.Space(10f);
		if (GUILayout.Button(Lang.T("Teleport to where you look (F3)"), primary))
		{
			TeleportToAim();
		}
		List<PlayerAvatar> list = (from p in SemiFunc.PlayerGetList()
			where p != Me && !p.deadSet
			select p).ToList();
		if (list.Count > 0)
		{
			Section("Go to a friend");
		}
		foreach (PlayerAvatar item in list)
		{
			if (GUILayout.Button(WithHost(item)))
			{
				MoveTo(item.transform.position + Vector3.up * 0.2f);
				Say(Lang.F("Went to {0}.", item.playerName));
			}
		}
	}

	private void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(ShiftCamera));
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(RestoreCamera));
	}

	private void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(ShiftCamera));
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(RestoreCamera));
	}

	// F7. While following: first person, third person, their face, and round again.
	private void CycleView()
	{
		if (buddyId != null || closest)
		{
			if (!thirdPerson)
			{
				thirdPerson = true;
				faceView = false;
				SetFaceCam(on: false);
				Say("Third person.");
			}
			else if (!faceCam)
			{
				SetFaceCam(on: true);
				Say("Looking at their face.");
			}
			else
			{
				thirdPerson = false;
				Say("First person.");
			}
			return;
		}
		if (!thirdPerson)
		{
			thirdPerson = true;
			faceView = false;
		}
		else if (!faceView)
		{
			faceView = true;
		}
		else
		{
			thirdPerson = false;
		}
	}

	private void SetFaceCam(bool on)
	{
		faceCam = on;
		PlayerPrefs.SetInt("MyFirstMod.FaceCam", on ? 1 : 0);
	}

	private void ShowOwnBody()
	{
		if (UseThirdPerson && (bool)Me.playerAvatarVisuals)
		{
			Me.playerAvatarVisuals.showSelfOverrideTimer = 0.2f;
		}
	}

	// Third person from behind your character, pointed at the friend's face. Only the picture
	// moves; your own aim is left alone.
	private bool ShowFace(Camera cam, Camera main)
	{
		if (!thirdPerson || !faceCam || !Ready || Me.deadSet || MapOpen || (buddyId == null && !closest) || !main || (cam != main && cam.transform.parent != main.transform))
		{
			return false;
		}
		PlayerAvatar buddy = Buddy();
		if (!buddy || buddy.deadSet || !buddy.PlayerVisionTarget || !buddy.PlayerVisionTarget.VisionTransform)
		{
			return false;
		}
		Vector3 face = buddy.PlayerVisionTarget.VisionTransform.position;
		Vector3 body = ((bool)Me.tumble && Me.tumble.isTumbling) ? Me.tumble.physGrabObject.transform.position : Me.transform.position + Vector3.up;
		Vector3 away = Vector3.ProjectOnPlane(body - face, Vector3.up);
		away = away.sqrMagnitude > 0.04f ? away.normalized : Facing(buddy) * Vector3.forward;
		// Above and to one side, so your character does not cover their face.
		Vector3 wanted = body + away * (cameraDistance * 0.7f) + Vector3.Cross(Vector3.up, away) * 0.55f + Vector3.up * 0.65f;
		Vector3 arm = wanted - body;
		if (Physics.SphereCast(body, 0.15f, arm.normalized, out RaycastHit hit, arm.magnitude, LayerMask.GetMask("Default"), QueryTriggerInteraction.Ignore))
		{
			wanted = body + arm.normalized * Mathf.Max(0.3f, hit.distance);
		}
		shifted = cam;
		originalPosition = cam.transform.localPosition;
		originalRotation = cam.transform.localRotation;
		cam.transform.SetPositionAndRotation(wanted, Quaternion.LookRotation(face - wanted));
		return true;
	}

	private void ShiftCamera(Camera cam)
	{
		Camera main = Camera.main;
		if (ShowFace(cam, main))
		{
			return;
		}
		if (UseThirdPerson && (bool)main && (!(cam != main) || !(cam.transform.parent != main.transform)))
		{
			Vector3 vector = (faceView ? main.transform.forward : (-main.transform.forward));
			Vector3 vector2 = vector * cameraDistance + Vector3.up * (faceView ? 0f : 0.3f);
			Vector3 position = main.transform.position;
			float num = vector2.magnitude;
			if (Physics.SphereCast(position, 0.2f, vector2 / num, out var hitInfo, num, LayerMask.GetMask("Default"), QueryTriggerInteraction.Ignore))
			{
				num = hitInfo.distance;
			}
			shifted = cam;
			originalPosition = cam.transform.localPosition;
			originalRotation = cam.transform.localRotation;
			Quaternion rotation = Quaternion.LookRotation(-main.transform.forward);
			cam.transform.position += vector2.normalized * num;
			if (faceView)
			{
				cam.transform.rotation = rotation;
			}
		}
	}

	private void RestoreCamera(Camera cam)
	{
		if (!(cam != shifted))
		{
			cam.transform.localPosition = originalPosition;
			cam.transform.localRotation = originalRotation;
			shifted = null;
		}
	}
}
