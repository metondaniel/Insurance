using Contracts;
using Microsoft.EntityFrameworkCore;
using PropostaService.Application;
using PropostaService.Domain;
using PropostaService.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ProposalDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("db")
             ?? Environment.GetEnvironmentVariable("PROPOSTA_DB")
             ?? "Host=localhost;Port=5432;Database=propostas;Username=postgres;Password=postgres";
    opt.UseNpgsql(cs);
});
builder.Services.AddScoped<IProposalRepository, ProposalRepository>();
builder.Services.AddScoped<ProposalService>();

builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/propostas", async (CreateProposalRequest req, ProposalService svc, CancellationToken ct) =>
{
    var res = await svc.CreateAsync(req.CustomerName, req.ProductCode, req.Premium, ct);
    if (!res.IsSuccess) return Results.BadRequest(new { error = res.Error });
    var p = res.Value!;
    return Results.Created($"/propostas/{p.Id}", new ProposalDto(p.Id, p.CustomerName, p.ProductCode, p.Premium,
        (ProposalStatusDto)p.Status, p.CreatedAt, p.UpdatedAt));
})
    .WithName("CreateProposal");

app.MapGet("/propostas", async (ProposalService svc, CancellationToken ct) =>
{
    var list = await svc.ListAsync(ct);
    return Results.Ok(list.Select(p => new ProposalDto(p.Id, p.CustomerName, p.ProductCode, p.Premium,
        (ProposalStatusDto)p.Status, p.CreatedAt, p.UpdatedAt)));
})
    .WithName("ListProposals");

app.MapGet("/propostas/{id:guid}", async (Guid id, ProposalService svc, CancellationToken ct) =>
{
    var p = await svc.GetAsync(id, ct);
    return p is null ? Results.NotFound() :
        Results.Ok(new ProposalDto(p.Id, p.CustomerName, p.ProductCode, p.Premium,
        (ProposalStatusDto)p.Status, p.CreatedAt, p.UpdatedAt));
})
    .WithName("GetProposal");

app.MapGet("/propostas/{id:guid}/status", async (Guid id, ProposalService svc, CancellationToken ct) =>
{
    var p = await svc.GetAsync(id, ct);
    return p is null ? Results.NotFound() :
        Results.Ok(new ProposalStatusResponse(p.Id, (ProposalStatusDto)p.Status));
})
    .WithName("GetProposalStatus");

app.MapPatch("/propostas/{id:guid}/status", async (Guid id, ChangeStatusRequest req, ProposalService svc, CancellationToken ct) =>
{
    var res = await svc.ChangeStatusAsync(id, (ProposalStatus)req.Status, ct);
    return res.IsSuccess ? Results.NoContent() : Results.NotFound(new { error = res.Error });
})
    .WithName("ChangeProposalStatus");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProposalDbContext>();
    db.Database.EnsureCreated();
}
app.Run();
