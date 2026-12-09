using VaImports.Api.DTOs.Cupons;

namespace VaImports.Api.Services;

public interface ICupomService
{
    Task<List<CupomResponseDto>> ListarAsync();

    Task<CupomResponseDto?> ObterPorIdAsync(int id);

    Task<CupomResponseDto> CriarAsync(CriarCupomRequestDto dto);

    Task<bool> AtualizarAsync(int id, CriarCupomRequestDto dto);

    Task<bool> AlterarStatusAsync(int id, bool ativo);

    Task<ValidarCupomResponseDto> ValidarParaClienteAsync(
        int clienteId,
        string codigo);

    Task<ValidarCupomResponseDto> ValidarParaDemonstracaoAsync(
        string codigo,
        List<ItemCupomDemonstracaoDto> itens);}