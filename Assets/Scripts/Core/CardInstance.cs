using System;

namespace CoB.Core
{
    [Serializable]
    public sealed class CardInstance
    {
        public int Id;
        public CardDefinition Def;

        public CardInstance(int id, CardDefinition def)
        {
            Id = id;
            Def = def ?? throw new ArgumentNullException(nameof(def));
        }

        public override string ToString() => $"{Id}:{Def?.name}";
    }
}

