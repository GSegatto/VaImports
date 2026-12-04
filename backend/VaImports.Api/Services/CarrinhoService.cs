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

        if (produto is null || !produto.Ativo)
        {
            return null;
        }

        var variantesAtivas = produto.Variantes
            .Where(v => v.Ativo)
            .ToList();

        VarianteProduto? variante = null;
        decimal precoUnitario;
        int estoqueDisponivel;

        if (variantesAtivas.Count > 0)
        {
            if (!dto.VarianteProdutoId.HasValue)
            {
                return null;
            }

            variante = variantesAtivas.FirstOrDefault(
                v => v.Id == dto.VarianteProdutoId.Value
            );

            if (variante is null)
            {
                return null;
            }

            precoUnitario = variante.Preco;
            estoqueDisponivel = variante.Estoque;
        }
        else
        {
            if (dto.VarianteProdutoId.HasValue)
            {
                return null;
            }

            precoUnitario = produto.Preco;
            estoqueDisponivel = produto.Estoque;
        }

        if (dto.Quantidade <= 0 ||
            dto.Quantidade > estoqueDisponivel)
        {
            return null;
        }

        var carrinho = await ObterOuCriarCarrinhoAsync(clienteId);

        var itemExistente = carrinho.Itens.FirstOrDefault(i =>
            i.ProdutoId == dto.ProdutoId &&
            i.VarianteProdutoId == dto.VarianteProdutoId
        );

        if (itemExistente is not null)
        {
            var novaQuantidade =
                itemExistente.Quantidade + dto.Quantidade;

            if (novaQuantidade > estoqueDisponivel)
            {
                return null;
            }

            itemExistente.Quantidade = novaQuantidade;
            itemExistente.PrecoUnitario = precoUnitario;
            itemExistente.DataModificacao = DateTime.UtcNow;
        }
        else
        {
            carrinho.Itens.Add(new ItemCarrinho
            {
                ProdutoId = produto.Id,
                Produto = produto,
                VarianteProdutoId = variante?.Id,
                VarianteProduto = variante,
                Quantidade = dto.Quantidade,
                PrecoUnitario = precoUnitario,
                DataCriacao = DateTime.UtcNow
            });
        }

        carrinho.DataModificacao = DateTime.UtcNow;

        await _carrinhoRepository.SalvarAlteracoesAsync();

        var carrinhoAtualizado =
            await _carrinhoRepository.ObterPorIdAsync(carrinho.Id);

        return carrinhoAtualizado is null
            ? null
            : MapearCarrinho(carrinhoAtualizado);
    }

    public async Task<CarrinhoResponseDto?> AtualizarQuantidadeAsync(
        int clienteId,
        int itemId,
        int quantidade)
    {
        if (quantidade <= 0)
        {
            return null;
        }

        var carrinho =
            await _carrinhoRepository.ObterPorClienteIdAsync(clienteId);

        if (carrinho is null)
        {
            return null;
        }

        var item = carrinho.Itens.FirstOrDefault(
            i => i.Id == itemId
        );

        if (item is null)
        {
            return null;
        }

        var produto = await _produtoRepository.ObterPorIdAsync(
            item.ProdutoId
        );

        if (produto is null || !produto.Ativo)
        {
            return null;
        }

        decimal precoUnitario;
        int estoqueDisponivel;

        if (item.VarianteProdutoId.HasValue)
        {
            var variante = produto.Variantes.FirstOrDefault(
                v => v.Id == item.VarianteProdutoId.Value &&
                     v.Ativo
            );

            if (variante is null)
            {
                return null;
            }

            precoUnitario = variante.Preco;
            estoqueDisponivel = variante.Estoque;
        }
        else
        {
            var possuiVariantesAtivas = produto.Variantes.Any(
                v => v.Ativo
            );

            if (possuiVariantesAtivas)
            {
                return null;
            }

            precoUnitario = produto.Preco;
            estoqueDisponivel = produto.Estoque;
        }

        if (quantidade > estoqueDisponivel)
        {
            return null;
        }

        item.Quantidade = quantidade;
        item.PrecoUnitario = precoUnitario;
        item.DataModificacao = DateTime.UtcNow;

        carrinho.DataModificacao = DateTime.UtcNow;

        await _carrinhoRepository.SalvarAlteracoesAsync();

        var carrinhoAtualizado =
            await _carrinhoRepository.ObterPorIdAsync(carrinho.Id);

        return carrinhoAtualizado is null
            ? null
            : MapearCarrinho(carrinhoAtualizado);
    }

    public async Task<bool> RemoverItemAsync(
        int clienteId,
        int itemId)
    {
        var carrinho =
            await _carrinhoRepository.ObterPorClienteIdAsync(clienteId);

        if (carrinho is null)
        {
            return false;
        }

        var item = carrinho.Itens.FirstOrDefault(
            i => i.Id == itemId
        );

        if (item is null)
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

        if (carrinho is not null)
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

    private static CarrinhoResponseDto MapearCarrinho(
        Carrinho carrinho)
    {
        var itens = carrinho.Itens
            .Select(item => new ItemCarrinhoResponseDto
            {
                Id = item.Id,
                ProdutoId = item.ProdutoId,
                VarianteProdutoId = item.VarianteProdutoId,
                NomeVariante = item.VarianteProduto?.Nome,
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
