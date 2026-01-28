using System.Collections.Generic;

namespace Fateplay.Match
{
    public interface IRoundLogic
    {
        GameId Id { get; }
        List<PlayerRuntime> ResolveSurvivors(List<PlayerRuntime> alivePlayers, System.Random rng);
    }
}