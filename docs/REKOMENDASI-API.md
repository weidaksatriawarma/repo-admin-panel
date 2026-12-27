# 5 API untuk subtitle suara di R.E.P.O.

Untuk mengubah voice chat pemain lain menjadi teks, lalu diterjemahkan (Mandarin, English, Indonesia).
Harga dicek 27 Desember 2026 dan bisa berubah. Bintang adalah penilaian kami dari harga, bahasa dan kemudahan, **belum dari uji langsung di game**.

| Peringkat | Layanan | Rekomendasi | Teks dari suara, per jam | Bisa di Dewata Lingo |
|---|---|---|---|---|
| 1 | Alibaba `qwen3-asr-flash` | ⭐⭐⭐⭐⭐ **Disarankan** | sekitar US$0,13 | Ya |
| 2 | DeepSeek ASR | ⭐⭐⭐⭐ | US$0,058 (promo), normal US$0,116 | Ya |
| 3 | Groq `whisper-large-v3-turbo` | ⭐⭐⭐⭐ | US$0,04, minimal 10 detik per kalimat | Ya (**gratis terbaik**) |
| 4 | OpenAI `gpt-transcribe` | ⭐⭐⭐ | sekitar US$0,27 | Ya |
| 5 | Google Gemini Flash-Lite | ⭐⭐⭐ | ada tier gratis; harga belum kami pastikan | Ya |

## Urutan prioritas

> **Perhatian:** paket gratis sering error dan bisa lambat karena batasnya kecil. Pada percobaan kami, Groq gratis lama memunculkan teks. Supaya lancar, pakai layanan berbayar.

| Urutan | Berbayar + gratis | Berbayar saja | Gratis saja |
|---|---|---|---|
| 1 | Alibaba | Alibaba | Groq |
| 2 | Groq | DeepSeek | Google Gemini |
| 3 | DeepSeek | OpenAI | |
| 4 | OpenAI | | |
| 5 | Google Gemini | | |

Gratis hanya selama akun tetap di paket gratisnya. Di paket gratis Gemini, Google bisa memakai data yang dikirim. Pada percobaan kami, Groq masih sering salah mendengar bahasa Mandarin.

## Alibaba: dari daftar sampai jalan

1. Buat API key (wilayah **Singapore**, pilih di kanan atas): <https://modelstudio.console.alibabacloud.com/ap-southeast-1/settings/api-key>
2. Tambah cara bayar, lalu isi saldo (**Add Payment Method**, **Top-up & Remittance**): <https://billing-cost.console.alibabacloud.com/fortune/billing-account>
3. Di game: **Voice → Voice settings → Alibaba**, salin key, tekan **Paste and save**, lalu **Test**.

**Jangan beli Token Plan** (langganan bulanan Alibaba, key `sk-sp-`). Menurut aturannya hanya untuk alat coding, bukan aplikasi atau mod seperti ini, key bisa diblokir, model yang dipakai mod tidak termasuk, dan paket pribadi tidak bisa di-refund.

## Hemat, Seimbang, atau Bagus (Alibaba, wilayah Singapore)

| Mode | Model terjemahan (per 1 juta token, masuk/keluar) | Batas per sesi | US$10 kira-kira |
|---|---|---|---|
| Hemat | qwen-mt-lite (US$0,12 / 0,36) | 15 menit | 4.100 menit suara |
| Seimbang | qwen-mt-flash (US$0,16 / 0,49) | 30 menit | 4.000 menit suara |
| Bagus | qwen-mt-plus (US$2,46 / 7,37) | 60 menit | 1.200 menit suara |

Suara ke teks sama di semua mode (qwen3-asr-flash, US$0,000035 per detik). Menit per US$10 adalah perkiraan.

## Mode yang disarankan per bahasa

| Belajar | Others speak | Translate into | When to translate |
|---|---|---|---|
| Mandarin | Chinese | Indonesian | Hold the key |
| Inggris | English | Indonesian | Hold the key |
| Indonesia | Indonesian | Chinese atau English | Hold the key |

Di game: **Voice → Voice settings → Recommended**.

## Untuk pemain di China (tanpa VPN)

Kunci dibuat di situs China masing-masing. Belum ada yang kami uji di game.

