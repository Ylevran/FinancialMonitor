using System.Threading.Channels;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;
using FinancialMonitor.Services;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Xunit;

namespace FinancialMonitor.Tests.Services;

public class TransactionProcessorTests
{
    private readonly ITransactionRepository _repository = Substitute.For<ITransactionRepository>();

    private readonly Channel<TransactionNotification> _channel =
        Channel.CreateUnbounded<TransactionNotification>();

    private readonly PendingTransactionStore _pendingStore = new();
    private readonly FakeTimeProvider _timeProvider = new();
    private readonly TransactionProcessor _sut;

    public TransactionProcessorTests()
    {
        _sut = new TransactionProcessor(_repository, _channel.Writer, _pendingStore, _timeProvider);
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldReturnPendingTransaction_WhenCalled()
    {
        // Arrange
        var now = DateTime.UtcNow;
        _timeProvider.AdjustTime(now);
        var tcs = new TaskCompletionSource();
        _repository.AddAsync(Arg.Any<Transaction>()).Returns(tcs.Task);

        // Act
        var result = await _sut.ProcessTransactionAsync(42.5, "EUR");

        // Assert
        result.TransactionId.Should().NotBeEmpty();
        result.UtcTimestamp.Should().Be(now);
        result.Amount.Should().Be(42.5);
        result.Currency.Should().Be("EUR");
        result.Status.Should().Be(TransactionStatus.Pending);
        _pendingStore.GetById(result.TransactionId).Should().NotBeNull();

        tcs.SetResult();
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldWriteAddedNotification_WhenCalled()
    {
        //Arrange
        var tcs = new TaskCompletionSource();
        _repository.AddAsync(Arg.Any<Transaction>()).Returns(tcs.Task);

        // Act
        await _sut.ProcessTransactionAsync(10.0, "USD");

        // Assert
        var notification = await _channel.Reader.ReadAsync();
        notification.EventType.Should().Be(NotificationEventType.Added);
        notification.Transaction.Status.Should().Be(TransactionStatus.Pending);

        tcs.SetResult();
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldWriteCompletedUpdate_WhenDbSucceeds()
    {
        // Act
        var result = await _sut.ProcessTransactionAsync(10.0, "USD");

        // Assert
        var added = await _channel.Reader.ReadAsync();
        added.EventType.Should().Be(NotificationEventType.Added);

        var updated = await _channel.Reader.ReadAsync();
        updated.EventType.Should().Be(NotificationEventType.StatusUpdated);
        updated.Transaction.Status.Should().Be(TransactionStatus.Completed);
        _pendingStore.GetById(result.TransactionId).Should().BeNull();
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldWriteFailedUpdate_WhenDbThrows()
    {
        // Arrange
        _repository.AddAsync(Arg.Any<Transaction>()).Returns(_ => throw new Exception("db error"));

        // Act
        var result = await _sut.ProcessTransactionAsync(10.0, "USD");

        // Assert
        var added = await _channel.Reader.ReadAsync();
        added.EventType.Should().Be(NotificationEventType.Added);

        var updated = await _channel.Reader.ReadAsync();
        updated.EventType.Should().Be(NotificationEventType.StatusUpdated);
        updated.Transaction.Status.Should().Be(TransactionStatus.Failed);
        _pendingStore.GetById(result.TransactionId).Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public async Task ProcessTransactionAsync_ShouldThrowArgumentOutOfRange_WhenAmountIsNotPositive(double amount)
    {
        // Act
        var act = () => _sut.ProcessTransactionAsync(amount, "USD");

        // Assert
        await act.Should().ThrowAsync<ArgumentOutOfRangeException>()
            .WithParameterName("amount");
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldThrowArgumentException_WhenCurrencyIsInvalid()
    {
        // Act
        var act = () => _sut.ProcessTransactionAsync(100, "INVALID");

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithParameterName("currency");
    }
}