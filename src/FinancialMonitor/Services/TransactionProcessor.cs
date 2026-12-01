using System.Threading.Channels;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;

namespace FinancialMonitor.Services;

public class TransactionProcessor(
    ITransactionRepository repository,
    ChannelWriter<Transaction> channelWriter,
    TimeProvider timeProvider) : ITransactionProcessor
{
    private readonly ITransactionRepository _repository = repository;
    private readonly ChannelWriter<Transaction> _channelWriter = channelWriter;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Transaction> ProcessTransactionAsync(double amount, string currency)
    {
        var transaction = new Transaction(Guid.NewGuid(), amount, currency,
            TransactionStatus.Pending, _timeProvider.GetUtcNow().DateTime);
        try
        {
            await _repository.AddAsync(transaction);
            transaction.Status = TransactionStatus.Completed;
        }
        catch (Exception)
        {
            transaction.Status = TransactionStatus.Failed;
        }

        await _channelWriter.WriteAsync(transaction);
        return transaction;
    }
}