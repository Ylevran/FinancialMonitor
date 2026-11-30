using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;

namespace FinancialMonitor.Services;

public class TransactionProcessor(ITransactionRepository repository) : ITransactionProcessor
{
    private readonly ITransactionRepository _repository = repository;

    public async Task<Transaction> ProcessTransactionAsync(double amount, string currency)
    {
        var transaction = new Transaction(Guid.NewGuid(), amount, currency, TransactionStatus.Pending,
            DateTime.UtcNow);
        await _repository.AddAsync(transaction);
        return transaction;
    }
}