# Heave Ho 2: 8 لاعبين (Heave Ho 2 Eight Players)

مود يرفع عدد اللاعبين المحليين في **Heave Ho 2** من 4 إلى 8. يعمل عبر **BepInEx 6 (IL2CPP)**.

- **حد الانضمام:** يرتفع من 4 إلى 8 لاعبين، ويمكن تغييره من الإعدادات.
- **التحكم:** يضيف اللاعبين 5 إلى 8 إلى نظام التحكم في اللعبة (Rewired).
- **اختيار الشخصيات:** يضيف 4 خانات إلى شاشة اختيار الشخصيات.
- **المراحل:** مع أكثر من 4 لاعبين، تستخدم المراحل نسخة الـ4 لاعبين.
- **خط النهاية يتوسع تلقائيًا:**
  - مع أكثر من 4 لاعبين، تتوسع منطقة الفوز عرضيًا بنسبة عدد اللاعبين ÷ 4. مثلًا 6 لاعبين = ×1.5، و8 لاعبين = ×2.
  - التوسيع يتعدّل إذا دخل لاعب أو خرج أثناء المرحلة.
- **أضواء الوعاء:** أضواء وعاء النهاية مصممة لـ4 لاعبين. المود يعطي كل لاعب زائد ضوءًا منها بدل أن تتعطل.

> ⚠️ **حالة التجربة:** تأكدت من أن المود يُحمَّل بدون أخطاء، ومن وجود 8 لاعبين في نظام التحكم، و8 خانات في شاشة الاختيار. **اللعب الفعلي بأكثر من 4 لاعبين لم يُجرَّب بعد**، وكذلك توسيع خط النهاية. إذا جربته، افتح Issue وأرفق الملف `BepInEx\LogOutput.log`.

## التثبيت

1. ثبّت **BepInEx 6.0.0-be.794** (نسخة Unity IL2CPP win-x64) من [builds.bepinex.dev](https://builds.bepinex.dev/projects/bepinex_be):
   - فك الضغط داخل مجلد اللعبة.
   - شغّل اللعبة مرة واحدة من Steam.
2. نزّل الملف `HeaveHo2-EightPlayers.zip` من صفحة [Releases](https://github.com/blbl25522-design/HeaveHo2-Mods/releases).
3. فك الضغط داخل مجلد اللعبة. يُنشئ الملف `BepInEx\plugins\HeaveHo2EightPlayers\HeaveHo2EightPlayers.dll`.
4. شغّل اللعبة **من Steam**، ووصّل يد تحكم لكل لاعب.

## الإعدادات

الإعدادات في الملف `BepInEx\config\mod.heaveho2.eightplayers.cfg`:

| الإعداد | الوصف |
|---|---|
| `MaxPlayers` | أقصى عدد للاعبين المحليين، من 4 إلى 8. الافتراضي 8. |
| `ScaleFinishLine` | تشغيل أو إيقاف توسيع خط النهاية. |
| `Diagnostics` | يكتب تفاصيل وعاء النهاية وأزرار التحكم في السجل. مفيد لتتبّع الأخطاء. |

## ملاحظات

- المود للعب **المحلي فقط**. لا تستخدمه في اللعب أونلاين.
- خانات شاشة الاختيار صغيرة، لأن الخانات الثماني مضغوطة في صف واحد.
- الذي يتوسع هو منطقة الكشف عند خط النهاية فقط، وليس شكل الوعاء.
- يعمل مع [مود التعريب](../HeaveHo2Arabic) في نفس المستودع.

## الإزالة

احذف المجلد `BepInEx\plugins\HeaveHo2EightPlayers`.

## البناء من الكود

- تحتاج .NET 8 SDK، ونسخة من اللعبة مثبت عليها BepInEx وشُغّلت مرة واحدة.
- الأمر:

  ```powershell
  dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Heave Ho 2"
  ```

- المستودع لا يحتوي أي ملفات من اللعبة.

---

**English:** Raises local players in Heave Ho 2 from 4 to 8, as a BepInEx 6 IL2CPP plugin. It adds Rewired players 5–8 and character-select slots 5–8, and widens the finish-bowl trigger by players/4 once there are more than 4 players. It also patches the bowl lights so they don't fail with more than 4 players. Playing with 5 or more real players hasn't been tested yet, so reports are welcome.

Heave Ho 2 is © Le Cartel Studio / Devolver Digital. This is an unofficial fan mod.
