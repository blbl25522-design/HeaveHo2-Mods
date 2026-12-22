# Heave Ho 2 Arabic

An Arabic translation mod for **Heave Ho 2**, built on **BepInEx 6 (IL2CPP)**.

- Translates all the game's text: 580 strings, covering menus, settings, controls and messages.
- Does the Arabic letter shaping, right-to-left ordering and word wrapping itself.
- Replaces the **English** language slot with Arabic. It shows as "العربية" in the language list.

## Install

1. Install **BepInEx 6.0.0-be.794** (Unity IL2CPP win-x64) from [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - Extract it into the game folder.
   - Launch the game once from Steam and wait for the main menu.
2. Download `HeaveHo2-Arabic.zip` from [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases).
3. Extract it into the game folder. This creates `BepInEx\plugins\HeaveHo2Arabic\` containing `HeaveHo2Arabic.dll` and `ar.tsv`.
4. Launch the game **from Steam**. If Arabic doesn't appear, pick "العربية" in Settings → Language.

## Settings

Settings are in `BepInEx\config\mod.heaveho2.arabic.cfg`:

| Setting | Description |
|---|---|
| `Enabled` | Turns the translation on or off. |
| `ReplaceLanguage` | Which language slot Arabic replaces. Default `EN`. |
| `MirrorAlignment` | Mirrors text alignment from left to right. |
| `FontNames` | Fonts the mod tries. If none works, it uses Unity's built-in font. |

## Editing the translation

- The translation is in `ar.tsv`.
- Each line is `Key<TAB>Text`.
- Lines starting with `#` are comments.
- Keep `{0}` placeholders and `<color>` tags as they are.
- Restart the game after editing.

## Notes

- Made for local play. Online play hasn't been tested.
- The font is plain, not the game's stylized font.
- Tanween and other diacritics are removed.

## Uninstall

Delete the `BepInEx\plugins\HeaveHo2Arabic` folder.

## Building from source

- You need the .NET 8 SDK and a copy of the game with BepInEx installed and launched once.
- Run:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- This repo contains no game files. Reference assemblies are read from your own game install.

---

<div dir="rtl">

## العربية: تعريب Heave Ho 2 (Heave Ho 2 Arabic)

مود يعرّب لعبة **Heave Ho 2**. يعمل عبر **BepInEx 6 (IL2CPP)**.

- يترجم كل نصوص اللعبة: 580 نصًا، تشمل القوائم والإعدادات والتحكم والرسائل.
- يربط الحروف العربية ببعضها، ويكتب من اليمين لليسار، ويقسّم الأسطر الطويلة.
- يأخذ خانة اللغة **English** ويضع العربية مكانها. تظهر في قائمة اللغات باسم "العربية".

### التثبيت

1. ثبّت **BepInEx 6.0.0-be.794** (نسخة Unity IL2CPP win-x64) من [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - فك الضغط داخل مجلد اللعبة.
   - شغّل اللعبة مرة واحدة من Steam، وانتظر حتى تظهر القائمة الرئيسية.
2. نزّل ملف `HeaveHo2-Arabic.zip` من صفحة [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases).
3. فك الضغط داخل مجلد اللعبة. يُنشئ المجلد `BepInEx\plugins\HeaveHo2Arabic\`، وفيه ملفان: `HeaveHo2Arabic.dll` و`ar.tsv`.
4. شغّل اللعبة **من Steam**. إذا لم تظهر العربية، اختر "العربية" من الإعدادات ← اللغة.

### الإعدادات

الإعدادات في الملف `BepInEx\config\mod.heaveho2.arabic.cfg`:

| الإعداد | الوصف |
|---|---|
| `Enabled` | تشغيل التعريب أو إيقافه. |
| `ReplaceLanguage` | خانة اللغة التي تُستبدل بالعربية. الافتراضي `EN`. |
| `MirrorAlignment` | يعكس محاذاة النص من اليسار إلى اليمين. |
| `FontNames` | الخطوط التي يجرّبها المود. إذا لم ينجح أي منها، يستخدم خط Unity المدمج. |

### تعديل الترجمة

- الترجمة في الملف `ar.tsv`.
- كل سطر بالشكل `المفتاح<TAB>النص`.
- السطر الذي يبدأ بـ`#` تعليق.
- احتفظ بالرموز `{0}` ووسوم `<color>` كما هي.
- بعد التعديل، أعد تشغيل اللعبة.

### ملاحظات

- المود مخصص للعب المحلي. اللعب أونلاين لم يُجرَّب.
- الخط بسيط، وليس بستايل خط اللعبة.
- التنوين والتشكيل محذوفان.

### الإزالة

احذف المجلد `BepInEx\plugins\HeaveHo2Arabic`.

### البناء من الكود

- تحتاج .NET 8 SDK، ونسخة من اللعبة مثبت عليها BepInEx وشُغّلت مرة واحدة.
- الأمر:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- المستودع لا يحتوي أي ملفات من اللعبة. مكتبات المراجع تُقرأ من نسخة اللعبة على جهازك.

</div>

---

Heave Ho 2 is © Le Cartel Studio / Devolver Digital. This is an unofficial fan mod.
