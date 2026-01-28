using System;
using Fateplay.Match;

namespace Fateplay.Core
{
    [Serializable]
    public class PlayerProfile
    {
        public string playerId = "local";

        // Lifetime
        public int matchesPlayed;
        public int wins;

        // "Season" aggregates (you can decide what a season is later)
        public int seasonRoundsSurvived;
        public int seasonPoints;

        public MatchResult lastMatch;

        public void ApplyMatch(MatchResult r)
        {
            matchesPlayed++;
            if (r.wonMatch) wins++;

            seasonRoundsSurvived += r.roundsSurvived;
            seasonPoints += r.points;

            lastMatch = r;
        }

        public void ResetSeason()
        {
            seasonRoundsSurvived = 0;
            seasonPoints = 0;
            lastMatch = null;
        }

        public LeaderboardKey GetLeaderboardKey()
        {
            return new LeaderboardKey
            {
                wins = wins,
                rounds = seasonRoundsSurvived,
                points = seasonPoints
            };
        }
    }
}