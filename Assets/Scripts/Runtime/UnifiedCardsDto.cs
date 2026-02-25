using System;
using CoB.Core;

namespace CoB.Runtime
{
    // DTO wrapper for JsonUtility (Unity can't parse top-level arrays)
    [Serializable]
    public sealed class UnifiedCardsDto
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

