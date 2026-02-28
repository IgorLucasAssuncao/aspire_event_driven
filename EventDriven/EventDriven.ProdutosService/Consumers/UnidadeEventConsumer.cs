using EventDrive.UnidadesService.Models;
using EventDriven.ProdutosService.Data;
using EventDriven.Shared;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace EventDriven.ProdutosService.Consumers;

public class UnidadesEventConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly ILogger<UnidadesEventConsumer> _logger;
    private IChannel? _channel;
    private const string QueueName = "Unidades";
    private readonly IServiceProvider Provider;

    public UnidadesEventConsumer(IConnection connection, ILogger<UnidadesEventConsumer> logger, IServiceProvider serviceProvider)
    {
        Provider = serviceProvider;
        _connection = connection;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += (_, ea) => ProcessMessageAsync(ea, stoppingToken);

            await _channel.BasicConsumeAsync(
                queue: QueueName,
                autoAck: false,
                consumerTag: "UnidadesConsumer",
                consumer: consumer,
                cancellationToken: stoppingToken);

            _logger.LogInformation("Consumer iniciado");
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Consumer cancelado");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro no consumer");
            throw;
        }
    }

    private async Task ProcessMessageAsync(BasicDeliverEventArgs ea, CancellationToken cancellationToken)
    {
        try
        {
            var DbContext = Provider.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var @event = JsonSerializer.Deserialize<EventModel<Unidade>>(json);

            if (@event == null)
            {
                await _channel!.BasicNackAsync(ea.DeliveryTag, false, false, cancellationToken);
                _logger.LogWarning("Mensagem não desserializada");
                return;
            }

            _logger.LogInformation("Evento recebido: {TipoEvento} - {CorrelationId}", @event.TipoEvento, @event.CorrelationId);

            if (@event.Data == null)
                return;

            var unidade = await DbContext.Unidades.FirstOrDefaultAsync(x => x.IdUnidade == @event.Data.IdUnidade);

            if (unidade == null)
            {
                var unidadePreco = new UnidadePreco()
                {
                    Nome = @event.Data.Nome,
                    IdUnidade = @event.Data.IdUnidade,
                    Status = UnidadeStatus.NaoPrecificada,
                    Preco = 0m
                };

                DbContext.Unidades.Add(unidadePreco);
            }
            else 
            {
                unidade.Nome = @event.Data.Nome;
                DbContext.Unidades.Update(unidade);
            }

            await DbContext.SaveChangesAsync();
            await _channel!.BasicAckAsync(ea.DeliveryTag, false, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar mensagem");
            await _channel!.BasicNackAsync(ea.DeliveryTag, false, true);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel != null)
        {
            await _channel.CloseAsync(cancellationToken: cancellationToken);
            await _channel.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}
