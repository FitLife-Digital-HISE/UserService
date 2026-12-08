using RabbitMQ.Client;
using System.Text.Json;

namespace UserService.Messaging;

public class RabbitMqPublisher : IRabbitMqPublisher
{
    private readonly RabbitMqConnection _rabbitMqConnection;

    public RabbitMqPublisher(RabbitMqConnection rabbitMqConnection)
    {
        _rabbitMqConnection = rabbitMqConnection;
    }

    public async Task PublishAsync<T>(string routingKey, T message)
    {
        await using var connection =
            await _rabbitMqConnection.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "fitlife",
            type: ExchangeType.Direct,
            durable: true);

        var body = JsonSerializer.SerializeToUtf8Bytes(message);

        await channel.BasicPublishAsync(
            exchange: "fitlife",
            routingKey: routingKey,
            body: body);
    }
}