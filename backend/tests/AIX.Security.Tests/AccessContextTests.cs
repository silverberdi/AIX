using System.Reflection;
using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class AccessContextTests
{
    private static SecurityPrincipal ValidPrincipal() =>
        SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!;

    // 4.2 Factory validation tests

    [Fact]
    public void create_with_valid_principal_and_boundary_succeeds_and_carries_each()
    {
        var principal = ValidPrincipal();
        var tenantId = TenantId.New();
        var workspaceId = WorkspaceId.New();

        var result = AccessContext.Create(principal, tenantId, workspaceId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Principal.Should().BeSameAs(principal);
        result.Value!.TenantId.Should().Be(tenantId);
        result.Value!.WorkspaceId.Should().Be(workspaceId);
    }

    [Fact]
    public void create_with_empty_tenant_fails_with_tenant_id_required()
    {
        var result = AccessContext.Create(ValidPrincipal(), new TenantId(Guid.Empty), WorkspaceId.New());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.TenantIdRequired);
    }

    [Fact]
    public void create_with_empty_workspace_fails_with_workspace_id_required()
    {
        var result = AccessContext.Create(ValidPrincipal(), TenantId.New(), new WorkspaceId(Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.WorkspaceIdRequired);
    }

    [Fact]
    public void create_with_null_principal_reference_throws()
    {
        var act = () => AccessContext.Create(null!, TenantId.New(), WorkspaceId.New());

        act.Should().Throw<ArgumentNullException>();
    }

    // 4.3 No-decision / no-resolution regression test

    [Fact]
    public void access_context_exposes_only_principal_and_boundary()
    {
        var publicProperties = typeof(AccessContext)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name)
            .ToList();

        publicProperties.Should().BeEquivalentTo("Principal", "TenantId", "WorkspaceId");
    }

    [Fact]
    public void access_context_performs_no_authorization_decision_or_tenant_resolution()
    {
        var memberNames = typeof(AccessContext)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Select(m => m.Name);

        foreach (var name in memberNames)
        {
            name.Should().NotContainAny(
                "Authorize", "IsAllowed", "CanAccess", "HasPermission", "Permission", "Role", "Policy",
                "Resolve", "FromHeader", "FromHost", "Exists", "Search", "Discover");
        }
    }
}
