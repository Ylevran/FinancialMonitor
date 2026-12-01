using System.Runtime.InteropServices.JavaScript;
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

    private readonly ChannelWriter<Transaction> _channelWriter =
        Substitute.For<ChannelWriter<Transaction>>();

    private readonly FakeTimeProvider _timeProvider = new FakeTimeProvider();

    private readonly TransactionProcessor _sut;

    public TransactionProcessorTests()
    {
        _sut = new TransactionProcessor(_repository, _channelWriter, _timeProvider);
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldReturnCorrectTransaction_WhenCalled()
    {
        // Arrange
        var now = DateTime.UtcNow;
        _timeProvider.AdjustTime(now);

        // Act
        var result = await _sut.ProcessTransactionAsync(42.5, "EUR");

        // Assert
        result.TransactionId.Should().NotBeEmpty();
        result.UtcTimestamp.Should().Be(now);
        result.Amount.Should().Be(42.5);
        result.Currency.Should().Be("EUR");
        result.Status.Should().Be(TransactionStatus.Completed);
        await _repository.Received(1).AddAsync(result);
        await _channelWriter.Received(1).WriteAsync(result);
    }

    [Fact]
    public async Task ProcessTransactionAsync_ShouldReturnFailedStatus_WhenRepositoryThrows()
    {
        // Arrange
        _repository.AddAsync(Arg.Any<Transaction>()).Returns(_ => throw new Exception("db error"));

        // Act
        var result = await _sut.ProcessTransactionAsync(10.0, "USD");

        // Assert
        result.Status.Should().Be(TransactionStatus.Failed);
        await _channelWriter.Received(1).WriteAsync(result);
    }
}