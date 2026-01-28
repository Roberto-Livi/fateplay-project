using System;
using System.Collections.Generic;

namespace Fateplay.Match
{
    [Serializable]
    public class MatchResult
    {
        public bool wonMatch;
        public int roundsSurvived;
        public int points;

        public List<GameId> roundOrder = new();
        public List<int> roundPoints = new();
        public List<string> top5 = new();
    }
}