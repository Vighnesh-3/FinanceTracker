using financeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace financeTracker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Budget> Budgets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>().Property(t => t.TransactionType).HasConversion<string>();
    }

}

// The options contain your connection string and database provider. The : base(options) passes them up to EF Core's DbContext so it can do its job.