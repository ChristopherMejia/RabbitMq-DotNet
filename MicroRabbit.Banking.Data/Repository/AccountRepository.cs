using MicroRabbit.Banking.Data.Context;
using MicroRAbbit.Banking.Domain.Interfaces;
using MicroRAbbit.Banking.Domain.Models;

namespace MicroRabbit.Banking.Data.Repository
{
    public class AccountRepository : IAcccountRepository
    {
        private readonly BankingDbContext _context;

        public AccountRepository( BankingDbContext bankingDbContext)
        {
            _context = bankingDbContext;
        }

        public IEnumerable<Account> GetAccounts()
        {
            return _context.Accounts.ToList();
        }
    }
}
