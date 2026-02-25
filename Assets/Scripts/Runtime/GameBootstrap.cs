using System;
using UnityEngine;

namespace CoB.Runtime
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Data")]
        public string CardsJsonPath = "Data/unified_cards_sample.json";

        private void Start()
        {
            try
            {
                var cards = UnifiedCardsLoader.LoadFromStreamingAssets(CardsJsonPath);
                Debug.Log($"[CoB] Loaded cards. disciple={cards.disciple?.Length ?? 0}, starters={cards.starters?.Length ?? 0}, attire={cards.attire?.Length ?? 0}");
                Debug.Log("[CoB] Next: wire Core.GameEngine (to be added) and run a sample turn.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[CoB] Bootstrap error: {e.Message}\n{e}");
            }
        }
    }
}

