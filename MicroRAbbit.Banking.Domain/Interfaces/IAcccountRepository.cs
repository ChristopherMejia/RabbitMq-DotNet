using MicroRAbbit.Banking.Domain.Models;

namespace MicroRAbbit.Banking.Domain.Interfaces
{
    public interface IAcccountRepository
    {
        IEnumerable<Account> GetAccounts();
    }
}
