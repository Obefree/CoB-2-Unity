using System;
using System.Collections.Generic;

namespace CoB.Core
{
    public enum ZoneKind
    {
        Pile,
        Row,
        Slot
    }

    [Serializable]
    public sealed class Zone
    {
        public string Id;
        public ZoneKind Kind;
        public List<CardInstance> Cards = new();

        public Zone(string id, ZoneKind kind)
        {
            Id = id;
            Kind = kind;
        }

        public int Count => Cards.Count;

        public CardInstance Top => Cards.Count > 0 ? Cards[^1] : null;

        public void Push(CardInstance c) => Cards.Add(c);

        public CardInstance Pop()
        {
            if (Cards.Count == 0) return null;
            var idx = Cards.Count - 1;
            var c = Cards[idx];
            Cards.RemoveAt(idx);
            return c;
        }

        public CardInstance RemoveAt(int index)
        {
            if (index < 0 || index >= Cards.Count) return null;
            var c = Cards[index];
            Cards.RemoveAt(index);
            return c;
        }

        public void AddMany(IEnumerable<CardInstance> list)
        {
            foreach (var c in list) Cards.Add(c);
        }
    }
}

