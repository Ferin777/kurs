using CurrencyExchange.Data;
using CurrencyExchange.Server;
using CurrencyExchange.Server.BackgroundServices;
using CurrencyExchange.Server.Networking;
using CurrencyExchange.Server.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");

builder.Services.Configure<ServerOptions>(builder.Configuration.GetSection("Server"));

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString));

// HTTP client для API НБРБ
builder.Services.AddHttpClient<NbrbRateService>();

builder.Services.AddSingleton<SessionManager>();
builder.Services.AddSingleton<TcpServer>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RateService>();
builder.Services.AddScoped<RateUpdateService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<OperationService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<CommandDispatcher>();

builder.Services.AddHostedService<RateUpdateBackgroundService>();

using var host = builder.Build();

// Миграции + seed
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

var server = host.Services.GetRequiredService<TcpServer>();
using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

Console.WriteLine("Press Ctrl+C to stop the server.");
await server.RunAsync(cts.Token);
