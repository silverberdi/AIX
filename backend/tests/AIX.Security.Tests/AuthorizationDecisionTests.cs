using AIX.Security.Domain;
using AIX.SharedKernel.Primitives;
using FluentAssertions;

namespace AIX.Security.Tests;

public class AuthorizationDecisionTests
{
    private static AccessContext ValidContext() =>
        AccessContext.Create(
            SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!,
            TenantId.New(),
            WorkspaceId.New()).Value!;

    private static AuthorizationAction ValidAction() => AuthorizationAction.Create("read").Value!;

    private static AuthorizationResource ValidResource() =>
        AuthorizationResource.Create("document", "doc-123").Value!;

    [Fact]
    public void allow_produces_allowed_decision_with_no_reason_and_carries_its_parts()
    {
        var context = ValidContext();
        var action = ValidAction();
        var resource = ValidResource();

        var decision = AuthorizationDecision.Allow(context, action, resource);

        decision.IsAllowed.Should().BeTrue();
        decision.DenialReason.Should().BeNull();
        decision.Context.Should().BeSameAs(context);
        decision.Action.Should().BeSameAs(action);
        decision.Resource.Should().BeSameAs(resource);
    }

    [Fact]
    public void deny_produces_denied_decision_that_carries_the_reason_and_its_parts()
    {
        var context = ValidContext();
        var action = ValidAction();
        var resource = ValidResource();

        var decision = AuthorizationDecision.Deny(context, action, resource, SecurityErrors.AuthorizationDenied);

        decision.IsAllowed.Should().BeFalse();
        decision.DenialReason.Should().Be(SecurityErrors.AuthorizationDenied);
        decision.Context.Should().BeSameAs(context);
        decision.Action.Should().BeSameAs(action);
        decision.Resource.Should().BeSameAs(resource);
    }

    [Fact]
    public void allow_with_null_context_throws()
    {
        var act = () => AuthorizationDecision.Allow(null!, ValidAction(), ValidResource());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void allow_with_null_action_throws()
    {
        var act = () => AuthorizationDecision.Allow(ValidContext(), null!, ValidResource());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void allow_with_null_resource_throws()
    {
        var act = () => AuthorizationDecision.Allow(ValidContext(), ValidAction(), null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void deny_with_null_context_throws()
    {
        var act = () => AuthorizationDecision.Deny(null!, ValidAction(), ValidResource(), SecurityErrors.AuthorizationDenied);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void deny_with_default_empty_error_throws()
    {
        var act = () => AuthorizationDecision.Deny(ValidContext(), ValidAction(), ValidResource(), default);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void decisions_built_from_equal_inputs_are_equal_by_value()
    {
        var principal = SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!;
        var tenantId = TenantId.New();
        var workspaceId = WorkspaceId.New();

        AuthorizationDecision Build()
        {
            var context = AccessContext.Create(principal, tenantId, workspaceId).Value!;
            return AuthorizationDecision.Deny(
                context,
                AuthorizationAction.Create("read").Value!,
                AuthorizationResource.Create("document", "doc-123").Value!,
                SecurityErrors.AuthorizationDenied);
        }

        var first = Build();
        var second = Build();

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }
}
