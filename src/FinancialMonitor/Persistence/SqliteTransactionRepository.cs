using FinancialMonitor.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitor.Persistence;

public class SqliteTransactionRepository(IDbContextFactory<AppDbContext> dbFactory) : ITransactionRepository
{
    public async Task<Transaction?> GetByIdAsync(Guid transactionId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Transactions.FindAsync(transactionId);
    }

    public async Task<IReadOnlyList<Transaction>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Transactions.ToListAsync();
    }

    public async Task AddAsync(Transaction transaction)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();
    }
}
