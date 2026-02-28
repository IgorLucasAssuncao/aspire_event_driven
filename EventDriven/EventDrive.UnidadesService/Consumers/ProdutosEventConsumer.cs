using EventDrive.UnidadesService.Data;
using EventDrive.UnidadesService.Models;
using EventDriven.Shared;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace EventDrive.UnidadesService.Consumers;

public class ProdutosEventConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly ILogger<ProdutosEventConsumer> _logger;
    private IChannel? _channel;
    private const string QueueName = "Produtos";
    private readonly IServiceProvider Provider;

    public ProdutosEventConsumer(IConnection connection, ILogger<ProdutosEventConsumer> logger, IServiceProvider serviceProvider)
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
            var @event = JsonSerializer.Deserialize<EventModel<Guid>>(json);

            if (@event == null)
            {
                await _channel!.BasicNackAsync(ea.DeliveryTag, false, false, cancellationToken);
                _logger.LogWarning("Mensagem não desserializada");
                return;
            }

            _logger.LogInformation("Evento recebido: {TipoEvento} - {CorrelationId}", @event.TipoEvento, @event.CorrelationId);

            var unidade = DbContext.Unidades.FirstOrDefault(x => x.IdUnidade == @event.Data);

            if (unidade == null)
                return;

            unidade.Status = UnidadeStatus.Vendida;
           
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
