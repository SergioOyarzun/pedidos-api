using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Pedidos.Api.Tests;

public class HealthzTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Healthz_responde_200()
    {
        var cliente = factory.CreateClient();

        var respuesta = await cliente.GetAsync("/healthz");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }
}