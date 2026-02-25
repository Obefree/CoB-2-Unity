using System;

namespace CoB.Core
{
    [Serializable]
    public sealed class CardDefinition
    {
        // NOTE: field names intentionally match unified_cards*.json keys for Unity JsonUtility.
        public string name;
        public string type;      // Disciple / Attire / Starter / Monster / Event / Consumable / Altar
        public string color;     // "neutral" | "{grey}" etc. (normalize later)
        public int cost;

        public string effect1;
        public string effect1text;
        public string effect2;
        public string effect2text;

        public int copies = 1;
        public string set = "Base";
        public string card_type;  // legacy field from JSON ("card_type")
    }
}

