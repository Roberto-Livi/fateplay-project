using UnityEngine;
using Fateplay.Match;

namespace Fateplay.Core
{
    public class GameController : MonoBehaviour
    {
        private PlayerProfile _profile;

        private void Awake()
        {
            _profile = ProfileStore.LoadOrCreate();
            Debug.Log($"Loaded profile: {_profile.GetLeaderboardKey()}");
        }

        [ContextMenu("Simulate Match")]
        public void SimulateMatch()
        {
            int seed = Random.Range(1, int.MaxValue);

            // IMPORTANT: uses pool (Rounds 1–4) + fixed final round
            var result = MatchSimulator.SimulateLocalPlayerMatch(GameConstants.DefaultNonFinalGamePool, seed);

            Debug.Log($"Match complete | RoundsSurvived: {result.roundsSurvived}, Points: {result.points}, Win: {result.wonMatch}");
            Debug.Log($"RoundOrder: {string.Join(", ", result.roundOrder)}");
            Debug.Log($"RoundPoints: [{string.Join(", ", result.roundPoints)}]");

            _profile.ApplyMatch(result);
            ProfileStore.Save(_profile);

            Debug.Log($"Season Totals → {_profile.GetLeaderboardKey()}");
        }

        [ContextMenu("Reset Season")]
        public void ResetSeason()
        {
            _profile.ResetSeason();
            ProfileStore.Save(_profile);
            Debug.Log("Season reset.");
        }

        [ContextMenu("Wipe Profile (Dev)")]
        public void WipeProfile()
        {
            ProfileStore.Wipe();
            _profile = ProfileStore.LoadOrCreate();
            Debug.Log("Profile wiped and recreated.");
        }
    }
}
