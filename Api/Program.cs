using Api.Application.Common.Behaviors;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Api.Infrastructure.Data;
using Api.Infrastructure.ExceptionHandling;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar DbContext con SQL Server (Aspire 13+)
builder.AddSqlServerDbContext<ApplicationDbContext>("bd");

// Configurar MediatR y el ValidationBehavior
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Registrar Validadores de FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Registrar Manejador de Excepciones Global
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Inicializar la base de datos SQL Server con datos de ejemplo fuera de Testing.
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Asegurar que la base de datos y las tablas estan creadas en SQL Server.
    await context.Database.EnsureCreatedAsync();

    if (!await context.Usuarios.AnyAsync())
    {
        // Insertar datos de prueba (Seed)
        var usuario1 = new Usuario(
            Nombre.From("Juan"),
            Apellido.From("Perez"),
            Email.From("juan@perez.com")
        );

        var usuario2 = new Usuario(
            Nombre.From("Maria"),
            Apellido.From("Gomez"),
            Email.From("maria@gomez.com")
        );

        var usuarioConBug = new Usuario(
            Nombre.From("Pedro"),
            Apellido.From("Ramirez"),
            Email.From("pedro@ramirez.com")
        );

        context.Usuarios.AddRange(usuario1, usuario2, usuarioConBug);
        await context.SaveChangesAsync();
    }
}

await app.RunAsync();

public partial class Program
{
    protected Program() { }
}
