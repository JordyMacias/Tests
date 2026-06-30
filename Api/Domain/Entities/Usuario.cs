namespace Api.Domain.Entities;

using Api.Domain.Common;
using Api.Domain.ValueObjects;

public class Usuario : BaseEntity
{
    public Nombre Nombre { get; private set; }
    public Apellido Apellido { get; private set; }
    public Email Email { get; private set; }

    // Constructor privado para EF Core
    private Usuario() { }

    public Usuario(Nombre nombre, Apellido apellido, Email email)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
    }

    public void UpdateProfile(Nombre nombre, Apellido apellido)
    {
        Nombre = nombre;
        Apellido = apellido;
    }

    public void UpdateEmail(Email email)
    {
        Email = email;
    }
}
