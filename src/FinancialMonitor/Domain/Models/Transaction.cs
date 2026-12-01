using FinancialMonitor.Domain.Enums;

namespace FinancialMonitor.Domain.Models;

public class Transaction(
    Guid transactionId,
    double amount,
    string currency,
    TransactionStatus status,
    DateTime utcTimestamp)
{
    public Guid TransactionId { get; } = transactionId;
    public double Amount { get; } = amount;
    public string Currency { get; } = currency;
    public TransactionStatus Status { get; set; } = status;
    public DateTime UtcTimestamp { get; } = utcTimestamp;
}