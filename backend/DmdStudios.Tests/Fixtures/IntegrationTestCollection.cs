namespace DmdStudios.Tests.Fixtures;

[CollectionDefinition(
    "Integration Tests",
    DisableParallelization = true)]
public class IntegrationTestCollection
    : ICollectionFixture<IntegrationTestFixture>
{
}