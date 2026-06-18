using Microsoft.EntityFrameworkCore;
using MesaAyuda.Core;

namespace MesaAyuda.Api;

public sealed class EfTicketRepository : ITicketRepository
{
    private readonly TicketDbContext _context;

    public EfTicketRepository(TicketDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .OrderByDescending(t => t.CreadoEn)
            .ToListAsync();
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<bool> UpdateAsync(Ticket ticket)
    {
        var existing = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticket.Id);
        if (existing == null)
            return false;

        existing.Solicitante = ticket.Solicitante;
        existing.Correo = ticket.Correo;
        existing.Categoria = ticket.Categoria;
        existing.Titulo = ticket.Titulo;
        existing.Descripcion = ticket.Descripcion;
        existing.Prioridad = ticket.Prioridad;
        existing.Estado = ticket.Estado;
        existing.CerradoEn = ticket.CerradoEn;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null)
            return false;

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return true;
    }
}
