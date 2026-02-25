using System;

namespace CoB.Core
{
    public enum TurnPhase
    {
        Idle,
        Start,
        Main,
        End
    }

    [Serializable]
    public sealed class MarketState
    {
        public Zone Deck = new Zone("market:deck", ZoneKind.Pile);
        public Zone Row = new Zone("market:row", ZoneKind.Row);
        public Zone Trash = new Zone("market:trash", ZoneKind.Pile);
    }

    [Serializable]
    public sealed class MonsterState
    {
        public Zone Deck = new Zone("monsters:deck", ZoneKind.Pile);
        public Zone Discard = new Zone("monsters:discard", ZoneKind.Pile);
        public CardInstance Active;
    }

    [Serializable]
    public sealed class TurnState
    {
        public int Number;
        public string CurrentPlayerId;
        public TurnPhase Phase = TurnPhase.Idle;
    }

    [Serializable]
    public sealed class GameState
    {
        public PlayerState P1;
        public PlayerState P2;
        public TurnState Turn = new();

        public MarketState Market = new();
        public MonsterState Monsters = new();

        public GameState(string p1Id, string p2Id, int startingHp)
        {
            P1 = new PlayerState(p1Id, startingHp);
            P2 = new PlayerState(p2Id, startingHp);
            Turn.CurrentPlayerId = p1Id;
        }

        public PlayerState GetPlayer(string id) => id == P1.Id ? P1 : P2;
        public PlayerState Other(string id) => id == P1.Id ? P2 : P1;
    }
}

