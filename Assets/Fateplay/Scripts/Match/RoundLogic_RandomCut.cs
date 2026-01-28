using System;
using System.Collections.Generic;

namespace Fateplay.Match
{
    public class RoundLogic_RandomCut : IRoundLogic
    {
        public GameId Id { get; }
        private readonly float surviveRate;

        public RoundLogic_RandomCut(GameId id, float surviveRate)
        {
            Id = id;
            this.surviveRate = Math.Clamp(surviveRate, 0.05f, 1f);
        }

        public List<PlayerRuntime> ResolveSurvivors(List<PlayerRuntime> alivePlayers, Random rng)
        {
            int alive = alivePlayers.Count;
            if (alive <= 1) return new List<PlayerRuntime>(alivePlayers);

            int survivorsTarget = Math.Max(1, (int)Math.Round(alive * surviveRate));

            var copy = new List<PlayerRuntime>(alivePlayers);
            for (int i = copy.Count - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                (copy[i], copy[j]) = (copy[j], copy[i]);
            }

            return copy.GetRange(0, Math.Min(survivorsTarget, copy.Count));
        }
    }
}