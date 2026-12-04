using VaImports.Api.DTOs.Pagamentos;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class PagamentoService : IPagamentoService
{
    private readonly IPagamentoRepository _pagamentoRepository;
    private readonly IPedidoRepository _pedidoRepository;

    public PagamentoService(
        IPagamentoRepository pagamentoRepository,
        IPedidoRepository pedidoRepository)
    {
        _pagamentoRepository = pagamentoRepository;
        _pedidoRepository = pedidoRepository;
    }

    public async Task<PagamentoResponseDto?> CriarAsync(
        int clienteId,
        int pedidoId,
        CriarPagamentoRequestDto dto)
    {
        var pedido = await _pedidoRepository
            .ObterPorIdParaAtualizacaoAsync(pedidoId);

        if (pedido is null || pedido.ClienteId != clienteId)
            return null;

        if (pedido.Status != PedidoStatus.Pendente)
            return null;

        var pagamentoExistente = await _pagamentoRepository
            .ObterPorPedidoIdAsync(pedidoId);

        if (pagamentoExistente is not null)
            return null;

        var metodo = dto.Metodo.Trim();

        if (!metodo.Equals("Pix", StringComparison.OrdinalIgnoreCase) &&
            !metodo.Equals("Cartao", StringComparison.OrdinalIgnoreCase))
            return null;

        var dataAtual = DateTime.UtcNow;

        var pagamento = new Pagamento
        {
            PedidoId = pedidoId,
            Metodo = metodo.Equals(
                "Pix",
                StringComparison.OrdinalIgnoreCase)
                ? "Pix"
                : "Cartao",
            Valor = pedido.Total,
            Status = "Aprovado",
            CodigoTransacao = $"SIM-{Guid.NewGuid():N}",
            DataCriacao = dataAtual
        };

        pedido.Status = PedidoStatus.Pago;
        pedido.DataModificacao = dataAtual;

        await _pagamentoRepository.AdicionarAsync(pagamento);
        await _pedidoRepository.SalvarAlteracoesAsync();

        return MapearParaResponse(pagamento);
    }

    public async Task<PagamentoResponseDto?> ObterPorPedidoIdAsync(
        int clienteId,
        int pedidoId)
    {
        var pedido = await _pedidoRepository
            .ObterPorIdAsync(pedidoId);

        if (pedido is null || pedido.ClienteId != clienteId)
            return null;

        var pagamento = await _pagamentoRepository
            .ObterPorPedidoIdAsync(pedidoId);

        if (pagamento is null)
            return null;

        return MapearParaResponse(pagamento);
    }

    private static PagamentoResponseDto MapearParaResponse(
        Pagamento pagamento)
    {
        return new PagamentoResponseDto
        {
            Id = pagamento.Id,
            PedidoId = pagamento.PedidoId,
            Metodo = pagamento.Metodo,
            Valor = pagamento.Valor,
            Status = pagamento.Status,
            CodigoTransacao = pagamento.CodigoTransacao,
            DataCriacao = pagamento.DataCriacao,
            DataModificacao = pagamento.DataModificacao
        };
    }
}