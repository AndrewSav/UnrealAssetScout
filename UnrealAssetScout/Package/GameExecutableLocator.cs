using System;
using System.IO;
using System.Linq;

namespace UnrealAssetScout.Package;

// Finds the game executable that belongs to a Paks folder, using the standard Unreal install layout
// <Project>/Content/Paks and <Project>/Binaries/<Platform>.
// Used by UsmapGeneration, which reads type information out of that executable.
internal static class GameExecutableLocator
{
    private static readonly string[] PlatformDirectories = ["Win64", "WinGDK"];

    internal static string? Find(string paksDirectory)
    {
        var directory = new DirectoryInfo(Path.TrimEndingDirectorySeparator(Path.GetFullPath(paksDirectory)));
        while (directory is not null && !directory.Name.Equals("Content", StringComparison.OrdinalIgnoreCase))
            directory = directory.Parent;

        if (directory?.Parent is not { } projectDirectory)
            return null;

        // The folder can also hold launchers and crash reporters, which are far smaller than the game.
        return PlatformDirectories
            .Select(platform => new DirectoryInfo(Path.Combine(projectDirectory.FullName, "Binaries", platform)))
            .Where(binaries => binaries.Exists)
            .SelectMany(binaries => binaries.EnumerateFiles("*.exe"))
            .OrderByDescending(file => file.Name.Contains("-Shipping", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(file => file.Length)
            .FirstOrDefault()?.FullName;
    }
}
