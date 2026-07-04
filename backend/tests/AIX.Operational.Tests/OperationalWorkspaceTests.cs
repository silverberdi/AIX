using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWorkspaceTests
{
    private static OperationalWorkspaceName ValidName() =>
        OperationalWorkspaceName.Create("Invoice queue").Value!;

    private static OperationalWorkspacePurpose ValidPurpose() =>
        OperationalWorkspacePurpose.Create("Review open invoices").Value!;

    private static OperationalWorkspaceScope ValidScope() =>
        OperationalWorkspaceScope.Create("tenant-a/workspace-b").Value!;

    [Fact]
    public void create_with_valid_composed_parts_succeeds()
    {
        var id = OperationalWorkspaceId.New();
        var name = ValidName();
        var purpose = ValidPurpose();
        var scope = ValidScope();

        var result = OperationalWorkspace.Create(id, name, purpose, scope);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value.Name.Should().Be(name);
        result.Value.Purpose.Should().Be(purpose);
        result.Value.Scope.Should().Be(scope);
    }

    [Fact]
    public void create_with_empty_identity_fails_with_workspace_id_required()
    {
        var result = OperationalWorkspace.Create(
            new OperationalWorkspaceId(Guid.Empty),
            ValidName(),
            ValidPurpose(),
            ValidScope());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspaceIdRequired);
    }

    [Fact]
    public void create_with_null_identity_throws()
    {
        var act = () => OperationalWorkspace.Create(null!, ValidName(), ValidPurpose(), ValidScope());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_name_throws()
    {
        var act = () => OperationalWorkspace.Create(
            OperationalWorkspaceId.New(),
            null!,
            ValidPurpose(),
            ValidScope());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_purpose_throws()
    {
        var act = () => OperationalWorkspace.Create(
            OperationalWorkspaceId.New(),
            ValidName(),
            null!,
            ValidScope());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_scope_throws()
    {
        var act = () => OperationalWorkspace.Create(
            OperationalWorkspaceId.New(),
            ValidName(),
            ValidPurpose(),
            null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void duplicate_names_are_allowed_with_different_identities()
    {
        var name = ValidName();
        var purpose = ValidPurpose();
        var scope = ValidScope();

        var first = OperationalWorkspace.Create(OperationalWorkspaceId.New(), name, purpose, scope);
        var second = OperationalWorkspace.Create(OperationalWorkspaceId.New(), name, purpose, scope);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        first.Value!.Id.Should().NotBe(second.Value!.Id);
        first.Value.Name.Should().Be(second.Value.Name);
    }
}
