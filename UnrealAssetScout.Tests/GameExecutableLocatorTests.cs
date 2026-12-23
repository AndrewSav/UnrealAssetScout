using UnrealAssetScout.Package;

namespace UnrealAssetScout.Tests;

public sealed class GameExecutableLocatorTests
{
    [Fact]
    public void Find_PrefersTheShippingExecutableOverLargerOnes()
    {
        using var temp = new TempDir();
        var shipping = Path.GetFullPath(temp.File("Game/Binaries/Win64/Game-Win64-Shipping.exe"));
        File.WriteAllBytes(temp.File("Game/Binaries/Win64/Launcher.exe"), new byte[100]);

        Assert.Equal(shipping, GameExecutableLocator.Find(PaksUnder(temp, "Game/Content/Paks")));
    }

    [Fact]
    public void Find_WithoutAShippingExecutable_TakesTheLargest()
    {
        using var temp = new TempDir();
        temp.File("Game/Binaries/Win64/Launcher.exe");
        var server = Path.GetFullPath(temp.File("Game/Binaries/Win64/GameServer.exe"));
        File.WriteAllBytes(server, new byte[100]);

        Assert.Equal(server, GameExecutableLocator.Find(PaksUnder(temp, "Game/Content/Paks")));
    }

    [Fact]
    public void Find_PaksSubfolder_StillFindsTheProject()
    {
        using var temp = new TempDir();
        var executable = Path.GetFullPath(temp.File("Game/Binaries/WinGDK/Game-WinGDK-Shipping.exe"));

        Assert.Equal(executable, GameExecutableLocator.Find(PaksUnder(temp, "Game/Content/Paks/Mods") + "/"));
    }

    [Theory]
    [InlineData("Game/Content/Paks")]
    [InlineData("LoosePaks")]
    public void Find_NoExecutable_ReturnsNull(string paks)
    {
        using var temp = new TempDir();

        Assert.Null(GameExecutableLocator.Find(PaksUnder(temp, paks)));
    }

    private static string PaksUnder(TempDir temp, string relativePath) =>
        Directory.CreateDirectory(Path.Combine(temp.Path, relativePath)).FullName;
}
