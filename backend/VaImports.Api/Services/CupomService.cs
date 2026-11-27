using VaImports.Api.DTOs.Cupons;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class CupomService : ICupomService
{
    private readonly ICupomRepository _cupomRepository;

    public CupomService(ICupomRepository cupomRepository)
    {
        _cupomRepository = cupomRepository;
    }

    public async Task<List<CupomResponseDto>> ListarAsync()
    {
        var cupons = await _cupomRepository.ListarAsync();

        return cupons.Select(MapearParaResponse).ToList();
    }

    public async Task<CupomResponseDto?> ObterPorIdAsync(int id)
    {
        var cupom = await _cupomRepository.ObterPorIdAsync(id);

        return cupom is null ? null : MapearParaResponse(cupom);
    }

    public async Task<CupomResponseDto> CriarAsync(CriarCupomRequestDto dto)
    {
        ValidarDados(dto);

        var codigo = dto.Codigo.Trim().ToUpperInvariant();

        var cupomExistente = await _cupomRepository.ObterPorCodigoAsync(codigo);

        if (cupomExistente is not null)
            throw new InvalidOperationException("Já existe um cupom com esse código.");

        var cupom = new Cupom
        {
            Codigo = codigo,
            TipoDesconto = dto.TipoDesconto.Trim(),
            ValorDesconto = dto.ValorDesconto,
            ValorMinimoPedido = dto.ValorMinimoPedido,
            LimiteUtilizacoes = dto.LimiteUtilizacoes,
            Utilizacoes = 0,
            DataInicio = dto.DataInicio,
            DataValidade = dto.DataValidade,
            Ativo = true
        };

        await _cupomRepository.AdicionarAsync(cupom);
        await _cupomRepository.SalvarAlteracoesAsync();

        return MapearParaResponse(cupom);
    }

    public async Task<bool> AtualizarAsync(int id, CriarCupomRequestDto dto)
    {
        ValidarDados(dto);

        var cupom = await _cupomRepository.ObterPorCodigoAsync(
            (await _cupomRepository.ObterPorIdAsync(id))?.Codigo ?? string.Empty);

        if (cupom is null)
            return false;

        var novoCodigo = dto.Codigo.Trim().ToUpperInvariant();

        var cupomComMesmoCodigo = await _cupomRepository.ObterPorCodigoAsync(novoCodigo);

        if (cupomComMesmoCodigo is not null && cupomComMesmoCodigo.Id != id)
            throw new InvalidOperationException("Já existe outro cupom com esse código.");

        cupom.Codigo = novoCodigo;
        cupom.TipoDesconto = dto.TipoDesconto.Trim();
        cupom.ValorDesconto = dto.ValorDesconto;
        cupom.ValorMinimoPedido = dto.ValorMinimoPedido;
        cupom.LimiteUtilizacoes = dto.LimiteUtilizacoes;
        cupom.DataInicio = dto.DataInicio;
        cupom.DataValidade = dto.DataValidade;
        cupom.DataModificacao = DateTime.UtcNow;

        await _cupomRepository.SalvarAlteracoesAsync();

        return true;
    }

    public async Task<bool> AlterarStatusAsync(int id, bool ativo)
    {
        var cupom = await _cupomRepository.ObterPorIdAsync(id);

        if (cupom is null)
            return false;

        // Busca a entidade rastreada para permitir a atualização.
        cupom = await _cupomRepository.ObterPorCodigoAsync(cupom.Codigo);

        if (cupom is null)
            return false;

        cupom.Ativo = ativo;
        cupom.DataModificacao = DateTime.UtcNow;

        await _cupomRepository.SalvarAlteracoesAsync();

        return true;
    }

    private static void ValidarDados(CriarCupomRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Codigo))
            throw new InvalidOperationException("O código do cupom é obrigatório.");

        if (dto.TipoDesconto != "Percentual" &&
            dto.TipoDesconto != "ValorFixo")
        {
            throw new InvalidOperationException(
                "O tipo de desconto deve ser Percentual ou ValorFixo.");
        }

        if (dto.ValorDesconto <= 0)
            throw new InvalidOperationException("O valor do desconto deve ser maior que zero.");

        if (dto.TipoDesconto == "Percentual" && dto.ValorDesconto > 100)
            throw new InvalidOperationException("O desconto percentual não pode ultrapassar 100%.");

        if (dto.ValorMinimoPedido < 0)
            throw new InvalidOperationException("O valor mínimo não pode ser negativo.");

        if (dto.LimiteUtilizacoes <= 0)
            throw new InvalidOperationException("O limite de utilizações deve ser maior que zero.");

        if (dto.DataInicio > dto.DataValidade)
            throw new InvalidOperationException("A data inicial não pode ser posterior à validade.");
    }

    private static CupomResponseDto MapearParaResponse(Cupom cupom)
    {
        return new CupomResponseDto
        {
            Id = cupom.Id,
            Codigo = cupom.Codigo,
            TipoDesconto = cupom.TipoDesconto,
            ValorDesconto = cupom.ValorDesconto,
            ValorMinimoPedido = cupom.ValorMinimoPedido,
            LimiteUtilizacoes = cupom.LimiteUtilizacoes,
            Utilizacoes = cupom.Utilizacoes,
            DataInicio = cupom.DataInicio,
            DataValidade = cupom.DataValidade,
            Ativo = cupom.Ativo,
            DataCriacao = cupom.DataCriacao,
            DataModificacao = cupom.DataModificacao
        };
    }
}