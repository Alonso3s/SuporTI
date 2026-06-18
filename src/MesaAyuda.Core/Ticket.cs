using System.ComponentModel.DataAnnotations;

namespace MesaAyuda.Core;

public enum TicketStatus
{
    Abierto,
    EnProceso,
    Cerrado
}

public enum TicketPriority
{
    Baja,
    Media,
    Alta,
    Critica
}

public sealed class Ticket
{
    [Key]
    public int Id { get; set; }
    public string Solicitante { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public TicketPriority Prioridad { get; set; } = TicketPriority.Media;
    public TicketStatus Estado { get; set; } = TicketStatus.Abierto;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public DateTime? CerradoEn { get; set; }
}
