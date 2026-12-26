using System;
using System.Collections.Generic;
using System.Linq;

namespace MyFirstMod;

// The game has no Indonesian, so its menu words are translated here, keyed by the game's English.
public static class Indonesian
{
	private static readonly Dictionary<string, string> Words = string.Join("|", new[]
	{
		"Private Game=Permainan Pribadi|Public Game=Permainan Publik|Join Friend=Gabung Teman|Singleplayer=Main Sendiri|Tutorial=Panduan|Customize=Ubah Tampilan",
		"Settings=Pengaturan|Quit Game=Keluar Permainan|Host a Game=Buat Permainan|Menu=Menu|Main Menu=Menu Utama|Continue=Lanjutkan|Back=Kembali|< Go Back=< Kembali",
		"Self Destruct=Hancurkan Diri|Active Moons=Bulan Aktif|Yes=Ya|No=Tidak|OK=Oke|Confirm=Konfirmasi|Warning=Peringatan|I understand=Saya mengerti",
		"Regions=Wilayah|Pick Best Region=Pilih Wilayah Terbaik|Asia=Asia|Japan=Jepang|Europe=Eropa|Australia=Australia|India=India|South Korea=Korea Selatan",
		"USA East=Amerika Timur|USA West=Amerika Barat|Chinese Mainland=Tiongkok Daratan|Hong Kong=Hong Kong|South Africa=Afrika Selatan|South America=Amerika Selatan|Turkey=Turki",
		"Server List=Daftar Server|Search=Cari|Create New=Buat Baru|Random Matchmaking=Cari Lawan Acak|Join Server=Gabung Server|Password=Kata Sandi|Lobby=Ruang Tunggu",
		"Gameplay=Permainan|Graphics=Grafis|Audio=Suara|Controls=Kontrol|Language=Bahasa|On=Nyala|Off=Mati|Toggle=Sekali Tekan|Hold=Tahan",
		"Very Low=Sangat Rendah|Low=Rendah|Medium=Sedang|High=Tinggi|Very High=Sangat Tinggi|Default=Bawaan|Minimal=Minimal|Full=Penuh|Small=Kecil|None=Tidak Ada",
		"Windowed=Mode Jendela|Fullscreen=Layar Penuh|Unlimited=Tanpa Batas|Window Mode=Mode Layar|Reset to Default Settings=Kembalikan ke Bawaan",
		"Reset Gameplay Settings=Atur Ulang Permainan|Reset Graphics Settings=Atur Ulang Grafis|Reset Audio Settings=Atur Ulang Suara|Reset Controls Settings=Atur Ulang Kontrol",
		"Tips=Petunjuk|Player Names=Nama Pemain|Aim Sensitivity=Kepekaan Bidik|Camera Shake=Guncangan Kamera|Master Volume=Volume Utama|Music Volume=Volume Musik",
		"SFX Volume=Volume Efek|Microphone=Mikrofon|Microphone Volume=Volume Mikrofon|Push to Talk=Tekan untuk Bicara|Text to Speech Volume=Volume Suara Teks",
		"Movement=Gerakan|Move Forward=Maju|Move Back=Mundur|Move Left=Ke Kiri|Move Right=Ke Kanan|Jump=Lompat|Crouch=Jongkok|Sprint=Lari|Tumble=Berguling",
		"Grabbing=Memegang|Rotate=Putar|Push=Dorong|Pull=Tarik|Map=Peta|Interact=Berinteraksi|Chat=Obrolan|Chat:=Obrolan:|Other=Lainnya",
		"Level=Tingkat|Upgrades=Peningkatan|Health=Kesehatan|Stamina=Stamina|Strength=Kekuatan|Range=Jangkauan|Sprint Speed=Kecepatan Lari|Extra Jump=Lompatan Tambahan",
		"Shop=Toko|Loading=Memuat|Game Over=Permainan Selesai|Start Game=Mulai Permainan|Invite=Undang|Leave=Keluar|Leave Lobby=Keluar Ruangan|Skip=Lewati",
		"Are you sure?=Kamu yakin?|New Game=Permainan Baru|Saved Games=Simpanan|Delete Save=Hapus Simpanan|Load Save=Muat Simpanan|Delete=Hapus|Clear=Bersihkan|Randomize=Acak",
		"Head=Kepala|Arms=Lengan|Body=Badan|Legs=Kaki|Hat=Topi|Select Color=Pilih Warna|Change Color=Ganti Warna|Cosmetics=Penampilan|Presets=Pilihan Siap",
		"Gun=Pistol|Shotgun=Senapan|Grenade=Granat|Sword=Pedang|Hammer=Palu|Frying Pan=Wajan|Baseball Bat=Pemukul Bisbol|C.A.R.T.=Troli|Valuable Tracker=Pelacak Barang Berharga",
		"Ready=Siap|Locked=Terkunci|Active=Aktif|Completed=Selesai|Extracting=Mengangkut|Extract=Angkut|Full Moon=Bulan Purnama|Half Moon=Bulan Separuh|Crescent Moon=Bulan Sabit"
	}).Split('|').Select(line => line.Split('=')).ToDictionary(parts => parts[0], parts => parts[1], StringComparer.OrdinalIgnoreCase);

	// null when the line has no translation here, and the game's text is left as it is.
	public static string For(string english)
	{
		return english != null && Words.TryGetValue(english.Trim(), out string word) ? word : null;
	}
}
