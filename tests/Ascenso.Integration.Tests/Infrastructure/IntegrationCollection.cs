namespace Ascenso.Integration.Tests.Infrastructure;

/// <summary>
/// Colección única de integración: comparte una sola AscensoApiFactory (y por tanto una sola BD ascenso_test)
/// entre todas las clases decoradas con [Collection("Integration")]. xUnit ejecuta las clases de una misma
/// colección en serie, evitando carreras de TRUNCATE / seed entre clases de prueba.
/// </summary>
[CollectionDefinition(AscensoApiFactory.CollectionName)]
public sealed class IntegrationCollection : ICollectionFixture<AscensoApiFactory>
{
}
