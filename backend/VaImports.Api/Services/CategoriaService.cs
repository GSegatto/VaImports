
using VaImports.Api.DTOs;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaResponseDto>> ListarAsync()
    {
        var categorias = await _repository.ListarAsync();

        return categorias
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<CategoriaResponseDto?> ObterPorIdAsync(int id)
    {
        var categoria = await _repository.ObterPorIdAsync(id);

        if (categoria is null)
        {
            return null;
        }

        return MapearParaResponse(categoria);
    }

    public async Task<CategoriaResponseDto> CriarAsync(
        CategoriaRequestDto dto)
    {
        var nomeExiste = await _repository.ExisteNomeAsync(dto.Nome);

        if (nomeExiste)
        {
            throw new ArgumentException(
                "Já existe uma categoria com esse nome.");
        }

        var categoria = new Categoria
        {
            Nome = dto.Nome.Trim(),
            Ativo = dto.Ativo,
            DataCriacao = DateTime.UtcNow
        };

        var categoriaCriada = await _repository.AdicionarAsync(categoria);

        return MapearParaResponse(categoriaCriada);
    }

    public async Task<CategoriaResponseDto?> AtualizarAsync(
        int id,
        CategoriaRequestDto dto)
    {
        var categoria = await _repository.ObterPorIdAsync(id);

        if (categoria is null)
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
                "Já existe outra categoria com esse nome.");
        }

        categoria.Nome = dto.Nome.Trim();
        categoria.Ativo = dto.Ativo;
        categoria.DataModificacao = DateTime.UtcNow;

        await _repository.AtualizarAsync(categoria);

        return MapearParaResponse(categoria);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var categoria = await _repository.ObterPorIdAsync(id);

        if (categoria is null)
        {
            return false;
        }

        await _repository.RemoverAsync(categoria);

        return true;
    }

    private static CategoriaResponseDto MapearParaResponse(
        Categoria categoria)
    {
        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Ativo = categoria.Ativo,
            DataCriacao = categoria.DataCriacao,
            DataModificacao = categoria.DataModificacao
        };
    }
}
