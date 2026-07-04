using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWidgetDefinitionTests
{
    private static OperationalWidgetTitle ValidTitle() =>
        OperationalWidgetTitle.Create("Open invoices").Value!;

    private static OperationalWidgetType ValidType() => OperationalWidgetType.Summary;

    private static OperationalWidgetConfiguration ValidConfiguration() =>
        OperationalWidgetConfiguration.Create("{\"intent\":\"count\"}").Value!;

    [Fact]
    public void create_with_valid_composed_parts_succeeds()
    {
        var id = OperationalWidgetId.New();
        var workspaceId = OperationalWorkspaceId.New();
        var title = ValidTitle();
        var type = ValidType();
        var configuration = ValidConfiguration();

        var result = OperationalWidgetDefinition.Create(id, workspaceId, title, type, configuration);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value.WorkspaceId.Should().Be(workspaceId);
        result.Value.Title.Should().Be(title);
        result.Value.Type.Should().Be(type);
        result.Value.Configuration.Should().Be(configuration);
    }

    [Fact]
    public void create_with_empty_widget_identity_fails_with_widget_id_required()
    {
        var result = OperationalWidgetDefinition.Create(
            new OperationalWidgetId(Guid.Empty),
            OperationalWorkspaceId.New(),
            ValidTitle(),
            ValidType(),
            ValidConfiguration());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetIdRequired);
    }

    [Fact]
    public void create_with_empty_workspace_identity_fails_with_widget_workspace_id_required()
    {
        var result = OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            new OperationalWorkspaceId(Guid.Empty),
            ValidTitle(),
            ValidType(),
            ValidConfiguration());

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetWorkspaceIdRequired);
    }

    [Fact]
    public void create_with_null_identity_throws()
    {
        var act = () => OperationalWidgetDefinition.Create(
            null!,
            OperationalWorkspaceId.New(),
            ValidTitle(),
            ValidType(),
            ValidConfiguration());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_workspace_id_throws()
    {
        var act = () => OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            null!,
            ValidTitle(),
            ValidType(),
            ValidConfiguration());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_title_throws()
    {
        var act = () => OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            OperationalWorkspaceId.New(),
            null!,
            ValidType(),
            ValidConfiguration());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_type_throws()
    {
        var act = () => OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            OperationalWorkspaceId.New(),
            ValidTitle(),
            null!,
            ValidConfiguration());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_configuration_throws()
    {
        var act = () => OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            OperationalWorkspaceId.New(),
            ValidTitle(),
            ValidType(),
            null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void duplicate_titles_are_allowed_with_different_identities()
    {
        var title = ValidTitle();
        var type = ValidType();
        var configuration = ValidConfiguration();
        var workspaceId = OperationalWorkspaceId.New();

        var first = OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            workspaceId,
            title,
            type,
            configuration);

        var second = OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            workspaceId,
            title,
            type,
            configuration);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        first.Value!.Id.Should().NotBe(second.Value!.Id);
        first.Value.Title.Should().Be(second.Value.Title);
    }

    [Fact]
    public void create_succeeds_without_verifying_workspace_existence()
    {
        var nonExistentWorkspaceId = OperationalWorkspaceId.New();

        var result = OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            nonExistentWorkspaceId,
            ValidTitle(),
            ValidType(),
            ValidConfiguration());

        result.IsSuccess.Should().BeTrue();
        result.Value!.WorkspaceId.Should().Be(nonExistentWorkspaceId);
    }
}
