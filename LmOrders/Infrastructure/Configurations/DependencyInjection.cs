using Domain.Repositories;
using LMOrders.Application.Services;
using LMOrders.Infrastructure.Data.Contexts;
using LMOrders.Infrastructure.Data.Repositories;
using LMOrders.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using RabbitMQ.Client;
using Microsoft.Extensions.Configuration;

namespace LMOrders.Infrastructure.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // MediatR (Registra Handlers da Application)
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IPublishingService).Assembly));

            // Repositórios (DIP)
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            services.AddScoped<IPedidoItemRepository, PedidoItemRepository>();

            // Contextos de Banco
            services.AddDbContext<SqlDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SqlDb")));
            services.AddSingleton<MongoDbContext>();

            // Serviço de Mensageria (Singleton para a IConnection)
            services.AddSingleton<IConnection>(_ =>
            {
                var factory = new ConnectionFactory { HostName = configuration["RabbitMQ:HostName"] ?? "rabbitmq" };
                return (IConnection)factory.CreateConnectionAsync();
            });


            services.AddSingleton<IPublishingService, RabbitMqPublishingService>();

            // Cache Redis (Requisito 5)
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("RedisCache");
                options.InstanceName = "LMOrders:";
            });

            return services;
        }
    }
}

