using System.Threading.Channels;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;

namespace FinancialMonitor.Services;

public class TransactionProcessor(
    ITransactionRepository repository,
    ChannelWriter<TransactionNotification> channelWriter,
    IPendingTransactionStore pendingStore,
    TimeProvider timeProvider) : ITransactionProcessor
{
    private readonly ITransactionRepository _repository = repository;
    private readonly ChannelWriter<TransactionNotification> _channelWriter = channelWriter;
    private readonly IPendingTransactionStore _pendingStore = pendingStore;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Transaction> ProcessTransactionAsync(double amount, string currency)
    {
        ValidateAmount(amount);
        ValidateCurrency(currency);

        var transaction = new Transaction(Guid.NewGuid(), amount, currency,
            TransactionStatus.Pending, _timeProvider.GetUtcNow().DateTime);

        _pendingStore.Add(transaction);
        await _channelWriter.WriteAsync(
            new TransactionNotification(transaction, NotificationEventType.Added));

        _ = PersistAndNotifyAsync(transaction);

        return transaction;
    }

    private static void ValidateCurrency(string currency)
    {
        if (!Enum.TryParse<Currency>(currency, out _))
        {
            throw new ArgumentException($"Currency '{currency}' is not supported.",
                nameof(currency));
        }
    }

    private static void ValidateAmount(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0.");
        }
    }

    private async Task PersistAndNotifyAsync(Transaction transaction)
    {
        try
        {
            await _repository.AddAsync(transaction);
            transaction.Status = TransactionStatus.Completed;
        }
        catch (Exception)
        {
            transaction.Status = TransactionStatus.Failed;
        }

        _pendingStore.TryRemove(transaction.TransactionId, out _);
        await _channelWriter.WriteAsync(
            new TransactionNotification(transaction, NotificationEventType.StatusUpdated));
    }
}