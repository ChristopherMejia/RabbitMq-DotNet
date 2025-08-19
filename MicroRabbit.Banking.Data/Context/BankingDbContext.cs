using Microsoft.EntityFrameworkCore;
using MicroRAbbit.Banking.Domain.Models;

namespace MicroRabbit.Banking.Data.Context
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext( DbContextOptions<BankingDbContext> options) :base(options)
        {}

        public DbSet<Account> Accounts { get; set; }    

    }
}
