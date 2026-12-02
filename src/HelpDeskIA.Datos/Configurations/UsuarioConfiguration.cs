using HelpDeskIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskIA.Datos.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(usuario => usuario.NombreCompleto).IsRequired();
        builder.Property(usuario => usuario.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(usuario => usuario.FechaActualizacion).HasDefaultValueSql("GETUTCDATE()");
    }
}
