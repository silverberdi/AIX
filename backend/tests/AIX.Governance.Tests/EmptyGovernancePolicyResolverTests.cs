using AIX.Governance.Application;
using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class EmptyGovernancePolicyResolverTests
{
    private static GovernanceScopeReference ValidScope() =>
        GovernanceScopeReference.Create("document-type-invoice").Value!;

    [Fact]
    public void resolve_with_valid_scope_returns_empty_collection()
    {
        var resolver = new EmptyGovernancePolicyResolver();

        var result = resolver.Resolve(ValidScope());

        result.Should().BeEmpty();
    }

    [Fact]
    public void resolve_with_two_equal_scopes_yields_equal_empty_results()
    {
        var resolver = new EmptyGovernancePolicyResolver();
        var scope = ValidScope();

        var first = resolver.Resolve(scope);
        var second = resolver.Resolve(scope);

        first.Should().BeEquivalentTo(second);
        first.Should().BeEmpty();
    }

    [Fact]
    public void resolve_with_null_scope_throws()
    {
        var resolver = new EmptyGovernancePolicyResolver();

        var act = () => resolver.Resolve(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void a_fresh_instance_behaves_identically_resolver_is_stateless()
    {
        var scope = ValidScope();

        var first = new EmptyGovernancePolicyResolver().Resolve(scope);
        var second = new EmptyGovernancePolicyResolver().Resolve(scope);

        first.Should().BeEquivalentTo(second);
    }

    [Fact]
    public void resolver_is_stateless_with_no_constructor_dependencies()
    {
        var constructors = typeof(EmptyGovernancePolicyResolver).GetConstructors();

        constructors.Should().ContainSingle();
        constructors.Single().GetParameters().Should().BeEmpty();

        typeof(EmptyGovernancePolicyResolver)
            .GetFields(System.Reflection.BindingFlags.Instance
                | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic)
            .Should().BeEmpty();
    }
}
