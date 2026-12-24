using System.Reflection;
using NetArchTest.Rules;

namespace Protocolo.Api.Tests;

public sealed class ArchitectureTests
{
    private const string ModulesNamespace = "Protocolo.Api.Modules";

    private static readonly Assembly ApiAssembly = typeof(Program).Assembly;

    private static readonly string[] Layers = ["Domain", "Application", "Endpoints"];

    private static readonly string[] Modules =
    [
        "Access",
        "Catalog",
        "Requests",
        "Files",
        "Workflow",
        "DeadlinesNotifications",
        "Reports",
        "Review",
    ];

    public static TheoryData<string> ModuleNames => [.. Modules];

    [Fact]
    public void Modules_AreTheExpectedOnes()
    {
        var found = ApiAssembly.GetTypes()
            .Select(type => type.Namespace)
            .OfType<string>()
            .Where(name => name.StartsWith($"{ModulesNamespace}.", StringComparison.Ordinal))
            .Select(name => name.Split('.')[3])
            .Distinct();

        Assert.Equal(Modules.Order(), found.Order());
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_HasTypesInEveryLayer(string module)
    {
        Assert.All(Layers, layer => Assert.NotEmpty(
            Types.InAssembly(ApiAssembly)
                .That()
                .ResideInNamespace($"{ModulesNamespace}.{module}.{layer}")
                .GetTypes()));
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_DoesNotUseTheLayersOfOtherModules(string module)
    {
        var forbidden = Modules
            .Where(other => other != module)
            .SelectMany(other => Layers.Select(layer => $"{ModulesNamespace}.{other}.{layer}"))
            .ToArray();

        AssertHasNoDependency(module, forbidden);
    }

    [Fact]
    public void Review_DoesNotUseAnyOtherModule()
    {
        var forbidden = Modules
            .Where(other => other != "Review")
            .Select(other => $"{ModulesNamespace}.{other}")
            .ToArray();

        AssertHasNoDependency("Review", forbidden);
    }

    private static void AssertHasNoDependency(string module, string[] forbidden)
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace($"{ModulesNamespace}.{module}")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Forbidden dependencies in: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
