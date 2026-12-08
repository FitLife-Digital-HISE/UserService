namespace UserService.Messaging;

public interface IRabbitMqPublisher
{
    Task PublishAsync<T>(string routingKey, T message);
}