using FinancialMonitor.Domain.Models;

namespace FinancialMonitor.Persistence;

public interface IPendingTransactionStore
{
    void Add(Transaction transaction);
    bool TryRemove(Guid id, out Transaction? transaction);
    Transaction? GetById(Guid id);
    IReadOnlyList<Transaction> GetAll();
}
