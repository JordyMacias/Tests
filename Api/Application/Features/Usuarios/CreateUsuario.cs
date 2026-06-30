namespace Api.Application.Features.Usuarios;

using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;

// 1. Comando (Request de MediatR)
public record CreateUsuarioCommand(string Nombre, string Apellido, string Email)
    : IRequest<CreateUsuarioDto>;

// 2. Validador (FluentValidation + Integración con validación de Vogen)
public class CreateUsuarioCommandValidator : AbstractValidator<CreateUsuarioCommand>
{
    public CreateUsuarioCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .Custom(
                (nombre, context) =>
                {
                    try
                    {
                        Nombre.From(nombre);
                    }
                    catch (Exception ex)
                    {
                        context.AddFailure(ex.Message);
                    }
                }
            );

        RuleFor(x => x.Apellido)
            .Custom(
                (apellido, context) =>
                {
                    try
                    {
                        Apellido.From(apellido);
                    }
                    catch (Exception ex)
                    {
                        context.AddFailure(ex.Message);
                    }
                }
            );

        RuleFor(x => x.Email)
            .Custom(
                (email, context) =>
                {
                    try
                    {
                        Email.From(email);
                    }
                    catch (Exception ex)
                    {
                        context.AddFailure(ex.Message);
                    }
                }
            );
    }
}

// 3. Manejador (Handler)
public class CreateUsuarioCommandHandler : IRequestHandler<CreateUsuarioCommand, CreateUsuarioDto>
{
    private readonly ApplicationDbContext _context;

    public CreateUsuarioCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreateUsuarioDto> Handle(
        CreateUsuarioCommand request,
        CancellationToken cancellationToken
    )
    {
        var nombre = Nombre.From(request.Nombre);
        var apellido = Apellido.From(request.Apellido);
        var email = Email.From(request.Email);

        var usuario = new Usuario(nombre, apellido, email);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateUsuarioDto(
            usuario.Id,
            usuario.Nombre.Value,
            usuario.Apellido.Value,
            usuario.Email.Value
        );
    }
}

// 4. DTO de Respuesta
public record CreateUsuarioDto(Guid Id, string Nombre, string Apellido, string Email);
