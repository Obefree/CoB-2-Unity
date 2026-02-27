using System;
using CoB.Core;

namespace CoB.Runtime
{
    // JsonUtility-friendly wrapper that matches unified_cards*.json shape.
    [Serializable]
    public sealed class UnifiedCardsJson
    {
        public CardDefinition[] disciple;
        public CardDefinition[] starters;
        public CardDefinition[] attire;
        public CardDefinition[] monsters;
        public CardDefinition[] events;
        public CardDefinition[] consumables;
        public CardDefinition[] altars;
    }
}

