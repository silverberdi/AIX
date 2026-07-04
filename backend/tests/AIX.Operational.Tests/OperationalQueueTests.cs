using System.Reflection;
using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalQueueTests
{
    private static OperationalQueueName ValidName() =>
        OperationalQueueName.Create("Invoice review").Value!;

    private static OperationalQueueKind ValidKind() => OperationalQueueKind.Inbox;

    private static OperationalQueueScope ValidScope() =>
        OperationalQueueScope.Create("status:open").Value!;

    private static OperationalQueuePriorityIntent ValidPriorityIntent() =>
        OperationalQueuePriorityIntent.Create(1).Value!;

    [Fact]
    public void create_with_valid_composed_parts_succeeds()
    {
        var id = OperationalQueueId.New();
        var workspaceId = OperationalWorkspaceId.New();
        var name = ValidName();
        var kind = ValidKind();
        var scope = ValidScope();
        var priorityIntent = ValidPriorityIntent();

        var result = OperationalQueue.Create(id, workspaceId, name, kind, scope, priorityIntent);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value.WorkspaceId.Should().Be(workspaceId);
        result.Value.Name.Should().Be(name);
        result.Value.Kind.Should().Be(kind);
        result.Value.Scope.Should().Be(scope);
        result.Value.PriorityIntent.Should().Be(priorityIntent);
    }

    [Fact]
    public void create_with_empty_queue_identity_fails_with_queue_id_required()
    {
        var result = OperationalQueue.Create(
            new OperationalQueueId(Guid.Empty),
            OperationalWorkspaceId.New(),
            ValidName(),
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueIdRequired);
    }

    [Fact]
    public void create_with_empty_workspace_identity_fails_with_queue_workspace_id_required()
    {
        var result = OperationalQueue.Create(
            OperationalQueueId.New(),
            new OperationalWorkspaceId(Guid.Empty),
            ValidName(),
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueWorkspaceIdRequired);
    }

    [Fact]
    public void create_with_null_identity_throws()
    {
        var act = () => OperationalQueue.Create(
            null!,
            OperationalWorkspaceId.New(),
            ValidName(),
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_workspace_id_throws()
    {
        var act = () => OperationalQueue.Create(
            OperationalQueueId.New(),
            null!,
            ValidName(),
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_name_throws()
    {
        var act = () => OperationalQueue.Create(
            OperationalQueueId.New(),
            OperationalWorkspaceId.New(),
            null!,
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_kind_throws()
    {
        var act = () => OperationalQueue.Create(
            OperationalQueueId.New(),
            OperationalWorkspaceId.New(),
            ValidName(),
            null!,
            ValidScope(),
            ValidPriorityIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_scope_throws()
    {
        var act = () => OperationalQueue.Create(
            OperationalQueueId.New(),
            OperationalWorkspaceId.New(),
            ValidName(),
            ValidKind(),
            null!,
            ValidPriorityIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_priority_intent_throws()
    {
        var act = () => OperationalQueue.Create(
            OperationalQueueId.New(),
            OperationalWorkspaceId.New(),
            ValidName(),
            ValidKind(),
            ValidScope(),
            null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void duplicate_names_are_allowed_with_different_identities()
    {
        var name = ValidName();
        var kind = ValidKind();
        var scope = ValidScope();
        var priorityIntent = ValidPriorityIntent();
        var workspaceId = OperationalWorkspaceId.New();

        var first = OperationalQueue.Create(
            OperationalQueueId.New(),
            workspaceId,
            name,
            kind,
            scope,
            priorityIntent);

        var second = OperationalQueue.Create(
            OperationalQueueId.New(),
            workspaceId,
            name,
            kind,
            scope,
            priorityIntent);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        first.Value!.Id.Should().NotBe(second.Value!.Id);
        first.Value.Name.Should().Be(second.Value.Name);
    }

    [Fact]
    public void create_succeeds_without_verifying_workspace_existence()
    {
        var nonExistentWorkspaceId = OperationalWorkspaceId.New();

        var result = OperationalQueue.Create(
            OperationalQueueId.New(),
            nonExistentWorkspaceId,
            ValidName(),
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent());

        result.IsSuccess.Should().BeTrue();
        result.Value!.WorkspaceId.Should().Be(nonExistentWorkspaceId);
    }

    [Fact]
    public void queue_carries_priority_intent_without_item_ordering_surface()
    {
        var queue = OperationalQueue.Create(
            OperationalQueueId.New(),
            OperationalWorkspaceId.New(),
            ValidName(),
            ValidKind(),
            ValidScope(),
            ValidPriorityIntent()).Value!;

        queue.PriorityIntent.Rank.Should().Be(1);

        var properties = typeof(OperationalQueue)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name);

        properties.Should().NotContain("SortOrder");
        properties.Should().NotContain("Sequence");
        properties.Should().NotContain("ItemOrder");
        properties.Should().NotContain("Members");
    }
}
