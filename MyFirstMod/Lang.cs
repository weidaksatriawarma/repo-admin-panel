using System.Collections.Generic;
using UnityEngine;

namespace MyFirstMod;

// The English text is the key. Text with no translation is shown as it is, which also keeps
// player and item names untouched. To add a line: English, Indonesian, Simplified Chinese.
public static class Lang
{
	public static readonly string[] Names = { "EN", "ID", "中文" };

	private const string Saved = "MyFirstMod.Language";

	private static int current = Mathf.Clamp(PlayerPrefs.GetInt(Saved, SystemDefault()), 0, 2);

	public static int Current
	{
		get => current;
		set
		{
			current = value;
			PlayerPrefs.SetInt(Saved, value);
		}
	}

	public static bool Chinese => current == 2;

	public static string T(string english)
	{
		if (current == 0 || english == null || !Table.TryGetValue(english, out var other))
		{
			return english;
		}
		return current == 1 ? other.id : other.zh;
	}

	// For text with values in it: the key holds {0}, {1} and so on.
	public static string F(string english, params object[] values)
	{
		return string.Format(T(english), values);
	}

	private static int SystemDefault()
	{
		switch (Application.systemLanguage)
		{
		case SystemLanguage.Indonesian:
			return 1;
		case SystemLanguage.Chinese:
		case SystemLanguage.ChineseSimplified:
			return 2;
		default:
			return 0;
		}
	}

