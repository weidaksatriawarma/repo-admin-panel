# Catatan pengembangan

## Perintah (dari folder project)
| Tujuan | Perintah |
|---|---|
| Build | `dotnet build -c Release` |
| Hot reload | salin `MyFirstMod.dll` dari `bin/Release` ke `BepInEx/scripts/` |
| Paket Thunderstore | `python thunderstore/package.py` (hasil di `dist/`) |

Perubahan kecil cukup hot reload. Perubahan patch Harmony: tutup dan buka lagi gamenya.

## Log
- `BepInEx/LogOutput.log`
- `%USERPROFILE%\AppData\LocalLow\semiwork\Repo\Player.log`

Build pengembangan mencatat baris `Menu text: ...` untuk melengkapi pasangan warna di
`Glossary.cs`. Paket rilis tidak.

## Peta file
| File | Isi |
|---|---|
| `words.txt`, `packs/` | Ungkapan bawaan (tab: topik, wheel, zh, pinyin, en, id) |
| `Pinyin.cs`, `English.cs`, `Glossary.cs` | Teks menu: pinyin, English, warna |
| `CardPopup.cs`, `Phrases.cs`, `UserWords.cs` | Word wheel dan daftar kata |
| `LearnPage.cs`, `Study.cs` | Halaman Learn, chat masuk, target level |
| `VoiceSubtitles.cs`, `ApiKeys.cs` | Subtitle suara dan penyimpanan kunci |
| `ItemNames.cs`, `PlayerNames.cs` | Nama benda dan pemain |
| `AdminPanel.cs`, `Settings.cs`, `Lang.cs` | Panel, pengaturan, teks antarmuka |
| `MenuCredit.cs`, `Performance.cs`, `Hotkeys.cs` | Credit, performa, tombol |

## Aturan
- Jangan menaruh API key di kode, config, log, atau chat.
- Pengaturan angka baru: sesuaikan juga batasnya (`AcceptableValueRange`) di `Settings.cs`,
  kalau tidak nilainya dipotong diam-diam.
