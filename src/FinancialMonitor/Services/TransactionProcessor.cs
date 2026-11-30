using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;

namespace FinancialMonitor.Services;

public class TransactionProcessor(ITransactionRepository repository) : ITransactionProcessor
{
    private readonly ITransactionRepository _repository = repository;

    public async Task<Guid> ProcessTransactionAsync(double amount, string currency)
    {
        var guid = Guid.NewGuid();
        var transaction = new Transaction(guid, amount, currency, TransactionStatus.Pending,
            DateTime.UtcNow);
        await _repository.AddAsync(transaction);
        return guid;
    }
}