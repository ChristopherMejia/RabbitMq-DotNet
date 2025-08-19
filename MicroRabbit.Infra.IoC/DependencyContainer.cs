using MediatR;
using MicroRabbit.Banking.Application.Interfaces;
using MicroRabbit.Banking.Application.Services;
using MicroRabbit.Banking.Data.Context;
using MicroRabbit.Banking.Data.Repository;
using MicroRabbit.Domain.Core.Bus;
using MicroRabbit.Infra.Bus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace MicroRabbit.Infra.IoC
{
    public static class DependencyContainer
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register Handlers
            //services.AddTransient<IRequestHandler<CreateTransferCommand, bool>, TransferCommandHandler>();
            // MediatR Mediator
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            // Register application services
            //services.AddTransient<IAccountService, AccountService>();
            //services.AddTransient<ITransferService, TransferService>();
            // Register domain Bus
            services.AddSingleton<IEventBus, RabbitMqBus>();
            // Register repositories
            //services.AddTransient<IAcccountRepository, AccountRepository>(); // Uncomment and implement repository if needed
            //services.AddTransient<ITransferRepository, TransferRepository>();
            // Register DbContext
            //services.AddTransient<BankingDbContext>(); // Uncomment and implement DbContext if needed
            //services.AddTransient<TransferDbContext>();
            // Register event bus

            return services;
        }
    }
}
