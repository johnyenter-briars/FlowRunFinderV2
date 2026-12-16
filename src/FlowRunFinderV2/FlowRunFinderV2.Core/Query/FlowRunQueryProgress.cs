namespace FlowRunFinderV2.Core.Query;

public sealed class FlowRunQueryProgress
{
    public FlowRunQueryProgress(
        int candidateRecordCount,
        int skippedRecordCount,
        int evaluatedRecordCount,
        int matchCount,
        int percentEvaluated)
    {
        CandidateRecordCount = candidateRecordCount;
        SkippedRecordCount = skippedRecordCount;
        EvaluatedRecordCount = evaluatedRecordCount;
        MatchCount = matchCount;
        PercentEvaluated = Math.Max(0, Math.Min(100, percentEvaluated));
    }

    public int CandidateRecordCount { get; }
    public int SkippedRecordCount { get; }
    public int EvaluatedRecordCount { get; }
    public int MatchCount { get; }
    public int PercentEvaluated { get; }
}
