using System.Globalization;
using System.Text;

namespace ERNPCedits;

/// <summary>Port of summoner.lua's minimal JSON reader / writer. The tree is made of Dictionary&lt;string, object&gt;,
/// List&lt;object&gt;, string, double and bool. null values are dropped, exactly like the script's reader, and
/// trailing commas and a UTF-8 BOM are tolerated.</summary>
/// <summary>A JSON object that Enc writes in the order its keys were added (every other object is written with sorted keys). Used for the
/// "face" block of custom_npc.json, so a colour stays Red, Green, Blue and the groups stay in the builder's order.</summary>
internal sealed class OrderedObject : Dictionary<string, object> { }

internal static class Json
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    // ------------------------------------------------------------------ reader
    sealed class Reader
    {
        readonly string s;
        int pos;

        public Reader(string text)
        {
            s = text;
            pos = 0;
            if (s.Length > 0 && s[0] == '\uFEFF') pos = 1;
        }

        Exception Fail(string msg) { return new FormatException(msg + " (at character " + (pos + 1) + ")"); }

        void Ws()
        {
            while (pos < s.Length && (s[pos] == ' ' || s[pos] == '\t' || s[pos] == '\r' || s[pos] == '\n')) pos++;
        }

        char Cur() { return pos < s.Length ? s[pos] : '\0'; }

        string Str()
        {
            StringBuilder sb = new StringBuilder();
            pos++;
            while (true)
            {
                if (pos >= s.Length) throw Fail("unterminated string");
                char c = s[pos];
                if (c == '"') { pos++; break; }
                if (c == '\\')
                {
                    char n = pos + 1 < s.Length ? s[pos + 1] : '\0';
                    if (n == 'u')
                    {
                        int cp = 63;
                        if (pos + 6 <= s.Length)
                        {
                            int v;
                            if (int.TryParse(s.Substring(pos + 2, 4), NumberStyles.HexNumber, Inv, out v)) cp = v;
                        }
                        sb.Append((char)cp);
                        pos += 6;
                    }
                    else
                    {
                        if (n == 'n') sb.Append('\n');
                        else if (n == 't') sb.Append('\t');
                        else if (n == 'r') sb.Append('\r');
                        else if (n == 'b') sb.Append('\b');
                        else if (n == 'f') sb.Append('\f');
                        else sb.Append(n);
                        pos += 2;
                    }
                }
                else { sb.Append(c); pos++; }
            }
            return sb.ToString();
        }

        bool Starts(string word) { return string.CompareOrdinal(s, pos, word, 0, word.Length) == 0; }

        public object Value()
        {
            Ws();
            char c = Cur();
            if (c == '{')
            {
                pos++;
                Dictionary<string, object> t = new Dictionary<string, object>();
                Ws();
                if (Cur() == '}') { pos++; return t; }
                while (true)
                {
                    Ws();
                    if (Cur() != '"') throw Fail("expected a quoted name");
                    string k = Str();
                    Ws();
                    if (Cur() != ':') throw Fail("expected ':'");
                    pos++;
                    object v = Value();
                    if (v != null) t[k] = v;
                    Ws();
                    char d = Cur();
                    pos++;
                    if (d == '}') break;
                    if (d != ',') { pos--; throw Fail("expected ',' or '}'"); }
                    Ws();
                    if (Cur() == '}') { pos++; break; }              // tolerate a trailing comma
                }
                return t;
            }
            if (c == '[')
            {
                pos++;
                List<object> t = new List<object>();
                Ws();
                if (Cur() == ']') { pos++; return t; }
                while (true)
                {
                    object v = Value();
                    if (v != null) t.Add(v);
                    Ws();
                    char d = Cur();
                    pos++;
                    if (d == ']') break;
                    if (d != ',') { pos--; throw Fail("expected ',' or ']'"); }
                    Ws();
                    if (Cur() == ']') { pos++; break; }              // tolerate a trailing comma
                }
                return t;
            }
            if (c == '"') return Str();
            if (Starts("true")) { pos += 4; return true; }
            if (Starts("false")) { pos += 5; return false; }
            if (Starts("null")) { pos += 4; return null; }
            int start = pos;
            if (Cur() == '-') pos++;
            int digits = 0;
            while (pos < s.Length && char.IsDigit(s[pos]) && s[pos] < 128) { pos++; digits++; }
            if (digits == 0) { pos = start; throw Fail("unexpected character '" + (c == '\0' ? "end of file" : c.ToString()) + "'"); }
            if (Cur() == '.') { pos++; while (pos < s.Length && s[pos] >= '0' && s[pos] <= '9') pos++; }
            if (Cur() == 'e' || Cur() == 'E')
            {
                pos++;
                if (Cur() == '+' || Cur() == '-') pos++;
                while (pos < s.Length && s[pos] >= '0' && s[pos] <= '9') pos++;
            }
            double num;
            if (!double.TryParse(s.Substring(start, pos - start), NumberStyles.Float, Inv, out num))
                throw Fail("bad number");
            return num;
        }
    }

    /// <summary>Parses a JSON text. Returns null for a top-level null. Throws FormatException with the position on bad input.</summary>
    public static object Parse(string text)
    {
        Reader r = new Reader(text);
        return r.Value();
    }

    // ------------------------------------------------------------------ Lua-like accessors
    public static bool IsObj(object o) { return o is Dictionary<string, object>; }
    public static bool IsArr(object o) { return o is List<object>; }
    public static bool IsTable(object o) { return o is Dictionary<string, object> || o is List<object>; }

    /// <summary>t[key] for an object (null if missing or not an object).</summary>
    public static object Get(object o, string key)
    {
        Dictionary<string, object> d = o as Dictionary<string, object>;
        object v;
        if (d != null && d.TryGetValue(key, out v)) return v;
        return null;
    }

    /// <summary>t[i] (1-based, like Lua) for an array.</summary>
    public static object At(object o, int i1)
    {
        List<object> l = o as List<object>;
        if (l != null && i1 >= 1 && i1 <= l.Count) return l[i1 - 1];
        return null;
    }

    /// <summary>Lua's  t.a or t.b or t.c : the first key whose value is present and not false.</summary>
    public static object First(object o, params string[] keys)
    {
        foreach (string k in keys)
        {
            object v = Get(o, k);
            if (v != null && !(v is bool && !(bool)v)) return v;
        }
        return null;
    }

    /// <summary>Lua's tonumber() on a JSON value: numbers, and strings that hold a number.</summary>
    public static double? Num(object o)
    {
        if (o is double) return (double)o;
        string s = o as string;
        if (s != null)
        {
            double d;
            if (double.TryParse(s.Trim(), NumberStyles.Float, Inv, out d)) return d;
        }
        return null;
    }

    /// <summary>floor(tonumber(x)) or null.</summary>
    public static int? Int(object o)
    {
        double? d = Num(o);
        if (!d.HasValue) return null;
        return (int)Math.Floor(d.Value);
    }

    public static string Text(object o)
    {
        if (o == null) return null;
        string s = o as string;
        if (s != null) return s;
        if (o is double)
        {
            double d = (double)o;
            if (d == Math.Floor(d) && Math.Abs(d) < 1e15) return ((long)d).ToString(Inv);
            return d.ToString("R", Inv);
        }
        if (o is bool) return (bool)o ? "true" : "false";
        return o.ToString();
    }

    // ------------------------------------------------------------------ writer (custom_npc.json)
    static readonly string[] Order = new string[]
    {
        "ai", "npc", "think", "level", "hp", "team", "stats", "weapons", "armor", "talismans", "spells", "items", "ashes", "id", "count"
    };

    static int OrderIdx(string k)
    {
        for (int i = 0; i < Order.Length; i++) if (Order[i] == k) return i + 1;
        return 1000;
    }

    static string JStr(string s)
    {
        StringBuilder sb = new StringBuilder("\"");
        foreach (char c in s)
        {
            if (c == '"') sb.Append("\\\"");
            else if (c == '\\') sb.Append("\\\\");
            else if (c == '\n') sb.Append("\\n");
            else if (c == '\r') sb.Append("\\r");
            else if (c == '\t') sb.Append("\\t");
            else if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
            else sb.Append(c);
        }
        sb.Append('"');
        return sb.ToString();
    }

    /// <summary>CN.enc: objects with the script's key order, flat containers on one line, nested ones indented.</summary>
    public static string Enc(object v, string ind)
    {
        if (v is double || v is int || v is long || v is float)
        {
            double d = Convert.ToDouble(v, Inv);
            if (d == Math.Floor(d) && Math.Abs(d) < 1e15) return ((long)d).ToString(Inv);
            return d.ToString("G6", Inv);
        }
        if (v is bool) return (bool)v ? "true" : "false";
        string str = v as string;
        if (str != null) return JStr(str);
        List<object> arr = v as List<object>;
        Dictionary<string, object> dict = v as Dictionary<string, object>;
        if (arr == null && dict == null) return "null";

        List<string> keys = new List<string>();
        List<object> vals = new List<object>();
        bool isArr = arr != null && arr.Count > 0;
        if (isArr)
        {
            foreach (object x in arr) vals.Add(x);
        }
        else if (dict is OrderedObject)
        {
            foreach (KeyValuePair<string, object> kv in dict) { keys.Add(kv.Key); vals.Add(kv.Value); }
        }
        else if (dict != null)
        {
            List<string> ks = new List<string>(dict.Keys);
            ks.Sort(delegate (string a, string b)
            {
                int ia = OrderIdx(a), ib = OrderIdx(b);
                if (ia != ib) return ia.CompareTo(ib);
                return string.CompareOrdinal(a, b);
            });
            foreach (string k in ks) { keys.Add(k); vals.Add(dict[k]); }
        }
        if (vals.Count == 0) return isArr ? "[]" : "{}";

        bool flat = true;
        foreach (object x in vals) if (x is List<object> || x is Dictionary<string, object>) { flat = false; break; }
        List<string> parts = new List<string>();
        for (int i = 0; i < vals.Count; i++)
        {
            string val = Enc(vals[i], ind + "  ");
            parts.Add(isArr ? val : (JStr(keys[i]) + ": " + val));
        }
        string o = isArr ? "[" : "{", c = isArr ? "]" : "}";
        bool tall = dict is OrderedObject && vals.Count > 8;      // a long group of plain numbers: one entry per line
        if (flat && !tall) return o + string.Join(", ", parts) + c;
        return o + "\n" + ind + "  " + string.Join(",\n" + ind + "  ", parts) + "\n" + ind + c;
    }
}
