namespace LMOrders.Application.Services
{
    // Abstração de mensageria para RabbitMQ/Kafka/ServiceBus
    public interface IPublishingService
    {
        Task PublishAsync<T>(T message, string routingKey) where T : class;
    }
}