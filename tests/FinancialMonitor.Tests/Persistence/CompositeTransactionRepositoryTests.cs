using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace FinancialMonitor.Tests.Persistence;

public class CompositeTransactionRepositoryTests
{
    private readonly ITransactionRepository _inner = Substitute.For<ITransactionRepository>();
    private readonly IPendingTransactionStore _pendingStore = Substitute.For<IPendingTransactionStore>();
    private readonly CompositeTransactionRepository _sut;

    public CompositeTransactionRepositoryTests()
    {
        _sut = new CompositeTransactionRepository(_inner, _pendingStore);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPendingTransaction_WhenFoundInPendingStore()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = new Transaction(id, 100.0, "USD", TransactionStatus.Pending, DateTime.UtcNow);
        _pendingStore.GetById(id).Returns(transaction);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.Should().Be(transaction);
        await _inner.DidNotReceive().GetByIdAsync(Arg.Any<Guid>());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldFallBackToDb_WhenNotInPendingStore()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = new Transaction(id, 100.0, "USD", TransactionStatus.Completed, DateTime.UtcNow);
        _pendingStore.GetById(id).Returns((Transaction?)null);
        _inner.GetByIdAsync(id).Returns(transaction);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.Should().Be(transaction);
    }

    [Fact]
    public async Task GetAllAsync_ShouldMergeAndDeduplicateByPendingFirst()
    {
        // Arrange
        var sharedId = Guid.NewGuid();
        var pendingTx = new Transaction(sharedId, 100.0, "USD", TransactionStatus.Pending, DateTime.UtcNow);
        var dbTx = new Transaction(sharedId, 100.0, "USD", TransactionStatus.Completed, DateTime.UtcNow);
        var dbOnly = new Transaction(Guid.NewGuid(), 200.0, "EUR", TransactionStatus.Completed, DateTime.UtcNow);

        _pendingStore.GetAll().Returns(new List<Transaction> { pendingTx });
        _inner.GetAllAsync().Returns(new List<Transaction> { dbTx, dbOnly });

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(pendingTx);
        result.Should().Contain(dbOnly);
        result.Should().NotContain(dbTx);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnDbOnly_WhenNoPendingTransactions()
    {
        // Arrange
        var dbTx = new Transaction(Guid.NewGuid(), 100.0, "USD", TransactionStatus.Completed, DateTime.UtcNow);
        _pendingStore.GetAll().Returns(new List<Transaction>());
        _inner.GetAllAsync().Returns(new List<Transaction> { dbTx });

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().ContainSingle().Which.Should().Be(dbTx);
    }

    [Fact]
    public async Task AddAsync_ShouldDelegateToInnerRepository()
    {
        // Arrange
        var transaction = new Transaction(Guid.NewGuid(), 100.0, "USD", TransactionStatus.Pending, DateTime.UtcNow);

        // Act
        await _sut.AddAsync(transaction);

        // Assert
        await _inner.Received(1).AddAsync(transaction);
    }
}
