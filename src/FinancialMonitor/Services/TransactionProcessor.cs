using System.Threading.Channels;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.Persistence;

namespace FinancialMonitor.Services;

public class TransactionProcessor(ITransactionRepository repository, ChannelWriter<Transaction> channelWriter) : ITransactionProcessor
{
    private readonly ITransactionRepository _repository = repository;
    private readonly ChannelWriter<Transaction> _channelWriter = channelWriter;

    public async Task<Transaction> ProcessTransactionAsync(double amount, string currency)
    {
        var transaction = new Transaction(Guid.NewGuid(), amount, currency, TransactionStatus.Pending,
            DateTime.UtcNow);
        await _repository.AddAsync(transaction);
        await _channelWriter.WriteAsync(transaction);
        return transaction;
    }
}