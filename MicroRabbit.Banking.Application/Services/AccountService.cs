using MicroRabbit.Banking.Application.Interfaces;
using MicroRabbit.Banking.Application.Models;
using MicroRabbit.Domain.Core.Bus;
using MicroRAbbit.Banking.Domain.Commands;
using MicroRAbbit.Banking.Domain.Interfaces;
using MicroRAbbit.Banking.Domain.Models;

namespace MicroRabbit.Banking.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAcccountRepository _accountRepository;
        private readonly IEventBus _eventBus;

        public AccountService( IAcccountRepository acccountRepository, IEventBus eventBus)
        {
            _accountRepository = acccountRepository;
            _eventBus = eventBus;
        }

        public IEnumerable<Account> GetAccounts()
        {
            return _accountRepository.GetAccounts();
        }

        public void Transfer(AccountTransfer accountTransfer)
        {
            var createTransferCommand = new CreateTransferCommand(
                accountTransfer.FromAccount,
                accountTransfer.toAccount,
                accountTransfer.Amount);

            _eventBus.SendCommand(createTransferCommand);
        }
    }
}
