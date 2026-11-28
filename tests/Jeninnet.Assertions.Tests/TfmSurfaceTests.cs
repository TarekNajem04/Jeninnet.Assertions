//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Assertions/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions.Tests;

/// <summary>
/// Verifies that conditional public APIs appear only on the target frameworks that
/// define them. The gate inspects the real Release outputs produced for every TFM.
/// </summary>
[TestClass]
public class TfmSurfaceTests {
    private const string REFERENCE_FRAMEWORK = "net11.0";

    private static readonly string[] _frameworks = [
        "netstandard2.0", "net6.0", "net8.0", "net10.0", REFERENCE_FRAMEWORK,
    ];

    private static readonly string[] _manifestHeader = [
        "// Conditional public API surface for each TFM relative to net11.0.",
        "// Regenerate with JENINNET_TFM_REGEN=1 after a deliberate multi-targeting change.",
        "// (+ = in this TFM only, - = in net11.0 only)",
    ];

    /// <summary>
    /// Compares every TFM's conditional surface diff against the committed manifest.
    /// With JENINNET_TFM_REGEN=1 the manifest is regenerated from current build outputs.
    /// </summary>
    [TestMethod]
    public void ConditionalSurface_MatchesCommittedManifest() {
        var actual = ComputeManifest();
        var manifestPath = Path.Combine(BaselineDirectory, "Jeninnet.Assertions.TfmSurface.txt");

        if(Environment.GetEnvironmentVariable("JENINNET_TFM_REGEN") == "1") {
            Directory.CreateDirectory(BaselineDirectory);
            File.WriteAllLines(manifestPath, [.. _manifestHeader, .. actual]);
            File.Exists(manifestPath).Should().BeTrue($"manifest was not written: {manifestPath}");
            return;
        }

        File.Exists(manifestPath).Should().BeTrue($"missing committed per-TFM surface manifest: {manifestPath}");

        var expected = File.ReadAllLines(manifestPath)
                           .Where(static line => !line.StartsWith("//", StringComparison.Ordinal))
                           .ToArray();
        actual.Should().Equal(expected, "every conditional API difference must be committed and reviewed");
    }

    private static string[] ComputeManifest() {
        var reference = Dump(REFERENCE_FRAMEWORK);
        var lines = new List<string>();

        foreach(var framework in _frameworks.Where(static framework => framework != REFERENCE_FRAMEWORK)) {
            var differences = PublicApiSurfaceTests.DiffLines(reference, Dump(framework), includeLegend: false);
            lines.AddRange(differences.Select(difference => $"{framework} {difference}"));
        }

        return [.. lines.OrderBy(static line => line, StringComparer.Ordinal)];
    }

    private static string[] Dump(string framework) {
        var assemblyPath = Path.Combine(
            RepositoryRoot, "src", "Jeninnet.Assertions", "bin", "Release", framework, "Jeninnet.Assertions.dll");
        File.Exists(assemblyPath).Should().BeTrue(
            $"Release output for {framework} is missing; build the library before running this gate: {assemblyPath}");

        var context = new TfmLoadContext("tfm-surface-" + framework);
        try {
            return PublicApiSurfaceTests.DumpAssembly(context.LoadFromAssemblyPath(assemblyPath));
        }
        finally {
            context.Unload();
        }
    }

    private static string BaselineDirectory => Path.Combine(RepositoryRoot, "tests", "Jeninnet.Assertions.Tests", "ApiBaselines");

    private static string RepositoryRoot {
        get {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while(directory is not null && !File.Exists(Path.Combine(directory.FullName, "Directory.Packages.props"))) {
                directory = directory.Parent;
            }

            if(directory is null) {
                throw new InvalidOperationException("repository root could not be located from the test output directory");
            }

            return directory.FullName;
        }
    }
}

/// <summary>
/// Isolated load context so same-identity assemblies for different TFMs can coexist
/// inside one test process without assembly-name collisions.
/// </summary>
internal sealed class TfmLoadContext : AssemblyLoadContext {
    /// <summary>Creates a collectible context for one target framework.</summary>
    /// <param name="name">The context name.</param>
    internal TfmLoadContext(string name) : base(name, isCollectible: true) { }

    /// <summary>Delegates dependency resolution to the default load context.</summary>
    /// <param name="assemblyName">The requested dependency.</param>
    /// <returns>Always <see langword="null"/> so the runtime falls back to the default context.</returns>
    protected override Assembly? Load(AssemblyName assemblyName) => null;
}
