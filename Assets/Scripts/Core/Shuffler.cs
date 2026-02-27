using System;
using System.Collections.Generic;

namespace CoB.Core
{
    public static class Shuffler
    {
        public static void ShuffleInPlace<T>(IList<T> list, Rng rng)
        {
            if (list == null || rng == null) return;
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.NextInt(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}

