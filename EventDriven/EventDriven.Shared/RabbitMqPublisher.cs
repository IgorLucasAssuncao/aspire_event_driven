using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace EventDriven.Shared
{

    public interface IRabbitMqPublisher
    {
        Task PublicarEvento<T>(TipoEvento tipoEvento, string correlationId, string queue, T data);
    }

    public class RabbitMqPublisher : IRabbitMqPublisher
    {
        private readonly IConnection RabbitMqConnection;

        public RabbitMqPublisher(IConnection rabbitMqConnection)
        {
            RabbitMqConnection = rabbitMqConnection;
        }
        
        public async Task PublicarEvento<T>(
        TipoEvento tipoEvento,
        string correlationId,
        string queue,
        T data)
        {
            using var channel = await RabbitMqConnection.CreateChannelAsync();

            var @event = new EventModel<T>
            {
                TipoEvento = tipoEvento,
                CorrelationId = correlationId,
                Data = data
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: queue,
                mandatory: true,
                body: body);
        }
    }
}
