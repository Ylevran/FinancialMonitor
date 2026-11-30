using FinancialMonitor.Domain.Models;

namespace FinancialMonitor.Persistence;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid transactionId);
    Task<IReadOnlyList<Transaction>> GetAllAsync();
    Task AddAsync(Transaction transaction);
}
