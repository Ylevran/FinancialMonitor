using FinancialMonitor.Domain.Models;

namespace FinancialMonitor.Services;

public interface ITransactionProcessor
{
    Task<Transaction> ProcessTransactionAsync(double amount, string currency);
}