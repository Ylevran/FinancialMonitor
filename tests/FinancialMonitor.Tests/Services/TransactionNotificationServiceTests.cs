using System.Threading.Channels;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Hubs;
using FinancialMonitor.Services;
using FluentAssertions;
using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using Xunit;

namespace FinancialMonitor.Tests.Services;

public class TransactionNotificationServiceTests
{
    private readonly Channel<TransactionNotification> _channel =
        Channel.CreateUnbounded<TransactionNotification>();

    private readonly IClientProxy _clientProxy = Substitute.For<IClientProxy>();
    private readonly TransactionNotificationService _sut;

    public TransactionNotificationServiceTests()
    {
        var hubContext = Substitute.For<IHubContext<TransactionHub>>();
        var clients = Substitute.For<IHubClients>();
        hubContext.Clients.Returns(clients);
        clients.All.Returns(_clientProxy);
        _sut = new TransactionNotificationService(_channel.Reader, hubContext);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSendTransactionAdded_WhenAddedNotificationIsInChannel()
    {
        // Arrange
        var transaction = new Transaction(Guid.NewGuid(), 100.0, "USD", TransactionStatus.Pending,
            DateTime.UtcNow);
        await _channel.Writer.WriteAsync(
            new TransactionNotification(transaction, NotificationEventType.Added));
        _channel.Writer.Complete();

        // Act
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await _sut.StartAsync(cts.Token);
        await Task.Delay(200);

        // Assert
        await _clientProxy.Received(1).SendCoreAsync(
            "TransactionAdded",
            Arg.Is<object?[]>(args => args.Length == 1 && args[0] == transaction),
            Arg.Any<CancellationToken>());

        await _sut.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task
        ExecuteAsync_ShouldSendTransactionStatusUpdated_WhenStatusUpdatedNotificationIsInChannel()
    {
        // Arrange
        var transaction = new Transaction(Guid.NewGuid(), 100.0, "USD", TransactionStatus.Completed,
            DateTime.UtcNow);
        await _channel.Writer.WriteAsync(
            new TransactionNotification(transaction, NotificationEventType.StatusUpdated));
        _channel.Writer.Complete();

        // Act
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await _sut.StartAsync(cts.Token);
        await Task.Delay(200);

        // Assert
        await _clientProxy.Received(1).SendCoreAsync(
            "TransactionStatusUpdated",
            Arg.Is<object?[]>(args => args.Length == 1 && args[0] == transaction),
            Arg.Any<CancellationToken>());

        await _sut.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldStopProcessing_WhenCancellationIsRequested()
    {
        // Arrange
        var transaction = new Transaction(Guid.NewGuid(), 100.0, "USD", TransactionStatus.Pending,
            DateTime.UtcNow);
        await _channel.Writer.WriteAsync(
            new TransactionNotification(transaction, NotificationEventType.Added));

        // Act
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var act = async () =>
        {
            await _sut.StartAsync(cts.Token);
            await _sut.StopAsync(CancellationToken.None);
        };

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
        await _clientProxy.DidNotReceive().SendCoreAsync(
            Arg.Any<string>(),
            Arg.Any<object?[]>(),
            Arg.Any<CancellationToken>());
    }
}