using System;
using System.Diagnostics;
using System.IO;
using CUE4Parse.FileProvider;
using CUE4Parse.MappingsProvider.Usmap;
using UnrealAssetScout.Logging;

namespace UnrealAssetScout.Package;

// Generates mappings from the game executable with CUE4Parse's UsmapGen, and reports the outcome.
// Created by Program.Run when --usmap is not given, and passed to ListProcessor and IncrementalRunner,
// which call it only once mappings turn out to be needed.
internal sealed class UsmapGeneration(AbstractFileProvider provider, string paksDirectory)
{
    private bool? _succeeded;

    internal bool TryGenerate() => _succeeded ??= Generate();

    internal void WriteSummary()
    {
        if (_succeeded is not { } succeeded)
            return;

        RuntimeLogging.LogSummary(succeeded
            ? "Mappings: generated with UsmapGen, because --usmap was not given. " +
              "A .usmap dumped from the running game is more reliable"
            : "Mappings: none. --usmap was not given and generating them failed, " +
              "so packages that need mappings were not read");
    }

    private bool Generate()
    {
        var executable = GameExecutableLocator.Find(paksDirectory);
        if (executable is null)
        {
            AppLog.Error(
                "Mappings are needed, --usmap was not given, and no game executable to generate them from " +
                "was found for {Paks}. Provide a .usmap file via --usmap",
                paksDirectory);
            return false;
        }

        RuntimeLogging.LogSummary(
            "Mappings are needed and --usmap was not given: generating them with UsmapGen from {Executable} ...",
            executable);

        var stopwatch = Stopwatch.StartNew();
        var temporaryPath = Path.Combine(Path.GetTempPath(), $"uas-{Guid.NewGuid():N}.usmap");
        try
        {
            if (!UsmapGenerator.Generate(executable, temporaryPath, EUsmapCompressionMethod.None))
            {
                AppLog.Error(
                    "UsmapGen could not generate mappings from {Executable}. Provide a .usmap file via --usmap, " +
                    "or add --log-libs to see the reason",
                    executable);
                return false;
            }

            provider.MappingsContainer = new FileUsmapTypeMappingsProvider(temporaryPath);
        }
        finally
        {
            File.Delete(temporaryPath);
        }

        var mappings = provider.MappingsForGame!;
        RuntimeLogging.LogSummary(
            "Using generated mappings: {Types:N0} types, {Enums:N0} enums (generated in {Seconds:N1}s)",
            mappings.Types.Count, mappings.Enums.Count, stopwatch.Elapsed.TotalSeconds);
        return true;
    }
}
