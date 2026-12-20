using rag_2_backend.Infrastructure.Common.Model;

namespace rag_2_backend.Infrastructure.Module.GameRecord.Dto;

public class GameRecordRequest
{
    public required string GameName { get; init; }
    public required string OutputSpec { get; init; }
    public required List<GameRecordValue> Values { get; init; }
    public required List<Player> Players { get; init; }
    // Best score of the whole session, tracked by the frontend; works also for records without values.
    public double? PrimaryScore { get; init; }
    public string? ModelName { get; init; }
}
