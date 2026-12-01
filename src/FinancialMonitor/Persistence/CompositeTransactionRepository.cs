using FinancialMonitor.Domain.Models;

namespace FinancialMonitor.Persistence;

public class CompositeTransactionRepository(
    [FromKeyedServices("db")] ITransactionRepository inner,
    IPendingTransactionStore pending) : ITransactionRepository
{
    private readonly ITransactionRepository _inner = inner;
    private readonly IPendingTransactionStore _pending = pending;

    public async Task<Transaction?> GetByIdAsync(Guid transactionId)
    {
        var pendingTx = _pending.GetById(transactionId);
        if (pendingTx is not null)
        {
            return pendingTx;
        }

        return await _inner.GetByIdAsync(transactionId);
    }

    public async Task<IReadOnlyList<Transaction>> GetAllAsync()
    {
        var dbTransactions = await _inner.GetAllAsync();
        var pendingTransactions = _pending.GetAll();

        if (pendingTransactions.Count == 0)
        {
            return dbTransactions;
        }

        var pendingIds = pendingTransactions.Select(t => t.TransactionId).ToHashSet();
        var merged = new List<Transaction>(pendingTransactions);
        foreach (var tx in dbTransactions)
        {
            if (!pendingIds.Contains(tx.TransactionId))
            {
                merged.Add(tx);
            }
        }

        return merged;
    }

    public Task AddAsync(Transaction transaction) =>
        _inner.AddAsync(transaction);
}