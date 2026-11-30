using System.Collections.Concurrent;
using FinancialMonitor.Domain.Models;

namespace FinancialMonitor.Persistence;

public class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly ConcurrentDictionary<Guid, Transaction> _store = new();

    public Task<Transaction?> GetByIdAsync(Guid transactionId)
    {
        _store.TryGetValue(transactionId, out var transaction);
        return Task.FromResult(transaction);
    }

    public Task<IReadOnlyList<Transaction>> GetAllAsync()
    {
        IReadOnlyList<Transaction> transactions = _store.Values.ToList().AsReadOnly();
        return Task.FromResult(transactions);
    }

    public Task AddAsync(Transaction transaction)
    {
        _store[transaction.TransactionId] = transaction;
        return Task.CompletedTask;
    }
}
