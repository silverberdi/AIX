using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class AuthorizationRequestTests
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
    public void create_carries_its_context_action_and_resource()
    {
        var context = ValidContext();
        var action = ValidAction();
        var resource = ValidResource();

        var request = AuthorizationRequest.Create(context, action, resource);

        request.Context.Should().BeSameAs(context);
        request.Action.Should().BeSameAs(action);
        request.Resource.Should().BeSameAs(resource);
    }

    [Fact]
    public void create_with_null_context_throws()
    {
        var act = () => AuthorizationRequest.Create(null!, ValidAction(), ValidResource());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_action_throws()
    {
        var act = () => AuthorizationRequest.Create(ValidContext(), null!, ValidResource());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_resource_throws()
    {
        var act = () => AuthorizationRequest.Create(ValidContext(), ValidAction(), null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void requests_built_from_equal_parts_are_equal_by_value()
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

        var first = Build();
        var second = Build();

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void requests_differing_in_any_part_are_not_equal()
    {
        var context = ValidContext();
        var action = ValidAction();
        var resource = ValidResource();

        var baseline = AuthorizationRequest.Create(context, action, resource);

        var differentAction = AuthorizationRequest.Create(
            context, AuthorizationAction.Create("write").Value!, resource);
        var differentResource = AuthorizationRequest.Create(
            context, action, AuthorizationResource.Create("document", "doc-456").Value!);
        var differentContext = AuthorizationRequest.Create(ValidContext(), action, resource);

        baseline.Should().NotBe(differentAction);
        baseline.Should().NotBe(differentResource);
        baseline.Should().NotBe(differentContext);
    }
}
