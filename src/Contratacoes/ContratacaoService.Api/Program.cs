using Contracts;
using Microsoft.EntityFrameworkCore;
using ContratacaoService.Application;
using ContratacaoService.Domain;
using ContratacaoService.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<HiringDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("db")
             ?? Environment.GetEnvironmentVariable("CONTRATACAO_DB")
             ?? "Host=localhost;Port=5432;Database=contratacoes;Username=postgres;Password=postgres";
    opt.UseNpgsql(cs);
});

builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<HiringService>();

// HttpClient for ProposalStatusGateway
var baseUrl = builder.Configuration.GetValue<string>("PropostaBaseUrl")
              ?? Environment.GetEnvironmentVariable("PROPOSTA_BASE_URL")
              ?? "http://localhost:5001"; // default
builder.Services.AddHttpClient<IProposalStatusGateway, ProposalStatusHttpGateway>(c =>
{
    c.BaseAddress = new Uri(baseUrl);
});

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

app.MapPost("/contratacoes", async (CreateContractRequest req, HiringService svc, CancellationToken ct) =>
{
    var res = await svc.HireAsync(req.ProposalId, ct);
    if (!res.IsSuccess) return Results.BadRequest(new { error = res.Error });
    var c = res.Value!;
    return Results.Created($"/contratacoes/{c.Id}", new ContractDto(c.Id, c.ProposalId, c.ContractedAt));
})
    .WithName("CreateContract");

app.MapGet("/contratacoes", async (HiringService svc, CancellationToken ct) =>
{
    var list = await svc.ListAsync(ct);
    return Results.Ok(list.Select(c => new ContractDto(c.Id, c.ProposalId, c.ContractedAt)));
})
    .WithName("ListContracts");

app.MapGet("/contratacoes/{id:guid}", async (Guid id, HiringService svc, CancellationToken ct) =>
{
    var c = await svc.GetAsync(id, ct);
    return c is null ? Results.NotFound() : Results.Ok(new ContractDto(c.Id, c.ProposalId, c.ContractedAt));
})
    .WithName("GetContract");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HiringDbContext>();
    db.Database.EnsureCreated();
}
app.Run();
