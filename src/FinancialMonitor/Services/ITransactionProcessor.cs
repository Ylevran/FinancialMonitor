namespace FinancialMonitor.Services;

public interface ITransactionProcessor
{
    Task<Guid> ProcessTransactionAsync(double amount, string currency);
}