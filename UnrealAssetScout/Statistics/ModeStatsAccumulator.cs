namespace UnrealAssetScout.Statistics;

// Counts successful mode-specific processing hits for later reporting.
// Owned by RunStatsAccumulator, configured by ExportProcessor for the active mode path, and built
// into ModeStats when RunStats is assembled.
internal sealed class ModeStatsAccumulator
{
    private string? _summaryLabel;
    private int _hitCount;

    internal void SetSummaryLabel(string summaryLabel) => _summaryLabel = summaryLabel;

    internal void RecordHit() => _hitCount++;

    internal ModeStats? Build()
        => _hitCount > 0 && !string.IsNullOrWhiteSpace(_summaryLabel)
            ? new ModeStats(_summaryLabel, _hitCount)
            : null;
}
