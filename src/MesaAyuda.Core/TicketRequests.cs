namespace MesaAyuda.Core;

public sealed class CreateTicketRequest
{
    public string Solicitante { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Categoria { get; set; } = "Soporte tecnico";
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public TicketPriority Prioridad { get; set; } = TicketPriority.Media;
}

public sealed class UpdateTicketRequest
{
    public string? Titulo { get; set; }
    public string? Descripcion { get; set; }
    public string? Categoria { get; set; }
    public TicketPriority? Prioridad { get; set; }
    public TicketStatus? Estado { get; set; }
}

public sealed class UpdateTicketStatusRequest
{
    public TicketStatus Estado { get; set; }
}
