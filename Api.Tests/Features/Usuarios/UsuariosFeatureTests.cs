using Api.Application.Common;
using Api.Application.Features.Usuarios;
using Api.Infrastructure.Data;
using Api.Tests.Infrastructure;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests.Features.Usuarios;

public class CreateUsuarioFeatureTests : IntegrationTestBase
{
    [Test]
    public async Task Send_WithValidData_PersistsUsuarioThroughPipeline()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(
            new CreateUsuarioCommand("Ana", "Lopez", "ana@lopez.com")
        );

        result.Nombre.Should().Be("Ana");
        result.Apellido.Should().Be("Lopez");
        result.Email.Should().Be("ana@lopez.com");

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var persisted = await db.Usuarios.SingleOrDefaultAsync(u => u.Id == result.Id);

        persisted.Should().NotBeNull();
        persisted!.Email.Value.Should().Be("ana@lopez.com");
    }

    [Test]
    public async Task Send_WithInvalidEmail_ThrowsValidationExceptionThroughPipeline()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var act = () => sender.Send(new CreateUsuarioCommand("Ana", "Lopez", "correo-invalido"));

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Test]
    public async Task Send_WithEmptyNombre_ThrowsValidationExceptionThroughPipeline()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var act = () => sender.Send(new CreateUsuarioCommand("", "Lopez", "ana@lopez.com"));

        await act.Should().ThrowAsync<ValidationException>();
    }
}

public class GetUsuariosFeatureTests : IntegrationTestBase
{
    [Test]
    public async Task Send_WhenDatabaseIsEmpty_ReturnsEmptyPaginatedList()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new GetUsuariosQuery());

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Test]
    public async Task Send_AfterCreatingUsuarios_ReturnsPaginatedResultsThroughPipeline()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        await sender.Send(new CreateUsuarioCommand("Carlos", "Ruiz", "carlos@ruiz.com"));
        await sender.Send(new CreateUsuarioCommand("Beatriz", "Mora", "beatriz@mora.com"));

        var result = await sender.Send(new GetUsuariosQuery());

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.TotalPages.Should().Be(1);
        result.Items.Select(u => u.Email).Should().Contain(["beatriz@mora.com", "carlos@ruiz.com"]);
    }
}

public class GetUsuarioFeatureTests : IntegrationTestBase
{
    [Test]
    public async Task Send_WhenUsuarioExists_ReturnsUsuarioThroughPipeline()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var created = await sender.Send(
            new CreateUsuarioCommand("Laura", "Diaz", "laura@diaz.com")
        );

        var result = await sender.Send(new GetUsuarioQuery(created.Id));

        result.Should().NotBeNull();
        result!.Nombre.Should().Be("Laura");
        result.Email.Should().Be("laura@diaz.com");
    }

    [Test]
    public async Task Send_WhenUsuarioDoesNotExist_ReturnsNullThroughPipeline()
    {
        using var scope = CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new GetUsuarioQuery(Guid.NewGuid()));

        result.Should().BeNull();
    }
}
