using System;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace HeaveHo2EightPlayers
{
    [BepInPlugin(GUID, "Heave Ho 2 Eight Players", "1.0.0")]
    public class Plugin : BasePlugin
    {
        public const string GUID = "mod.heaveho2.eightplayers";
        internal static ManualLogSource L;
        internal static ConfigEntry<int> MaxPlayers;
        internal static ConfigEntry<bool> ScaleFinish;
        internal static ConfigEntry<bool> Diagnostics;

        public override void Load()
        {
            L = Log;
            MaxPlayers = Config.Bind("General", "MaxPlayers", 8, new ConfigDescription("Maximum local players.", new AcceptableValueRange<int>(4, 8)));
            ScaleFinish = Config.Bind("General", "ScaleFinishLine", true, "Widen the finish bowl when more than 4 players are in the game.");
            Diagnostics = Config.Bind("Debug", "Diagnostics", false, "Log structure info (Rewired players, finish bowl hierarchy).");
            new Harmony(GUID).PatchAll(typeof(Patches));
            L.LogInfo($"Eight players mod loaded. MaxPlayers={MaxPlayers.Value}. Rewired ready at load: {Rewired.ReInput.isReady}");
        }

        internal static string Path(Transform t)
        {
            var sb = new StringBuilder(t.name);
            for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/");
            return sb.ToString();
        }

        internal static void Dump(Transform t, int depth, int maxDepth, StringBuilder sb)
        {
            sb.Append(new string(' ', depth * 2)).Append(t.name).Append(" active=").Append(t.gameObject.activeSelf)
              .Append(" pos=").Append(t.localPosition).Append(" scale=").Append(t.localScale).Append(" [");
            foreach (var c in t.GetComponents<Component>())
            {
                if (c == null) continue;
                sb.Append(c.GetIl2CppType().Name);
                var col = c.TryCast<Collider2D>();
                if (col != null) sb.Append("(trig=").Append(col.isTrigger).Append(" b=").Append(col.bounds.size).Append(')');
                sb.Append(' ');
            }
            sb.Append("]\n");
            if (depth >= maxDepth) return;
            for (int i = 0; i < t.childCount; i++) Dump(t.GetChild(i), depth + 1, maxDepth, sb);
        }
    }

    static class Patches
    {
        // Local join limit (returns 1 for solo modes, 4 otherwise).
        [HarmonyPostfix]
        [HarmonyPatch(typeof(LevelSelector), nameof(LevelSelector.GetMaxNumberOfPlayersToSelect))]
        static void MaxPlayersPostfix(ref int __result)
        {
            if (__result == 4) __result = Plugin.MaxPlayers.Value;
        }

        // Levels only have object setups for 2/3/4 players: use the 4-player setup above 4.
        [HarmonyPrefix]
        [HarmonyPatch(typeof(LevelManager), nameof(LevelManager.SetupForXPlayers))]
        static void SetupPrefix(ref LevelManager.PlayerNumber number)
        {
            var gm = Launcher.gameManager;
            int n = gm != null ? gm.GetNbPlayersInGame() : 0;
            if (n > 4 && number != LevelManager.PlayerNumber.FOUR_PLAYERS)
            {
                Plugin.L.LogInfo($"SetupForXPlayers({number}) with {n} players -> FOUR_PLAYERS");
                number = LevelManager.PlayerNumber.FOUR_PLAYERS;
            }
        }

        // Rewired is configured with 4 players: duplicate the last one before Rewired initializes.
        [HarmonyPrefix]
        [HarmonyPatch(typeof(Rewired.InputManager_Base), "Awake")]
        static void RewiredAwake(Rewired.InputManager_Base __instance)
        {
            try
            {
                var ud = __instance.userData;
                int before = ud.playerCount;
                // userData includes the "System" player, so 8 players = 9 entries.
                int target = Plugin.MaxPlayers.Value + 1;
                while (ud.playerCount < target && ud.playerCount > 1)
                    ud.DuplicatePlayer(ud.playerCount - 1);
                var names = ud.GetPlayerNames();
                Plugin.L.LogInfo($"Rewired players {before} -> {ud.playerCount}: {string.Join(", ", (string[])names)}");
            }
            catch (Exception e) { Plugin.L.LogWarning("Rewired player duplication failed: " + e); }
        }

        static readonly System.Collections.Generic.List<GameObject> extraSlots = new();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CharacterSelectSubMenu), nameof(CharacterSelectSubMenu.Awake))]
        static void AddSlots(CharacterSelectSubMenu __instance)
        {
            try
            {
                var slots = __instance.characterSlots;
                int want = Plugin.MaxPlayers.Value;
                if (slots == null || slots.Length >= want || slots.Length == 0) return;
                var arr = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<UICharacterSelectSlot>(want);
                for (int i = 0; i < slots.Length; i++) arr[i] = slots[i];
                var template = slots[slots.Length - 1];
                for (int i = slots.Length; i < want; i++)
                {
                    var go = UnityEngine.Object.Instantiate(template.gameObject, template.transform.parent, false);
                    go.name = $"PlayerSlot {i + 1:00}";
                    arr[i] = go.GetComponent<UICharacterSelectSlot>();
                    extraSlots.Add(go);
                }
                __instance.characterSlots = arr;
                // fit 8 slots in the width of 4
                var panel = __instance.panelPlayerSlots;
                if (panel != null)
                {
                    float f = (float)slots.Length / want;
                    panel.localScale = new Vector3(panel.localScale.x * f, panel.localScale.y * f, 1f);
                }
                CharacterSelectSubMenu.MaxPlayerSlots = want;
                Plugin.L.LogInfo($"Character select slots {slots.Length} -> {want}");
            }
            catch (Exception e) { Plugin.L.LogWarning("Adding slots failed: " + e); }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CharacterSelectSubMenu), "ActivatePlayerSlots")]
        static void ActivateExtra(CharacterSelectSubMenu __instance, bool active)
        {
            var slots = __instance.characterSlots;
            if (slots == null) return;
            for (int i = 4; i < slots.Length; i++)
                if (slots[i] != null && slots[i].gameObject.activeSelf != slots[3].gameObject.activeSelf)
                    slots[i].gameObject.SetActive(slots[3].gameObject.activeSelf);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CharacterSelectSubMenu), nameof(CharacterSelectSubMenu.Awake))]
        static void CharSelectAwake(CharacterSelectSubMenu __instance)
        {
            if (!Plugin.Diagnostics.Value) return;
            try
            {
                var p0 = Rewired.ReInput.players.GetPlayer(0);
                var sbk = new StringBuilder("[diag] Player0 bindings:\n");
                var list = new Il2CppSystem.Collections.Generic.List<Rewired.ActionElementMap>();
                for (int id = 0; id < 100; id++)
                {
                    var a = Rewired.ReInput.mapping.GetAction(id);
                    if (a == null) continue;
                    list.Clear();
                    int n = p0.controllers.maps.GetButtonMapsWithAction(id, true, list);
                    if (n == 0) continue;
                    sbk.Append("  ").Append(a.name).Append(": ");
                    for (int k = 0; k < list.Count; k++) { var m = list[k]; sbk.Append(m.controllerMap.controllerType).Append('/').Append(m.elementIdentifierName).Append('(').Append(m.axisContribution).Append(") "); }
                    sbk.AppendLine();
                }
                Plugin.L.LogInfo(sbk.ToString());
                var players = Rewired.ReInput.players;
                Plugin.L.LogInfo($"[diag] Rewired playerCount={players.playerCount} allPlayerCount={players.allPlayerCount}");
                Plugin.L.LogInfo($"[diag] CharacterSelect slots={__instance.characterSlots?.Length} MaxPlayerSlots={CharacterSelectSubMenu.MaxPlayerSlots}");
                if (__instance.panelPlayerSlots != null)
                {
                    var sb = new StringBuilder();
                    Plugin.Dump(__instance.panelPlayerSlots, 0, 1, sb);
                    Plugin.L.LogInfo("[diag] panelPlayerSlots:\n" + sb);
                }
            }
            catch (Exception e) { Plugin.L.LogWarning(e); }
        }

        // Finish line: widen the victory trigger horizontally by players/4 when more than 4 players are in game.
        // Only the trigger colliders are widened (not the bowl art/walls), so players around the bowl also count.
        static readonly Dictionary<int, int> appliedFor = new();
        static readonly Dictionary<int, Vector2> baseBox = new();      // BoxCollider2D / CapsuleCollider2D size
        static readonly Dictionary<int, float> baseRadius = new();     // CircleCollider2D radius
        static readonly Dictionary<int, Vector2[]> basePoly = new();   // PolygonCollider2D path 0
        static readonly Dictionary<int, Vector3> baseScale = new();    // fallback: transform scale

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Victory), nameof(Victory.Update))]
        static void VictoryUpdate(Victory __instance)
        {
            if (!Plugin.ScaleFinish.Value) return;
            var gm = Launcher.gameManager;
            if (gm == null) return;
            int n = gm.GetNbPlayersInGame();
            int key = __instance.GetInstanceID();
            if (appliedFor.TryGetValue(key, out int done) && done == n) return;
            appliedFor[key] = n;
            try
            {
                float f = n > 4 ? n / 4f : 1f;
                int changed = 0;
                foreach (var col in __instance.GetComponentsInChildren<Collider2D>(true))
                    if (col.isTrigger && Widen(col, f)) changed++;
                if (changed == 0)
                {
                    var t = __instance.transform;
                    if (!baseScale.TryGetValue(key, out var b)) { b = t.localScale; baseScale[key] = b; }
                    t.localScale = new Vector3(b.x * f, b.y, b.z);
                }
                if (n > 4 || done > 4)
                    Plugin.L.LogInfo($"Finish zone '{Plugin.Path(__instance.transform)}' x{f:0.##} for {n} players ({(changed > 0 ? changed + " trigger(s)" : "transform")})");
            }
            catch (Exception e) { Plugin.L.LogWarning("Finish zone scaling failed: " + e.Message); }
        }

        static bool Widen(Collider2D col, float f)
        {
            int id = col.GetInstanceID();
            var box = col.TryCast<BoxCollider2D>();
            if (box != null)
            {
                if (!baseBox.TryGetValue(id, out var s)) { s = box.size; baseBox[id] = s; }
                box.size = new Vector2(s.x * f, s.y);
                return true;
            }
            var cap = col.TryCast<CapsuleCollider2D>();
            if (cap != null)
            {
                if (!baseBox.TryGetValue(id, out var s)) { s = cap.size; baseBox[id] = s; }
                cap.size = new Vector2(s.x * f, s.y);
                return true;
            }
            var circle = col.TryCast<CircleCollider2D>();
            if (circle != null)
            {
                if (!baseRadius.TryGetValue(id, out var r)) { r = circle.radius; baseRadius[id] = r; }
                circle.radius = r * f;
                return true;
            }
            var poly = col.TryCast<PolygonCollider2D>();
            if (poly != null && poly.pathCount > 0)
            {
                if (!basePoly.TryGetValue(id, out var pts))
                {
                    var src = poly.GetPath(0);
                    pts = new Vector2[src.Length];
                    for (int i = 0; i < pts.Length; i++) pts[i] = src[i];
                    basePoly[id] = pts;
                }
                float cx = 0; foreach (var v in pts) cx += v.x; cx /= pts.Length;
                var arr = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<Vector2>(pts.Length);
                for (int i = 0; i < pts.Length; i++) arr[i] = new Vector2(cx + (pts[i].x - cx) * f, pts[i].y);
                poly.SetPath(0, arr);
                return true;
            }
            return false;
        }

        // The bowl lights only have layouts for 1-4 players; with more, the game falls back to the 1-player
        // layout and indexes past its end. Give it a layout as long as MaxPlayers (4-player lights reused).
        static readonly Dictionary<int, Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<Transform>> origLights1 = new();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(BowlLightsFinish), "SetTeamsLights")]
        static void LightsPrefix(BowlLightsFinish __instance)
        {
            try
            {
                var gm = Launcher.gameManager;
                int n = gm != null ? gm.GetNbPlayersInGame() : 0;
                int key = __instance.GetInstanceID();
                if (!origLights1.ContainsKey(key)) origLights1[key] = __instance.lights1Player;
                var l4 = __instance.lights4Players;
                if (n > 4 && l4 != null && l4.Length > 0)
                {
                    int len = Math.Max(Plugin.MaxPlayers.Value, n);
                    if (__instance.lights1Player == null || __instance.lights1Player.Length < len)
                    {
                        var ext = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<Transform>(len);
                        for (int i = 0; i < len; i++) ext[i] = l4[i % l4.Length];
                        __instance.lights1Player = ext;
                    }
                }
                else if (origLights1[key] != null && __instance.lights1Player != origLights1[key])
                    __instance.lights1Player = origLights1[key];
            }
            catch (Exception e) { Plugin.L.LogWarning("Bowl lights fix failed: " + e.Message); }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Victory), "Start")]
        static void VictoryStart(Victory __instance)
        {
            if (!Plugin.Diagnostics.Value) return;
            try
            {
                var t = __instance.transform;
                var sb = new StringBuilder();
                sb.Append("[diag] Victory at ").Append(Plugin.Path(t)).Append('\n');
                var root = t.parent != null ? t.parent : t;
                Plugin.Dump(root, 0, 3, sb);
                Plugin.L.LogInfo(sb.ToString());
            }
            catch (Exception e) { Plugin.L.LogWarning(e); }
        }
    }
}
