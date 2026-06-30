namespace Api.Infrastructure.Data;

using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);

            entity.Property(u => u.Apellido).IsRequired().HasMaxLength(100);

            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);

            entity.HasIndex(u => u.Email).IsUnique();
        });

        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Nombre>().HaveConversion<Nombre.EfCoreValueConverter>();
        configurationBuilder.Properties<Apellido>().HaveConversion<Apellido.EfCoreValueConverter>();
        configurationBuilder.Properties<Email>().HaveConversion<Email.EfCoreValueConverter>();

        base.ConfigureConventions(configurationBuilder);
    }
}
