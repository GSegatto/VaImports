
using VaImports.Api.DTOs;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProdutoService(
        IProdutoRepository repository,
        ICategoriaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<ProdutoResponseDto>> ListarAsync()
    {
        var produtos = await _repository.ListarAsync();

        return produtos
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<List<ProdutoResponseDto>> FiltrarAsync(
        string? nome,
        int? categoriaId,
        decimal? precoMinimo,
        decimal? precoMaximo)
    {
        if (precoMinimo.HasValue && precoMinimo.Value < 0)
        {
            throw new ArgumentException(
                "O preço mínimo não pode ser negativo.");
        }

        if (precoMaximo.HasValue && precoMaximo.Value < 0)
        {
            throw new ArgumentException(
                "O preço máximo não pode ser negativo.");
        }

        if (precoMinimo.HasValue &&
            precoMaximo.HasValue &&
            precoMinimo.Value > precoMaximo.Value)
        {
            throw new ArgumentException(
                "O preço mínimo não pode ser maior que o preço máximo.");
        }

        if (categoriaId.HasValue && categoriaId.Value <= 0)
        {
            throw new ArgumentException(
                "Informe uma categoria válida.");
        }

        var produtos = await _repository.FiltrarAsync(
            nome?.Trim(),
            categoriaId,
            precoMinimo,
            precoMaximo
        );

        return produtos
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<ProdutoResponseDto?> ObterPorIdAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id);

        if (produto is null)
        {
            return null;
        }

        return MapearParaResponse(produto);
    }

    public async Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto dto)
    {
        var nomeExiste = await _repository.ExisteNomeAsync(dto.Nome);

        if (nomeExiste)
        {
            throw new ArgumentException(
                "Já existe um produto com esse nome.");
        }

        var categoria = await ValidarCategoriaAsync(dto.CategoriaId);

        var produto = new Produto
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Peso = dto.Peso,
            Altura = dto.Altura,
            Largura = dto.Largura,
            Comprimento = dto.Comprimento,
            ImagemUrl = dto.ImagemUrl,
            Ativo = dto.Ativo,
            DataCriacao = DateTime.UtcNow,
            CategoriaId = categoria.Id
        };

        var produtoCriado = await _repository.AdicionarAsync(produto);

        produtoCriado.Categoria = categoria;

        return MapearParaResponse(produtoCriado);
    }

    public async Task<ProdutoResponseDto?> AtualizarAsync(
        int id,
        ProdutoRequestDto dto)
    {
        var produto = await _repository.ObterPorIdAsync(id);

        if (produto is null)
        {
            return null;
        }

        var nomeExiste = await _repository.ExisteNomeAsync(
            dto.Nome,
            id
        );

        if (nomeExiste)
        {
            throw new ArgumentException(
                "Já existe outro produto com esse nome.");
        }

        var categoria = await ValidarCategoriaAsync(dto.CategoriaId);

        produto.Nome = dto.Nome.Trim();
        produto.Descricao = dto.Descricao;
        produto.Preco = dto.Preco;
        produto.Estoque = dto.Estoque;
        produto.Peso = dto.Peso;
        produto.Altura = dto.Altura;
        produto.Largura = dto.Largura;
        produto.Comprimento = dto.Comprimento;
        produto.ImagemUrl = dto.ImagemUrl;
        produto.Ativo = dto.Ativo;
        produto.CategoriaId = categoria.Id;
        produto.Categoria = categoria;
        produto.DataModificacao = DateTime.UtcNow;

        await _repository.AtualizarAsync(produto);

        return MapearParaResponse(produto);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id);

        if (produto is null)
        {
            return false;
        }

        await _repository.RemoverAsync(produto);

        return true;
    }

    private async Task<Categoria> ValidarCategoriaAsync(int categoriaId)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(categoriaId);

        if (categoria is null)
        {
            throw new ArgumentException(
                "A categoria informada não existe.");
        }

        if (!categoria.Ativo)
        {
            throw new ArgumentException(
                "A categoria informada está inativa.");
        }

        return categoria;
    }

    private static ProdutoResponseDto MapearParaResponse(Produto produto)
    {
        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Peso = produto.Peso,
            Altura = produto.Altura,
            Largura = produto.Largura,
            Comprimento = produto.Comprimento,
            ImagemUrl = produto.ImagemUrl,
            Ativo = produto.Ativo,
            DataCriacao = produto.DataCriacao,
            DataModificacao = produto.DataModificacao,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria.Nome
        };
    }
}
