using System.Collections.Generic;
using System.Text;

namespace HeaveHo2Arabic
{
    /// <summary>
    /// Converts logical Arabic text into presentation forms (joined letters) and visual
    /// right-to-left order, so engines without shaping (Unity UI Text) display it correctly.
    /// Keeps rich-text tags (&lt;color=..&gt;...&lt;/color&gt;) and LTR runs (numbers, Latin, {0}) intact.
    /// </summary>
    public static class ArabicShaper
    {
        // isolated, final, initial, medial  (0 = form does not exist)
        static readonly Dictionary<char, char[]> Forms = new()
        {
            ['ء'] = new[] { 'ﺀ', '\0', '\0', '\0' },
            ['آ'] = new[] { 'ﺁ', 'ﺂ', '\0', '\0' },
            ['أ'] = new[] { 'ﺃ', 'ﺄ', '\0', '\0' },
            ['ؤ'] = new[] { 'ﺅ', 'ﺆ', '\0', '\0' },
            ['إ'] = new[] { 'ﺇ', 'ﺈ', '\0', '\0' },
            ['ئ'] = new[] { 'ﺉ', 'ﺊ', 'ﺋ', 'ﺌ' },
            ['ا'] = new[] { 'ﺍ', 'ﺎ', '\0', '\0' },
            ['ب'] = new[] { 'ﺏ', 'ﺐ', 'ﺑ', 'ﺒ' },
            ['ة'] = new[] { 'ﺓ', 'ﺔ', '\0', '\0' },
            ['ت'] = new[] { 'ﺕ', 'ﺖ', 'ﺗ', 'ﺘ' },
            ['ث'] = new[] { 'ﺙ', 'ﺚ', 'ﺛ', 'ﺜ' },
            ['ج'] = new[] { 'ﺝ', 'ﺞ', 'ﺟ', 'ﺠ' },
            ['ح'] = new[] { 'ﺡ', 'ﺢ', 'ﺣ', 'ﺤ' },
            ['خ'] = new[] { 'ﺥ', 'ﺦ', 'ﺧ', 'ﺨ' },
            ['د'] = new[] { 'ﺩ', 'ﺪ', '\0', '\0' },
            ['ذ'] = new[] { 'ﺫ', 'ﺬ', '\0', '\0' },
            ['ر'] = new[] { 'ﺭ', 'ﺮ', '\0', '\0' },
            ['ز'] = new[] { 'ﺯ', 'ﺰ', '\0', '\0' },
            ['س'] = new[] { 'ﺱ', 'ﺲ', 'ﺳ', 'ﺴ' },
            ['ش'] = new[] { 'ﺵ', 'ﺶ', 'ﺷ', 'ﺸ' },
            ['ص'] = new[] { 'ﺹ', 'ﺺ', 'ﺻ', 'ﺼ' },
            ['ض'] = new[] { 'ﺽ', 'ﺾ', 'ﺿ', 'ﻀ' },
            ['ط'] = new[] { 'ﻁ', 'ﻂ', 'ﻃ', 'ﻄ' },
            ['ظ'] = new[] { 'ﻅ', 'ﻆ', 'ﻇ', 'ﻈ' },
            ['ع'] = new[] { 'ﻉ', 'ﻊ', 'ﻋ', 'ﻌ' },
            ['غ'] = new[] { 'ﻍ', 'ﻎ', 'ﻏ', 'ﻐ' },
            ['ف'] = new[] { 'ﻑ', 'ﻒ', 'ﻓ', 'ﻔ' },
            ['ق'] = new[] { 'ﻕ', 'ﻖ', 'ﻗ', 'ﻘ' },
            ['ك'] = new[] { 'ﻙ', 'ﻚ', 'ﻛ', 'ﻜ' },
            ['ل'] = new[] { 'ﻝ', 'ﻞ', 'ﻟ', 'ﻠ' },
            ['م'] = new[] { 'ﻡ', 'ﻢ', 'ﻣ', 'ﻤ' },
            ['ن'] = new[] { 'ﻥ', 'ﻦ', 'ﻧ', 'ﻨ' },
            ['ه'] = new[] { 'ﻩ', 'ﻪ', 'ﻫ', 'ﻬ' },
            ['و'] = new[] { 'ﻭ', 'ﻮ', '\0', '\0' },
            ['ى'] = new[] { 'ﻯ', 'ﻰ', '\0', '\0' },
            ['ي'] = new[] { 'ﻱ', 'ﻲ', 'ﻳ', 'ﻴ' },
            ['پ'] = new[] { 'ﭖ', 'ﭗ', 'ﭘ', 'ﭙ' }, // پ
            ['چ'] = new[] { 'ﭺ', 'ﭻ', 'ﭼ', 'ﭽ' }, // چ
            ['ڤ'] = new[] { 'ﭪ', 'ﭫ', 'ﭬ', 'ﭭ' }, // ڤ
            ['گ'] = new[] { 'ﮒ', 'ﮓ', 'ﮔ', 'ﮕ' }, // گ
        };

