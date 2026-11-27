
using VaImports.Api.DTOs;

namespace VaImports.Api.Services;

public interface IProdutoService
{
    Task<List<ProdutoResponseDto>> ListarAsync();

    Task<List<ProdutoResponseDto>> FiltrarAsync(
        string? nome,
        int? categoriaId,
        decimal? precoMinimo,
        decimal? precoMaximo);

    Task<ProdutoResponseDto?> ObterPorIdAsync(int id);

    Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto dto);

    Task<ProdutoResponseDto?> AtualizarAsync(int id, ProdutoRequestDto dto);

    Task<bool> RemoverAsync(int id);
}
