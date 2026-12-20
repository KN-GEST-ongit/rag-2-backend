#region

using rag_2_backend.Infrastructure.Module.Leaderboard.Dto;
using rag_2_backend.Infrastructure.Util;
using Xunit;

#endregion

namespace rag_2_backend.Test.Util;

public class Rag2AiRouteParserTest
{
    [Fact]
    public void GetModelIdsForGame_ShouldReturnGamePrefixedPaths()
    {
        var routes = new[]
        {
            new Rag2AiRouteInfo { Path = "/flappybird-ppo/", Name = "PPO" },
            new Rag2AiRouteInfo { Path = "/crossyroad-dqn/", Name = "DQN" }
        };

        var result = Rag2AiRouteParser.GetModelIdsForGame("flappybird", routes).ToList();

        Assert.Contains("flappybird-ppo", result);
        Assert.DoesNotContain("crossyroad-dqn", result);
    }

    [Fact]
    public void BuildOfficialModelNames_ShouldIncludePathAndFallback()
    {
        var routes = new[] { new Rag2AiRouteInfo { Path = "/flappybird-ppo/", Name = "PPO" } };
        var names = Rag2AiRouteParser.BuildOfficialModelNames(routes, ["flappybird-trpo"]);

        Assert.True(names.ContainsKey("flappybird-ppo"));
        Assert.True(names.ContainsKey("PPO"));
        Assert.True(names.ContainsKey("flappybird-trpo"));
    }

    [Fact]
    public void BuildOfficialModelNames_ShouldMapPathToCanonicalName()
    {
        var routes = new[] { new Rag2AiRouteInfo { Path = "/flappybird-ppo/", Name = "PPO" } };
        var names = Rag2AiRouteParser.BuildOfficialModelNames(routes, []);

        Assert.Equal("PPO", names["flappybird-ppo"]);
    }

    [Fact]
    public void BuildOfficialModelNames_ShouldMatchCaseInsensitive()
    {
        var names = Rag2AiRouteParser.BuildOfficialModelNames([], ["flappybird-ppo"]);
        Assert.True(names.ContainsKey("FlappyBird-PPO"));
    }
}