        // lam + alef variants -> ligature (isolated, final)
        static readonly Dictionary<char, char[]> LamAlef = new()
        {
            ['آ'] = new[] { 'ﻵ', 'ﻶ' },
            ['أ'] = new[] { 'ﻷ', 'ﻸ' },
            ['إ'] = new[] { 'ﻹ', 'ﻺ' },
            ['ا'] = new[] { 'ﻻ', 'ﻼ' },
        };

        public static bool HasArabic(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s)
                if (c >= '؀' && c <= 'ۿ') return true;
            return false;
        }

        static bool IsHaraka(char c) => (c >= 'ً' && c <= 'ٟ') || c == 'ٰ';
        static bool IsArabicLetter(char c) => Forms.ContainsKey(c);
        static bool JoinsNext(char c) => Forms.TryGetValue(c, out var f) && f[2] != '\0';
        static bool IsRtlChar(char c) => (c >= '֐' && c <= 'ࣿ') || (c >= 'ﭐ' && c <= '﻿');
        static bool IsStrongLtr(char c) => char.IsLetterOrDigit(c) && !IsRtlChar(c);

        /// <summary>Joins letters (logical order kept). Diacritics are dropped (the game fonts rarely support them well).</summary>
        public static string Shape(string text)
        {
            var src = new StringBuilder(text.Length);
            foreach (char c in text) if (!IsHaraka(c) && c != 'ـ') src.Append(c);
            string s = src.ToString();
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (!IsArabicLetter(c)) { sb.Append(c); continue; }
                char prev = i > 0 ? s[i - 1] : '\0';
                bool joinPrev = JoinsNext(prev);

                if (c == 'ل' && i + 1 < s.Length && LamAlef.TryGetValue(s[i + 1], out var lig))
                {
                    sb.Append(joinPrev ? lig[1] : lig[0]);
                    i++;
                    continue;
                }

                char next = i + 1 < s.Length ? s[i + 1] : '\0';
                bool joinNext = JoinsNext(c) && IsArabicLetter(next);
                var f = Forms[c];
                char outc;
                if (joinPrev && joinNext) outc = f[3];
                else if (joinPrev) outc = f[1] != '\0' ? f[1] : f[0];
                else if (joinNext) outc = f[2];
                else outc = f[0];
                sb.Append(outc == '\0' ? f[0] : outc);
            }
            return sb.ToString();
        }

        struct Tok { public string Text; public bool IsTag; public bool IsOpen; public bool IsClose; public int Pair; }

        static List<Tok> Tokenize(string s)
        {
            var toks = new List<Tok>();
            var buf = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '<')
                {
                    int end = s.IndexOf('>', i);
                    if (end > i && end - i < 64 && IsKnownTag(s.Substring(i + 1, end - i - 1)))
                    {
                        if (buf.Length > 0) { toks.Add(new Tok { Text = buf.ToString() }); buf.Clear(); }
                        string tag = s.Substring(i, end - i + 1);
                        bool close = tag.StartsWith("</");
                        toks.Add(new Tok { Text = tag, IsTag = true, IsClose = close, IsOpen = !close, Pair = -1 });
                        i = end;
                        continue;
                    }
                }
                buf.Append(s[i]);
            }
            if (buf.Length > 0) toks.Add(new Tok { Text = buf.ToString() });
            // pair tags
            var stack = new Stack<int>();
            for (int i = 0; i < toks.Count; i++)
            {
                if (!toks[i].IsTag) continue;
                if (toks[i].IsOpen) stack.Push(i);
                else if (stack.Count > 0)
                {
                    int o = stack.Pop();
                    var a = toks[o]; a.Pair = i; toks[o] = a;
                    var b = toks[i]; b.Pair = o; toks[i] = b;
                }
            }
            return toks;
        }

        static bool IsKnownTag(string inner)
        {
            string t = inner.TrimStart('/').ToLowerInvariant();
            return t.StartsWith("color") || t == "b" || t == "i" || t.StartsWith("size") || t.StartsWith("material") || t.StartsWith("quad");
        }

        /// <summary>Reverses one line (already shaped) into visual order, keeping LTR runs and tags valid.</summary>
        public static string ReverseLine(string line)
        {
            var toks = Tokenize(line);
            // Split text tokens into "units": RTL chars individually, LTR runs (latin/digits/{..}) as blocks.
            var units = new List<(string text, int tagIndex)>();
            for (int ti = 0; ti < toks.Count; ti++)
            {
                var t = toks[ti];
                if (t.IsTag) { units.Add((null, ti)); continue; }
                string s = t.Text;
                int i = 0;
                while (i < s.Length)
                {
                    char c = s[i];
                    if (IsStrongLtr(c) || c == '{')
                    {
                        int j = i;
                        // extend LTR run: letters, digits, and neutral chars between strong LTR chars
                        int lastStrong = i;
                        bool inBrace = false;
                        while (j < s.Length)
                        {
                            char d = s[j];
                            if (d == '{') inBrace = true;
                            if (inBrace || IsStrongLtr(d)) lastStrong = j;
                            else if (IsRtlChar(d)) break;
                            if (d == '}') inBrace = false;
                            j++;
                        }
                        units.Add((s.Substring(i, lastStrong - i + 1), -1));
                        i = lastStrong + 1;
                    }
                    else
                    {
                        units.Add((Mirror(c).ToString(), -1));
                        i++;
                    }
                }
            }
            units.Reverse();
            var sb = new StringBuilder(line.Length);
            foreach (var u in units)
            {
                if (u.text != null) { sb.Append(u.text); continue; }
                var t = toks[u.tagIndex];
                if (t.Pair < 0) { sb.Append(t.Text); continue; }
                // when reversed, the closing tag comes first: emit the opener's text there, and vice versa
                sb.Append(t.IsClose ? toks[t.Pair].Text : toks[t.Pair].Text);
            }
            return sb.ToString();
        }

        static char Mirror(char c) => c switch
        {
            '(' => ')', ')' => '(', '[' => ']', ']' => '[', '«' => '»', '»' => '«',
            '?' => '؟', ';' => '؛',
            _ => c,
        };

        /// <summary>Shape + visual order for single-line text. Multi-line: each '\n' line reversed separately.</summary>
        public static string Process(string text)
        {
            string shaped = Shape(text);
            var lines = shaped.Split('\n');
            for (int i = 0; i < lines.Length; i++) lines[i] = ReverseLine(lines[i]);
            return string.Join("\n", lines);
        }

        /// <summary>Strip rich text tags (for measuring).</summary>
        public static string StripTags(string s)
        {
            var sb = new StringBuilder();
            foreach (var t in Tokenize(s)) if (!t.IsTag) sb.Append(t.Text);
            return sb.ToString();
        }

        /// <summary>
        /// Greedy word-wrap of shaped logical text using a width function, keeping tags balanced per line,
        /// then reverse every line. Tags spanning lines are closed/re-opened.
        /// </summary>
        public static string ProcessWrapped(string text, System.Func<string, float> measure, float maxWidth)
        {
            string shaped = Shape(text);
            var outLines = new List<string>();
            foreach (var para in shaped.Split('\n'))
            {
                var words = para.Split(' ');
                var cur = new StringBuilder();
                foreach (var w in words)
                {
                    string candidate = cur.Length == 0 ? w : cur + " " + w;
                    if (cur.Length > 0 && measure(StripTags(candidate)) > maxWidth)
                    {
                        outLines.Add(cur.ToString());
                        cur.Clear();
                        cur.Append(w);
                    }
                    else
                    {
                        cur.Clear();
                        cur.Append(candidate);
                    }
                }
                outLines.Add(cur.ToString());
            }
            // balance tags across lines
            var open = new List<string>();
            for (int i = 0; i < outLines.Count; i++)
            {
                string prefix = string.Concat(open);
                string line = prefix + outLines[i];
                foreach (var t in Tokenize(outLines[i]))
                {
                    if (!t.IsTag) continue;
                    if (t.IsOpen) open.Add(t.Text);
                    else if (open.Count > 0) open.RemoveAt(open.Count - 1);
                }
                for (int k = open.Count - 1; k >= 0; k--)
                {
                    string name = open[k].Substring(1).Split('=', '>')[0];
                    line += "</" + name + ">";
                }
                outLines[i] = ReverseLine(line);
            }
            return string.Join("\n", outLines);
        }
    }
}
