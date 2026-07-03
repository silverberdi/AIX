using AIX.Governance.Application;
using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class NoOpGovernanceAuditEventRecorderTests
{
    private static readonly DateTimeOffset FixedOccurredAt = new(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);

    private static GovernanceAuditEvent ValidAuditEvent() =>
        GovernanceAuditEvent.Create(
            GovernanceAuditEventId.New(),
            GovernanceAuditEventType.PolicyCreated,
            FixedOccurredAt,
            "actor-1",
            "target-1").Value!;

    [Fact]
    public void record_with_valid_audit_event_completes_without_throwing()
    {
        var recorder = new NoOpGovernanceAuditEventRecorder();
        var auditEvent = ValidAuditEvent();

        var act = () => recorder.Record(auditEvent);

        act.Should().NotThrow();
    }

    [Fact]
    public void record_does_not_persist_mutate_or_retain_state()
    {
        var recorder = new NoOpGovernanceAuditEventRecorder();
        var auditEvent = ValidAuditEvent();
        var snapshot = (
            auditEvent.EventId,
            auditEvent.EventType,
            auditEvent.OccurredAt,
            auditEvent.Actor,
            auditEvent.Target,
            auditEvent.PolicyId,
            auditEvent.CorrelationId,
            auditEvent.CausationId,
            auditEvent.Details);

        recorder.Record(auditEvent);

        (
            auditEvent.EventId,
            auditEvent.EventType,
            auditEvent.OccurredAt,
            auditEvent.Actor,
            auditEvent.Target,
            auditEvent.PolicyId,
            auditEvent.CorrelationId,
            auditEvent.CausationId,
            auditEvent.Details).Should().Be(snapshot);
    }

    [Fact]
    public void record_with_null_event_throws()
    {
        var recorder = new NoOpGovernanceAuditEventRecorder();

        var act = () => recorder.Record(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void a_fresh_instance_behaves_identically_recorder_is_stateless()
    {
        var auditEvent = ValidAuditEvent();

        var actFirst = () => new NoOpGovernanceAuditEventRecorder().Record(auditEvent);
        var actSecond = () => new NoOpGovernanceAuditEventRecorder().Record(auditEvent);

        actFirst.Should().NotThrow();
        actSecond.Should().NotThrow();
    }

    [Fact]
    public void recorder_is_stateless_with_no_constructor_dependencies()
    {
        var constructors = typeof(NoOpGovernanceAuditEventRecorder).GetConstructors();

        constructors.Should().ContainSingle();
        constructors.Single().GetParameters().Should().BeEmpty();

        typeof(NoOpGovernanceAuditEventRecorder)
            .GetFields(System.Reflection.BindingFlags.Instance
                | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic)
            .Should().BeEmpty();
    }
}
