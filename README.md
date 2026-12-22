# مودات Heave Ho 2 (Heave Ho 2 Mods)

مودان للعبة **Heave Ho 2**، يعملان عبر **BepInEx 6 (IL2CPP)**. كل مود مستقل عن الثاني، وتقدر تركّب واحدًا منهما أو الاثنين معًا.

| المود | الوصف | التفاصيل |
|---|---|---|
| **التعريب** | ترجمة كاملة للعبة (580 نصًا) مع ربط الحروف والاتجاه من اليمين لليسار | [HeaveHo2Arabic](HeaveHo2Arabic) |
| **8 لاعبين** | حتى 8 لاعبين محليين، وخط النهاية يتوسع تلقائيًا مع أكثر من 4 لاعبين | [HeaveHo2EightPlayers](HeaveHo2EightPlayers) |

## التثبيت السريع

1. ثبّت **BepInEx 6.0.0-be.794** (نسخة Unity IL2CPP win-x64) من [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - فك الضغط داخل مجلد اللعبة.
   - شغّل اللعبة مرة واحدة من Steam.
2. نزّل من صفحة [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases) ملف المود الذي تريده:
   - `HeaveHo2-Arabic.zip`
   - `HeaveHo2-EightPlayers.zip`
3. فك الضغط داخل مجلد اللعبة، ثم شغّل اللعبة **من Steam**.

## البناء من الكود

- تحتاج .NET 8 SDK، ونسخة من اللعبة مثبت عليها BepInEx وشُغّلت مرة واحدة.
- ادخل مجلد المود ونفّذ:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- الإعدادات المشتركة للمودين في `Directory.Build.props`.
- المستودع لا يحتوي أي ملفات من اللعبة.

---

**English:** Two independent BepInEx 6 IL2CPP mods for Heave Ho 2:
- an Arabic translation;
- up to 8 local players, with a finish line that widens automatically.

Download them from Releases.

Heave Ho 2 is © Le Cartel Studio / Devolver Digital. This is an unofficial fan mod.
