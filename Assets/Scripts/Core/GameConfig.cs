using System;
using System.Collections.Generic;

namespace CoB.Core
{
    [Serializable]
    public sealed class GameConfig
    {
        public string Player1Id = "p1";
        public string Player2Id = "p2";
        public string FirstPlayerId = "p1";

        public int StartingHp = 50;

        // Starting deck spec: cardName -> count (e.g. Prayer:7, Strike:3)
        public Dictionary<string, int> StartingDeck = new()
        {
            { "Prayer", 7 },
            { "Strike", 3 },
        };

        public int FirstPlayerInitialHand = 3;
        public int SecondPlayerInitialHand = 5;

        public int DrawPerTurn = 5;

        public int MarketRowSize = 6;
        public int EventsToShuffleIntoMarket = 0; // default 0 for sample; rules often use 6
    }
}

