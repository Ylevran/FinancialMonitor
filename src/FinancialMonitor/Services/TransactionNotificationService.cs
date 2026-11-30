using System.Threading.Channels;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FinancialMonitor.Services;

public class TransactionNotificationService(
    ChannelReader<Transaction> channelReader,
    IHubContext<TransactionHub> hubContext) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var transaction in channelReader.ReadAllAsync(stoppingToken))
        {
            await hubContext.Clients.All.SendAsync("TransactionAdded", transaction, stoppingToken);
        }
    }
}
