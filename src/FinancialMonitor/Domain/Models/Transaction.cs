using FinancialMonitor.Domain.Enums;

namespace FinancialMonitor.Domain.Models;

public record Transaction(
    Guid TransactionId,
    double Amount,
    string Currency,
    TransactionStatus Status,
    DateTime UtcTimestamp);