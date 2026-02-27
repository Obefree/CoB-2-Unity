using System;
using System.Collections.Generic;

namespace CoB.Core
{
    public sealed class GameEngine
    {
        public readonly GameConfig Config;
        public readonly CardDatabase Db;
        public readonly GameState State;
        public readonly Rng Rng;

        public Action<string> OnLog;

        private int _cid = 1;

        public GameEngine(CardDatabase db, GameConfig cfg, uint seed)
        {
            Db = db ?? throw new ArgumentNullException(nameof(db));
            Config = cfg ?? throw new ArgumentNullException(nameof(cfg));
            Rng = new Rng(seed);

            Db.BuildIndexes();
            State = new GameState(cfg.Player1Id, cfg.Player2Id, cfg.StartingHp);
        }

        private void Log(string s)
        {
            if (OnLog != null) OnLog(s);
        }

        private CardInstance MakeInstance(CardDefinition def) => new(_cid++, def);

        public void NewGame()
        {
            var s = State;
            s.Turn.Number = 0;
            s.Turn.Phase = TurnPhase.Idle;
            s.Turn.CurrentPlayerId = Config.FirstPlayerId;

            ResetPlayer(s.P1);
            ResetPlayer(s.P2);

            BuildStartingDeck(s.P1);
            BuildStartingDeck(s.P2);

            Shuffler.ShuffleInPlace(s.P1.Deck.Cards, Rng);
            Shuffler.ShuffleInPlace(s.P2.Deck.Cards, Rng);

            SetupMarket();
            SetupMonsters();

            var first = s.GetPlayer(Config.FirstPlayerId);
            var second = s.Other(Config.FirstPlayerId);
            Draw(first, Config.FirstPlayerInitialHand);
            Draw(second, Config.SecondPlayerInitialHand);

            Log($"NEW GAME. first={first.Id} hand={Config.FirstPlayerInitialHand}, second={second.Id} hand={Config.SecondPlayerInitialHand}");
        }

        private void ResetPlayer(PlayerState p)
        {
            p.ResetTurn();
            p.Poison = 0;
            p.Bleed = 0;
            p.AltarTokens = 0;

            p.Deck.Cards.Clear();
            p.Hand.Cards.Clear();
            p.Discard.Cards.Clear();
            p.Played.Cards.Clear();
            p.Attire.Cards.Clear();
            p.Trash.Cards.Clear();
        }

        private void BuildStartingDeck(PlayerState p)
        {
            foreach (var kv in Config.StartingDeck)
            {
                if (!Db.TryGetStarter(kv.Key, out var def))
                {
                    Log($"WARN: starter not found: {kv.Key}");
                    continue;
                }
                for (var i = 0; i < kv.Value; i++)
                    p.Deck.Push(MakeInstance(def));
            }
        }

        public void StartTurn()
        {
            var s = State;
            if (s.Turn.Phase != TurnPhase.Idle) return;

            s.Turn.Number += 1;
            s.Turn.Phase = TurnPhase.Start;

            var p = s.GetPlayer(s.Turn.CurrentPlayerId);
            p.ResetTurn();

            // Start-of-turn: Bleed, Poison (rules)
            if (p.Bleed > 0)
            {
                var dmg = p.Bleed;
                p.Hp -= dmg;
                p.Bleed = Math.Max(0, p.Bleed - 1);
                Log($"{p.Id}: Bleed {dmg} (hp={p.Hp}) bleed now={p.Bleed}");
            }
            if (p.Poison >= 20)
            {
                Log($"{p.Id}: Poison>=20 (lose) TODO");
            }
            else if (p.Poison > 0)
            {
                var dmg = p.Poison;
                p.Hp -= dmg;
                Log($"{p.Id}: Poison {dmg} (hp={p.Hp})");
            }

            s.Turn.Phase = TurnPhase.Main;
            Log($"TURN {s.Turn.Number} start -> main ({p.Id})");
        }

        public void EndTurn()
        {
            var s = State;
            if (s.Turn.Phase != TurnPhase.Main) return;
            s.Turn.Phase = TurnPhase.End;

            var p = s.GetPlayer(s.Turn.CurrentPlayerId);

            // discard played + hand; attire stays
            MoveAll(p.Played, p.Discard);
            MoveAll(p.Hand, p.Discard);

            // burn unspent pools (altar tokens persist)
            p.ResetTurn();

            Draw(p, Config.DrawPerTurn);

            s.Turn.CurrentPlayerId = s.Other(p.Id).Id;
            s.Turn.Phase = TurnPhase.Idle;
            Log($"END TURN -> next={s.Turn.CurrentPlayerId}");
        }

        public void PlayFirstFromHand()
        {
            var s = State;
            if (s.Turn.Phase != TurnPhase.Main) return;
            var p = s.GetPlayer(s.Turn.CurrentPlayerId);
            if (p.Hand.Count == 0) return;
            PlayFromHand(p, 0);
        }

