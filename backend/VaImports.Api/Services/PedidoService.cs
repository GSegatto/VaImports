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
    private readonly IProdutoRepository _produtoRepository;
    private readonly AppDbContext _context;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarrinhoRepository carrinhoRepository,
        IEnderecoRepository enderecoRepository,
        ICupomRepository cupomRepository,
        IProdutoRepository produtoRepository,
        AppDbContext context)
    {
        _pedidoRepository = pedidoRepository;
        _carrinhoRepository = carrinhoRepository;
        _enderecoRepository = enderecoRepository;
        _cupomRepository = cupomRepository;
        _produtoRepository = produtoRepository;
        _context = context;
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

        if (pedido is null ||
            pedido.ClienteId != clienteId)
        {
            return null;
        }

        return MapearParaResponse(pedido);
    }

    public async Task<PedidoResponseDto?> CriarAsync(
        int clienteId,
        CriarPedidoRequestDto dto)
    {
        var endereco =
            await _enderecoRepository.ObterPorIdAsync(dto.EnderecoId);

        if (endereco is null ||
            endereco.ClienteId != clienteId)
        {
            return null;
        }

        var carrinho =
            await _carrinhoRepository.ObterPorClienteIdAsync(clienteId);

        if (carrinho is null ||
            !carrinho.Itens.Any())
        {
            return null;
        }

        foreach (var item in carrinho.Itens)
        {
            if (!item.Produto.Ativo ||
                item.Produto.Estoque < item.Quantidade)
            {
                return null;
            }
        }

        await using var transacao =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var dataAtual = DateTime.UtcNow;

            var subtotal = carrinho.Itens.Sum(
                item =>
                    item.PrecoUnitario *
                    item.Quantidade);

            const decimal frete = 0m;

            Cupom? cupom = null;
            decimal desconto = 0m;

            if (!string.IsNullOrWhiteSpace(dto.CodigoCupom))
            {
                var codigoCupom =
                    dto.CodigoCupom
                        .Trim()
                        .ToUpperInvariant();

                cupom =
                    await _cupomRepository
                        .ObterPorCodigoAsync(codigoCupom);

                if (cupom is null ||
                    !cupom.Ativo)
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
                    cupom.Utilizacoes >=
                    cupom.LimiteUtilizacoes.Value)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                if (cupom.ValorMinimoPedido.HasValue &&
                    subtotal <
                    cupom.ValorMinimoPedido.Value)
                {
                    await transacao.RollbackAsync();
                    return null;
                }

                if (cupom.TipoDesconto == "Percentual")
                {
                    desconto =
                        subtotal *
                        cupom.ValorDesconto /
                        100m;
                }
                else if (cupom.TipoDesconto == "ValorFixo")
                {
                    desconto =
                        cupom.ValorDesconto;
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

                var cupomUtilizado =
                    await _cupomRepository.RegistrarUtilizacaoAsync(cupom.Id);

                if (!cupomUtilizado)
                {
                    await transacao.RollbackAsync();
                    return null;
                }
            }

            // Baixa condicional do estoque.
            //
            // Se outro pedido consumir o estoque
            // antes desta operação, o método retorna
            // false e toda a transação será desfeita.
            foreach (var item in carrinho.Itens)
            {
                var estoqueBaixado =
                    await _produtoRepository.BaixarEstoqueAsync(
                        item.ProdutoId,
                        item.Quantidade);

                if (!estoqueBaixado)
                {
                    await transacao.RollbackAsync();
                    return null;
                }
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
                    subtotal -
                    desconto +
                    frete,
                    2,
                    MidpointRounding.AwayFromZero),

                Status = "Pendente",
                DataCriacao = dataAtual,

                Itens = carrinho.Itens
                    .Select(item => new ItemPedido
                    {
                        ProdutoId = item.ProdutoId,
                        NomeProduto = item.Produto.Nome,
                        ImagemUrl = item.Produto.ImagemUrl,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = item.PrecoUnitario,
                        Subtotal =
                            item.PrecoUnitario *
                            item.Quantidade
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

            Status = pedido.Status,
            DataCriacao = pedido.DataCriacao,
            DataModificacao = pedido.DataModificacao
        };
    }
}