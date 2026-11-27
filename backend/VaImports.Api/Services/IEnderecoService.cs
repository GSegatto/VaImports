
using VaImports.Api.DTOs;

namespace VaImports.Api.Services;

public interface IEnderecoService
{
    Task<List<EnderecoResponseDto>> ListarPorClienteAsync(int clienteId);

    Task<EnderecoResponseDto?> ObterPorIdAsync(
        int clienteId,
        int enderecoId);

    Task<EnderecoResponseDto> CriarAsync(
        int clienteId,
        EnderecoRequestDto dto);

    Task<EnderecoResponseDto?> AtualizarAsync(
        int clienteId,
        int enderecoId,
        EnderecoRequestDto dto);

    Task<bool> RemoverAsync(int clienteId, int enderecoId);
}
