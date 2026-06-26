using System.Reflection;
using AIX.Search.Contracts;
using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SavedSearchBoundaryTests
{
    [Fact]
    public void saved_search_lives_in_the_search_domain_assembly()
    {
        var types = new[] { typeof(SavedSearch), typeof(SavedSearchId), typeof(SavedSearchErrors) };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Search");
            type.Namespace.Should().Be("AIX.Search.Domain");
        }
    }

    [Fact]
    public void search_still_references_sharedkernel_and_search_contracts_only()
    {
        var assembly = typeof(SavedSearch).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Search");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().Contain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
    }

    [Fact]
    public void saved_search_does_not_couple_to_the_projection_contract()
    {
        var savedSearchType = typeof(SavedSearch);

        var referencedTypes = new List<Type?>();

        foreach (var property in savedSearchType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            referencedTypes.Add(property.PropertyType);
        }

        foreach (var field in savedSearchType.GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
        {
            referencedTypes.Add(field.FieldType);
        }

        foreach (var constructor in savedSearchType.GetConstructors(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance))
        {
            referencedTypes.AddRange(constructor.GetParameters().Select(p => p.ParameterType));
        }

        foreach (var method in savedSearchType.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            referencedTypes.Add(method.ReturnType);
            referencedTypes.AddRange(method.GetParameters().Select(p => p.ParameterType));
        }

        referencedTypes
            .Where(t => t is not null)
            .Select(t => t!.Assembly.GetName().Name)
            .Should()
            .NotContain("AIX.Search.Contracts", "the saved-search aggregate must not embed or expose the projection transport");
    }
}
