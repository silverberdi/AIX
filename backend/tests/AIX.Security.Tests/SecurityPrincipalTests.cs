using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class SecurityPrincipalTests
{
    // 4.1 Factory validation tests

    [Fact]
    public void create_with_valid_identity_and_type_succeeds()
    {
        var id = PrincipalId.New();

        var result = SecurityPrincipal.Create(id, PrincipalType.User);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value!.Type.Should().Be(PrincipalType.User);
    }

    [Fact]
    public void create_with_empty_identity_fails_with_principal_id_required()
    {
        var id = new PrincipalId(Guid.Empty);

        var result = SecurityPrincipal.Create(id, PrincipalType.User);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.PrincipalIdRequired);
    }

    [Fact]
    public void create_with_undefined_principal_type_fails_with_principal_type_unknown()
    {
        var undefinedType = (PrincipalType)999;

        var result = SecurityPrincipal.Create(PrincipalId.New(), undefinedType);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.PrincipalTypeUnknown);
    }

    [Fact]
    public void create_with_null_identity_reference_throws()
    {
        var act = () => SecurityPrincipal.Create(null!, PrincipalType.User);

        act.Should().Throw<ArgumentNullException>();
    }

    // 4.3 Principal-type coverage tests

    [Theory]
    [InlineData(PrincipalType.User)]
    [InlineData(PrincipalType.Service)]
    public void create_supports_user_and_service_principals(PrincipalType type)
    {
        var result = SecurityPrincipal.Create(PrincipalId.New(), type);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Type.Should().Be(type);
    }
}
