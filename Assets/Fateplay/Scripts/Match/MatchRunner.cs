using System;
using System.Collections.Generic;
using System.Linq;

namespace Fateplay.Match
{
    public class MatchRunner
    {
        public const int PlayersPerMatch = 32;
        public const int RoundsPerMatch = 5;

        private readonly System.Random rng;

        public MatchRunner(int? seed = null)
        {
            rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
        }

        public MatchRunResult RunMatch(List<GameId> pool)
        {
            if (pool == null || pool.Count == 0) throw new ArgumentException("Game pool cannot be empty.");
            if (!pool.Contains(GameId.PushForward)) throw new ArgumentException("Pool must include PushForward.");

            var players = new List<PlayerRuntime>(PlayersPerMatch);
            for (int i = 0; i < PlayersPerMatch; i++)
                players.Add(new PlayerRuntime(i));

            var selectable = pool.Where(g => g != GameId.PushForward).Distinct().ToList();
            if (selectable.Count == 0) throw new ArgumentException("Pool must include at least one non-PushForward game.");

            var roundOrder = new List<GameId>(RoundsPerMatch);
            for (int i = 0; i < RoundsPerMatch - 1; i++)
                roundOrder.Add(selectable[rng.Next(selectable.Count)]);
            roundOrder.Add(GameId.PushForward);

            var logics = BuildRoundLogic(roundOrder);

            var alive = new List<PlayerRuntime>(players);
            var roundPoints = new int[RoundsPerMatch];

            for (int roundIndex = 0; roundIndex < RoundsPerMatch; roundIndex++)
            {
                var survivors = logics[roundIndex].ResolveSurvivors(alive, rng);

                int pointsThisRoundTotal = 0;
                var survivorSet = new HashSet<PlayerRuntime>(survivors);

                foreach (var p in alive)
                {
                    if (survivorSet.Contains(p))
                    {
                        int pts = rng.Next(10, 41);
                        p.points += pts;
                        p.roundsSurvived += 1;
                        pointsThisRoundTotal += pts;
                    }
                    else
                    {
                        p.eliminated = true;
                        if (p.eliminatedAtRound == 0) p.eliminatedAtRound = roundIndex + 1;
                    }
                }

                roundPoints[roundIndex] = pointsThisRoundTotal;
                alive = survivors;

                if (alive.Count <= 1)
                {
                    for (int j = roundIndex + 1; j < RoundsPerMatch; j++)
                        roundPoints[j] = 0;
                    break;
                }
            }

            bool wonMatch = alive.Count == 1;

            var standings = players
                .OrderBy(p => p.eliminated)
                .ThenByDescending(p => p.eliminated ? p.eliminatedAtRound : int.MaxValue)
                .ThenByDescending(p => p.points)
                .ToList();

            return new MatchRunResult
            {
                roundOrder = roundOrder,
                roundPoints = roundPoints,
                standings = standings,
                wonMatch = wonMatch
            };
        }

        private List<IRoundLogic> BuildRoundLogic(List<GameId> roundOrder)
        {
            var surviveRates = new float[] { 0.75f, 0.65f, 0.55f, 0.45f, 0.10f };
            var list = new List<IRoundLogic>(roundOrder.Count);

            for (int i = 0; i < roundOrder.Count; i++)
                list.Add(new RoundLogic_RandomCut(roundOrder[i], surviveRates[Math.Min(i, surviveRates.Length - 1)]));

            return list;
        }
    }

    public class MatchRunResult
    {
        public List<GameId> roundOrder;
        public int[] roundPoints;
        public List<PlayerRuntime> standings;
        public bool wonMatch;
    }
}