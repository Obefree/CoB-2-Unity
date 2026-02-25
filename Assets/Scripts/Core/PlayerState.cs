using System;

namespace CoB.Core
{
    [Serializable]
    public sealed class TurnPools
    {
        public int Souls;
        public int Mana;
        public int Damage;
        public int Heal;

        public void Reset()
        {
            Souls = 0;
            Mana = 0;
            Damage = 0;
            Heal = 0;
        }
    }

    [Serializable]
    public sealed class PlayerState
    {
        public string Id;
        public int Hp;
        public int Poison;
        public int Bleed;

        public Zone Deck;
        public Zone Hand;
        public Zone Discard;
        public Zone Played;
        public Zone Attire;
        public Zone Trash;

        public int AltarTokens;
        public bool AltarUsedThisTurn;

        public TurnPools Turn = new();

        public PlayerState(string id, int startingHp)
        {
            Id = id;
            Hp = startingHp;

            Deck = new Zone($"{id}:deck", ZoneKind.Pile);
            Hand = new Zone($"{id}:hand", ZoneKind.Row);
            Discard = new Zone($"{id}:discard", ZoneKind.Pile);
            Played = new Zone($"{id}:played", ZoneKind.Row);
            Attire = new Zone($"{id}:attire", ZoneKind.Row);
            Trash = new Zone($"{id}:trash", ZoneKind.Pile);
        }

        public void ResetTurn()
        {
            Turn.Reset();
            AltarUsedThisTurn = false;
        }
    }
}

