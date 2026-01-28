using System;
using System.Collections.Generic;

namespace Fateplay.Core
{
    public enum GameId
    {
        GHOST_NUMBER,
        RED_BLUE,
        SOLO_PICK,
        TAKE_KEEP,
        PUSH_FORWARD
        // Add more later (e.g., DUAL_DILEMMA, AUCTION, etc.)
    }

    public static class GameConstants
    {
        public const int MaxPlayersPerMatch = 32;      // locked :contentReference[oaicite:1]{index=1}
        public const int RoundsPerMatch = 5;           // locked :contentReference[oaicite:2]{index=2}
        public const GameId FinalRoundGame = GameId.PUSH_FORWARD;

        /// <summary>
        /// The pool used to choose Rounds 1–4. Expand this list as you add new games.
        /// Keep PUSH_FORWARD OUT of this pool (it is always round 5).
        /// </summary>
        public static readonly List<GameId> DefaultNonFinalGamePool = new List<GameId>
        {
            GameId.GHOST_NUMBER,
            GameId.RED_BLUE,
            GameId.SOLO_PICK,
            GameId.TAKE_KEEP
        };
    }
}