using FinancialMonitor.Persistence;
using FinancialMonitor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
builder.Services.AddSingleton<ITransactionProcessor, TransactionProcessor>();

var app = builder.Build();

app.MapControllers();

app.Run();
