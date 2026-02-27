using CoB.Core;
using UnityEngine;

namespace CoB.Runtime
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Data")]
        public string CardsJsonPath = "Data/unified_cards_sample.json";

        [Header("Demo")]
        public uint Seed = 123;

        private GameEngine _engine;

        private void Start()
        {
            var db = UnifiedCardsLoader.LoadFromStreamingAssets(CardsJsonPath);

            var cfg = new GameConfig
            {
                Player1Id = "p1",
                Player2Id = "p2",
                FirstPlayerId = "p1",
                StartingHp = 50,
                EventsToShuffleIntoMarket = 0,
            };

            _engine = new GameEngine(db, cfg, Seed);
            _engine.OnLog = (s) => Debug.Log($"[CoB] {s}");

            _engine.NewGame();
            _engine.StartTurn();
            _engine.PlayFirstFromHand();
            _engine.EndTurn();
        }
    }
}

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

