using Aspire.Hosting;
using Aspire.Hosting.Dotnet;
using Microsoft.Extensions.Logging.Abstractions;

namespace PromptBabbler.Orchestration.IntegrationTests;

[TestClass]
[TestCategory("Integration")]
public sealed class AppHostModelTests
{
    [TestMethod]
    public async Task CreateAsync_MigratedProjects_PreservesResourcesAndEndpoints()
    {
        await using var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.PromptBabbler_AppHost>();

        builder.Resources.OfType<DotnetProjectResource>().Select(resource => resource.Name)
            .Should().BeEquivalentTo("api", "mcp-server", "seed-importer");

        var api = builder.CreateResourceBuilder<DotnetProjectResource>("api");
        var mcpServer = builder.CreateResourceBuilder<DotnetProjectResource>("mcp-server");

        api.Resource.Annotations.OfType<EndpointAnnotation>()
            .Should().Contain(endpoint => endpoint.Name == "http");
        mcpServer.Resource.Annotations.OfType<EndpointAnnotation>()
            .Should().Contain(endpoint => endpoint.IsExternal);
        builder.Resources.Should().Contain(resource => resource.Name == "frontend");
        builder.Resources.Should().Contain(resource => resource.Name == "foundryProject");
    }

    [TestMethod]
    public async Task CreateAsync_MigratedProjects_PreservesConnectionAndSeedConfiguration()
    {
        await using var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.PromptBabbler_AppHost>();

        var api = builder.CreateResourceBuilder<DotnetProjectResource>("api");
        var apiConfiguration = await ExecutionConfigurationBuilder.Create(api.Resource)
            .WithEnvironmentVariablesConfig()
            .BuildAsync(new(DistributedApplicationOperation.Publish), NullLogger.Instance, CancellationToken.None);

        apiConfiguration.EnvironmentVariables.Should().ContainKey("ConnectionStrings__cosmos");
        apiConfiguration.EnvironmentVariables.Should().ContainKey("ConnectionStrings__foundryProject");
        apiConfiguration.EnvironmentVariables.Should().ContainKey("ACCESS_CODE");

        var seedImporter = builder.CreateResourceBuilder<DotnetProjectResource>("seed-importer");
        var seedConfiguration = await ExecutionConfigurationBuilder.Create(seedImporter.Resource)
            .WithEnvironmentVariablesConfig()
            .BuildAsync(new(DistributedApplicationOperation.Publish), NullLogger.Instance, CancellationToken.None);

        var seedEnvironment = seedConfiguration.EnvironmentVariables.ToDictionary();
        seedEnvironment["PROMPT_BABBLER_API_URL"]
            .Should().Be("{api.bindings.http.url}");
        var seedDataPath = seedEnvironment["PROMPT_BABBLER_SEED_DATA_PATH"];
        File.Exists(seedDataPath).Should().BeTrue();
    }
}
