using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceAuditEventTests
{
    private static readonly DateTimeOffset FixedOccurredAt = new(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void create_with_required_fields_only_succeeds()
    {
        var eventId = GovernanceAuditEventId.New();

        var result = GovernanceAuditEvent.Create(
            eventId,
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor-1",
            "target-1");

        result.IsSuccess.Should().BeTrue();
        result.Value!.EventId.Should().Be(eventId);
        result.Value.EventType.Should().Be(GovernanceAuditEventType.PolicyCreated);
        result.Value.OccurredAt.Should().Be(FixedOccurredAt);
        result.Value.Actor.Value.Should().Be("actor-1");
        result.Value.Target.Value.Should().Be("target-1");
        result.Value.PolicyId.Should().BeNull();
        result.Value.CorrelationId.Should().BeNull();
        result.Value.CausationId.Should().BeNull();
        result.Value.Details.Should().BeNull();
    }

    [Fact]
    public void create_with_optional_fields_succeeds()
    {
        var eventId = GovernanceAuditEventId.New();
        var policyId = GovernancePolicyId.New();

        var result = GovernanceAuditEvent.Create(
            eventId,
            GovernanceAuditEventType.RetentionDefinitionCreated,
            FixedOccurredAt,
            "actor-2",
            "target-2",
            policyId,
            "correlation-1",
            "causation-1",
            "  retention definition recorded  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.PolicyId.Should().Be(policyId);
        result.Value.CorrelationId!.Value.Should().Be("correlation-1");
        result.Value.CausationId!.Value.Should().Be("causation-1");
        result.Value.Details!.Value.Should().Be("retention definition recorded");
    }

    [Fact]
    public void create_with_empty_details_wrapper_succeeds()
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyStateChanged,
            FixedOccurredAt,
            "actor",
            "target",
            details: "   ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Details!.Value.Should().BeEmpty();
    }

    [Theory]
    [InlineData(GovernanceAuditEventType.PolicyCreated)]
    [InlineData(GovernanceAuditEventType.PolicyStateChanged)]
    [InlineData(GovernanceAuditEventType.RetentionDefinitionCreated)]
    [InlineData(GovernanceAuditEventType.GovernanceScopeBindingCreated)]
    public void create_accepts_each_defined_event_type(GovernanceAuditEventType eventType)
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            eventType,
            FixedOccurredAt,
            "actor",
            "target");

        result.IsSuccess.Should().BeTrue();
        result.Value!.EventType.Should().Be(eventType);
    }

    [Fact]
    public void create_with_empty_event_id_fails_with_audit_event_id_required()
    {
        var result = GovernanceAuditEvent.Create(
            new GovernanceAuditEventId(Guid.Empty),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor",
            "target");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditEventIdRequired);
    }

    [Fact]
    public void create_with_undefined_event_type_fails_with_audit_event_type_unknown()
    {
        var undefinedType = (GovernanceAuditEventType)999;

        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            undefinedType,
            FixedOccurredAt,
            "actor",
            "target");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditEventTypeUnknown);
    }

    [Fact]
    public void create_with_default_occurred_at_fails_with_audit_occurred_at_required()
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            default,
            "actor",
            "target");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditOccurredAtRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_actor_fails_with_audit_actor_reference_required(string? actor)
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            actor!,
            "target");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditActorReferenceRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_target_fails_with_audit_target_reference_required(string? target)
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor",
            target!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditTargetReferenceRequired);
    }

    [Fact]
    public void create_with_empty_optional_policy_id_fails_with_policy_id_required()
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor",
            "target",
            new GovernancePolicyId(Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyIdRequired);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_correlation_fails_with_audit_correlation_id_required(string correlation)
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor",
            "target",
            correlationId: correlation);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditCorrelationIdRequired);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_causation_fails_with_audit_causation_id_required(string causation)
    {
        var result = GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor",
            "target",
            causationId: causation);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditCausationIdRequired);
    }

    [Fact]
    public void create_with_null_event_id_reference_throws()
    {
        var act = () => GovernanceAuditEvent.Create(
            null!,
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor",
            "target");

        act.Should().Throw<ArgumentNullException>();
    }
}
