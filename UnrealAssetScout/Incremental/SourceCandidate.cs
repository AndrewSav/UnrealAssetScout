using System.Collections.Generic;

namespace UnrealAssetScout.Incremental;

// The files that make up one source in the current source set S, which is keyed by source path.
// Produced by SourceSetBuilder from the mounted provider, consumed by ExportPlanner.
internal sealed record SourceCandidate(IReadOnlyList<string> Constituents);
