using System;

namespace Fateplay.Match
{
    [Serializable]
    public class PlayerRuntime
    {
        public int seat;              // 0..31
        public string displayName;    // "P01"
        public bool eliminated;
        public int roundsSurvived;
        public int points;
        public int eliminatedAtRound; // 1..N, or 0 if never

        public PlayerRuntime(int seatIndex)
        {
            seat = seatIndex;
            displayName = $"P{(seatIndex + 1).ToString("00")}";
            eliminated = false;
            roundsSurvived = 0;
            points = 0;
            eliminatedAtRound = 0;
        }
    }
}