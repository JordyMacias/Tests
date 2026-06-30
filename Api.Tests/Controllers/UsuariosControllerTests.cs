using System.Net;
using System.Net.Http.Json;
using Api.Application.Common;
using Api.Application.Features.Usuarios;
using Api.Tests.Infrastructure;
using FluentAssertions;

namespace Api.Tests.Controllers;

public class UsuariosControllerTests : IntegrationTestBase
{
    [Test]
    public async Task GetAll_ReturnsOkWithPaginatedPayload()
    {
        var client = CreateClient();

        var response = await client.GetAsync("/api/usuarios");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<PaginatedList<GetUsuariosDto>>();
        payload.Should().NotBeNull();
        payload!.PageNumber.Should().Be(1);
        payload.PageSize.Should().Be(10);
    }

    [Test]
    public async Task Post_WithValidPayload_ReturnsCreated()
    {
        var client = CreateClient();
        var command = new CreateUsuarioCommand("MVC", "Tester", "mvc@tester.com");

        var response = await client.PostAsJsonAsync("/api/usuarios", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<CreateUsuarioDto>();
        created.Should().NotBeNull();
        created!.Email.Should().Be("mvc@tester.com");
    }

    [Test]
    public async Task GetById_WhenUsuarioDoesNotExist_ReturnsNotFound()
    {
        var client = CreateClient();

        var response = await client.GetAsync($"/api/usuarios/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task GetById_AfterCreate_ReturnsUsuario()
    {
        var client = CreateClient();
        var createResponse = await client.PostAsJsonAsync(
            "/api/usuarios",
            new CreateUsuarioCommand("End", "ToEnd", "e2e@test.com")
        );
        var created = await createResponse.Content.ReadFromJsonAsync<CreateUsuarioDto>();

        var response = await client.GetAsync($"/api/usuarios/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var usuario = await response.Content.ReadFromJsonAsync<GetUsuarioDto>();
        usuario!.Email.Should().Be("e2e@test.com");
    }
}
