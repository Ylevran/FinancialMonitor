using System.Collections.Concurrent;
using FinancialMonitor.Domain.Models;

namespace FinancialMonitor.Persistence;

public class PendingTransactionStore : IPendingTransactionStore
{
    private readonly ConcurrentDictionary<Guid, Transaction> _store = new();

    public void Add(Transaction transaction) =>
        _store.TryAdd(transaction.TransactionId, transaction);

    public bool TryRemove(Guid id, out Transaction? transaction) =>
        _store.TryRemove(id, out transaction);

    public Transaction? GetById(Guid id) =>
        _store.GetValueOrDefault(id);

    public IReadOnlyList<Transaction> GetAll() =>
        _store.Values.ToList();
}
