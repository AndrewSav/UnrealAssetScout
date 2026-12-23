namespace UnrealAssetScout.Incremental;

// The values ManifestSource.S can hold: how a source's last export ended.
// Set by ExportProcessor, recorded by SourceRecorder, and read by ExportPlanner and IncrementalRunner.
internal static class SourceStatus
{
    internal const string Ok = "ok";
    internal const string Failed = "failed";
    internal const string FailedWithoutUsmap = "failed-without-usmap";
    internal const string SkippedBySkipList = "skipped-by-skip-list";
}
