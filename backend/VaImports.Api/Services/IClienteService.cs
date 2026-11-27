using VaImports.Api.DTOs;
using VaImports.Api.Services;

namespace VaImports.Api.Services;

public interface IClienteService
{
    Task<List<ClienteResponseDto>> ListarAsync();

    Task<ClienteResponseDto?> ObterPorIdAsync(int id);

    Task<ClienteResponseDto?> ObterPorUsuarioIdAsync(
        string usuarioId);

    Task<ClienteResponseDto> CriarAsync(
        ClienteRequestDto dto);

    Task<ClienteResponseDto?> AtualizarAsync(
        int id,
        ClienteRequestDto dto);

    Task<bool> RemoverAsync(int id);
}