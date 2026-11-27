using VaImports.Api.DTOs;

namespace VaImports.Api.Services;

public interface ICategoriaService
{
    Task<List<CategoriaResponseDto>> ListarAsync();

    Task<CategoriaResponseDto?> ObterPorIdAsync(int id);

    Task<CategoriaResponseDto> CriarAsync(CategoriaRequestDto dto);

    Task<CategoriaResponseDto?> AtualizarAsync(
        int id,
        CategoriaRequestDto dto);

    Task<bool> RemoverAsync(int id);
}