using SeasiaConnectSalary.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace SeasiaConnectSalary.Persistence.Context;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<User> tblUsers { get; set; }
    public DbSet<Role> tblRoles { get; set; }
   


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
            "Server =.; Database = SeasiaConnectSalaryDB; MultipleActiveResultSets = true; Trusted_Connection = true; TrustServerCertificate = True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}