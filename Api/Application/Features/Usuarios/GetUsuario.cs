namespace Api.Application.Features.Usuarios;

using Api.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

// 1. Consulta (Query)
public record GetUsuarioQuery(Guid Id) : IRequest<GetUsuarioDto?>;

// 2. Manejador (Handler)
public class GetUsuarioQueryHandler : IRequestHandler<GetUsuarioQuery, GetUsuarioDto?>
{
    private readonly ApplicationDbContext _context;

    public GetUsuarioQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetUsuarioDto?> Handle(
        GetUsuarioQuery request,
        CancellationToken cancellationToken
    )
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(
            u => u.Id == request.Id,
            cancellationToken
        );

        if (usuario == null)
            return null;

        return new GetUsuarioDto(
            usuario.Id,
            usuario.Nombre.Value,
            usuario.Apellido.Value,
            usuario.Email.Value
        );
    }
}

// 3. DTO de Respuesta
public record GetUsuarioDto(Guid Id, string Nombre, string Apellido, string Email);
