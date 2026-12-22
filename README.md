# Heave Ho 2 Mods

Two independent mods for **Heave Ho 2**, built on **BepInEx 6 (IL2CPP)**. Install either one, or both.

| Mod | What it does | Details |
|---|---|---|
| **Arabic translation** | Full Arabic translation of the game (580 strings), with letter joining and right-to-left text | [HeaveHo2Arabic](HeaveHo2Arabic) |
| **8 players** | Up to 8 local players, and the finish line widens automatically when there are more than 4 | [HeaveHo2EightPlayers](HeaveHo2EightPlayers) |

## Quick install

1. Install **BepInEx 6.0.0-be.794** (Unity IL2CPP win-x64) from [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - Extract it into the game folder.
   - Launch the game once from Steam.
2. From [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases), download the mod you want:
   - `HeaveHo2-Arabic.zip`
   - `HeaveHo2-EightPlayers.zip`
3. Extract it into the game folder, then launch the game **from Steam**.

## Building from source

- You need the .NET 8 SDK and a copy of the game with BepInEx installed and launched once.
- In a mod's folder, run:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- Build settings shared by both mods are in `Directory.Build.props`.
- This repo contains no game files.

---

<div dir="rtl">

## العربية: مودات Heave Ho 2 (Heave Ho 2 Mods)

مودان للعبة **Heave Ho 2**، يعملان عبر **BepInEx 6 (IL2CPP)**. كل مود مستقل عن الثاني، وتقدر تركّب واحدًا منهما أو الاثنين معًا.

| المود | الوصف | التفاصيل |
|---|---|---|
| **التعريب** | ترجمة كاملة للعبة (580 نصًا) مع ربط الحروف والاتجاه من اليمين لليسار | [HeaveHo2Arabic](HeaveHo2Arabic) |
| **8 لاعبين** | حتى 8 لاعبين محليين، وخط النهاية يتوسع تلقائيًا مع أكثر من 4 لاعبين | [HeaveHo2EightPlayers](HeaveHo2EightPlayers) |

### التثبيت السريع

1. ثبّت **BepInEx 6.0.0-be.794** (نسخة Unity IL2CPP win-x64) من [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - فك الضغط داخل مجلد اللعبة.
   - شغّل اللعبة مرة واحدة من Steam.
2. نزّل من صفحة [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases) ملف المود الذي تريده:
   - `HeaveHo2-Arabic.zip`
   - `HeaveHo2-EightPlayers.zip`
3. فك الضغط داخل مجلد اللعبة، ثم شغّل اللعبة **من Steam**.

### البناء من الكود

- تحتاج .NET 8 SDK، ونسخة من اللعبة مثبت عليها BepInEx وشُغّلت مرة واحدة.
- ادخل مجلد المود ونفّذ:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- الإعدادات المشتركة للمودين في `Directory.Build.props`.
- المستودع لا يحتوي أي ملفات من اللعبة.

</div>

---

Heave Ho 2 is © Le Cartel Studio / Devolver Digital. This is an unofficial fan mod.
