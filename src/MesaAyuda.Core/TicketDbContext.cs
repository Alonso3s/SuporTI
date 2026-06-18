using Microsoft.EntityFrameworkCore;

namespace MesaAyuda.Core;

public sealed class TicketDbContext : DbContext
{
    public DbSet<Ticket> Tickets { get; set; } = null!;

    public TicketDbContext(DbContextOptions<TicketDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar entidad Ticket
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).ValueGeneratedOnAdd();
            
            entity.Property(t => t.Solicitante)
                .IsRequired()
                .HasMaxLength(255);
                
            entity.Property(t => t.Correo)
                .IsRequired()
                .HasMaxLength(255);
                
            entity.Property(t => t.Categoria)
                .HasMaxLength(100);
                
            entity.Property(t => t.Titulo)
                .IsRequired()
                .HasMaxLength(500);
                
            entity.Property(t => t.Descripcion)
                .IsRequired();
                
            entity.Property(t => t.Prioridad)
                .HasConversion<int>();
                
            entity.Property(t => t.Estado)
                .HasConversion<int>();
                
            entity.Property(t => t.CreadoEn)
                .IsRequired();
                
            entity.Property(t => t.CerradoEn)
                .IsRequired(false);
        });
    }
}
