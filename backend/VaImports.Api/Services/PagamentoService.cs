using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.DTOs.Pagamentos;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class PagamentoService : IPagamentoService
{
    private readonly IPagamentoRepository _pagamentoRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICupomRepository _cupomRepository;
    private readonly AppDbContext _context;

    public PagamentoService(
        IPagamentoRepository pagamentoRepository,
        IPedidoRepository pedidoRepository,
        ICupomRepository cupomRepository,
        AppDbContext context)
    {
        _pagamentoRepository = pagamentoRepository;
        _pedidoRepository = pedidoRepository;
        _cupomRepository = cupomRepository;
        _context = context;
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

        var dataAtual = DateTime.UtcNow;

        if (pedido.Status != PedidoStatus.Pendente ||
            (pedido.DataExpiracao.HasValue &&
             pedido.DataExpiracao.Value <= dataAtual))
        {
            return null;
        }

        var pagamentoExistente = await _pagamentoRepository
            .ObterPorPedidoIdAsync(pedidoId);

        if (pagamentoExistente is not null)
            return null;

        var metodo = dto.Metodo?.Trim();

        if (!string.Equals(
            metodo,
            "Pix",
            StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var pagamento = new Pagamento
        {
            PedidoId = pedidoId,
            Metodo = "Pix",
            Valor = pedido.Total,
            Status = "Pendente",
            CodigoTransacao = $"SIM-{Guid.NewGuid():N}",
            DataCriacao = dataAtual
        };

        await _pagamentoRepository.AdicionarAsync(pagamento);
        await _pagamentoRepository.SalvarAlteracoesAsync();

        return MapearParaResponse(pagamento);
    }

    public async Task<PagamentoResponseDto?> ObterPorPedidoIdAsync(
        int clienteId,
        int pedidoId)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(pedidoId);

        if (pedido is null || pedido.ClienteId != clienteId)
            return null;

        var pagamento = await _pagamentoRepository
            .ObterPorPedidoIdAsync(pedidoId);

        return pagamento is null
            ? null
            : MapearParaResponse(pagamento);
    }

    public async Task<PagamentoResponseDto?> ConfirmarSimulacaoAsync(
        int clienteId,
        int pedidoId)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var transacaoEncerrada = false;

        try
        {
            var pedido = await _pedidoRepository
                .ObterPorIdParaAtualizacaoAsync(pedidoId);

            if (pedido is null || pedido.ClienteId != clienteId)
            {
                await transacao.RollbackAsync();
                return null;
            }

            var pagamento = await _pagamentoRepository
                .ObterPorPedidoIdParaAtualizacaoAsync(pedidoId);

            if (pagamento is null || pagamento.Metodo != "Pix")
            {
                await transacao.RollbackAsync();
                return null;
            }

            if (pagamento.Status == "Aprovado" &&
                pedido.Status == PedidoStatus.Pago)
            {
                await transacao.CommitAsync();
                return MapearParaResponse(pagamento);
            }

            var dataAtual = DateTime.UtcNow;

            if (pagamento.Status != "Pendente" ||
                pedido.Status != PedidoStatus.Pendente)
            {
                await transacao.RollbackAsync();
                return null;
            }

            if (pedido.DataExpiracao.HasValue &&
                pedido.DataExpiracao.Value <= dataAtual)
            {
                await transacao.RollbackAsync();
                return null;
            }

            // O estoque só é baixado neste momento.
            // Pedidos antigos já baixados são preservados pelo indicador.
            if (!pedido.EstoqueBaixado)
            {
                foreach (var item in pedido.Itens)
                {
                    int linhasAfetadas;

                    if (item.VarianteProdutoId.HasValue)
                    {
                        var varianteId = item.VarianteProdutoId.Value;

                        linhasAfetadas = await _context.VariantesProdutos
                            .Where(v =>
                                v.Id == varianteId &&
                                v.ProdutoId == item.ProdutoId &&
                                v.Ativo &&
                                v.Estoque >= item.Quantidade)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(
                                    v => v.Estoque,
                                    v => v.Estoque - item.Quantidade)
                                .SetProperty(
                                    v => v.DataModificacao,
                                    dataAtual));
                    }
                    else
                    {
                        var possuiVariantesAtivas =
                            await _context.VariantesProdutos.AnyAsync(v =>
                                v.ProdutoId == item.ProdutoId &&
                                v.Ativo);

                        if (possuiVariantesAtivas)
                        {
                            await transacao.RollbackAsync();
                            await transacao.DisposeAsync();
                            transacaoEncerrada = true;

                            pedido.Status = PedidoStatus.Cancelado;
                            pedido.EstoqueBaixado = false;
                            pedido.DataModificacao = dataAtual;

                            pagamento.Status = "Cancelado";
                            pagamento.DataModificacao = dataAtual;

                            await _pagamentoRepository.SalvarAlteracoesAsync();

                            return MapearParaResponse(pagamento);
                        }

                        linhasAfetadas = await _context.Produtos
                            .Where(p =>
                                p.Id == item.ProdutoId &&
                                p.Ativo &&
                                p.Estoque >= item.Quantidade)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(
                                    p => p.Estoque,
                                    p => p.Estoque - item.Quantidade)
                                .SetProperty(
                                    p => p.DataModificacao,
                                    dataAtual));
                    }

                    if (linhasAfetadas != 1)
                    {
                        await transacao.RollbackAsync();
                        await transacao.DisposeAsync();
                        transacaoEncerrada = true;

                        pedido.Status = PedidoStatus.Cancelado;
                        pedido.EstoqueBaixado = false;
                        pedido.DataModificacao = dataAtual;

                        pagamento.Status = "Cancelado";
                        pagamento.DataModificacao = dataAtual;

                        await _pagamentoRepository.SalvarAlteracoesAsync();

                        return MapearParaResponse(pagamento);
                    }
                }

                // Mantém o estoque agregado do produto sincronizado
                // com a soma das variantes ativas.
                var produtosComVariantes = pedido.Itens
                    .Where(i => i.VarianteProdutoId.HasValue)
                    .Select(i => i.ProdutoId)
                    .Distinct()
                    .ToList();

                foreach (var produtoId in produtosComVariantes)
                {
                    var estoqueTotal = await _context.VariantesProdutos
                        .Where(v =>
                            v.ProdutoId == produtoId &&
                            v.Ativo)
                        .SumAsync(v => (int?)v.Estoque) ?? 0;

                    await _context.Produtos
                        .Where(p => p.Id == produtoId)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                p => p.Estoque,
                                estoqueTotal)
                            .SetProperty(
                                p => p.DataModificacao,
                                dataAtual));
                }

                pedido.EstoqueBaixado = true;
            }

            // O cupom também só é contabilizado no pagamento aprovado.
            // Pedidos antigos já contabilizados não são contados novamente.
            if (pedido.CupomId.HasValue && !pedido.CupomUtilizado)
            {
                var cupom = await _context.Cupons
                    .FirstOrDefaultAsync(c => c.Id == pedido.CupomId.Value);

                if (cupom is null ||
                    !cupom.Ativo ||
                    dataAtual < cupom.DataInicio ||
                    dataAtual > cupom.DataValidade ||
                    (cupom.ValorMinimoPedido.HasValue &&
                     pedido.Subtotal < cupom.ValorMinimoPedido.Value) ||
                    (cupom.LimiteUtilizacoes.HasValue &&
                     cupom.Utilizacoes >= cupom.LimiteUtilizacoes.Value))
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                var cupomContabilizado =
                    await _cupomRepository.RegistrarUtilizacaoAsync(
                        cupom.Id);

                if (!cupomContabilizado)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                pedido.CupomUtilizado = true;
            }

            pagamento.Status = "Aprovado";
            pagamento.DataModificacao = dataAtual;

            pedido.Status = PedidoStatus.Pago;
            pedido.DataModificacao = dataAtual;

            await _pagamentoRepository.SalvarAlteracoesAsync();
            await transacao.CommitAsync();

            return MapearParaResponse(pagamento);
        }
        catch
        {
            if (!transacaoEncerrada)
                await transacao.RollbackAsync();

            throw;
        }
    }

    private static PagamentoResponseDto MapearParaResponse(
        Pagamento pagamento)
    {
        var pixCopiaECola = pagamento.Metodo == "Pix"
            ? GerarPixSimulado(pagamento)
            : null;

        return new PagamentoResponseDto
        {
            Id = pagamento.Id,
            PedidoId = pagamento.PedidoId,
            Metodo = pagamento.Metodo,
            Valor = pagamento.Valor,
            Status = pagamento.Status,
            CodigoTransacao = pagamento.CodigoTransacao,
            PixCopiaECola = pixCopiaECola,
            DataCriacao = pagamento.DataCriacao,
            DataModificacao = pagamento.DataModificacao
        };
    }

    private static string GerarPixSimulado(Pagamento pagamento)
    {
        var valor = pagamento.Valor.ToString(
            "F2",
            CultureInfo.InvariantCulture);

        return
            $"VAIMPORTS-SIMULACAO|PEDIDO={pagamento.PedidoId}" +
            $"|VALOR={valor}|TRANSACAO={pagamento.CodigoTransacao}";
    }
}