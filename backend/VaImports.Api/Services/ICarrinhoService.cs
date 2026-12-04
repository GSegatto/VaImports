using VaImports.Api.DTOs.Carrinho;

namespace VaImports.Api.Services;

public interface ICarrinhoService
{
    Task<CarrinhoResponseDto> ObterAsync(int clienteId);

    Task<CarrinhoResponseDto?> AdicionarItemAsync(
        int clienteId,
        AdicionarItemCarrinhoRequestDto dto);

    Task<CarrinhoResponseDto?> AtualizarQuantidadeAsync(
        int clienteId,
        int itemId,
        int quantidade);

    Task<bool> RemoverItemAsync(
        int clienteId,
        int itemId);
}