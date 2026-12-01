using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;
using FluentAssertions;
using Xunit;

namespace FinancialMonitor.Tests.Persistence;

public class InMemoryTransactionRepositoryTests
{
    private readonly InMemoryTransactionRepository _sut = new();

    [Fact]
    public async Task AddAsync_ShouldStoreTransaction_WhenTransactionIsValid()
    {
        // Arrange
        var transaction = CreateTransaction();

        // Act
        await _sut.AddAsync(transaction);

        // Assert
        var result = await _sut.GetByIdAsync(transaction.TransactionId);
        result.Should().Be(transaction);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Act
        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenStoreIsEmpty()
    {
        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTransactions_WhenMultipleExist()
    {
        // Arrange
        var t1 = CreateTransaction();
        var t2 = CreateTransaction();
        var t3 = CreateTransaction();
        await _sut.AddAsync(t1);
        await _sut.AddAsync(t2);
        await _sut.AddAsync(t3);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain([t1, t2, t3]);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowInvalidOperationException_WhenDuplicateIdIsAdded()
    {
        // Arrange
        var id = Guid.NewGuid();
        var original =
            new Transaction(id, 100.0, "USD", TransactionStatus.Pending, DateTime.UtcNow);
        await _sut.AddAsync(original);
        var duplicate =
            new Transaction(id, 200.0, "EUR", TransactionStatus.Completed, DateTime.UtcNow);

        // Act
        var act = () => _sut.AddAsync(duplicate);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    private static Transaction CreateTransaction(Guid? id = null) =>
        new(id ?? Guid.NewGuid(), 100.0, "USD", TransactionStatus.Pending, DateTime.UtcNow);
}