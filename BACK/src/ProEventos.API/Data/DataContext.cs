using Microsoft.EntityFrameworkCore;
using ProEventos.API.Models;

namespace ProEventos.API.Data;

public sealed class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<Evento> Eventos => Set<Evento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Evento>(entity =>
        {
            entity.ToTable("Eventos");
            entity.Property(evento => evento.Tema).HasMaxLength(140).IsRequired();
            entity.Property(evento => evento.Local).HasMaxLength(120).IsRequired();
            entity.Property(evento => evento.Descricao).HasMaxLength(500).IsRequired();
            entity.Property(evento => evento.Categoria).HasMaxLength(40).IsRequired();
        });
    }
}