        public CardInstance PlayFromHand(PlayerState p, int handIndex)
        {
            var c = p.Hand.RemoveAt(handIndex);
            if (c == null) return null;
            p.Played.Push(c);
            Log($"{p.Id}: play {c.Def.name}");

            ApplyEffectText(p, c.Def.effect1);
            return c;
        }

        private void ApplyEffectText(PlayerState p, string effect)
        {
            if (string.IsNullOrWhiteSpace(effect)) return;
            var tokens = EffectTokens.Tokenize(effect);
            foreach (var t in tokens)
            {
                var key = (t.Key ?? string.Empty).Trim().ToLowerInvariant();
                var v = t.Value ?? 1;

                if (key == "damage")
                {
                    p.Turn.Damage += v;
                    Log($"{p.Id}: +Damage {v} (pool={p.Turn.Damage})");
                }
                else if (key == "burn" || key == "blessing")
                {
                    p.Turn.Souls += v;
                    Log($"{p.Id}: +Souls {v} (pool={p.Turn.Souls})");
                }
                else if (key == "mana")
                {
                    p.Turn.Mana += v;
                    Log($"{p.Id}: +Mana {v} (pool={p.Turn.Mana})");
                }
                else if (key == "heal")
                {
                    p.Turn.Heal += v;
                    p.Hp += v;
                    Log($"{p.Id}: Heal {v} (hp={p.Hp})");
                }
                else if (key == "draw")
                {
                    Draw(p, v);
                }
                else
                {
                    Log($"{p.Id}: TODO token {{{t.Raw}}}");
                }
            }
        }

        private void Draw(PlayerState p, int n)
        {
            for (var i = 0; i < n; i++)
            {
                var one = DrawOneWithReshuffle(p);
                if (one == null) break;
                p.Hand.Push(one);
            }
            Log($"{p.Id}: draw {n} (hand={p.Hand.Count}, deck={p.Deck.Count}, discard={p.Discard.Count})");
        }

        private CardInstance DrawOneWithReshuffle(PlayerState p)
        {
            var c = p.Deck.Pop();
            if (c != null) return c;
            if (p.Discard.Count == 0) return null;

            // reshuffle discard -> deck
            var moved = new List<CardInstance>(p.Discard.Cards);
            p.Discard.Cards.Clear();
            p.Deck.AddMany(moved);
            Shuffler.ShuffleInPlace(p.Deck.Cards, Rng);
            Log($"{p.Id}: reshuffle discard -> deck ({p.Deck.Count})");
            return p.Deck.Pop();
        }

        private void SetupMarket()
        {
            var m = State.Market;
            m.Deck.Cards.Clear();
            m.Row.Cards.Clear();
            m.Trash.Cards.Clear();

            // Rules baseline: disciple + attire
            var baseDefs = new List<CardDefinition>();
            foreach (var c in Db.disciple) if (c != null && !IsAltar(c)) baseDefs.Add(c);
            foreach (var c in Db.attire) if (c != null) baseDefs.Add(c);

            // add events (optional)
            var eventDefs = new List<CardDefinition>();
            foreach (var e in Db.events) if (e != null) eventDefs.Add(e);
            Shuffler.ShuffleInPlace(eventDefs, Rng);

            var addEvents = Math.Max(0, Math.Min(Config.EventsToShuffleIntoMarket, eventDefs.Count));
            for (var i = 0; i < baseDefs.Count; i++) m.Deck.Push(MakeInstance(baseDefs[i]));
            for (var i = 0; i < addEvents; i++) m.Deck.Push(MakeInstance(eventDefs[i]));

            Shuffler.ShuffleInPlace(m.Deck.Cards, Rng);

            for (var i = 0; i < Config.MarketRowSize; i++)
            {
                var c = m.Deck.Pop();
                if (c == null) break;
                m.Row.Push(c);
            }
        }

        private bool IsAltar(CardDefinition c)
        {
            var t = (c?.type ?? string.Empty).Trim().ToLowerInvariant();
            return t == "altar" || t == "алтарь" || t == "altare";
        }

        private void SetupMonsters()
        {
            var ms = State.Monsters;
            ms.Deck.Cards.Clear();
            ms.Discard.Cards.Clear();
            ms.Active = null;

            var list = new List<CardDefinition>();
            foreach (var m in Db.monsters) if (m != null) list.Add(m);

            CardDefinition giantRat = null;
            for (var i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].name, "Giant Rat", StringComparison.OrdinalIgnoreCase))
                {
                    giantRat = list[i];
                    list.RemoveAt(i);
                    break;
                }
            }

            Shuffler.ShuffleInPlace(list, Rng);
            foreach (var d in list) ms.Deck.Push(MakeInstance(d));
            ms.Active = giantRat != null ? MakeInstance(giantRat) : ms.Deck.Pop();
        }

        private void MoveAll(Zone from, Zone to)
        {
            if (from == null || to == null) return;
            if (from.Cards.Count == 0) return;
            to.AddMany(from.Cards);
            from.Cards.Clear();
        }
    }
}

