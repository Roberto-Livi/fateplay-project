using System;

namespace Fateplay.Core
{
    [Serializable]
    public struct LeaderboardKey : IComparable<LeaderboardKey>
    {
        public int wins;
        public int rounds;
        public int points;

        // Higher is better
        public int CompareTo(LeaderboardKey other)
        {
            int c;

            c = other.wins.CompareTo(wins);
            if (c != 0) return c;

            c = other.rounds.CompareTo(rounds);
            if (c != 0) return c;

            c = other.points.CompareTo(points);
            return c;
        }

        public override string ToString() => $"W:{wins} R:{rounds} P:{points}";
    }
}