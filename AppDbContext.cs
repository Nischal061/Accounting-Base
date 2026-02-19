using AccountingBase.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccountingBase;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Coa> ChartOfAccounts { get; set; }
    public DbSet<Ledger> Ledgers { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options
            .UseNpgsql(WebApplication.CreateBuilder().Configuration.GetConnectionString("DefaultConnection"))
            .UseSnakeCaseNamingConvention();
    }
}