using MediatR;
using MicroRabbit.Domain.Core.Bus;
using MicroRAbbit.Banking.Domain.Commands;
using MicroRAbbit.Banking.Domain.Events;

namespace MicroRAbbit.Banking.Domain.CommandHandlers
{
    public class TransferCommandHandler : IRequestHandler<CreateTransferCommand, bool>
    {
        private readonly IEventBus _eventBus;

        public TransferCommandHandler( IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public Task<bool> Handle(CreateTransferCommand request, CancellationToken cancellationToken)
        {
            _eventBus.Publish(new TransferCreatedEvent(request.To, request.From, request.Amount));
            return Task.FromResult(true);
        }
    }
}
