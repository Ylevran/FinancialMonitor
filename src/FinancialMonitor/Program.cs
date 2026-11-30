using System.Threading.Channels;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Hubs;
using FinancialMonitor.Persistence;
using FinancialMonitor.Services;

var builder = WebApplication.CreateBuilder(args);

var channel = Channel.CreateUnbounded<Transaction>();
builder.Services.AddSingleton(channel.Reader);
builder.Services.AddSingleton(channel.Writer);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
builder.Services.AddSingleton<ITransactionProcessor, TransactionProcessor>();
builder.Services.AddHostedService<TransactionNotificationService>();

var app = builder.Build();

app.MapControllers();
app.MapHub<TransactionHub>("/monitor");

app.Run();