| Layanan | Suara ke teks | Terjemahan | Biaya |
|---|---|---|---|
| Alibaba China (百炼, Beijing) | qwen3-asr-flash | qwen-mt-flash | Berbayar |
| DeepSeek | DeepSeek ASR | deepseek-flash | Berbayar |
| SiliconFlow (硅基流动) | FunAudioLLM/SenseVoiceSmall | tencent/Hunyuan-MT-7B | Keduanya tercantum gratis |
| Zhipu (智谱) | glm-asr-2512 | glm-4.7-flash | Terjemahan gratis, harga suara belum kami pastikan |
| StepFun (阶跃星辰) | stepaudio-2.5-asr | step-3.5-flash | Berbayar, murah |

## 1. Alibaba (disarankan)
Mendukung Mandarin (termasuk beberapa dialek), Kanton, English dan Indonesia. Satu key untuk teks dan terjemahan. Halaman harga mencantumkan kuota gratis 10 jam untuk region Singapore (laporan menyebut berlaku 90 hari; cek di akun Anda).
[Harga](https://www.alibabacloud.com/help/en/model-studio/model-pricing) · [Bahasa](https://www.alibabacloud.com/help/en/model-studio/qwen-asr-api-reference)

## 2. DeepSeek
Murah dan mendukung Mandarin, English, Indonesia. Bahasa dideteksi otomatis, tidak bisa dipilih manual.
[Dokumentasi](https://api-docs.deepseek.com/guides/asr/)

## 3. Groq (Whisper)
Cepat dan murah untuk audio panjang. Karena minimal ditagih 10 detik, kalimat 3 detik dibayar seperti 10 detik. Perlu model lain untuk terjemahan.
[Dokumentasi](https://console.groq.com/docs/speech-to-text)

## 4. OpenAI
Sudah bisa dipakai di mod, tetapi paling mahal. Model `gpt-4o-mini-transcribe` akan dimatikan 26 Februari 2027; penggantinya `gpt-transcribe`.
[Harga](https://developers.openai.com/api/docs/pricing) · [Jadwal penghentian](https://developers.openai.com/api/docs/deprecations)

## 5. Google Gemini
Enak untuk mencoba gratis. Data dari tier gratis bisa dipakai Google untuk memperbaiki produknya.
[Harga](https://ai.google.dev/gemini-api/docs/pricing)

## Cara kerjanya
Mod yang menangkap suara di game. API hanya menerima potongan audio yang Anda minta (tombol **L**), mengubahnya jadi teks, lalu menerjemahkannya. Beri tahu teman di room bahwa Anda memakai subtitle.

## AI per bahasa suara ("Others speak")

| Bahasa yang diucapkan | Disarankan | Catatan |
| --- | --- | --- |
| Mandarin, Inggris, Indonesia, Jepang, Korea, Hindi, Arab, Rusia | Alibaba (Qwen) | Tercantum di daftar bahasa qwen3-asr-flash |
| Bengali, Urdu | Groq (whisper-large-v3) | Tidak tercantum di qwen3-asr-flash; Whisper bersifat multibahasa |

Terjemahan qwen-mt mendukung semua bahasa di atas. Hasil pengenalan suara untuk Jepang, Korea, Hindi, Arab, Rusia, Bengali dan Urdu belum diuji di mod ini.

## OpenRouter

Satu kunci untuk banyak model (https://openrouter.ai/settings/keys). Suara jadi teks lewat `/api/v1/audio/transcriptions`, lalu diterjemahkan lewat `/api/v1/chat/completions`. Pinyin dibuat oleh mod.

- Transkrip bawaan: `qwen/qwen3-asr-1.7b`
- Terjemahan bawaan: `deepseek/deepseek-v4.1-flash`
- Model bisa diganti di `BepInEx/config/MyFirstMod.cfg`. Belum diuji di game dengan kunci asli.

## Layanan tambahan (belum diuji di game)

Untuk hasil terbaik tetap pakai **Alibaba berbayar**.

| Layanan | Suara ke teks | Terjemahan | Yang perlu diisi |
| --- | --- | --- | --- |
| Cloudflare Workers AI | whisper-large-v3-turbo | qwen3-30b | Token dan account ID. 10.000 Neurons gratis per hari |
| Deepgram | nova-3 | pakai layanan lain | API key |
| Azure Speech | short audio REST | pakai layanan lain | Key dan region |
| AssemblyAI | universal-3-6-pro | pakai layanan lain | API key |

Deepgram dan Azure harus diberi tahu bahasanya: kalau "Others speak" masih Automatic, dipakai bahasa yang sedang dipelajari. Baidu (khusus China): suara ke teks lewat `https://vop.baidu.com/server_api`, hanya Mandarin atau Inggris, terjemahan pakai layanan lain. Tempel dua kunci dalam satu baris: `APIKey:SecretKey`.
