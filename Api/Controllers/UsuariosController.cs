namespace Api.Controllers;

using Api.Application.Common;
using Api.Application.Features.Usuarios;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly ISender _sender;

    public UsuariosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<CreateUsuarioDto>> Create(CreateUsuarioCommand command)
    {
        var result = await _sender.Send(command);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetUsuarioDto>> Get(Guid id)
    {
        var result = await _sender.Send(new GetUsuarioQuery(id));
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<GetUsuariosDto>>> GetAll()
    {
        var result = await _sender.Send(new GetUsuariosQuery());
        return Ok(result);
    }
}
