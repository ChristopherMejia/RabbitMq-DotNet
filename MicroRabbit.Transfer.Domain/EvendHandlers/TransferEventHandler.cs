using MicroRabbit.Domain.Core.Bus;
using MicroRabbit.Transfer.Domain.Events;
using MicroRabbit.Transfer.Domain.Interfaces;
using MicroRabbit.Transfer.Domain.Models;

namespace MicroRabbit.Transfer.Domain.EvendHandlers
{
    public class TransferEventHandler : IEventHandler<TransferCreatedEvent>
    {
        private readonly ITransferRepository _transferRepository;
        public TransferEventHandler( ITransferRepository transferRepository)
        {
            _transferRepository = transferRepository;
        }

        public Task Handle(TransferCreatedEvent @event)
        {
            // Logic to handle the transfer event, e.g., saving to the database
            var transfer = new TransferLog
            {
                FromAccount = @event.From,
                ToAccount = @event.To,
                Amount = @event.Amount
            };
            _transferRepository.AddTransferLog(transfer);
            return Task.CompletedTask;
        }
    }
}
