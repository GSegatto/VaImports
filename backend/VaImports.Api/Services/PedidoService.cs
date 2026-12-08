using VaImports.Api.DTOs.Pedidos;
using VaImports.Api.Models;
using VaImports.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;

namespace VaImports.Api.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICarrinhoRepository _carrinhoRepository;
    private readonly IEnderecoRepository _enderecoRepository;
    private readonly ICupomRepository _cupomRepository;
    private readonly AppDbContext _context;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarrinhoRepository carrinhoRepository,
        IEnderecoRepository enderecoRepository,
        ICupomRepository cupomRepository,
        AppDbContext context)
    {
        _pedidoRepository = pedidoRepository;
        _carrinhoRepository = carrinhoRepository;
        _enderecoRepository = enderecoRepository;
        _cupomRepository = cupomRepository;
        _context = context;
    }

    public async Task<List<PedidoAdminResponseDto>> ListarTodosParaAdminAsync()
    {
        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Cliente)
                .ThenInclude(c => c.Usuario)
            .Include(p => p.Itens)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();

        return pedidos.Select(p => new PedidoAdminResponseDto
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            NomeCliente = p.Cliente?.Usuario?.Nome ?? "Cliente",
            EmailCliente = p.Cliente?.Usuario?.Email ?? string.Empty,
            Status = p.Status.ToString(),
            Subtotal = p.Subtotal,
            Desconto = p.Desconto,
            Frete = p.Frete,
            Total = p.Total,
            CodigoCupom = p.CodigoCupom,
            QuantidadeItens = p.Itens.Sum(i => i.Quantidade),
            DataCriacao = p.DataCriacao,
            DataModificacao = p.DataModificacao
        }).ToList();
    }

    public async Task<PedidoResponseDto?> AtualizarStatusAsync(
        int pedidoId,
        PedidoStatus novoStatus)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        try
        {
            var pedido = await _pedidoRepository
                .ObterPorIdParaAtualizacaoAsync(pedidoId);

            if (pedido is null)
            {
                await transacao.RollbackAsync();
                return null;
            }

            var transicaoValida = (pedido.Status, novoStatus) switch
            {
                (PedidoStatus.Pendente, PedidoStatus.Cancelado) => true,
                (PedidoStatus.Pago, PedidoStatus.EmSeparacao) => true,
                (PedidoStatus.EmSeparacao, PedidoStatus.Enviado) => true,
                (PedidoStatus.Enviado, PedidoStatus.Entregue) => true,
                _ => false
            };

            if (!transicaoValida)
            {
                await transacao.RollbackAsync();
                return null;
            }

            if (pedido.Status == PedidoStatus.Pendente &&
                novoStatus == PedidoStatus.Cancelado)
            {
                if (pedido.EstoqueBaixado)
                {
                    foreach (var item in pedido.Itens)
                    {
                        if (item.Quantidade <= 0)
                            throw new InvalidOperationException(
                                $"Quantidade inválida no item do pedido {pedido.Id}.");

                        if (item.VarianteProdutoId.HasValue)
                        {
                            var linhas = await _context.VariantesProdutos
                                .Where(v =>
                                    v.Id == item.VarianteProdutoId.Value &&
                                    v.ProdutoId == item.ProdutoId)
                                .ExecuteUpdateAsync(setters =>
                                    setters
                                        .SetProperty(
                                            v => v.Estoque,
                                            v => v.Estoque + item.Quantidade)
                                        .SetProperty(
                                            v => v.DataModificacao,
                                            DateTime.UtcNow));

                            if (linhas != 1)
                                throw new InvalidOperationException(
                                    $"Não foi possível devolver o estoque da variante {item.VarianteProdutoId}.");
                        }
                        else
                        {
                            var linhas = await _context.Produtos
                                .Where(p => p.Id == item.ProdutoId)
                                .ExecuteUpdateAsync(setters =>
                                    setters
                                        .SetProperty(
                                            p => p.Estoque,
                                            p => p.Estoque + item.Quantidade)
                                        .SetProperty(
                                            p => p.DataModificacao,
                                            DateTime.UtcNow));

                            if (linhas != 1)
                                throw new InvalidOperationException(
                                    $"Não foi possível devolver o estoque do produto {item.ProdutoId}.");
                        }
                    }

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

                        var linhas = await _context.Produtos
                            .Where(p => p.Id == produtoId)
                            .ExecuteUpdateAsync(setters =>
                                setters
                                    .SetProperty(p => p.Estoque, estoqueTotal)
                                    .SetProperty(
                                        p => p.DataModificacao,
                                        DateTime.UtcNow));

                        if (linhas != 1)
                            throw new InvalidOperationException(
                                $"Não foi possível sincronizar o estoque do produto {produtoId}.");
                    }

                    pedido.EstoqueBaixado = false;
                }

                if (pedido.CupomUtilizado && pedido.CupomId.HasValue)
                {
                    var liberado = await _cupomRepository
                        .LiberarUtilizacaoAsync(pedido.CupomId.Value);

                    if (!liberado)
                        throw new InvalidOperationException(
                            $"Não foi possível liberar o cupom do pedido {pedido.Id}.");

                    pedido.CupomUtilizado = false;
                }

                var pagamento = await _context.Pagamentos
                    .FirstOrDefaultAsync(p => p.PedidoId == pedido.Id);

                if (pagamento is not null &&
                    pagamento.Status == "Pendente")
                {
                    pagamento.Status = "Cancelado";
                    pagamento.DataModificacao = DateTime.UtcNow;
                }
            }

            pedido.Status = novoStatus;
            pedido.DataModificacao = DateTime.UtcNow;

            await _pedidoRepository.SalvarAlteracoesAsync();
            await transacao.CommitAsync();

            return MapearParaResponse(pedido);
        }
        catch
        {
            await transacao.RollbackAsync();
            throw;
        }
    }
    public async Task<List<PedidoResponseDto>> ListarPorClienteAsync(
        int clienteId)
    {
        var pedidos =
            await _pedidoRepository.ListarPorClienteAsync(clienteId);

        return pedidos
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<PedidoResponseDto?> ObterPorIdAsync(
        int clienteId,
        int pedidoId)
    {
        var pedido =
            await _pedidoRepository.ObterPorIdAsync(pedidoId);

        if (pedido is null || pedido.ClienteId != clienteId)
            return null;

        return MapearParaResponse(pedido);
    }

    public async Task<PedidoResponseDto?> CriarAsync(
        int clienteId,
        CriarPedidoRequestDto dto)
    {
        var endereco =
            await _enderecoRepository.ObterPorIdAsync(dto.EnderecoId);

        if (endereco is null || endereco.ClienteId != clienteId)
            return null;

        var carrinho =
            await _carrinhoRepository.ObterPorClienteIdAsync(clienteId);

        if (carrinho is null || !carrinho.Itens.Any())
            return null;

        // Valida o produto e a variante escolhida.
        foreach (var item in carrinho.Itens)
        {
            if (!item.Produto.Ativo || item.Quantidade <= 0)
                return null;

            if (item.VarianteProdutoId.HasValue)
            {
                var variante = item.VarianteProduto;

                if (variante is null ||
                    !variante.Ativo ||
                    variante.ProdutoId != item.ProdutoId ||
                    variante.Estoque < item.Quantidade)
                {
                    return null;
                }
            }
            else
            {
                var possuiVariantesAtivas =
                    await _context.VariantesProdutos.AnyAsync(v =>
                        v.ProdutoId == item.ProdutoId &&
                        v.Ativo);

                if (possuiVariantesAtivas ||
                    item.Produto.Estoque < item.Quantidade)
                {
                    return null;
                }
            }
        }

        await using var transacao =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var dataAtual = DateTime.UtcNow;

            // Atualiza os preços com os valores atuais do banco.
            foreach (var item in carrinho.Itens)
            {
                item.PrecoUnitario = item.VarianteProdutoId.HasValue
                    ? item.VarianteProduto!.Preco
                    : item.Produto.Preco;
            }

            var subtotal = carrinho.Itens.Sum(
                item => item.PrecoUnitario * item.Quantidade);

            var frete = CalcularFrete(endereco.Estado);

            Cupom? cupom = null;
            decimal desconto = 0m;

            if (!string.IsNullOrWhiteSpace(dto.CodigoCupom))
            {
                var codigoCupom = dto.CodigoCupom
                    .Trim()
                    .ToUpperInvariant();

                cupom = await _cupomRepository
                    .ObterPorCodigoAsync(codigoCupom);

                if (cupom is null || !cupom.Ativo)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                if (dataAtual < cupom.DataInicio ||
                    dataAtual > cupom.DataValidade)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                if (cupom.LimiteUtilizacoes.HasValue &&
                    cupom.Utilizacoes >= cupom.LimiteUtilizacoes.Value)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                if (cupom.ValorMinimoPedido.HasValue &&
                    subtotal < cupom.ValorMinimoPedido.Value)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                if (cupom.TipoDesconto == "Percentual")
                {
                    desconto =
                        subtotal * cupom.ValorDesconto / 100m;
                }
                else if (cupom.TipoDesconto == "ValorFixo")
                {
                    desconto = cupom.ValorDesconto;
                }
                else
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                desconto = Math.Round(
                    Math.Min(desconto, subtotal),
                    2,
                    MidpointRounding.AwayFromZero);


            }

            var pedido = new Pedido
            {
                ClienteId = clienteId,

                CupomId = cupom?.Id,
                CodigoCupom = cupom?.Codigo,

                Cep = endereco.Cep,
                Estado = endereco.Estado,
                Cidade = endereco.Cidade,
                Bairro = endereco.Bairro,
                Rua = endereco.Rua,
                Numero = endereco.Numero,
                Complemento = endereco.Complemento,

                Subtotal = subtotal,
                Desconto = desconto,
                Frete = frete,

                Total = Math.Round(
                    subtotal - desconto + frete,
                    2,
                    MidpointRounding.AwayFromZero),

                Status = PedidoStatus.Pendente,
                DataCriacao = dataAtual,
                DataExpiracao = dataAtual.AddMinutes(20),
                EstoqueBaixado = false,
                CupomUtilizado = false,

                Itens = carrinho.Itens
                    .Select(item => new ItemPedido
                    {
                        ProdutoId = item.ProdutoId,
                        VarianteProdutoId = item.VarianteProdutoId,
                        NomeProduto = item.Produto.Nome,
                        NomeVariante = item.VarianteProduto?.Nome,
                        ImagemUrl = item.Produto.ImagemUrl,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = item.PrecoUnitario,
                        Subtotal =
                            item.PrecoUnitario * item.Quantidade
                    })
                    .ToList()
            };

            carrinho.Itens.Clear();
            carrinho.DataModificacao = dataAtual;

            await _pedidoRepository.AdicionarAsync(pedido);
            await _pedidoRepository.SalvarAlteracoesAsync();

            await transacao.CommitAsync();

            return MapearParaResponse(pedido);
        }
        catch
        {
            await transacao.RollbackAsync();
            throw;
        }
    }

    private static decimal CalcularFrete(string? estado)
    {
        var uf = estado?
            .Trim()
            .ToUpperInvariant();

        return uf switch
        {
            "SP" => 19.90m,

            "RJ" or "MG" or "ES" => 29.90m,

            "PR" or "SC" or "RS" => 34.90m,

            "DF" or "GO" or "MT" or "MS" => 39.90m,

            "BA" or "SE" or "AL" or "PE" or
            "PB" or "RN" or "CE" or "PI" or "MA" => 49.90m,

            "AC" or "AP" or "AM" or "PA" or
            "RO" or "RR" or "TO" => 59.90m,

            _ => 59.90m
        };
    }

    private static PedidoResponseDto MapearParaResponse(
        Pedido pedido)
    {
        return new PedidoResponseDto
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            CodigoCupom = pedido.CodigoCupom,

            Cep = pedido.Cep,
            Estado = pedido.Estado,
            Cidade = pedido.Cidade,
            Bairro = pedido.Bairro,
            Rua = pedido.Rua,
            Numero = pedido.Numero,
            Complemento = pedido.Complemento,

            Itens = pedido.Itens
                .Select(item => new ItemPedidoResponseDto
                {
                    Id = item.Id,
                    ProdutoId = item.ProdutoId,
                    VarianteProdutoId = item.VarianteProdutoId,
                    NomeVariante = item.NomeVariante,
                    NomeProduto = item.NomeProduto,
                    ImagemUrl = item.ImagemUrl,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = item.PrecoUnitario,
                    Subtotal = item.Subtotal
                })
                .ToList(),

            Subtotal = pedido.Subtotal,
            Desconto = pedido.Desconto,
            Frete = pedido.Frete,
            Total = pedido.Total,

            Status = pedido.Status.ToString(),
            DataCriacao = pedido.DataCriacao,
            DataModificacao = pedido.DataModificacao,
            DataExpiracao = pedido.DataExpiracao
        };
    }
}