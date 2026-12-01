using FinancialMonitor.Domain.Enums;

namespace FinancialMonitor.Domain.Models;

public class Transaction(
    Guid transactionId,
    double amount,
    string currency,
    TransactionStatus status,
    DateTime utcTimestamp)
{
    public Guid TransactionId { get; private set; } = transactionId;
    public double Amount { get; private set; } = amount;
    public string Currency { get; private set; } = currency;
    public TransactionStatus Status { get; set; } = status;
    public DateTime UtcTimestamp { get; private set; } = utcTimestamp;
}