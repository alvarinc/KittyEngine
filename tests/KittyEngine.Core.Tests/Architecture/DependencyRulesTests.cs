using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace KittyEngine.Core.Tests.Architecture;

public sealed class DependencyRulesTests
{
    [Fact]
    public void DomainProject_DoesNotReferenceCoreOrAdapters()
    {
        var refs = GetProjectReferences("src/KittyEngine.Domain/KittyEngine.Domain.csproj");

        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Core", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Rendering", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Server", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Sample", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ApplicationProject_DoesNotReferenceCoreOrAdapters()
    {
        var refs = GetProjectReferences("src/KittyEngine.Application/KittyEngine.Application.csproj");

        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Core", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Rendering", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Server", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, r => r.Contains("KittyEngine.Sample", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void DomainAndApplication_SourceFiles_DoNotUseCoreNamespaces()
    {
        var root = GetRepositoryRoot();
        var domainFiles = Directory.GetFiles(Path.Combine(root, "src", "KittyEngine.Domain"), "*.cs", SearchOption.AllDirectories);
        var applicationFiles = Directory.GetFiles(Path.Combine(root, "src", "KittyEngine.Application"), "*.cs", SearchOption.AllDirectories);

        AssertNoCoreUsing(domainFiles);
        AssertNoCoreUsing(applicationFiles);
    }

    private static void AssertNoCoreUsing(IEnumerable<string> files)
    {
        foreach (var file in files)
        {
            var content = File.ReadAllText(file);
            Assert.DoesNotContain("using KittyEngine.Core", content, StringComparison.Ordinal);
            Assert.DoesNotContain("KittyEngine.Core.", content, StringComparison.Ordinal);
        }
    }

    private static List<string> GetProjectReferences(string relativeProjectPath)
    {
        var root = GetRepositoryRoot();
        var fullPath = Path.Combine(root, relativeProjectPath.Replace('/', Path.DirectorySeparatorChar));
        var document = XDocument.Load(fullPath);

        return document
            .Descendants()
            .Where(x => x.Name.LocalName == "ProjectReference")
            .Select(x => x.Attribute("Include")?.Value)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList()!;
    }

    private static string GetRepositoryRoot()
    {
        var directory = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(directory))
        {
            if (File.Exists(Path.Combine(directory, "Directory.Build.props")))
            {
                return directory;
            }

            directory = Directory.GetParent(directory)?.FullName ?? string.Empty;
        }

        throw new DirectoryNotFoundException("Repository root not found.");
    }
}
