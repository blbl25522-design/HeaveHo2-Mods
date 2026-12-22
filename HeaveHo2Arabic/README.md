# تعريب Heave Ho 2 (Heave Ho 2 Arabic)

مود يعرّب لعبة **Heave Ho 2**. يعمل عبر **BepInEx 6 (IL2CPP)**.

- يترجم كل نصوص اللعبة: 580 نصًا، تشمل القوائم والإعدادات والتحكم والرسائل.
- يربط الحروف العربية ببعضها، ويكتب من اليمين لليسار، ويقسّم الأسطر الطويلة.
- يأخذ خانة اللغة **English** ويضع العربية مكانها. تظهر في قائمة اللغات باسم "العربية".

## التثبيت

1. ثبّت **BepInEx 6.0.0-be.794** (نسخة Unity IL2CPP win-x64) من [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - فك الضغط داخل مجلد اللعبة.
   - شغّل اللعبة مرة واحدة من Steam، وانتظر حتى تظهر القائمة الرئيسية.
2. نزّل ملف `HeaveHo2-Arabic.zip` من صفحة [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases).
3. فك الضغط داخل مجلد اللعبة. يُنشئ المجلد `BepInEx\plugins\HeaveHo2Arabic\`، وفيه ملفان: `HeaveHo2Arabic.dll` و`ar.tsv`.
4. شغّل اللعبة **من Steam**. إذا لم تظهر العربية، اختر "العربية" من الإعدادات ← اللغة.

## الإعدادات

الإعدادات في الملف `BepInEx\config\mod.heaveho2.arabic.cfg`:

| الإعداد | الوصف |
|---|---|
| `Enabled` | تشغيل التعريب أو إيقافه. |
| `ReplaceLanguage` | خانة اللغة التي تُستبدل بالعربية. الافتراضي `EN`. |
| `MirrorAlignment` | يعكس محاذاة النص من اليسار إلى اليمين. |
| `FontNames` | الخطوط التي يجرّبها المود. إذا لم ينجح أي منها، يستخدم خط Unity المدمج. |

## تعديل الترجمة

- الترجمة في الملف `ar.tsv`.
- كل سطر بالشكل `المفتاح<TAB>النص`.
- السطر الذي يبدأ بـ`#` تعليق.
- احتفظ بالرموز `{0}` ووسوم `<color>` كما هي.
- بعد التعديل، أعد تشغيل اللعبة.

## ملاحظات

- المود مخصص للعب المحلي. اللعب أونلاين لم يُجرَّب.
- الخط بسيط، وليس بستايل خط اللعبة.
- التنوين والتشكيل محذوفان.

## الإزالة

احذف المجلد `BepInEx\plugins\HeaveHo2Arabic`.

## البناء من الكود

- تحتاج .NET 8 SDK، ونسخة من اللعبة مثبت عليها BepInEx وشُغّلت مرة واحدة.
- الأمر:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- المستودع لا يحتوي أي ملفات من اللعبة. مكتبات المراجع تُقرأ من نسخة اللعبة على جهازك.

---

**English:** An Arabic translation for Heave Ho 2. It's a BepInEx 6 IL2CPP plugin that replaces the English language slot with Arabic, and does the shaping, right-to-left reordering and word wrap itself. To install, extract the release zip into the game folder after installing BepInEx 6.0.0-be.794 (IL2CPP x64).

Heave Ho 2 is © Le Cartel Studio / Devolver Digital. This is an unofficial fan mod.
