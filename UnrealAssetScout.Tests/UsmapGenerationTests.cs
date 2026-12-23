using UnrealAssetScout.Incremental;
using UnrealAssetScout.Package;

namespace UnrealAssetScout.Tests;

public sealed class UsmapGenerationTests
{
    [Fact]
    public void PreparePackage_NeedsMappings_AsksForThemAndGoesOnToLoad()
    {
        var requests = 0;

        var context = PackageLoadSupport.PreparePackageForExport(
            new FakeVfsProvider(StringComparer.OrdinalIgnoreCase), PackageWithFlags(UnversionedProperties), false,
            () => { requests++; return true; });

        Assert.Equal(1, requests);
        Assert.NotEqual(PackageLoadResult.FailureRequiresUsmap, context.LoadResult);
    }

    [Fact]
    public void PreparePackage_NeedsMappingsThatCannotBeGenerated_FailsOnlyForThatReason()
    {
        var context = PackageLoadSupport.PreparePackageForExport(
            new FakeVfsProvider(StringComparer.OrdinalIgnoreCase), PackageWithFlags(UnversionedProperties), false,
            () => false);

        Assert.Equal(PackageLoadResult.FailureRequiresUsmap, context.LoadResult);
    }

    [Fact]
    public void PreparePackage_NeedsNoMappings_NeverAsksForThem()
    {
        var requests = 0;

        PackageLoadSupport.PreparePackageForExport(
            new FakeVfsProvider(StringComparer.OrdinalIgnoreCase), PackageWithFlags(0), false,
            () => { requests++; return true; });

        Assert.Equal(0, requests);
    }

    [Fact]
    public void TryGenerate_NoExecutable_ReturnsFalse()
    {
        using var temp = new TempDir();
        var generation = new UsmapGeneration(new FakeVfsProvider(StringComparer.OrdinalIgnoreCase), temp.Path);

        Assert.False(generation.TryGenerate());
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    public void PlanNeedsMappings_OnlyWhenTheManifestRecordedSome(bool recorded, bool rebuild, bool expected)
    {
        var usmap = new ManifestUsmapBlock();
        if (recorded)
            usmap.Types[0] = "fingerprint";

        Assert.Equal(expected, IncrementalRunner.PlanNeedsMappings(new ExportManifest { Usmap = usmap }, rebuild));
    }

    [Fact]
    public void PlanNeedsMappings_ASourceFailedForLackOfThem_ReturnsTrue()
    {
        var manifest = PlanInputsFixture.Manifest("Game/A.uasset");
        manifest.Sources[0].S = SourceStatus.FailedWithoutUsmap;

        Assert.True(IncrementalRunner.PlanNeedsMappings(manifest, rebuild: false));
    }

    [Fact]
    public void PlanNeedsMappings_NoManifest_ReturnsFalse() =>
        Assert.False(IncrementalRunner.PlanNeedsMappings(null, rebuild: false));

    private const uint UnversionedProperties = 0x2000;

    // The leading fields of a UE4 package header, up to the package flags.
    private static FakeGameFile PackageWithFlags(uint flags)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(0x9E2A83C1U);
        writer.Write(-7);
        for (var i = 0; i < 6; i++)
            writer.Write(0);
        writer.Write(flags);
        return new FakeGameFile("Game/A.uasset", stream.ToArray());
    }
}
