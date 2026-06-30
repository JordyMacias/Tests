namespace Api.Application.Features.Usuarios;

using Api.Application.Common;
using Api.Infrastructure.Data;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

// 1. Consulta (Query)
public record GetUsuariosQuery(int PageNumber = 1, int PageSize = 10)
    : IRequest<PaginatedList<GetUsuariosDto>>;

// 2. Validador (FluentValidation)
public class GetUsuariosQueryValidator : AbstractValidator<GetUsuariosQuery>
{
    public GetUsuariosQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

// 3. Manejador (Handler)
public class GetUsuariosQueryHandler
    : IRequestHandler<GetUsuariosQuery, PaginatedList<GetUsuariosDto>>
{
    private readonly ApplicationDbContext _context;

    public GetUsuariosQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<GetUsuariosDto>> Handle(
        GetUsuariosQuery request,
        CancellationToken cancellationToken
    )
    {
        var totalCount = await _context.Usuarios.CountAsync(cancellationToken);

        var usuarios = await _context
            .Usuarios.OrderBy(u => u.Nombre)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new GetUsuariosDto(u.Id, u.Nombre.Value, u.Apellido.Value, u.Email.Value))
            .ToListAsync(cancellationToken);

        return new PaginatedList<GetUsuariosDto>(
            usuarios,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}

// 4. DTO de Respuesta
public record GetUsuariosDto(Guid Id, string Nombre, string Apellido, string Email);
