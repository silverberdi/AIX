using System.Reflection;
using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceScopeBindingTests
{
    [Fact]
    public void create_with_valid_input_succeeds_and_exposes_binding_id_policy_id_and_scope_reference()
    {
        var bindingId = GovernanceScopeBindingId.New();
        var policyId = GovernancePolicyId.New();

        var result = GovernanceScopeBinding.Create(
            bindingId,
            policyId,
            "  document-type-invoice  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(bindingId);
        result.Value.PolicyId.Should().Be(policyId);
        result.Value.ScopeReference.Value.Should().Be("document-type-invoice");
    }

    [Fact]
    public void create_with_empty_binding_id_fails_with_scope_binding_id_required()
    {
        var bindingId = new GovernanceScopeBindingId(Guid.Empty);

        var result = GovernanceScopeBinding.Create(
            bindingId,
            GovernancePolicyId.New(),
            "document-type-invoice");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.ScopeBindingIdRequired);
    }

    [Fact]
    public void create_with_empty_policy_id_fails_with_policy_id_required()
    {
        var policyId = new GovernancePolicyId(Guid.Empty);

        var result = GovernanceScopeBinding.Create(
            GovernanceScopeBindingId.New(),
            policyId,
            "document-type-invoice");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyIdRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_invalid_scope_reference_fails_with_scope_reference_required(string? scopeReference)
    {
        var result = GovernanceScopeBinding.Create(
            GovernanceScopeBindingId.New(),
            GovernancePolicyId.New(),
            scopeReference!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.ScopeReferenceRequired);
    }

    [Fact]
    public void create_with_null_binding_id_throws()
    {
        var act = () => GovernanceScopeBinding.Create(
            null!,
            GovernancePolicyId.New(),
            "document-type-invoice");

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_policy_id_throws()
    {
        var act = () => GovernanceScopeBinding.Create(
            GovernanceScopeBindingId.New(),
            null!,
            "document-type-invoice");

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_does_not_construct_or_expose_governance_audit_event()
    {
        var result = GovernanceScopeBinding.Create(
            GovernanceScopeBindingId.New(),
            GovernancePolicyId.New(),
            "document-type-invoice");

        result.IsSuccess.Should().BeTrue();

        var binding = result.Value!;
        var publicMembers = binding
            .GetType()
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        foreach (var member in publicMembers)
        {
            var memberType = member switch
            {
                PropertyInfo property => property.PropertyType,
                FieldInfo field => field.FieldType,
                MethodInfo method => method.ReturnType,
                _ => null
            };

            memberType.Should().NotBe(typeof(GovernanceAuditEvent));
        }

        foreach (var referencedType in EnumerateReferencedTypes(typeof(GovernanceScopeBinding)))
        {
            referencedType.Should().NotBe(typeof(GovernanceAuditEvent));
            referencedType.Should().NotBe(typeof(GovernanceAuditEventId));
            referencedType.Should().NotBe(typeof(GovernanceAuditEventType));
        }
    }

    private static IEnumerable<Type> EnumerateReferencedTypes(Type root)
    {
        var visited = new HashSet<Type>();
        var queue = new Queue<Type>();

        void Enqueue(Type type)
        {
            if (!visited.Add(type))
            {
                return;
            }

            queue.Enqueue(type);
        }

        Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            foreach (var property in current.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                Enqueue(property.PropertyType);
            }

            foreach (var field in current.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                Enqueue(field.FieldType);
            }

            if (current.IsGenericType)
            {
                foreach (var argument in current.GetGenericArguments())
                {
                    Enqueue(argument);
                }
            }
        }
    }
}
