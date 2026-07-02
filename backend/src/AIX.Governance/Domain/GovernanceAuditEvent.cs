using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Pure domain model representing structured governance audit evidence. Carries identity, type, occurred-at,
/// opaque actor and target references, optional policy identity, optional correlation/causation identifiers,
/// and optional details only — no persistence, messaging, authorization, or policy execution.
/// </summary>
public sealed class GovernanceAuditEvent : ValueObject
{
    /// <summary>The strongly-typed audit event identity.</summary>
    public GovernanceAuditEventId EventId { get; }

    /// <summary>The governance-scoped audit event type.</summary>
    public GovernanceAuditEventType EventType { get; }

    /// <summary>The caller-supplied occurred-at timestamp.</summary>
    public DateTimeOffset OccurredAt { get; }

    /// <summary>The opaque actor reference.</summary>
    public GovernanceAuditActorReference Actor { get; }

    /// <summary>The opaque target reference.</summary>
    public GovernanceAuditTargetReference Target { get; }

    /// <summary>The optional governance policy identity when the evidence relates to a specific policy.</summary>
    public GovernancePolicyId? PolicyId { get; }

    /// <summary>The optional correlation identifier.</summary>
    public GovernanceAuditCorrelationId? CorrelationId { get; }

    /// <summary>The optional causation identifier.</summary>
    public GovernanceAuditCausationId? CausationId { get; }

    /// <summary>The optional free-text details.</summary>
    public GovernanceAuditDetails? Details { get; }

    private GovernanceAuditEvent(
        GovernanceAuditEventId eventId,
        GovernanceAuditEventType eventType,
        DateTimeOffset occurredAt,
        GovernanceAuditActorReference actor,
        GovernanceAuditTargetReference target,
        GovernancePolicyId? policyId,
        GovernanceAuditCorrelationId? correlationId,
        GovernanceAuditCausationId? causationId,
        GovernanceAuditDetails? details)
    {
        EventId = eventId;
        EventType = eventType;
        OccurredAt = occurredAt;
        Actor = actor;
        Target = target;
        PolicyId = policyId;
        CorrelationId = correlationId;
        CausationId = causationId;
        Details = details;
    }

    /// <summary>
    /// Creates a governance audit event, validating structural invariants only. The occurred-at timestamp is
    /// caller-supplied; actor and target references are validated via their factories; optional correlation,
    /// causation, and details are accepted when non-null parameters are supplied.
    /// </summary>
    public static Result<GovernanceAuditEvent> Create(
        GovernanceAuditEventId eventId,
        GovernanceAuditEventType eventType,
        DateTimeOffset occurredAt,
        string actorReference,
        string targetReference,
        GovernancePolicyId? policyId = null,
        string? correlationId = null,
        string? causationId = null,
        string? details = null)
    {
        ArgumentNullException.ThrowIfNull(eventId);

        if (eventId.Value == Guid.Empty)
        {
            return Result<GovernanceAuditEvent>.Failure(GovernanceErrors.AuditEventIdRequired);
        }

        if (!Enum.IsDefined(eventType))
        {
            return Result<GovernanceAuditEvent>.Failure(GovernanceErrors.AuditEventTypeUnknown);
        }

        if (occurredAt == default)
        {
            return Result<GovernanceAuditEvent>.Failure(GovernanceErrors.AuditOccurredAtRequired);
        }

        var actorResult = GovernanceAuditActorReference.Create(actorReference);
        if (!actorResult.IsSuccess)
        {
            return Result<GovernanceAuditEvent>.Failure(actorResult.Error!.Value);
        }

        var targetResult = GovernanceAuditTargetReference.Create(targetReference);
        if (!targetResult.IsSuccess)
        {
            return Result<GovernanceAuditEvent>.Failure(targetResult.Error!.Value);
        }

        if (policyId is not null && policyId.Value == Guid.Empty)
        {
            return Result<GovernanceAuditEvent>.Failure(GovernanceErrors.PolicyIdRequired);
        }

        GovernanceAuditCorrelationId? correlation = null;
        if (correlationId is not null)
        {
            var correlationResult = GovernanceAuditCorrelationId.Create(correlationId);
            if (!correlationResult.IsSuccess)
            {
                return Result<GovernanceAuditEvent>.Failure(correlationResult.Error!.Value);
            }

            correlation = correlationResult.Value;
        }

        GovernanceAuditCausationId? causation = null;
        if (causationId is not null)
        {
            var causationResult = GovernanceAuditCausationId.Create(causationId);
            if (!causationResult.IsSuccess)
            {
                return Result<GovernanceAuditEvent>.Failure(causationResult.Error!.Value);
            }

            causation = causationResult.Value;
        }

        GovernanceAuditDetails? detailsValue = null;
        if (details is not null)
        {
            var detailsResult = GovernanceAuditDetails.Create(details);
            detailsValue = detailsResult.Value;
        }

        return Result<GovernanceAuditEvent>.Success(
            new GovernanceAuditEvent(
                eventId,
                eventType,
                occurredAt,
                actorResult.Value!,
                targetResult.Value!,
                policyId,
                correlation,
                causation,
                detailsValue));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return EventId;
        yield return EventType;
        yield return OccurredAt;
        yield return Actor;
        yield return Target;
        yield return PolicyId;
        yield return CorrelationId;
        yield return CausationId;
        yield return Details;
    }
}
