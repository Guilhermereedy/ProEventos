using Microsoft.EntityFrameworkCore;
using ProEventos.API.Data;
using ProEventos.API.Models;
using ProEventos.API.Repositories;
using ProEventos.API.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ProEventos")
    ?? throw new InvalidOperationException("Configure a connection string named 'ProEventos'.");
var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200"];

builder.Services.AddDbContext<DataContext>(options =>
{
    switch (databaseProvider.ToLowerInvariant())
    {
        case "sqlite":
            options.UseSqlite(connectionString);
            break;
        case "sqlserver":
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
            break;
        default:
            throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'.");
    }
});
builder.Services.AddCors(options => options.AddPolicy("Storefront", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddControllers();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IEventoService, EventoService>();

var app = builder.Build();

app.UseCors("Storefront");
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

if (builder.Configuration.GetValue<bool>("Demo:InitializeDatabase"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
    await context.Database.EnsureCreatedAsync();
    if (!await context.Eventos.AnyAsync())
    {
        context.Eventos.AddRange(
            new Evento { EventoId = 1, Tema = "Engenharia de software na prática", Local = "Uberaba · MG", DataEvento = new DateTime(2027, 2, 20), Descricao = "Uma noite de conversas sobre arquitetura, decisões técnicas e construção de produtos.", QtdPessoas = 180, Categoria = "Tecnologia" },
            new Evento { EventoId = 2, Tema = "Produto digital em movimento", Local = "Uberlândia · MG", DataEvento = new DateTime(2027, 3, 12), Descricao = "Pessoas de produto e engenharia compartilham aprendizados de projetos reais.", QtdPessoas = 120, Categoria = "Produto" },
            new Evento { EventoId = 3, Tema = "Comunidade .NET Triângulo", Local = "Uberaba · MG", DataEvento = new DateTime(2027, 4, 9), Descricao = "Encontro da comunidade para trocar experiências com .NET, cloud e APIs.", QtdPessoas = 90, Categoria = "Comunidade" }
        );
        await context.SaveChangesAsync();
    }
}

await app.RunAsync();
