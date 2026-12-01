using FinancialMonitor.Domain.Enums;

namespace FinancialMonitor.Domain.Models;

public record TransactionNotification(Transaction Transaction, NotificationEventType EventType);
