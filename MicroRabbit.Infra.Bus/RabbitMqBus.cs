using MediatR;
using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using MicroRabbit.Domain.Core.Bus;
using Microsoft.Extensions.Options;
using MicroRabbit.Domain.Core.Events;
using MicroRabbit.Domain.Core.Commands;
using Microsoft.Extensions.DependencyInjection;


namespace MicroRabbit.Infra.Bus
{
    public sealed class RabbitMqBus : IEventBus
    {
        private readonly RabbitMqSettings? _settings;
        private readonly IMediator _mediator;
        private readonly Dictionary<string, List<Type>> _handlers;
        private readonly List<Type> _eventTypes;
        private readonly IServiceScopeFactory? _serviceScopeFactory;

        public RabbitMqBus(IMediator mediator, IServiceScopeFactory serviceScopeFactory, IOptions<RabbitMqSettings> settings)
        {
            _mediator = mediator;
            _serviceScopeFactory = serviceScopeFactory;
            _handlers = new Dictionary<string, List<Type>>();
            _eventTypes = new List<Type>();
            _settings = settings?.Value;
        }

        public async Task Publish<T>(T @event) where T : Event
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Hostname,
                UserName = _settings.Username,
                Password = _settings.Password,
            };

            using (var connection = await factory.CreateConnectionAsync())
            using (var channel = await connection.CreateChannelAsync())
            {
                var eventName = @event.GetType().Name;
                await channel.QueueDeclareAsync(queue: eventName,
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                var message = JsonConvert.SerializeObject(@event);
                var body = Encoding.UTF8.GetBytes(message);
                await channel.BasicPublishAsync(exchange: "",
                                     routingKey: eventName,
                                     body: body);
            }
        }

        public Task SendCommand<T>(T command) where T : Command
        {
            return _mediator.Send(command);
        }

        public void Subscribe<T, TH>()
            where T : Event
            where TH : IEventHandler<T>
        {
            var eventName = typeof(T).Name;
            var handlerType = typeof(TH);

            if (!_eventTypes.Contains(typeof(T)))
            {
                _eventTypes.Add(typeof(T));
            }
            if (!_handlers.ContainsKey(eventName))
            {
                _handlers.Add(eventName, new List<Type>());
            }
            if (_handlers[eventName].Any(s => s.GetType() == handlerType))
            {
                throw new ArgumentException($"Handler Type {typeof(TH).Name} already registered for '{eventName}'", nameof(TH));
            }
            _handlers[eventName].Add(handlerType);
            //_eventTypes.Add(typeof(T));
            StartBasicConsume<T>(eventName);
        }

        private async void StartBasicConsume<T>(string eventName) where T : Event
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Hostname,
                UserName = _settings.Username,
                Password = _settings.Password,
                //ConsumerDispatchConcurrency = 1, // Ensure single-threaded consumption
            };

            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: eventName,
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += Consumer_Received;

            await channel.BasicConsumeAsync(queue: eventName,
                                     autoAck: true,
                                     consumer: consumer);

        }

        private async Task Consumer_Received(object sender, BasicDeliverEventArgs e)
        {
            var eventName = e.RoutingKey;
            var message = Encoding.UTF8.GetString(e.Body.ToArray());

            try
            {
                await ProcessEvent(eventName, message).ConfigureAwait(false);
            }
            catch ( Exception ex)
            {

            }

        }

        private async Task ProcessEvent(string eventName, string message)
        {
            if (eventName == null) return;
            if (_handlers.ContainsKey(eventName))
            {
                using (var scope = _serviceScopeFactory?.CreateScope())
                {
                    if (scope == null) return;

                    foreach (var handlerType in _handlers[eventName])
                    {
                        var handler = scope.ServiceProvider.GetService(handlerType);
                        if (handler != null)
                        {
                            var eventType = _eventTypes.FirstOrDefault(t => t.Name == eventName);
                            var @event = JsonConvert.DeserializeObject(message, eventType);
                            var concreteType = typeof(IEventHandler<>).MakeGenericType(eventType);

                            await (Task)concreteType.GetMethod("Handle")?.Invoke(handler, new object[] { @event });
                        }
                    }
                }
            }
        }
    }
}
