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

        return produtos.Select(produto => MapearParaResponse(produto)).ToList();
    }

    public async Task<List<ProdutoResponseDto>> FiltrarAsync(
        string? nome,
        int? categoriaId,
        decimal? precoMinimo,
        decimal? precoMaximo)
    {
        if (precoMinimo.HasValue && precoMinimo.Value < 0)
            throw new ArgumentException("O preço mínimo não pode ser negativo.");

        if (precoMaximo.HasValue && precoMaximo.Value < 0)
            throw new ArgumentException("O preço máximo não pode ser negativo.");

        if (precoMinimo.HasValue &&
            precoMaximo.HasValue &&
            precoMinimo.Value > precoMaximo.Value)
        {
            throw new ArgumentException(
                "O preço mínimo não pode ser maior que o preço máximo.");
        }

        if (categoriaId.HasValue && categoriaId.Value <= 0)
            throw new ArgumentException("Informe uma categoria válida.");

        var produtos = await _repository.FiltrarAsync(
            nome?.Trim(),
            categoriaId,
            precoMinimo,
            precoMaximo);

        return produtos.Select(produto => MapearParaResponse(produto)).ToList();
    }

    public async Task<ProdutoResponseDto?> ObterPorIdAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id);

        return produto is null ? null : MapearParaResponse(produto);
    }

    public async Task<ProdutoResponseDto> CriarAsync(
        ProdutoRequestDto dto)
    {
        var nomeExiste = await _repository.ExisteNomeAsync(dto.Nome);

        if (nomeExiste)
            throw new ArgumentException("Já existe um produto com esse nome.");

        ValidarVariantes(dto.Variantes);
        ValidarImagens(dto.Imagens);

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
            Destaque = dto.Destaque,
            DataCriacao = DateTime.UtcNow,
            CategoriaId = categoria.Id
        };

        if (dto.Variantes is not null)
        {
            foreach (var varianteDto in dto.Variantes)
                produto.Variantes.Add(CriarVariante(varianteDto));

            SincronizarPrecoEEstoque(produto);
        }

        if (dto.Imagens is not null)
            SincronizarImagens(produto, dto.Imagens);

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
            return null;

        var nomeExiste = await _repository.ExisteNomeAsync(dto.Nome, id);

        if (nomeExiste)
            throw new ArgumentException(
                "Já existe outro produto com esse nome.");

        ValidarVariantes(dto.Variantes);
        ValidarImagens(dto.Imagens);

        if (dto.Variantes is not null)
            SincronizarVariantes(produto, dto.Variantes);

        if (dto.Imagens is not null)
            SincronizarImagens(produto, dto.Imagens);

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
        produto.Destaque = dto.Destaque;
        produto.CategoriaId = categoria.Id;

        SincronizarPrecoEEstoque(produto);

        produto.DataModificacao = DateTime.UtcNow;

        await _repository.AtualizarAsync(produto);

        return MapearParaResponse(produto, categoria.Nome);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id);

        if (produto is null)
            return false;

        await _repository.RemoverAsync(produto);

        return true;
    }

    private static void ValidarImagens(
        List<ImagemProdutoDto>? imagens)
    {
        if (imagens is null)
            return;

        if (imagens.Count > 10)
            throw new ArgumentException(
                "O produto pode ter no máximo 10 imagens complementares.");

        var ids = imagens
            .Where(i => i.Id.HasValue)
            .Select(i => i.Id!.Value)
            .ToList();

        if (ids.Any(id => id <= 0) ||
            ids.Count != ids.Distinct().Count())
        {
            throw new ArgumentException(
                "Os identificadores das imagens são inválidos ou duplicados.");
        }

        foreach (var imagem in imagens)
        {
            if (string.IsNullOrWhiteSpace(imagem.ImagemUrl) ||
                imagem.ImagemUrl.Length > 2048)
            {
                throw new ArgumentException(
                    "Informe uma URL válida para cada imagem.");
            }

            if (!Uri.TryCreate(
                    imagem.ImagemUrl,
                    UriKind.Absolute,
                    out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException(
                    "As imagens devem utilizar URLs HTTP ou HTTPS.");
            }

            if (imagem.Ordem < 0)
                throw new ArgumentException(
                    "A ordem das imagens não pode ser negativa.");
        }
    }

    private static void SincronizarImagens(
        Produto produto,
        List<ImagemProdutoDto> imagensDto)
    {
        var imagensExistentes = produto.Imagens.ToList();

        foreach (var imagemDto in imagensDto)
        {
            ImagemProduto? imagem;

            if (imagemDto.Id.HasValue)
            {
                imagem = imagensExistentes.FirstOrDefault(
                    i => i.Id == imagemDto.Id.Value);

                if (imagem is null)
                {
                    throw new ArgumentException(
                        $"A imagem de ID {imagemDto.Id} não pertence a este produto.");
                }

                imagem.ImagemUrl = imagemDto.ImagemUrl.Trim();
                imagem.Ordem = imagemDto.Ordem;
            }
            else
            {
                produto.Imagens.Add(new ImagemProduto
                {
                    ImagemUrl = imagemDto.ImagemUrl.Trim(),
                    Ordem = imagemDto.Ordem,
                    DataCriacao = DateTime.UtcNow
                });
            }
        }

        var idsRecebidos = imagensDto
            .Where(i => i.Id.HasValue)
            .Select(i => i.Id!.Value)
            .ToHashSet();

        foreach (var imagemExistente in imagensExistentes)
        {
            if (!idsRecebidos.Contains(imagemExistente.Id))
                produto.Imagens.Remove(imagemExistente);
        }
    }

    private static void ValidarVariantes(
        List<VarianteProdutoDto>? variantes)
    {
        if (variantes is null)
            return;

        var nomes = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var variante in variantes)
        {
            var nome = variante.Nome?.Trim();

            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException(
                    "Informe o nome de todas as variantes.");

            if (nome.Length > 50)
                throw new ArgumentException(
                    "O nome da variante deve ter no máximo 50 caracteres.");

            if (!nomes.Add(nome))
                throw new ArgumentException(
                    $"A variante '{nome}' está duplicada.");

            if (variante.Preco <= 0)
                throw new ArgumentException(
                    $"O preço da variante '{nome}' deve ser maior que zero.");

            if (variante.Estoque < 0)
                throw new ArgumentException(
                    $"O estoque da variante '{nome}' não pode ser negativo.");

            if (variante.Id.HasValue && variante.Id.Value <= 0)
                throw new ArgumentException(
                    "O identificador da variante é inválido.");
        }

        var ids = variantes
            .Where(v => v.Id.HasValue)
            .Select(v => v.Id!.Value)
            .ToList();

        if (ids.Count != ids.Distinct().Count())
            throw new ArgumentException(
                "Uma mesma variante foi enviada mais de uma vez.");
    }

    private static VarianteProduto CriarVariante(
        VarianteProdutoDto dto)
    {
        return new VarianteProduto
        {
            Nome = dto.Nome.Trim(),
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Ativo = dto.Ativo,
            DataCriacao = DateTime.UtcNow
        };
    }

    private static void SincronizarVariantes(
        Produto produto,
        List<VarianteProdutoDto> variantesDto)
    {
        var variantesExistentes = produto.Variantes.ToList();

        foreach (var varianteDto in variantesDto)
        {
            VarianteProduto? variante;

            if (varianteDto.Id.HasValue)
            {
                variante = variantesExistentes.FirstOrDefault(
                    v => v.Id == varianteDto.Id.Value);

                if (variante is null)
                    throw new ArgumentException(
                        $"A variante de ID {varianteDto.Id} não pertence a este produto.");
            }
            else
            {
                produto.Variantes.Add(CriarVariante(varianteDto));
                continue;
            }

            variante.Nome = varianteDto.Nome.Trim();
            variante.Preco = varianteDto.Preco;
            variante.Estoque = varianteDto.Estoque;
            variante.Ativo = varianteDto.Ativo;
            variante.DataModificacao = DateTime.UtcNow;
        }

        var idsRecebidos = variantesDto
            .Where(v => v.Id.HasValue)
            .Select(v => v.Id!.Value)
            .ToHashSet();

        foreach (var variante in variantesExistentes)
        {
            if (!idsRecebidos.Contains(variante.Id))
            {
                variante.Ativo = false;
                variante.DataModificacao = DateTime.UtcNow;
            }
        }
    }

    private static void SincronizarPrecoEEstoque(Produto produto)
    {
        var variantesAtivas = produto.Variantes
            .Where(v => v.Ativo)
            .ToList();

        if (variantesAtivas.Count == 0)
            return;

        produto.Preco = variantesAtivas.Min(v => v.Preco);
        produto.Estoque = variantesAtivas.Sum(v => v.Estoque);
    }

    private async Task<Categoria> ValidarCategoriaAsync(int categoriaId)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(
            categoriaId);

        if (categoria is null)
            throw new ArgumentException(
                "A categoria informada não existe.");

        if (!categoria.Ativo)
            throw new ArgumentException(
                "A categoria informada está inativa.");

        return categoria;
    }

    private static ProdutoResponseDto MapearParaResponse(
        Produto produto,
        string? categoriaNome = null)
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
            Destaque = produto.Destaque,
            DataCriacao = produto.DataCriacao,
            DataModificacao = produto.DataModificacao,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = categoriaNome ?? produto.Categoria?.Nome ?? string.Empty,

            Variantes = produto.Variantes
                .Select(v => new VarianteProdutoDto
                {
                    Id = v.Id,
                    Nome = v.Nome,
                    Preco = v.Preco,
                    Estoque = v.Estoque,
                    Ativo = v.Ativo
                })
                .ToList(),

            Imagens = produto.Imagens
                .OrderBy(i => i.Ordem)
                .ThenBy(i => i.Id)
                .Select(i => new ImagemProdutoDto
                {
                    Id = i.Id,
                    ImagemUrl = i.ImagemUrl,
                    Ordem = i.Ordem
                })
                .ToList()
        };
    }
}
