using RabbitMQ.Client;

namespace CybunnyMQ.Core.Messaging;

internal class RabbitMQConnection
{
    internal const string ArrivalsQueue = "pound.arrivals";

    internal static async Task<(IConnection, IChannel)> ConnectAsync()
    {
        var hostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";
        var factory = new ConnectionFactory { HostName = hostName, UserName = "guest", Password = "guest" };
        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: ArrivalsQueue,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        return (connection, channel);
    }
}
