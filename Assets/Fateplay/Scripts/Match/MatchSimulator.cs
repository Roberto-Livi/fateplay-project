using System;
using System.Collections.Generic;
using UnityEngine;
using CoreGameId = Fateplay.Core.GameId;

namespace Fateplay.Match
{
    public static class MatchSimulator
    {
        // This is the "pool" you mentioned: we can add more later easily.
        public static readonly List<GameId> GamePool = new()
        {
            GameId.GhostNumber,
            GameId.RedBlue,
            GameId.TakeKeep,
            GameId.SoloPick,
            GameId.PushForward
        };

        public static MatchResult SimulateOne(int? seed = null)
        {
            return SimulateWithPool(GamePool, seed);
        }

        public static MatchResult SimulateLocalPlayerMatch(List<CoreGameId> nonFinalPool, int? seed = null)
        {
            if (nonFinalPool == null || nonFinalPool.Count == 0)
                throw new ArgumentException("Non-final game pool cannot be empty.");

            var pool = new List<GameId>(nonFinalPool.Count + 1);
            foreach (var id in nonFinalPool)
            {
                var matchId = ToMatchGameId(id);
                if (matchId == GameId.PushForward) continue;
                if (!pool.Contains(matchId)) pool.Add(matchId);
            }
            pool.Add(GameId.PushForward);

            return SimulateWithPool(pool, seed);
        }

        private static MatchResult SimulateWithPool(List<GameId> pool, int? seed)
        {
            var runner = new MatchRunner(seed);
            var run = runner.RunMatch(pool);

            // Local player assumption for now: seat 0
            var local = run.standings.Find(p => p.seat == 0);

            var result = new MatchResult
            {
                wonMatch = run.wonMatch && run.standings[0].seat == 0, // seat0 must be #1 to "win"
                roundsSurvived = local != null ? local.roundsSurvived : 0,
                points = local != null ? local.points : 0,
                roundOrder = run.roundOrder,
                roundPoints = new List<int>(run.roundPoints)
            };

            // Top 5 debug names
            for (int i = 0; i < Mathf.Min(5, run.standings.Count); i++)
            {
                var p = run.standings[i];
                result.top5.Add($"{i + 1}. {p.displayName} (R:{p.roundsSurvived}, P:{p.points})");
            }

            return result;
        }

        private static GameId ToMatchGameId(CoreGameId id)
        {
            switch (id)
            {
                case CoreGameId.GHOST_NUMBER:
                    return GameId.GhostNumber;
                case CoreGameId.RED_BLUE:
                    return GameId.RedBlue;
                case CoreGameId.SOLO_PICK:
                    return GameId.SoloPick;
                case CoreGameId.TAKE_KEEP:
                    return GameId.TakeKeep;
                case CoreGameId.PUSH_FORWARD:
                    return GameId.PushForward;
                default:
                    throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown game id.");
            }
        }
    }
}
