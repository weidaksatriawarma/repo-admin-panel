# Dewata Lingo: learn Chinese, English or Indonesian while you play R.E.P.O.

**A free R.E.P.O. language learning mod.** The words you learn are the ones on your screen: menus,
items, furniture and the things you shout to your friends.

边玩 R.E.P.O. 边学中文、英语和印尼语。 · Belajar Mandarin, Inggris, dan Indonesia sambil main R.E.P.O.

**Install it, press F8, pick a language.** Free, every feature included. Made in Bali, Indonesia 🇮🇩 by Weida, **Dewata Tech**.

💻 **Open source (MIT).** Anyone may use, fork, change and share the code on [GitHub](https://github.com/weidaksatriawarma/repo-admin-panel). **Don't forget the credit:** Weida and PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia 🇮🇩 · [dewataai.com](https://dewataai.com) · [dewatatech.com](https://dewatatech.com) · [agungweida.com](https://agungweida.com)
开源项目，欢迎使用、分叉和修改，请务必保留署名。 · Kode terbuka: silakan pakai, fork, dan ubah. Jangan lupa cantumkan kreditnya.

> **Know before you install:** this mod is in **beta**, so expect some rough layouts and translations.
> It also has an admin panel with cheats: god mode and infinite stamina are **on** at every start.
> Turn them off in **F8 > Player**, and use it with friends who are happy for you to.

🎙️ **Live voice transcript and translation.** See what other players say as text, with pinyin and the meaning, shortly after each sentence. 💬 **AI chat help** translates what others type and suggests replies. Needs your own AI key. [Voice subtitles](#voice-subtitles-beta)

## 🎯 What you get

| You want to | The mod gives you |
|---|---|
| Read Chinese | Pinyin and English on the game's own Chinese menus, one colour per word |
| Learn the names of things | Look at or hold something: Chinese, pinyin, English and Indonesian |
| Speak with your team | A word wheel with 1,000+ words and sentences for gaming, daily life and business. Click one to send it to the game chat |
| Chat casually | Making friends, hobbies, playful teasing, and a Love set: light flirting, dating, romantic and making-up lines for friends who are up for it. Hide any topic on the Learn page |
| Understand any Chinese chat | Word by word, from a built-in Chinese dictionary |
| Get more FPS | An optional switch in Performance: no shadows, fewer lights, smaller textures (off by default) |
| Practise | A Learn page with quiz mode and a word on screen |
| Try Balinese | About 110 words and sentences, in Latin letters or aksara Bali (not yet checked by a native speaker) |

All 192 valuables are named, and so is common furniture.

## Voice subtitles (beta)

Off by default. It works in the lobby and on loading screens too. With your own API key, the mod shows what other players say: Chinese first with pinyin, then the translation (Simplified Chinese, English, Indonesian, Russian or French).

| What | How |
|---|---|
| Others speak | Automatic, Chinese, English, Indonesian, Japanese, Korean, Hindi, Arabic, Russian, Bengali or Urdu (the mod says which service suits each; the last seven are new and not yet tested with real speech) |
| Read other scripts | Japanese kana, Korean, Hindi, Bengali, Arabic, Urdu and Russian are also written in Latin letters (Arabic and Urdu without short vowels) |
| Choose a service | Alibaba (paid is recommended for the best result), Groq, DeepSeek, OpenAI, Google Gemini, OpenRouter, Cloudflare, Deepgram, Azure Speech or AssemblyAI. For mainland China: Alibaba China, SiliconFlow, Zhipu, StepFun or Baidu. Only Alibaba is well tested; several of the others are untested in the game |
| Dialects and slang | The translator is told to expect Cantonese, Sichuanese and other dialects, and Gen Z internet slang (results depend on the service) |
| Reply ideas | Three replies with characters, pinyin and meaning, to say aloud or send from the word wheel (off by default) |
| Pay only when you want | Translate while a key or mouse side button is held, switch it on and off, or always |
| Money or quality | Save money, Balanced, or Smart |
| Know what you spend | Usage for today and this month, with an estimated cost for Alibaba |
| Keep it going | Put your services in your own order; the mod moves to the next when one runs out |
| Learn from it | Word by word meaning, suggested replies, and a history you can review, correct and export with dates |

Alibaba is the one tested most so far. It takes DANA from Indonesia. Do not buy its monthly Token Plan: that is for coding tools only. Free plans often fail and can be slow.

- **What leaves your PC:** while it is on, other players' speech is sent to the service you choose. Tell your room, and switch it off if they object. Your own microphone is not sent.
- **AI chat help (optional, off):** when you switch it on, messages other players type are sent to your AI service for a translation and reply ideas. In Balanced mode spoken questions are sent for reply ideas too, and in Smart mode everything heard, with the last few lines. Player names are not added, and nothing is posted to the chat unless you pick it. AI can be wrong: read a reply before you send it.
- **Cost:** the service charges your account. The mod stops at the minutes you set for each session.
- **Your key:** encrypted for your Windows account and kept in `%LOCALAPPDATA%\DewataLingo`, not in the mod or config folders. It is only sent to the service you chose.

## Feedback

Found a bug or have an idea? Tell me on [Discord](https://discord.gg/6n8pZJzQEd) or [WhatsApp](https://wa.me/6285179755016).

## Learn while you play

- **Someone writes Chinese:** you see the pinyin and the meaning, and the word wheel opens with suggested replies. Learning English works the other way round.
- **Any other Chinese message:** explained word by word by a built-in dictionary, [CC-CEDICT](https://www.mdbg.net/chinese/dictionary?page=cc-cedict) (CC BY-SA 4.0). Meanings can also be in French ([CFDICT](https://chine.in/mandarin/dictionnaire/CFDICT/), CC BY-SA 3.0), or partly in Indonesian and Russian ([FreeDict/WikDict](https://freedict.org), CC BY-SA); missing words show in English.
- **5 words each level:** try them in chat and see how many you used.
- **Quiz review:** mark the words you missed and practise them again.

## Add your own words

You can also add single words in the game, or load the HSK 1 starter words.

Open the Learn page and find **My own words**. Copy text in this format and press **Import from clipboard**, or put `.json` files in `BepInEx/config/DewataLingo/words/` and press **Reload files**. **Export my words** copies them so you can send them to a friend.

```json
{
  "format": "dewata-lingo-words",
  "version": 1,
  "topics": [
    {
      "topic": "My words",
      "wheel": "Game",
      "phrases": [
        { "zh": "带我一个", "pinyin": "dài wǒ yí ge", "en": "Count me in", "id": "Ajak gw dong" }
      ]
    }
  ]
}
```

`wheel` is `Game`, `Life`, `Business`, `Love` or `Rude`. Only `zh` is required.

## 🚀 Start in 3 steps

1. Install **Dewata Lingo** with a mod manager and start R.E.P.O.
2. Press **F8**, click the flag of the language you speak, open **Learn** and pick what to learn.
3. In a level, look at things, or **hold F2** for the word wheel.

For pinyin in the menus, set the game language to **简体中文** (there is a button on the Learn tab).

中文玩家：按 **F8**，点中国国旗，打开“学习”，选择要学的语言。  
Pemain Indonesia: tekan **F8**, pilih bendera Indonesia, buka **Belajar**, lalu pilih bahasa.

## 📚 Which languages can I learn?

| You speak | You can learn | In the game's menus |
|---|---|---|
| English | Chinese (Mandarin) | Pinyin above the hanzi, English after it |
| Indonesian | Chinese (Mandarin) | Pinyin above the hanzi, English after it |
| 中文 | English | English first, Chinese small beside it |
| 中文 | Indonesian | Indonesian first, Chinese small beside it |
| English or Indonesian | Indonesian or English | Item names and word wheel |

The game's English is not always literal, so some lines do not match word for word. Indonesian menu
text covers menus and settings only.

## ❓ Questions

**Is there a R.E.P.O. mod to learn Chinese?**
Yes. Dewata Lingo shows pinyin and English with the game's Chinese text and names the things you look at.

**Do I need to know any Chinese first?**
No. Pinyin shows how to read each word and the English shows what it means.

**Do my friends need the mod?**
No. It changes what you see. Words you send from the word wheel appear in the normal game chat.

**Does it work for Chinese players learning English?**
Yes. Choose 中文 as your language and English as the one to learn.

**Is it free?**
Yes. Every feature is free and the code is open source (MIT) on
[GitHub](https://github.com/weidaksatriawarma/repo-admin-panel).

## ⌨️ Keys

| Key | Action |
|---|---|
| F8 | Open or close the panel |
| F2 (hold) | Word wheel |
| F1 | Say the pointed word |
| F5 | Change the language you are learning |
| Home | Say in Chinese that you are learning, so a new room knows |
| F6 | Show or hide the status boxes |
| F3 | Teleport to where you aim |
| F4 | Fly |
| F7 | Change view |
| F9 | Watch mode |
| F10 | Stop following |
| L (hold) | Translate voices |
| K | Hear the last sentence again |
| End | Stop the AI voice at once |

These are the starting keys. Change any of them in **F8 > Settings** (mouse side buttons work too). Drag the panel's corner to resize it.

## 🛠️ Also in the panel

Follow or ride on a friend, watch mode, third person, daylight, and host tools (faster healing,
team, item, level and weapon controls; the World and Guns tabs are still beta). The panel also shows who hosts the room, and you choose which tabs to see.

## 💡 Why this mod

I made it to help myself learn languages. Found a wrong translation or an ugly layout? Tell me on
[Discord](https://discord.gg/6n8pZJzQEd) and help make it better.  
这个模组还不完善，欢迎提出建议和纠正翻译错误。  
Mod ini belum sempurna. Masukan dan koreksi sangat diterima.

## 🎮 Play with me

**You teach Mandarin, I teach Indonesian.** (English or Balinese is fine too.) Beginners welcome.
**一起玩 R.E.P.O.：你教我中文，我教你印尼语。**

**[Join Dewata Lingo on Discord](https://discord.gg/6n8pZJzQEd)**, tell me your goal, and we pick a time.
China and Bali share the same clock (UTC+8).

💬 **Prefer WhatsApp?** Chat me directly: [+62 851-7975-5016](https://wa.me/6285179755016)

🟢 **WeChat / 微信:** +6285179755016 (or scan the QR code on the in-game About page) · [website](https://www.agungweida.com/zh)

[Play with me](https://www.agungweida.com/en/play-english) · [Main bareng](https://www.agungweida.com/id/play-english) · [和我一起玩](https://www.agungweida.com/zh/play-english) · [Steam](https://steamcommunity.com/id/dewatatech/)

Squad rules: 18+ only, be kind, speak the language you came to learn, no money or investment requests,
and never share passwords or IDs.

## ❤️ Support the mod

The mod is free and every feature stays free. If you like it, you can
[support it on Sociabuzz](https://sociabuzz.com/weida/tribe). Ideas, bug reports and translation fixes are
welcome on [Discord](https://discord.gg/6n8pZJzQEd).

## 📣 Follow me

[YouTube](https://www.youtube.com/@WeidaWebs) · [TikTok](https://www.tiktok.com/@weidaweb) · [Instagram](https://www.instagram.com/weidawebs/) · [Threads](https://www.threads.com/@weidawebs) · [X](https://x.com/WeidaWeb) · [Facebook](https://www.facebook.com/weidaksatriawarma) · [LinkedIn](https://www.linkedin.com/in/weidaksatriawarma) · [Duolingo](https://www.duolingo.com/profile/agungwei)

Enjoying the mod? Share it with a friend who is learning a language, and give it a like on Thunderstore.

## 🙏 Credits

Made by Weida and Dewata Tech (PT DEWATA ARTIFICIAL INTELLIGENCE), Bali, Indonesia.
Company: [dewataai.com](https://dewataai.com) · [dewatatech.com](https://dewatatech.com).
Personal site: [agungweida.com](https://agungweida.com).
Source code (MIT): [GitHub](https://github.com/weidaksatriawarma/repo-admin-panel).

Coded by Weida with an AI code assistant, Claude Code. A fan-made mod, not affiliated with the
makers of R.E.P.O.
