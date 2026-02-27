using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CoB.Core
{
    public readonly struct EffectToken
    {
        public readonly string Raw;
        public readonly string Key;
        public readonly int? Value;

        public EffectToken(string raw, string key, int? value)
        {
            Raw = raw;
            Key = key;
            Value = value;
        }
    }

    public static class EffectTokens
    {
        private static readonly Regex TokenRe = new(@"\{([^}]+)\}", RegexOptions.Compiled);

        public static List<EffectToken> Tokenize(string effectText)
        {
            var s = effectText ?? string.Empty;
            var list = new List<EffectToken>();
            foreach (Match m in TokenRe.Matches(s))
            {
                var raw = (m.Groups.Count > 1 ? m.Groups[1].Value : string.Empty).Trim();
                if (raw.Length == 0) continue;

                var parts = raw.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                var key = parts.Length > 0 ? parts[0] : raw;
                int parsed;
                int? val = null;
                if (parts.Length > 1 && int.TryParse(parts[1], out parsed)) val = parsed;
                list.Add(new EffectToken(raw, key, val));
            }
            return list;
        }
    }
}

