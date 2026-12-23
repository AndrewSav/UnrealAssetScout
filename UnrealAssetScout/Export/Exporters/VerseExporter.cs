using System;
using System.Text;
using CUE4Parse.UE4.Assets.Exports;
using CUE4Parse.UE4.Assets.Exports.Verse;
using UnrealAssetScout.Package;

namespace UnrealAssetScout.Export.Exporters;

// Exports Verse digests as readable `.verse` source files.
// Called by ExportProcessor verse-mode handlers when a package export matches `UVerseDigest`.
internal static class VerseExporter
{
    internal static ExportAttemptResult TryExport(UObject export, PackageExportContext packageContext, string outputDir, bool nestUnderPackage)
    {
        if (export is not UVerseDigest { ReadableCode: { } encodedCode })
            return ExportAttemptResult.NotHandled();

        var readableCode = Encoding.UTF8.GetString(encodedCode);
        if (string.IsNullOrWhiteSpace(readableCode))
            return ExportAttemptResult.NotHandled();

        try
        {
            var outPath = ExportPathUtils.ToOutputPath(
                outputDir,
                ExportPathUtils.ComposeExportPath(packageContext.Path, ExportPathUtils.ComposeExportLeaf(export), nestUnderPackage),
                ".verse");
            ExportPathUtils.WriteFile(outPath, readableCode);
            return ExportAttemptResult.Success($"{packageContext.Path}/{export.Name}", outPath);
        }
        catch (Exception e)
        {
            return ExportAttemptResult.Failure($"{packageContext.Path}/{export.Name}", e.Message);
        }
    }
}
