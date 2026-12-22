using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace HeaveHo2Arabic
{
    [BepInPlugin(GUID, "Heave Ho 2 Arabic", "1.0.0")]
    public class Plugin : BasePlugin
    {
        public const string GUID = "mod.heaveho2.arabic";
        internal static ManualLogSource Log;
        internal static Dictionary<string, string> Arabic = new();
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<string> ReplaceLanguage;
        internal static ConfigEntry<string> FontNames;
        internal static ConfigEntry<bool> MirrorAlignment;
        internal static ConfigEntry<bool> DumpMissing;
        internal static Font ArabicFont;
        internal static bool ArabicActive;

        public override void Load()
        {
            Log = base.Log;
            Enabled = Config.Bind("General", "Enabled", true, "Enable the Arabic translation.");
            ReplaceLanguage = Config.Bind("General", "ReplaceLanguage", "EN",
                "Which in-game language slot shows Arabic (EN, FR, DE, ES, PTBR, IT, RU, JP, KO, TCH, SCH). Pick that language in Settings > Languages.");
            FontNames = Config.Bind("General", "FontNames", "Segoe UI Bold,Segoe UI,Tahoma,Arial",
                "Windows fonts used for Arabic text, first one found wins.");
            MirrorAlignment = Config.Bind("General", "MirrorAlignment", true, "Right-align texts that were left-aligned.");
            DumpMissing = Config.Bind("Debug", "LogUntranslatedKeys", false, "Log keys missing from ar.tsv.");

            string dir = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            string file = Path.Combine(dir, "ar.tsv");
            if (File.Exists(file))
            {
                foreach (var raw in File.ReadAllLines(file))
                {
                    if (raw.Length == 0 || raw[0] == '#') continue;
                    int tab = raw.IndexOf('\t');
                    if (tab <= 0) continue;
                    Arabic[raw.Substring(0, tab).Trim()] = raw.Substring(tab + 1).Replace("\\n", "\n");
                }
            }
            Log.LogInfo($"Loaded {Arabic.Count} Arabic strings from {file}");
            if (!Enabled.Value) return;
            new Harmony(GUID).PatchAll(typeof(Patches));
        }

        static bool fontFailed;

        internal static Font GetFont()
        {
            if (ArabicFont != null || fontFailed) return ArabicFont;
            var names = FontNames.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            // The Font constructors are stripped from this build; Font.Internal_CreateFont (what new Font(name) calls) survives.
            var create = AccessTools.Method(typeof(Font), "Internal_CreateFont", new[] { typeof(Font), typeof(string) });
            foreach (var n in names)
            {
                try
                {
                    
                    var ptr = Il2CppInterop.Runtime.IL2CPP.il2cpp_object_new(Il2CppInterop.Runtime.Il2CppClassPointerStore<Font>.NativeClassPtr);
                    var f = new Font(ptr);
                    create.Invoke(null, new object[] { f, n });
                    
                    if (HasArabicGlyphs(f))
                    {
                        Keep(f);
                        Log.LogInfo("Arabic font: OS font '" + n + "'");
                        return ArabicFont = f;
                    }
                    Log.LogDebug("Font '" + n + "' has no Arabic glyphs, trying next");
                }
                catch (Exception e) { Log.LogWarning("Font '" + n + "' failed: " + (e.InnerException ?? e).Message); }
            }
            try
            {
                var builtin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (builtin != null && HasArabicGlyphs(builtin))
                {
                    Log.LogInfo("Arabic font: built-in LegacyRuntime.ttf");
                    return ArabicFont = builtin;
                }
            }
            catch (Exception e) { Log.LogWarning("Built-in font failed: " + e.Message); }
            fontFailed = true;
            Log.LogError("No font with Arabic glyphs found; Arabic text keeps the game font.");
            return null;
        }

        static void Keep(Font f)
        {
            f.hideFlags = HideFlags.DontUnloadUnusedAsset;
            UnityEngine.Object.DontDestroyOnLoad(f);
        }

        static bool HasArabicGlyphs(Font f)
        {
            const string probe = "ﺳﺎﻻ";
            f.RequestCharactersInTexture(probe, 32, FontStyle.Normal);
            foreach (char c in probe)
                if (!f.GetCharacterInfo(c, out var info, 32, FontStyle.Normal) || info.advance <= 0) return false;
            return true;
        }

        static bool processing;

        /// <summary>Shape, wrap and reverse Arabic text for a legacy UI Text.</summary>
        internal static string Process(Text t, string value)
        {
                        if (processing || !ArabicActive || !ArabicShaper.HasArabic(value)) return value;
            processing = true;
            try
            {
                var font = GetFont();
                if (font != null && t.font != font) t.font = font;
                if (MirrorAlignment.Value) t.alignment = Mirror(t.alignment);

                float width = t.rectTransform.rect.width;
                if (DumpMissing.Value)
                    Log.LogInfo($"text '{t.name}' w={width:0} h={t.rectTransform.rect.height:0} wrap={t.horizontalOverflow} vov={t.verticalOverflow} best={t.resizeTextForBestFit} size={t.fontSize} active={t.isActiveAndEnabled} val={value}");
                bool wrap = t.horizontalOverflow == HorizontalWrapMode.Wrap && width > 1f;
                if (!wrap) return ArabicShaper.Process(value);

                var settings = t.GetGenerationSettings(new Vector2(width, 100000f));
                settings.richText = false;
                if (t.resizeTextForBestFit) { settings.resizeTextForBestFit = false; settings.fontSize = t.resizeTextMaxSize; }
                settings.scaleFactor = 1f;
                var gen = new TextGenerator();
                float ppu = t.pixelsPerUnit <= 0 ? 1f : t.pixelsPerUnit;
                return ArabicShaper.ProcessWrapped(value, s => gen.GetPreferredWidth(s, settings) / ppu, width * 0.98f);
            }
            catch (Exception e)
            {
                Log.LogWarning("Arabic processing failed: " + e.Message);
                return value;
            }
            finally { processing = false; }
        }

        static TextAnchor Mirror(TextAnchor a) => a switch
        {
            TextAnchor.UpperLeft => TextAnchor.UpperRight,
            TextAnchor.MiddleLeft => TextAnchor.MiddleRight,
            TextAnchor.LowerLeft => TextAnchor.LowerRight,
            _ => a,
        };
    }

    static class Patches
    {
        static LocalizationManager.eLanguage Target()
        {
            return Enum.TryParse<LocalizationManager.eLanguage>(Plugin.ReplaceLanguage.Value.Trim(), true, out var l)
                ? l : LocalizationManager.eLanguage.EN;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(LocalizationManager), nameof(LocalizationManager.LoadLanguage))]
        static void AfterLoadLanguage(LocalizationManager.eLanguage language)
        {
            Plugin.ArabicActive = language == Target();
            if (!Plugin.ArabicActive) return;
            var texts = LocalizationManager.texts;
            if (texts == null) { Plugin.Log.LogWarning("texts dictionary is null"); return; }
            int replaced = 0;
            var missing = new List<string>();
            var keys = new List<string>();
            var e = texts.Keys.GetEnumerator();
            while (e.MoveNext()) keys.Add(e.Current);
            foreach (var k in keys)
            {
                if (Plugin.Arabic.TryGetValue(k, out var ar)) { texts[k] = ar; replaced++; }
                else missing.Add(k);
            }
            Plugin.Log.LogInfo($"Arabic applied to {language} slot: {replaced} strings replaced, {missing.Count} kept in original.");
            if (Plugin.DumpMissing.Value) foreach (var m in missing) Plugin.Log.LogInfo("  untranslated: " + m);
        }

        // Language name shown in the language picker for the replaced slot.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(LocalizationManager), nameof(LocalizationManager.GetTextFromLocalizationKey))]
        static void AfterGetText(string key, ref string __result)
        {
            if (Plugin.ArabicActive) return;
            // When another language is active, still show "العربية" for the replaced slot's name in the picker.
            if (key == LocalizationManager.GetLocaKeyFromLanguage(Target()) && Plugin.Arabic.TryGetValue("Language_English", out var name))
                __result = name;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Text), nameof(Text.text), MethodType.Setter)]
        static void BeforeSetText(Text __instance, ref string value)
        {
            value = Plugin.Process(__instance, value);
        }

        // Make the game itself use the Arabic font while Arabic is active, so its own width/size calculations
        // (autoWidthToTextSize, best wrap) are done with glyphs that exist.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(LocalizationManager), nameof(LocalizationManager.GetCurrentLanguageFont))]
        static void AfterGetFont(ref Font __result)
        {
            if (!Plugin.ArabicActive) return;
            var f = Plugin.GetFont();
            if (f != null) __result = f;
        }

        // Localization components re-apply the game font after setting text; keep Arabic font on Arabic texts.
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Localization), "SetFont")]
        static void AfterSetFont(Localization __instance)
        {
            if (!Plugin.ArabicActive) return;
            var t = __instance.GetComponent<Text>();
            if (t == null) return;
            string s = t.text;
            if (s == null) return;
            foreach (char c in s)
                if (c >= 'ﭐ' && c <= '﻿') { var f = Plugin.GetFont(); if (f != null) t.font = f; return; }
        }
    }
}
