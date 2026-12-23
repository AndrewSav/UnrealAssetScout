using System;
using System.IO;
using CUE4Parse.UE4.AssetRegistry;
using CUE4Parse.UE4.Assets.Exports.Material;
using CUE4Parse.UE4.BinaryConfig;
using CUE4Parse.UE4.Criware.Readers;
using CUE4Parse.UE4.FMod;
using CUE4Parse.UE4.Localization;
using CUE4Parse.UE4.Shaders;
using CUE4Parse.UE4.Wwise;
using UnrealAssetScout.Incremental;

namespace UnrealAssetScout.Export.Exporters;

// Exports non-package files for simple mode, including known typed formats and raw-file fallback.
// Called by ExportProcessor.ExportSimpleAsset so disk-write logic lives with other exporters while
// ExportProcessor keeps ownership of runtime logging and mode-stat accounting. Forwards its optional
// SourceRecorder to AudioBankExporter for Wwise media provenance.
internal static class SimpleFileExporter
{
    internal static SimpleFileExportResult Export(ExportItemInfo item, string outputDir, SourceRecorder? recorder)
    {
        var specializedResult = TryExportKnownFile(item, outputDir, recorder);
        if (specializedResult.Succeeded)
            return new SimpleFileExportResult(specializedResult, ExportAttemptResult.NotHandled());

        var rawFallbackResult = ExportRaw(item, outputDir);
        return new SimpleFileExportResult(specializedResult, rawFallbackResult);
    }

    private static ExportAttemptResult TryExportKnownFile(ExportItemInfo item, string outputDir, SourceRecorder? recorder)
    {
        var path = item.Path;
        var ext = Path.GetExtension(path).TrimStart('.').ToLowerInvariant();

        try
        {
            return ext switch
            {
                "locres" => SimpleExportSupport.TryExportJson<FTextLocalizationResource>(item, outputDir),
                "locmeta" => SimpleExportSupport.TryExportJson<FTextLocalizationMetaDataResource>(item, outputDir),
                _ when path.EndsWith("AssetRegistry.bin", StringComparison.OrdinalIgnoreCase) =>
                    SimpleExportSupport.TryExportJson<FAssetRegistryState>(item, outputDir),
                "bin" when path.Contains("GlobalShaderCache", StringComparison.OrdinalIgnoreCase) =>
                    SimpleExportSupport.TryExportJson<FGlobalShaderCache>(item, outputDir),
                "ini" when path.Contains("BinaryConfig", StringComparison.OrdinalIgnoreCase) =>
                    SimpleExportSupport.TryExportJson<FConfigCacheIni>(item, outputDir),
                "ushaderbytecode" or "ushadercode" => SimpleExportSupport.TryExportJson<FShaderCodeArchive>(item, outputDir),
                "upipelinecache" => SimpleExportSupport.TryExportJson<FPipelineCacheFile>(item, outputDir),
                "stinfo" => SimpleExportSupport.TryExportJson<FShaderTypeHashes>(item, outputDir),
                "udic" => OodleDictionaryExporter.TryExport(item, outputDir),
                "bank" => AudioBankExporter.TryExport<FModProvider>(item, outputDir, recorder),
                "bnk" or "pck" => AudioBankExporter.TryExport<WwiseProvider>(item, outputDir, recorder),
                "awb" => CriWareExporter.TryExport<AwbReader>(item, outputDir),
                "acb" => CriWareExporter.TryExport<AcbReader>(item, outputDir),
                _ => ExportAttemptResult.NotHandled()
            };
        }
        catch (Exception e)
        {
            return ExportAttemptResult.Failure(path, e.Message);
        }
    }

    internal static ExportAttemptResult ExportRaw(ExportItemInfo item, string outputDir)
    {
        var path = item.Path;

        try
        {
            if (!item.Provider.TrySaveAsset(item.File, out var data))
                return ExportAttemptResult.Failure(path, "could not save raw file");

            var outPath = Path.Combine(outputDir, path.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
            File.WriteAllBytes(outPath, data);
            return ExportAttemptResult.Success(path, outPath);
        }
        catch (Exception e)
        {
            return ExportAttemptResult.Failure(path, e.Message);
        }
    }
}
