using System;
using System.Collections.Generic;

namespace CoB.Core
{
    [Serializable]
    public sealed class CardDatabase
    {
        public CardDefinition[] disciple = Array.Empty<CardDefinition>();
        public CardDefinition[] starters = Array.Empty<CardDefinition>();
        public CardDefinition[] attire = Array.Empty<CardDefinition>();
        public CardDefinition[] monsters = Array.Empty<CardDefinition>();
        public CardDefinition[] events = Array.Empty<CardDefinition>();
        public CardDefinition[] consumables = Array.Empty<CardDefinition>();

        private Dictionary<string, CardDefinition> _startersByName;

        public void BuildIndexes()
        {
            _startersByName = new Dictionary<string, CardDefinition>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in starters)
            {
                if (c == null || string.IsNullOrWhiteSpace(c.name)) continue;
                _startersByName[c.name.Trim()] = c;
            }
        }

        public bool TryGetStarter(string name, out CardDefinition def)
        {
            def = null;
            if (_startersByName == null) BuildIndexes();
            if (string.IsNullOrWhiteSpace(name)) return false;
            return _startersByName.TryGetValue(name.Trim(), out def);
        }
    }
}

