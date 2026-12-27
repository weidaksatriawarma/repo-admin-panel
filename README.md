# Dewata Lingo

🇮🇩 **From Bali, Indonesia** · 来自印度尼西亚巴厘岛 · Dari Bali, Indonesia  
Made by Weida · **Dewata Tech**

Learn **Chinese, English and Indonesian** while you play
[R.E.P.O.](https://store.steampowered.com/app/3241660/REPO/). A BepInEx mod with an admin panel.
Made in Bali, Indonesia by [PT DEWATA ARTIFICIAL INTELLIGENCE](https://dewatatech.com).

## 🚧 Beta: still a work in progress

This mod is **not perfect yet** and needs a lot of improvement. Some things are not translated, and some
translations (especially Balinese) may be wrong. Please tell me what you find on
[Discord](https://discord.gg/6n8pZJzQEd).  
这个模组还不完善，欢迎提出建议和纠正翻译错误。  
Mod ini belum sempurna dan masih perlu banyak perbaikan. Masukan dan koreksi sangat diterima.

## 💡 Why this mod

I made this mod to help myself learn languages. If you want to use it or improve it, you are
welcome to: the code is open source (MIT) on
[GitHub](https://github.com/weidaksatriawarma/repo-admin-panel).

## 🎮 Play with me

**You teach Mandarin, I teach Indonesian.** (English or Balinese is fine too.) Beginners welcome.
**一起玩 R.E.P.O.：你教我中文，我教你印尼语。**

**[Join Dewata Lingo on Discord](https://discord.gg/6n8pZJzQEd)**, tell me your goal, and we pick a time.
China and Bali share the same clock (UTC+8).

💬 **Prefer WhatsApp?** Chat me directly: [+62 851-7975-5016](https://wa.me/6285179755016)

[Play with me](https://www.agungweida.com/en/play-english) · [Main bareng](https://www.agungweida.com/id/play-english) · [和我一起玩](https://www.agungweida.com/zh/play-english) · [Steam](https://steamcommunity.com/id/dewatatech/)

Squad rules: 18+ only, be kind, speak the language you came to learn, no money or investment requests,
and never share passwords or IDs.

## 📚 Choose what you are learning

Open the panel (**F8**), go to **Learn**, and pick Chinese, English or Indonesian. The flags at the
top of the panel set the language **you speak**; credits and buttons follow it.

| You speak | You can learn | In the game's menus |
|---|---|---|
| English | Chinese | Pinyin above the hanzi, English after it |
| Indonesian | Chinese | Pinyin above the hanzi, English after it |
| 中文 | English | English first, Chinese small beside it |
| 中文 | Indonesian | Indonesian first, Chinese small beside it |
| English or Indonesian | Indonesian or English | Flashcards |

**To change the game's menus, set the game language to 简体中文** (there is a button on the Learn tab).

- **One colour, one word.** The same word has the same colour in pinyin, hanzi and English.
- **Some lines do not match word for word.** The game's English is not always literal:
  月相说明 is shown by the game as "Active Moons".
- **Indonesian menu text** covers menus and settings only; other lines stay in Chinese.

## 🎙️ Voice subtitles (beta)

With your own API key, see what other players say and a translation. Choose Save money, Balanced or
Best quality, and translate only while a key is held. See [the tutorial](docs/TUTORIAL-AI.md) and
[the recommended services](docs/REKOMENDASI-API.md). Keys are encrypted on your PC and are never in this repository.

## 🌺 Balinese

Pick **Balinese** (Latin letters) or **Aksara Bali** on the Learn tab. About 110 words and sentences have
Balinese so far; the rest show Indonesian. A native speaker has not checked them yet. The game chat
and the price label use the Latin spelling.

## 🏷️ Item names

Look at or hold a valuable to see its name under its price, and at the bottom of the screen, in Chinese with pinyin, English and Indonesian, led by
the language you are learning. All 192 valuables are named, and so is common furniture you look at, such as shelves, chairs,
doors and paintings. Turn it off on the Learn tab.

## 🃏 Flashcards

170 cards in 15 topics: playing together, loot, monsters, reactions, greetings, introductions,
feelings, food, time and numbers, places, work and study, chatting online and more. Each card has
Chinese, pinyin, English and Indonesian.

**Hold F2** while playing to open the word wheel. Point at a topic on the circle to see its words,
then click a word (or press **F1**) to send it to the game chat in the language you are learning,
so everyone in the room sees it. The Learn tab also has a quiz and a "word on screen" option.

## 🛠️ Admin panel

| Tab | Who | What |
|---|---|---|
| Player | everyone | God mode, infinite stamina, no knockback, heal speed (host) |
| Move | everyone | Flying and movement |
| Friend | everyone | Follow a friend or ride along as a backpack, presets, heal lock |
| View | everyone | Third person, watch mode (small always-on-top window), daylight, status boxes |
| Team, Items, World, Guns | host | Team, item, level and weapon controls |
| Learn | everyone | What you are learning, menu style, cards, quiz |
| About | everyone | Version, credits, website QR codes, shortcuts |

**This mod contains cheats.** God mode and infinite stamina start **on**; turn them off in
**F8 > Player**. Use it with friends who are happy for you to.

## ⌨️ Keys

| Key | Action |
|---|---|
| F8 | Open or close the panel |
| F2 (hold) | Word wheel: point at a topic, click a word to say it |
| F1 | Word wheel: say the pointed word |
| F5 | Word wheel: change the language you are learning |
| F6 | Show or hide the status boxes |
| F3 | Teleport to where you aim |
| F4 | Fly |
| F7 | Change view |
| F9 | Watch mode |
| F10 | Stop following |

Other mods may use the same keys (REPOFidelity uses F10 by default).

## 🚀 Install

With a mod manager (r2modman or Gale): install **BepInExPack**, then import the mod's zip with
**Settings → Import local mod**. Each player who wants the learning features needs the mod.

Settings are saved in `BepInEx/config/MyFirstMod.cfg`.

## 🔧 Build

Requires the .NET SDK, Python 3, R.E.P.O. and BepInExPack. Clone into the game's `BepInEx` folder,
because the project finds the game's files relative to it:

```
cd "<R.E.P.O. folder>/BepInEx"
git clone https://github.com/weidaksatriawarma/repo-admin-panel src/MyFirstMod
dotnet build src/MyFirstMod -c Release
python src/MyFirstMod/thunderstore/package.py
```

Copy `bin/Release/netstandard2.1/MyFirstMod.dll` to `BepInEx/plugins` (or `BepInEx/scripts` to
hot reload with ScriptEngine). The upload zip is written to `dist/`.

| To change | Edit |
|---|---|
| Flashcards | `MyFirstMod/Phrases.cs` |
| Item and furniture names | `items.txt`, `things.txt` |
| Panel and credit translations | `MyFirstMod/Lang.cs` |
| Word colours and English matching | `MyFirstMod/Glossary.cs` |
| Indonesian menu words | `MyFirstMod/Indonesian.cs` |
| Pinyin in the game's text | `MyFirstMod/Pinyin.cs`, `pinyin.txt` |

Changes are listed in [CHANGELOG.md](CHANGELOG.md).

To change Balinese words, edit `balinese.txt`, then redraw the aksara pictures with
`python tools/aksara.py NotoSansBalinese.ttf` (needs `uharfbuzz` and `freetype-py`). The pictures are
numbered by line, so always redraw after editing.

## ❤️ Support the mod

The mod is free and every feature stays free. If you like it, you can
[support it on Sociabuzz](https://sociabuzz.com/weida/tribe). Ideas, bug reports and translation fixes are
welcome on [Discord](https://discord.gg/6n8pZJzQEd).

## 📣 Follow me

[YouTube](https://www.youtube.com/@WeidaWebs) · [TikTok](https://www.tiktok.com/@weidaweb) · [Instagram](https://www.instagram.com/weidawebs/) · [Threads](https://www.threads.com/@weidawebs) · [X](https://x.com/WeidaWeb) · [Facebook](https://www.facebook.com/weidaksatriawarma) · [LinkedIn](https://www.linkedin.com/in/weidaksatriawarma) · [Duolingo](https://www.duolingo.com/profile/agungwei)

Enjoying the mod? Share it with a friend who is learning a language, and give it a like on Thunderstore.

## 🔓 Open source: fork it, and keep the credit

Anyone may use, fork, change and share this code (MIT). Keep the [LICENSE](LICENSE) notice, and please show this credit:

> Based on Dewata Lingo by Weida and PT DEWATA ARTIFICIAL INTELLIGENCE, Bali, Indonesia 🇮🇩
> [dewataai.com](https://dewataai.com) · [dewatatech.com](https://dewatatech.com) · [agungweida.com](https://agungweida.com)

Siapa pun boleh memakai, fork, dan mengubah kode ini. Jangan lupa cantumkan kreditnya.
任何人都可以使用、分叉和修改本代码，请务必保留署名。

The Dewata Tech name and logo are not covered: give your own version its own name and logo.

## 🙏 Credits and license

Made by Weida ([agungweida.com](https://agungweida.com)), coded with an AI code assistant,
Claude Code. Made by Dewata Tech (PT DEWATA ARTIFICIAL INTELLIGENCE): [dewataai.com](https://dewataai.com) · [dewatatech.com](https://dewatatech.com).
Pinyin data generated with pypinyin (see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)).
MIT license; the Dewata Tech name and logo are not covered. A fan-made mod, not affiliated with the
makers of R.E.P.O.
