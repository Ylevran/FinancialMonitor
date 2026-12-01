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

builder.Services.AddDbContextFactory<AppDbContext>(o => o.UseSqlite("Data Source=financialmonitor.db"));
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IPendingTransactionStore, PendingTransactionStore>();
builder.Services.AddKeyedSingleton<ITransactionRepository, SqliteTransactionRepository>("db");
builder.Services.AddSingleton<ITransactionRepository, CompositeTransactionRepository>();
builder.Services.AddSingleton<ITransactionProcessor, TransactionProcessor>();
builder.Services.AddHostedService<TransactionNotificationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapControllers();
app.MapHub<TransactionHub>("/monitor");

app.Run();
