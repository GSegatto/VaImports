using VaImports.Api.DTOs.Carrinho;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class CarrinhoService : ICarrinhoService
{
    private readonly ICarrinhoRepository _carrinhoRepository;
    private readonly IProdutoRepository _produtoRepository;

    public CarrinhoService(
        ICarrinhoRepository carrinhoRepository,
        IProdutoRepository produtoRepository)
    {
        _carrinhoRepository = carrinhoRepository;
        _produtoRepository = produtoRepository;
    }

    public async Task<CarrinhoResponseDto> ObterAsync(int clienteId)
    {
        var carrinho = await ObterOuCriarCarrinhoAsync(clienteId);

        return MapearCarrinho(carrinho);
    }

    public async Task<CarrinhoResponseDto?> AdicionarItemAsync(
        int clienteId,
        AdicionarItemCarrinhoRequestDto dto)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(dto.ProdutoId);

        if (produto == null || !produto.Ativo)
        {
            return null;
        }

        if (dto.Quantidade > produto.Estoque)
        {
            return null;
        }

        var carrinho = await ObterOuCriarCarrinhoAsync(clienteId);

        var itemExistente = carrinho.Itens
            .FirstOrDefault(i => i.ProdutoId == dto.ProdutoId);

        if (itemExistente != null)
        {
            var novaQuantidade =
                itemExistente.Quantidade + dto.Quantidade;

            if (novaQuantidade > produto.Estoque)
            {
                return null;
            }

            itemExistente.Quantidade = novaQuantidade;
            itemExistente.DataModificacao = DateTime.UtcNow;
        }
        else
        {
            carrinho.Itens.Add(new ItemCarrinho
            {
                ProdutoId = produto.Id,
                Produto = produto,
                Quantidade = dto.Quantidade,
                PrecoUnitario = produto.Preco,
                DataCriacao = DateTime.UtcNow
            });
        }

        carrinho.DataModificacao = DateTime.UtcNow;

        await _carrinhoRepository.SalvarAlteracoesAsync();

        var carrinhoAtualizado =
            await _carrinhoRepository.ObterPorIdAsync(carrinho.Id);

        return carrinhoAtualizado == null
            ? null
            : MapearCarrinho(carrinhoAtualizado);
    }

    public async Task<bool> RemoverItemAsync(
        int clienteId,
        int itemId)
    {
        var carrinho =
            await _carrinhoRepository.ObterPorClienteIdAsync(clienteId);

        if (carrinho == null)
        {
            return false;
        }

        var item = carrinho.Itens
            .FirstOrDefault(i => i.Id == itemId);

        if (item == null)
        {
            return false;
        }

        carrinho.Itens.Remove(item);

        carrinho.DataModificacao = DateTime.UtcNow;

        await _carrinhoRepository.SalvarAlteracoesAsync();

        return true;
    }

    private async Task<Carrinho> ObterOuCriarCarrinhoAsync(
        int clienteId)
    {
        var carrinho =
            await _carrinhoRepository.ObterPorClienteIdAsync(clienteId);

        if (carrinho != null)
        {
            return carrinho;
        }

        carrinho = new Carrinho
        {
            ClienteId = clienteId,
            DataCriacao = DateTime.UtcNow
        };

        await _carrinhoRepository.AdicionarAsync(carrinho);
        await _carrinhoRepository.SalvarAlteracoesAsync();

        return carrinho;
    }

    private CarrinhoResponseDto MapearCarrinho(Carrinho carrinho)
    {
        var itens = carrinho.Itens
            .Select(item => new ItemCarrinhoResponseDto
            {
                Id = item.Id,
                ProdutoId = item.ProdutoId,
                NomeProduto = item.Produto.Nome,
                ImagemUrl = item.Produto.ImagemUrl,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario,
                Subtotal = item.PrecoUnitario * item.Quantidade
            })
            .ToList();

        return new CarrinhoResponseDto
        {
            Id = carrinho.Id,
            ClienteId = carrinho.ClienteId,
            Itens = itens,
            Total = itens.Sum(item => item.Subtotal)
        };
    }
}