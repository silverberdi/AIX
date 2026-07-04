using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Declarative relative priority intent for an operational queue — the only place where relative
/// priority is modeled. Lower rank values express higher operational intent priority. Priority
/// intent is declarative only: it does not define runtime scheduling, item ordering within a queue,
/// or automatic triage/classification algorithms.
/// </summary>
public sealed class OperationalQueuePriorityIntent : ValueObject
{
    /// <summary>
    /// The positive integer rank where <c>Rank &gt;= 1</c>. Rank <c>1</c> is the highest intent.
    /// </summary>
    public int Rank { get; }

    private OperationalQueuePriorityIntent(int rank) => Rank = rank;

    /// <summary>
    /// Creates a priority intent, rejecting ranks less than 1. Malformed input is reported as a
    /// failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalQueuePriorityIntent> Create(int rank)
    {
        if (rank < 1)
        {
            return Result<OperationalQueuePriorityIntent>.Failure(OperationalErrors.QueuePriorityIntentInvalid);
        }

        return Result<OperationalQueuePriorityIntent>.Success(new OperationalQueuePriorityIntent(rank));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Rank;
    }
}
