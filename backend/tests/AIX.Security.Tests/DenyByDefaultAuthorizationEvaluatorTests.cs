using AIX.Security.Application;
using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class DenyByDefaultAuthorizationEvaluatorTests
{
    private static AccessContext ValidContext() =>
        AccessContext.Create(
            SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!,
            TenantId.New(),
            WorkspaceId.New()).Value!;

    private static AuthorizationRequest ValidRequest() =>
        AuthorizationRequest.Create(
            ValidContext(),
            AuthorizationAction.Create("read").Value!,
            AuthorizationResource.Create("document", "doc-123").Value!);

    [Fact]
    public void evaluate_denies_and_carries_the_default_reason_and_request_parts()
    {
        var request = ValidRequest();
        var evaluator = new DenyByDefaultAuthorizationEvaluator();

        var decision = evaluator.Evaluate(request);

        decision.Should().NotBeNull();
        decision.IsAllowed.Should().BeFalse();
        decision.DenialReason.Should().Be(SecurityErrors.AuthorizationDenied);
        decision.Context.Should().BeSameAs(request.Context);
        decision.Action.Should().BeSameAs(request.Action);
        decision.Resource.Should().BeSameAs(request.Resource);
    }

    [Fact]
    public void evaluate_never_allows_for_any_request()
    {
        var evaluator = new DenyByDefaultAuthorizationEvaluator();

        var requests = new[]
        {
            AuthorizationRequest.Create(
                ValidContext(),
                AuthorizationAction.Create("read").Value!,
                AuthorizationResource.Create("document", "doc-1").Value!),
            AuthorizationRequest.Create(
                ValidContext(),
                AuthorizationAction.Create("write").Value!,
                AuthorizationResource.Create("workspace", "ws-2").Value!),
            AuthorizationRequest.Create(
                ValidContext(),
                AuthorizationAction.Create("delete").Value!,
                AuthorizationResource.Create("savedsearch", "ss-3").Value!)
        };

        foreach (var request in requests)
        {
            evaluator.Evaluate(request).IsAllowed.Should().BeFalse();
        }
    }

    [Fact]
    public void evaluate_with_null_request_throws()
    {
        var evaluator = new DenyByDefaultAuthorizationEvaluator();

        var act = () => evaluator.Evaluate(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void evaluate_is_deterministic_for_equal_requests()
    {
        var principal = SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!;
        var tenantId = TenantId.New();
        var workspaceId = WorkspaceId.New();

        AuthorizationRequest Build()
        {
            var context = AccessContext.Create(principal, tenantId, workspaceId).Value!;
            return AuthorizationRequest.Create(
                context,
                AuthorizationAction.Create("read").Value!,
                AuthorizationResource.Create("document", "doc-123").Value!);
        }

        var evaluator = new DenyByDefaultAuthorizationEvaluator();

        var first = evaluator.Evaluate(Build());
        var second = evaluator.Evaluate(Build());

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void a_fresh_instance_behaves_identically_evaluator_is_stateless()
    {
        var request = ValidRequest();

        var first = new DenyByDefaultAuthorizationEvaluator().Evaluate(request);
        var second = new DenyByDefaultAuthorizationEvaluator().Evaluate(request);

        first.Should().Be(second);
    }

    [Fact]
    public void evaluator_is_stateless_with_no_constructor_dependencies()
    {
        var constructors = typeof(DenyByDefaultAuthorizationEvaluator).GetConstructors();

        constructors.Should().ContainSingle();
        constructors.Single().GetParameters().Should().BeEmpty();

        typeof(DenyByDefaultAuthorizationEvaluator)
            .GetFields(System.Reflection.BindingFlags.Instance
                | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic)
            .Should().BeEmpty();
    }
}
