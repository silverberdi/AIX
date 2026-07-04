using AIX.Operational.Application;
using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class EmptyOperationalWorkspaceDefinitionReaderTests
{
    private static OperationalWorkspaceId ValidWorkspaceId() => OperationalWorkspaceId.New();

    [Fact]
    public void read_with_valid_workspace_id_returns_null()
    {
        var reader = new EmptyOperationalWorkspaceDefinitionReader();

        var result = reader.Read(ValidWorkspaceId());

        result.Should().BeNull();
    }

    [Fact]
    public void read_with_two_equal_workspace_ids_yields_equal_null_results()
    {
        var reader = new EmptyOperationalWorkspaceDefinitionReader();
        var workspaceId = ValidWorkspaceId();

        var first = reader.Read(workspaceId);
        var second = reader.Read(workspaceId);

        first.Should().BeNull();
        second.Should().BeNull();
    }

    [Fact]
    public void read_with_null_workspace_id_throws()
    {
        var reader = new EmptyOperationalWorkspaceDefinitionReader();

        var act = () => reader.Read(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void a_fresh_instance_behaves_identically_reader_is_stateless()
    {
        var workspaceId = ValidWorkspaceId();

        var first = new EmptyOperationalWorkspaceDefinitionReader().Read(workspaceId);
        var second = new EmptyOperationalWorkspaceDefinitionReader().Read(workspaceId);

        first.Should().BeNull();
        second.Should().BeNull();
    }

    [Fact]
    public void reader_is_stateless_with_no_constructor_dependencies()
    {
        var constructors = typeof(EmptyOperationalWorkspaceDefinitionReader).GetConstructors();

        constructors.Should().ContainSingle();
        constructors.Single().GetParameters().Should().BeEmpty();

        typeof(EmptyOperationalWorkspaceDefinitionReader)
            .GetFields(System.Reflection.BindingFlags.Instance
                | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic)
            .Should().BeEmpty();
    }
}
