using System.Reflection;
using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationIntentTests
{
    private static BulkOperationKind ValidKind() => BulkOperationKind.Assign;

    private static BulkOperationTargetScope ValidTargetScope() =>
        BulkOperationTargetScope.Create("status:open").Value!;

    private static BulkOperationTargetGroupingIntent ValidTargetGroupingIntent() =>
        BulkOperationTargetGroupingIntent.ExplicitSelection;

    private static BulkOperationSafetyIntent ValidSafetyIntent() =>
        BulkOperationSafetyIntent.Create(100, true, true).Value!;

    [Fact]
    public void create_with_valid_composed_parts_and_null_reason_succeeds()
    {
        var id = BulkOperationIntentId.New();
        var workspaceId = OperationalWorkspaceId.New();
        var kind = ValidKind();
        var targetScope = ValidTargetScope();
        var targetGroupingIntent = ValidTargetGroupingIntent();
        var safetyIntent = ValidSafetyIntent();

        var result = BulkOperationIntent.Create(
            id,
            workspaceId,
            kind,
            targetScope,
            targetGroupingIntent,
            safetyIntent);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value.WorkspaceId.Should().Be(workspaceId);
        result.Value.Kind.Should().Be(kind);
        result.Value.TargetScope.Should().Be(targetScope);
        result.Value.TargetGroupingIntent.Should().Be(targetGroupingIntent);
        result.Value.SafetyIntent.Should().Be(safetyIntent);
        result.Value.Reason.Should().BeNull();
    }

    [Fact]
    public void create_with_valid_reason_succeeds()
    {
        var reason = BulkOperationReason.Create("End of quarter review").Value!;

        var result = BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent(),
            reason);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Reason.Should().Be(reason);
    }

    [Fact]
    public void create_with_empty_intent_identity_fails_with_bulk_intent_id_required()
    {
        var result = BulkOperationIntent.Create(
            new BulkOperationIntentId(Guid.Empty),
            OperationalWorkspaceId.New(),
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentIdRequired);
    }

    [Fact]
    public void create_with_empty_workspace_identity_fails_with_bulk_intent_workspace_id_required()
    {
        var result = BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            new OperationalWorkspaceId(Guid.Empty),
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentWorkspaceIdRequired);
    }

    [Fact]
    public void create_with_null_identity_throws()
    {
        var act = () => BulkOperationIntent.Create(
            null!,
            OperationalWorkspaceId.New(),
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_workspace_id_throws()
    {
        var act = () => BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            null!,
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_kind_throws()
    {
        var act = () => BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            null!,
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_target_scope_throws()
    {
        var act = () => BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            ValidKind(),
            null!,
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_target_grouping_intent_throws()
    {
        var act = () => BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            ValidKind(),
            ValidTargetScope(),
            null!,
            ValidSafetyIntent());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_safety_intent_throws()
    {
        var act = () => BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void duplicate_kinds_are_allowed_with_different_identities()
    {
        var kind = ValidKind();
        var targetScope = ValidTargetScope();
        var targetGroupingIntent = ValidTargetGroupingIntent();
        var safetyIntent = ValidSafetyIntent();
        var workspaceId = OperationalWorkspaceId.New();

        var first = BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            workspaceId,
            kind,
            targetScope,
            targetGroupingIntent,
            safetyIntent);

        var second = BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            workspaceId,
            kind,
            targetScope,
            targetGroupingIntent,
            safetyIntent);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        first.Value!.Id.Should().NotBe(second.Value!.Id);
        first.Value.Kind.Should().Be(second.Value.Kind);
    }

    [Fact]
    public void create_succeeds_without_verifying_workspace_existence()
    {
        var nonExistentWorkspaceId = OperationalWorkspaceId.New();

        var result = BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            nonExistentWorkspaceId,
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent());

        result.IsSuccess.Should().BeTrue();
        result.Value!.WorkspaceId.Should().Be(nonExistentWorkspaceId);
    }

    [Fact]
    public void intent_carries_safety_intent_without_execution_surface()
    {
        var intent = BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            ValidKind(),
            ValidTargetScope(),
            ValidTargetGroupingIntent(),
            ValidSafetyIntent()).Value!;

        intent.SafetyIntent.MaxTargetCount.Should().Be(100);
        intent.SafetyIntent.RequiresConfirmation.Should().BeTrue();
        intent.SafetyIntent.RequiresPreview.Should().BeTrue();

        var properties = typeof(BulkOperationIntent)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name);

        properties.Should().NotContain("Status");
        properties.Should().NotContain("State");
        properties.Should().NotContain("SubmittedAt");
        properties.Should().NotContain("CompletedAt");
        properties.Should().NotContain("Pending");
        properties.Should().NotContain("Running");
    }

    [Fact]
    public void intent_exposes_no_status_or_lifecycle_properties()
    {
        var properties = typeof(BulkOperationIntent)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name);

        properties.Should().NotContain("Status");
        properties.Should().NotContain("State");
        properties.Should().NotContain("SubmittedAt");
        properties.Should().NotContain("CompletedAt");
        properties.Should().NotContain("Lifecycle");
    }
}
