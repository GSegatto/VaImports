using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Services;

public class ExpiracaoPedidosHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiracaoPedidosHostedService> _logger;

    public ExpiracaoPedidosHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<ExpiracaoPedidosHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Serviço automático de expiração de pedidos iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                var pedidoService = scope.ServiceProvider
                    .GetRequiredService<IPedidoService>();

                var agora = DateTime.UtcNow;

                var pedidosExpirados = await context.Pedidos
                    .AsNoTracking()
                    .Where(p =>
                        p.Status == PedidoStatus.Pendente &&
                        p.DataExpiracao.HasValue &&
                        p.DataExpiracao.Value <= agora)
                    .Select(p => p.Id)
                    .ToListAsync(stoppingToken);

                foreach (var pedidoId in pedidosExpirados)
                {
                    if (stoppingToken.IsCancellationRequested)
                        break;

                    try
                    {
                        var cancelado = await pedidoService.AtualizarStatusAsync(
                            pedidoId,
                            PedidoStatus.Cancelado);

                        if (cancelado is not null)
                        {
                            _logger.LogInformation(
                                "Pedido {PedidoId} expirado e cancelado automaticamente.",
                                pedidoId);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Erro ao expirar o pedido {PedidoId}.",
                            pedidoId);
                    }
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro durante a verificação de pedidos expirados.");
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(30),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "Serviço automático de expiração de pedidos encerrado.");
    }
}