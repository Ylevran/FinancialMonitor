using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitor.Persistence;

public class SqliteTransactionRepository(IDbContextFactory<AppDbContext> dbFactory)
    : ITransactionRepository
{
    public async Task<Transaction?> GetByIdAsync(Guid transactionId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var tx = await db.Transactions.FindAsync(transactionId);
        if (tx is not null)
            tx.Status = TransactionStatus.Completed;
        return tx;
    }

    public async Task<IReadOnlyList<Transaction>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var transactions = await db.Transactions.ToListAsync();
        foreach (var tx in transactions)
            tx.Status = TransactionStatus.Completed;
        return transactions;
    }

    public async Task AddAsync(Transaction transaction)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();
    }
}