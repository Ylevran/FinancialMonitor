using FinancialMonitor.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialMonitor.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasKey(t => t.TransactionId);
            entity.Property(t => t.Status).HasConversion<string>();
        });
    }
}
