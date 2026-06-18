namespace MesaAyuda.Core;

public sealed class TicketService
{
    private readonly ITicketRepository _repository;

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Ticket>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Ticket?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<Ticket> CreateAsync(CreateTicketRequest request)
    {
        Validate(request);

        var ticket = new Ticket
        {
            Solicitante = request.Solicitante.Trim(),
            Correo = request.Correo.Trim(),
            Categoria = request.Categoria.Trim(),
            Titulo = request.Titulo.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Prioridad = request.Prioridad,
            Estado = TicketStatus.Abierto,
            CreadoEn = DateTime.UtcNow
        };

        return await _repository.AddAsync(ticket);
    }

    public async Task<Ticket?> ChangeStatusAsync(int id, TicketStatus status)
    {
        var ticket = await _repository.GetByIdAsync(id);
        if (ticket is null)
            return null;

        ticket.Estado = status;
        ticket.CerradoEn = status == TicketStatus.Cerrado ? DateTime.UtcNow : null;

        return await _repository.UpdateAsync(ticket) ? ticket : null;
    }

    public async Task<Ticket?> UpdateAsync(int id, UpdateTicketRequest request)
    {
        var ticket = await _repository.GetByIdAsync(id);
        if (ticket is null)
            return null;

        if (!string.IsNullOrWhiteSpace(request.Titulo))
            ticket.Titulo = request.Titulo.Trim();
        
        if (!string.IsNullOrWhiteSpace(request.Descripcion))
            ticket.Descripcion = request.Descripcion.Trim();
        
        if (!string.IsNullOrWhiteSpace(request.Categoria))
            ticket.Categoria = request.Categoria.Trim();
        
        if (request.Prioridad.HasValue)
            ticket.Prioridad = request.Prioridad.Value;
        
        if (request.Estado.HasValue)
        {
            ticket.Estado = request.Estado.Value;
            ticket.CerradoEn = request.Estado.Value == TicketStatus.Cerrado ? DateTime.UtcNow : null;
        }

        return await _repository.UpdateAsync(ticket) ? ticket : null;
    }

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);

    public async Task<IReadOnlyList<Ticket>> GetByStatusAsync(TicketStatus status)
    {
        var all = await _repository.GetAllAsync();
        return all.Where(t => t.Estado == status).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Ticket>> GetByPriorityAsync(TicketPriority priority)
    {
        var all = await _repository.GetAllAsync();
        return all.Where(t => t.Prioridad == priority).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Ticket>> GetOpenAsync()
    {
        var all = await _repository.GetAllAsync();
        return all.Where(t => t.Estado == TicketStatus.Abierto || t.Estado == TicketStatus.EnProceso)
                  .ToList().AsReadOnly();
    }

    private static void Validate(CreateTicketRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Solicitante))
        {
            throw new ArgumentException("El solicitante es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Titulo))
        {
            throw new ArgumentException("El titulo es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion))
        {
            throw new ArgumentException("La descripcion es obligatoria.");
        }
    }
}
