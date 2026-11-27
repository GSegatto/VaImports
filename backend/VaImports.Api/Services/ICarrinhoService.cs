using VaImports.Api.DTOs.Carrinho;

namespace VaImports.Api.Services;

public interface ICarrinhoService
{
    Task<CarrinhoResponseDto> ObterAsync(int clienteId);

    Task<CarrinhoResponseDto?> AdicionarItemAsync(
        int clienteId,
        AdicionarItemCarrinhoRequestDto dto);

    Task<bool> RemoverItemAsync(int clienteId, int itemId);
}