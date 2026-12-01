using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;
using FluentAssertions;
using Xunit;

namespace FinancialMonitor.Tests.Persistence;

public class PendingTransactionStoreTests
{
    private readonly PendingTransactionStore _sut = new();

    [Fact]
    public void Add_ShouldStoreTransaction_WhenTransactionIsValid()
    {
        // Arrange
        var transaction = CreateTransaction();

        // Act
        _sut.Add(transaction);

        // Assert
        _sut.GetById(transaction.TransactionId).Should().Be(transaction);
    }

    [Fact]
    public void GetById_ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Act
        var result = _sut.GetById(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetAll_ShouldReturnEmptyList_WhenStoreIsEmpty()
    {
        // Act
        var result = _sut.GetAll();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetAll_ShouldReturnAllTransactions_WhenMultipleExist()
    {
        // Arrange
        var t1 = CreateTransaction();
        var t2 = CreateTransaction();
        var t3 = CreateTransaction();
        _sut.Add(t1);
        _sut.Add(t2);
        _sut.Add(t3);

        // Act
        var result = _sut.GetAll();

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain([t1, t2, t3]);
    }

    [Fact]
    public void TryRemove_ShouldRemoveAndReturnTransaction_WhenIdExists()
    {
        // Arrange
        var transaction = CreateTransaction();
        _sut.Add(transaction);

        // Act
        var removed = _sut.TryRemove(transaction.TransactionId, out var result);

        // Assert
        removed.Should().BeTrue();
        result.Should().Be(transaction);
        _sut.GetById(transaction.TransactionId).Should().BeNull();
    }

    [Fact]
    public void TryRemove_ShouldReturnFalse_WhenIdDoesNotExist()
    {
        // Act
        var removed = _sut.TryRemove(Guid.NewGuid(), out var result);

        // Assert
        removed.Should().BeFalse();
        result.Should().BeNull();
    }

    private static Transaction CreateTransaction(Guid? id = null) =>
        new(id ?? Guid.NewGuid(), 100.0, "USD", TransactionStatus.Pending, DateTime.UtcNow);
}
