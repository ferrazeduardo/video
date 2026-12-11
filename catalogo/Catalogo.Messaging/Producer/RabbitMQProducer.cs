using System;
using Catalogo.Domain.Interface;
using Catalogo.Messaging.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text.Json;

namespace Catalogo.Messaging.Producer;

public class RabbitMQProducer : IMessageProducer
{
    private readonly string _exchange;

    public RabbitMQProducer(IOptions<RabbitMQConfiguration> options)
    {
        _exchange = options.Value.Exchange ?? throw new ArgumentNullException(nameof(RabbitMQConfiguration.Exchange));
    }

    public async Task SendMessageAsync<T>(T message, CancellationToken cancellationToken) where T : class
    {
        var routingKey = "";
        var @event = JsonSerializer.SerializeToUtf8Bytes(message);
        ConnectionFactory factory = new ConnectionFactory();
        factory.UserName = "username";
        factory.Password = "s3Kre7";
        var endpoints = new System.Collections.Generic.List<AmqpTcpEndpoint> {
          new AmqpTcpEndpoint("hostname"),
          new AmqpTcpEndpoint("localhost")
        };
        await using var conn = await factory.CreateConnectionAsync(endpoints, cancellationToken);
        await using var channel = await conn.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.BasicPublishAsync(exchange: _exchange, routingKey: routingKey, true, body: @event);
        throw new NotImplementedException();
    }
}
