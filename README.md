# REPO Admin Panel

An in-game panel for [R.E.P.O.](https://store.steampowered.com/app/3241660/REPO/), built on BepInEx.
Made in Bali, Indonesia by [PT DEWATA ARTIFICIAL INTELLIGENCE](https://dewatatech.com).

Use it in games with friends who are happy for you to.

## Features

| Tab | Who | What |
|---|---|---|
| Player | everyone | God mode, infinite stamina, no knockback |
| Move | everyone | Flying and movement |
| Friend | everyone | Follow a friend or ride along as a backpack, presets, heal lock |
| View | everyone | Third person, watch mode (small always-on-top window), daylight mode |
| Team, Items, World, Guns | host | Team, item, level and weapon controls |

Keys: **F8** panel, **F4** fly, **F7** view, **F9** watch mode, **F10** stop following.

No knockback only protects the person who has the mod installed.

## Build

Requires the .NET SDK, R.E.P.O. and BepInExPack. Clone into the game's `BepInEx` folder, because
the project finds the game's files relative to it:

```
cd "<R.E.P.O. folder>/BepInEx"
git clone https://github.com/weidaksatriawarma/repo-admin-panel src/MyFirstMod
dotnet build src/MyFirstMod -c Release
```

Then copy `src/MyFirstMod/bin/Release/netstandard2.1/MyFirstMod.dll` to `BepInEx/plugins`
(or to `BepInEx/scripts` to hot reload with ScriptEngine).

## License

MIT. The Dewata Tech name and logo are not covered.
