using Microsoft.EntityFrameworkCore;
using MesaAyuda.Api;
using MesaAyuda.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Configure DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=mesaayuda.db";
builder.Services.AddDbContext<TicketDbContext>(options =>
    options.UseSqlite(connectionString, b => b.MigrationsAssembly("MesaAyuda.Api")));

builder.Services.AddScoped<ITicketRepository, EfTicketRepository>();
builder.Services.AddScoped<TicketService>();

var app = builder.Build();

// Apply migrations automatically
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TicketDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseCors();

app.MapGet("/", () => Results.Redirect("/api/tickets"));

app.MapGet("/api/tickets", async (TicketService service) =>
{
    var tickets = await service.GetAllAsync();
    return Results.Ok(tickets.OrderByDescending(ticket => ticket.CreadoEn));
});

app.MapGet("/api/tickets/{id:int}", async (int id, TicketService service) =>
{
    var ticket = await service.GetByIdAsync(id);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapPost("/api/tickets", async (CreateTicketRequest request, TicketService service) =>
{
    try
    {
        var ticket = await service.CreateAsync(request);
        return Results.Created($"/api/tickets/{ticket.Id}", ticket);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPut("/api/tickets/{id:int}/estado", async (int id, UpdateTicketStatusRequest request, TicketService service) =>
{
    var ticket = await service.ChangeStatusAsync(id, request.Estado);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapPut("/api/tickets/{id:int}", async (int id, UpdateTicketRequest request, TicketService service) =>
{
    var ticket = await service.UpdateAsync(id, request);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapDelete("/api/tickets/{id:int}", async (int id, TicketService service) =>
{
    return await service.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/api/tickets/estado/{estado:int}", async (int estado, TicketService service) =>
{
    if (!Enum.IsDefined(typeof(TicketStatus), estado))
        return Results.BadRequest(new { error = "Estado inválido" });
    
    var tickets = await service.GetByStatusAsync((TicketStatus)estado);
    return Results.Ok(tickets);
});

app.MapGet("/api/tickets/prioridad/{prioridad:int}", async (int prioridad, TicketService service) =>
{
    if (!Enum.IsDefined(typeof(TicketPriority), prioridad))
        return Results.BadRequest(new { error = "Prioridad inválida" });
    
    var tickets = await service.GetByPriorityAsync((TicketPriority)prioridad);
    return Results.Ok(tickets);
});

app.MapGet("/api/tickets/abiertos", async (TicketService service) =>
{
    var tickets = await service.GetOpenAsync();
    return Results.Ok(tickets);
});

app.Run();
