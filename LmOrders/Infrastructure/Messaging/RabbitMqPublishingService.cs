using LMOrders.Application.Services;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace LMOrders.Infrastructure.Messaging
{
    public class RabbitMqPublishingService : IPublishingService
    {
        private readonly IConnection _connection;
        private readonly string _exchangeName = "pedidos_exchange";

        public RabbitMqPublishingService(IConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public Task PublishAsync<T>(T message, string routingKey) where T : class
        {
            // O erro original estava aqui (_conection)
            using var channel = _connection.CreateModel();

            channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Topic, durable: true);

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: routingKey,
                basicProperties: null,
                body: body
            );

            return Task.CompletedTask;
        }
    }
}