	private static readonly Dictionary<string, (string id, string zh)> Table = new Dictionary<string, (string id, string zh)>
	{
		{ "Start or join a game to use the panel.", ("Mulai atau gabung game untuk memakai panel.", "开始或加入游戏后即可使用面板。") },
		{ "Drag the top bar to move the panel.", ("Seret bar atas untuk memindahkan panel.", "拖动顶部栏可移动面板。") },
		{ "ADMIN PANEL", ("PANEL ADMIN", "管理面板") },
		{ "HOST", ("HOST", "房主") },
		{ "GUEST", ("TAMU", "访客") },
		{ "Close  F8", ("Tutup  F8", "关闭  F8") },
		{ "About", ("Tentang", "关于") },
		{ "Player", ("Pemain", "玩家") },
		{ "Move", ("Gerak", "移动") },
		{ "Friend", ("Teman", "好友") },
		{ "View", ("Tampilan", "视角") },
		{ "Team", ("Tim", "队伍") },
		{ "Items", ("Barang", "物品") },
		{ "World", ("Dunia", "世界") },
		{ "Guns", ("Senjata", "枪械") },
		{ "Opening {0} in your browser.", ("Membuka {0} di browser.", "正在浏览器中打开 {0}。") },
		{ "Made in Bali, Indonesia  ·  PT DEWATA ARTIFICIAL INTELLIGENCE", ("Dibuat di Bali, Indonesia  ·  PT DEWATA ARTIFICIAL INTELLIGENCE", "印度尼西亚巴厘岛制作  ·  PT DEWATA ARTIFICIAL INTELLIGENCE") },
		{ "Mod made by Weida", ("Mod buatan Weida", "模组作者 Weida") },
		{ "REPO Admin Panel  ·  version {0}", ("REPO Admin Panel  ·  versi {0}", "REPO 管理面板  ·  版本 {0}") },
		{ "Made by Weida at PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia", ("Dibuat oleh Weida di PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia", "由印度尼西亚巴厘岛 PT DEWATA ARTIFICIAL INTELLIGENCE 的 Weida 制作") },
		{ "Coded with an AI code assistant, Claude Code", ("Dikodekan dengan AI assistant code, Claude Code", "借助 AI 编程助手 Claude Code 编写") },
		{ "Visit us", ("Kunjungi kami", "访问我们") },
		{ "Company", ("Perusahaan", "公司") },
		{ "Keyboard shortcuts", ("Tombol pintas", "快捷键") },
		{ "Open or close panel", ("Buka atau tutup panel", "打开或关闭面板") },
		{ "Fly", ("Terbang", "飞行") },
		{ "Change view", ("Ganti tampilan", "切换视角") },
		{ "Watch mode", ("Mode nonton", "观看模式") },
		{ "Stop following", ("Berhenti mengikuti", "停止跟随") },
		{ "Open source", ("Sumber terbuka", "开源") },
		{ "MIT License. The Dewata Tech name and logo are not covered.", ("Lisensi MIT. Nama dan logo Dewata Tech tidak termasuk.", "MIT 许可证。不包括 Dewata Tech 名称和标志。") },
		{ "View the source on GitHub", ("Lihat kode di GitHub", "在 GitHub 查看源码") },
		{ "Opening GitHub in your browser.", ("Membuka GitHub di browser.", "正在浏览器中打开 GitHub。") },
		{ "A fan-made mod, not affiliated with the makers of R.E.P.O.\nUse it with friends who are happy for you to.", ("Mod buatan penggemar, tidak terkait dengan pembuat R.E.P.O.\nPakai hanya bersama teman yang setuju.", "玩家自制模组，与 R.E.P.O. 开发者无关。\n请在朋友同意的情况下使用。") },
		{ "Healing friends", ("Menyembuhkan teman", "治疗好友") },
		{ "Heal speed: {0}x  ({1} health a second)", ("Kecepatan heal: {0}x  ({1} darah per detik)", "治疗速度：{0} 倍（每秒 {1} 生命）") },
		{ "Works for everyone who heals in your game.", ("Berlaku untuk semua yang heal di game kamu.", "对你房间里所有治疗者生效。") },
		{ "Faster healing only works when you are the host.", ("Heal lebih cepat hanya bisa kalau kamu host.", "只有房主才能加快治疗。") },
		{ "Cheats", ("Cheat", "作弊") },
		{ "God mode", ("Mode dewa (kebal)", "无敌模式") },
		{ "Infinite stamina", ("Stamina tanpa batas", "无限体力") },
		{ "No knockback", ("Anti terpental", "防击退") },
		{ "Hold monsters with no limit", ("Pegang monster tanpa batas", "无限抓取怪物") },
		{ "Full heal", ("Isi darah penuh", "完全治疗") },
		{ "Healed.", ("Sudah sembuh.", "已治疗。") },
		{ "After death", ("Setelah mati", "死亡后") },
		{ "Unlimited head talk (press E)", ("Kepala bisa bicara terus (tekan E)", "头颅无限说话（按 E）") },
		{ "Upgrades (+1)", ("Upgrade (+1)", "升级 (+1)") },
		{ "Tumble Wings", ("Sayap Tumble", "翻滚翅膀") },
		{ "Health", ("Darah", "生命") },
		{ "Stamina", ("Stamina", "体力") },
		{ "Sprint speed", ("Kecepatan lari", "冲刺速度") },
		{ "Extra jump", ("Lompatan ekstra", "额外跳跃") },
		{ "Grab strength", ("Kekuatan pegang", "抓取力量") },
		{ "Grab range", ("Jarak pegang", "抓取距离") },
		{ "upgraded.", ("di-upgrade.", "已升级。") },
		{ "Teleport to truck", ("Teleport ke truk", "传送到卡车") },
		{ "Speed: {0:0.0}x", ("Kecepatan: {0:0.0}x", "速度：{0:0.0} 倍") },
		{ "Extra jumps: {0}", ("Lompatan ekstra: {0}", "额外跳跃：{0}") },
		{ "Daylight", ("Mode siang", "白天模式") },
		{ "Bright like morning, no fog", ("Terang seperti pagi, tanpa kabut", "像早晨一样明亮，无雾") },
		{ "Brightness: {0:0.0}", ("Kecerahan: {0:0.0}", "亮度：{0:0.0}") },
		{ "Looks", ("Penampilan", "外观") },
		{ "Always show Tumble Wings", ("Selalu tampilkan Sayap Tumble", "始终显示翻滚翅膀") },
		{ "Needs the Tumble Wings upgrade. F7 to see them.", ("Perlu upgrade Sayap Tumble. Tekan F7 untuk melihat.", "需要翻滚翅膀升级。按 F7 查看。") },
		{ "Camera", ("Kamera", "摄像机") },
		{ "Third person (F7)", ("Orang ketiga (F7)", "第三人称 (F7)") },
		{ "Look at my face", ("Lihat wajah saya", "看我的脸") },
		{ "Camera distance: {0:0.0}", ("Jarak kamera: {0:0.0}", "摄像机距离：{0:0.0}") },
		{ "Throw power: {0:0}", ("Kekuatan lempar: {0:0}", "投掷力量：{0:0}") },
		{ "Players", ("Para pemain", "玩家列表") },
		{ "Dead", ("Mati", "已死亡") },
		{ "{0} HP", ("{0} HP", "{0} 生命") },
		{ "Revive", ("Hidupkan", "复活") },
		{ "Heal", ("Heal", "治疗") },
		{ "Done: {0}.", ("Selesai: {0}.", "完成：{0}。") },
		{ "Throw", ("Lempar", "投掷") },
		{ "Threw {0}.", ("{0} dilempar.", "已扔出 {0}。") },
		{ "Drop", ("Lepas", "放下") },
		{ "Carry", ("Angkat", "抱起") },
		{ "Carrying {0}.", ("Mengangkat {0}.", "正在抱起 {0}。") },
		{ "Dropped {0}.", ("{0} dilepas.", "已放下 {0}。") },
		{ "Watch mode off.", ("Mode nonton mati.", "观看模式已关闭。") },
		{ "Stopped.", ("Berhenti.", "已停止。") },
		{ "Waiting for friend", ("Menunggu teman", "等待好友") },
		{ "You are dead", ("Kamu mati", "你已死亡") },
		{ "Waiting", ("Menunggu", "等待中") },
		{ "Following", ("Mengikuti", "跟随中") },
		{ "Attaching", ("Menempel", "正在附着") },
		{ "On their back", ("Di punggungnya", "在背上") },
		{ "In front", ("Di depan", "在前面") },
		{ "On top", ("Di atas", "在头顶") },
		{ "On their left", ("Di kirinya", "在左侧") },
		{ "{0}   You: {1} HP", ("{0}   Kamu: {1} HP", "{0}   你：{1} 生命") },
		{ "F10 to stop", ("F10 untuk berhenti", "按 F10 停止") },
		{ "Level {0}", ("Level {0}", "第 {0} 关") },
		{ "In the shop", ("Di toko", "在商店") },
		{ "Extraction {0} / {1}   ${2:N0} / ${3:N0}", ("Ekstraksi {0} / {1}   ${2:N0} / ${3:N0}", "撤离点 {0} / {1}   ${2:N0} / ${3:N0}") },
		{ "Watch mode (F9)", ("Mode nonton (F9)", "观看模式 (F9)") },
		{ "Stop watching", ("Berhenti nonton", "停止观看") },
		{ "Watch my friend while I work", ("Nonton teman sambil kerja", "工作时观看好友") },
		{ "Small window on top, 30 FPS, mic muted, beeps if something happens.", ("Jendela kecil di atas, 30 FPS, mic mati, bunyi kalau ada kejadian.", "置顶小窗口，30 帧，麦克风静音，有情况时提示音。") },
		{ "Presets (Gentle ride knocks them least)", ("Preset (Nebeng lembut paling jarang menabrak)", "预设（“温和骑乘”击退最少）") },
		{ "Backpack", ("Ransel", "背包") },
		{ "Face to face", ("Berhadapan", "面对面") },
		{ "Left side", ("Sisi kiri", "左侧") },
		{ "Gentle ride", ("Nebeng lembut", "温和骑乘") },
		{ "selected.", ("dipilih.", "已选择。") },
		{ "Use my preset", ("Pakai preset saya", "使用我的预设") },
		{ "Using your preset.", ("Memakai preset kamu.", "正在使用你的预设。") },
		{ "Save one first.", ("Simpan dulu satu.", "请先保存一个预设。") },
		{ "Save current as mine", ("Simpan sebagai milik saya", "保存为我的预设") },
		{ "Saved as your preset.", ("Disimpan sebagai preset kamu.", "已保存为你的预设。") },
		{ "Healing", ("Penyembuhan", "治疗") },
		{ "Lock heal (tap grab once, tap again to stop)", ("Kunci heal (klik sekali, klik lagi untuk stop)", "锁定治疗（点一下抓取，再点停止）") },
		{ "Auto heal the friend I follow", ("Heal otomatis teman yang diikuti", "自动治疗跟随的好友") },
		{ "Presets", ("Preset", "预设") },
		{ "Always look at their face", ("Selalu lihat wajahnya", "始终看着对方的脸") },
		{ "Stay upright (less knockback)", ("Tetap tegak (lebih jarang terpental)", "保持直立（击退更少）") },
		{ "Position: {0}", ("Posisi: {0}", "位置：{0}") },
		{ "Side from their view: {0:0.0} (left - / right +)", ("Geser dari pandangannya: {0:0.0} (kiri - / kanan +)", "偏离对方视野：{0:0.0}（左 - / 右 +）") },
		{ "Up / down: {0:+0.0;-0.0;0.0}", ("Naik / turun: {0:+0.0;-0.0;0.0}", "上下：{0:+0.0;-0.0;0.0}") },
		{ "In front you always tumble, even with Stay upright on.", ("Di depan kamu selalu tumble, walau Tetap tegak aktif.", "在前面时始终翻滚，即使开启了保持直立。") },
		{ "Your friend can grab you and move you where they like.", ("Teman bisa memegang dan memindahkan kamu.", "好友可以抓住你并移到喜欢的位置。") },
		{ "Height above them: {0:0.0}", ("Tinggi di atasnya: {0:0.0}", "在对方上方的高度：{0:0.0}") },
		{ "Backpack faces backwards", ("Ransel menghadap belakang", "背包朝后") },
		{ "Backpack distance: {0:0.00} (further = fewer bumps)", ("Jarak ransel: {0:0.00} (lebih jauh = jarang menabrak)", "背包距离：{0:0.00}（越远碰撞越少）") },
		{ "Friends", ("Teman-teman", "好友列表") },
		{ "Closest player", ("Pemain terdekat", "最近的玩家") },
		{ "Stop", ("Stop", "停止") },
		{ "Follow", ("Ikuti", "跟随") },
		{ "Using the closest player. Press F8 to close.", ("Memakai pemain terdekat. Tekan F8 untuk tutup.", "已选择最近的玩家。按 F8 关闭。") },
		{ "Hanging on {0}. Press F8 to close.", ("Menempel di {0}. Tekan F8 untuk tutup.", "正挂在 {0} 身上。按 F8 关闭。") },
		{ "Following {0}. Press F8 to close.", ("Mengikuti {0}. Tekan F8 untuk tutup.", "正在跟随 {0}。按 F8 关闭。") },
		{ "No other players in this game.", ("Tidak ada pemain lain di game ini.", "本局没有其他玩家。") },
		{ "Spawn item in front of you", ("Munculkan barang di depan kamu", "在面前生成物品") },
		{ "No item matches your search.", ("Tidak ada barang yang cocok.", "没有匹配的物品。") },
		{ "spawned.", ("dimunculkan.", "已生成。") },
		{ "No truck in this level.", ("Tidak ada truk di level ini.", "本关没有卡车。") },
		{ "Stand up first.", ("Berdiri dulu.", "请先站起来。") },
		{ "Teleported to the truck.", ("Sudah teleport ke truk.", "已传送到卡车。") },
		{ "Spawn a gun in front of you", ("Munculkan senjata di depan kamu", "在面前生成枪械") },
		{ "No guns found in this game version.", ("Tidak ada senjata di versi game ini.", "此游戏版本中没有找到枪械。") },
		{ "Spawn one of each", ("Munculkan satu dari tiap jenis", "每种生成一个") },
		{ "Spawned {0} guns.", ("{0} senjata dimunculkan.", "已生成 {0} 把枪。") },
		{ "Money", ("Uang", "金钱") },
		{ "added.", ("ditambahkan.", "已添加。") },
		{ "Shop", ("Toko", "商店") },
		{ "Go to the shop to use this.", ("Pergi ke toko untuk memakai ini.", "前往商店后可用。") },
		{ "Bring all shop items to me", ("Bawa semua barang toko ke saya", "把商店物品全拿过来") },
		{ "Loot magnet", ("Magnet harta", "战利品磁铁") },
		{ "Loot to truck", ("Harta ke truk", "战利品到卡车") },
		{ "Loot to me", ("Harta ke saya", "战利品到我这") },
		{ "done.", ("selesai.", "完成。") },
		{ "Enemies", ("Musuh", "敌人") },
		{ "Despawn all enemies", ("Hilangkan semua musuh", "清除所有敌人") },
		{ "Enemies despawned.", ("Musuh dihilangkan.", "敌人已清除。") },
		{ "Moved {0} shop items to you.", ("{0} barang toko dipindah ke kamu.", "已把 {0} 件商店物品移到你身边。") },
		{ "{0} on.", ("{0} aktif.", "{0} 已开启。") },
		{ "{0} off.", ("{0} mati.", "{0} 已关闭。") },
		{ "Fly on.", ("Terbang aktif.", "飞行已开启。") },
		{ "Fly off.", ("Terbang mati.", "飞行已关闭。") },
		{ "Look at a floor or wall first.", ("Lihat lantai atau dinding dulu.", "请先看向地面或墙壁。") },
		{ "Teleported.", ("Sudah teleport.", "已传送。") },
		{ "Movement", ("Gerakan", "移动") },
		{ "Fly (F4)", ("Terbang (F4)", "飞行 (F4)") },
		{ "WASD to move, Space up, Ctrl down, Shift faster.", ("WASD gerak, Spasi naik, Ctrl turun, Shift cepat.", "WASD 移动，空格上升，Ctrl 下降，Shift 加速。") },
		{ "Low gravity", ("Gravitasi rendah", "低重力") },
		{ "Jump power: {0:0.0}x", ("Kekuatan lompat: {0:0.0}x", "跳跃力：{0:0.0} 倍") },
		{ "Teleport to where you look (F3)", ("Teleport ke arah pandangan (F3)", "传送到视线处 (F3)") },
		{ "Go to a friend", ("Pergi ke teman", "前往好友身边") },
		{ "Went to {0}.", ("Pergi ke {0}.", "已前往 {0}。") },
		{ "Third person.", ("Orang ketiga.", "第三人称。") },
		{ "Looking at their face.", ("Melihat wajahnya.", "正在看对方的脸。") },
		{ "First person.", ("Orang pertama.", "第一人称。") },
	};
}
