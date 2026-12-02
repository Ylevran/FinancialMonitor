using System.Text.Json.Serialization;
using System.Threading.Channels;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Hubs;
using FinancialMonitor.Persistence;
using FinancialMonitor.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var channel = Channel.CreateUnbounded<TransactionNotification>();
builder.Services.AddSingleton(channel.Reader);
builder.Services.AddSingleton(channel.Writer);

var dbConn = builder.Configuration.GetConnectionString("Database");
builder.Services.AddDbContextFactory<AppDbContext>(o =>
{
    if (!string.IsNullOrEmpty(dbConn))
    {
        o.UseNpgsql(dbConn);
    }
    else
    {
        o.UseSqlite("Data Source=financialmonitor.db");
    }
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientApp", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
var signalR = builder.Services.AddSignalR()
    .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var redisConn = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrEmpty(redisConn))
{
    signalR.AddStackExchangeRedis(redisConn);
}

builder.Services.AddSingleton<IPendingTransactionStore, PendingTransactionStore>();
builder.Services.AddKeyedSingleton<ITransactionRepository, SqliteTransactionRepository>("db");
builder.Services.AddSingleton<ITransactionRepository, CompositeTransactionRepository>();
builder.Services.AddSingleton<ITransactionProcessor, TransactionProcessor>();
builder.Services.AddHostedService<TransactionNotificationService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapHealthChecks("/health");
app.UseCors("ClientApp");
app.MapControllers();
app.MapHub<TransactionHub>("/monitor");

app.Run();