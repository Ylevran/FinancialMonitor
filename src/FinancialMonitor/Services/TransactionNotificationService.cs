using System.Threading.Channels;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FinancialMonitor.Services;

public class TransactionNotificationService(
    ChannelReader<TransactionNotification> channelReader,
    IHubContext<TransactionHub> hubContext) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var notification in channelReader.ReadAllAsync(stoppingToken))
        {
            var eventName = notification.EventType switch
            {
                NotificationEventType.Added => "TransactionAdded",
                NotificationEventType.StatusUpdated => "TransactionStatusUpdated",
                _ => throw new ArgumentOutOfRangeException()
            };

            await hubContext.Clients.All.SendAsync(eventName, notification.Transaction, stoppingToken);
        }
    }
}
