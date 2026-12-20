using rag_2_backend.Infrastructure.Module.Leaderboard.Dto;

namespace rag_2_backend.Infrastructure.Util;

public static class Rag2AiRouteParser
{
    public static string NormalizePath(string path) => path.Trim().Trim('/');

    public static IEnumerable<string> GetModelIdsForGame(string gameName, IEnumerable<Rag2AiRouteInfo> routes)
    {
        var prefix = $"{gameName}-";
        foreach (var route in routes)
        {
            var pathId = NormalizePath(route.Path);
            if (pathId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                yield return pathId;

            if (!string.IsNullOrWhiteSpace(route.Name))
                yield return $"{gameName}-{route.Name.ToLowerInvariant()}";
        }
    }

    public static Dictionary<string, string> BuildOfficialModelNames(
        IEnumerable<Rag2AiRouteInfo> routes,
        IEnumerable<string> fallbackModels
    )
    {
        var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var fallback in fallbackModels)
        {
            if (!string.IsNullOrWhiteSpace(fallback))
                names.TryAdd(fallback.Trim(), fallback.Trim());
        }

        foreach (var route in routes)
        {
            var canonicalName = route.Name?.Trim();
            if (string.IsNullOrWhiteSpace(canonicalName))
                continue;

            names.TryAdd(canonicalName, canonicalName);

            var pathId = NormalizePath(route.Path);
            if (!string.IsNullOrWhiteSpace(pathId))
            {
                names.TryAdd(pathId, canonicalName);
                var lastSegment = pathId.Split('/').Last();
                if (!string.IsNullOrWhiteSpace(lastSegment))
                    names.TryAdd(lastSegment, canonicalName);
            }
        }

        return names;
    }
}
