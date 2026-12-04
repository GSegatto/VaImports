using VaImports.Api.DTOs.Cupons;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class CupomService : ICupomService
{
    private readonly ICupomRepository _cupomRepository;
    private readonly ICarrinhoService _carrinhoService;

    public CupomService(
        ICupomRepository cupomRepository,
        ICarrinhoService carrinhoService)
    {
        _cupomRepository = cupomRepository;
        _carrinhoService = carrinhoService;
    }

    public async Task<List<CupomResponseDto>> ListarAsync()
    {
        var cupons = await _cupomRepository.ListarAsync();

        return cupons
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<CupomResponseDto?> ObterPorIdAsync(int id)
    {
        var cupom = await _cupomRepository.ObterPorIdAsync(id);

        return cupom is null
            ? null
            : MapearParaResponse(cupom);
    }

    public async Task<CupomResponseDto> CriarAsync(
        CriarCupomRequestDto dto)
    {
        ValidarDados(dto);

        var codigo = dto.Codigo.Trim().ToUpperInvariant();

        var cupomExistente =
            await _cupomRepository.ObterPorCodigoAsync(codigo);

        if (cupomExistente is not null)
        {
            throw new InvalidOperationException(
                "Já existe um cupom com esse código.");
        }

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
            Ativo = true,
            DataCriacao = DateTime.UtcNow
        };

        await _cupomRepository.AdicionarAsync(cupom);
        await _cupomRepository.SalvarAlteracoesAsync();

        return MapearParaResponse(cupom);
    }

    public async Task<bool> AtualizarAsync(
        int id,
        CriarCupomRequestDto dto)
    {
        ValidarDados(dto);

        var cupom = await _cupomRepository.ObterPorIdAsync(id);

        if (cupom is null)
            return false;

        var novoCodigo = dto.Codigo.Trim().ToUpperInvariant();

        var cupomComMesmoCodigo =
            await _cupomRepository.ObterPorCodigoAsync(novoCodigo);

        if (
            cupomComMesmoCodigo is not null &&
            cupomComMesmoCodigo.Id != id
        )
        {
            throw new InvalidOperationException(
                "Já existe outro cupom com esse código.");
        }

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

    public async Task<bool> AlterarStatusAsync(
        int id,
        bool ativo)
    {
        var cupom = await _cupomRepository.ObterPorIdAsync(id);

        if (cupom is null)
            return false;

        cupom.Ativo = ativo;
        cupom.DataModificacao = DateTime.UtcNow;

        await _cupomRepository.SalvarAlteracoesAsync();

        return true;
    }

    public async Task<ValidarCupomResponseDto> ValidarParaClienteAsync(
        int clienteId,
        string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new InvalidOperationException(
                "Informe o código do cupom.");
        }

        codigo = codigo.Trim().ToUpperInvariant();

        var carrinho = await _carrinhoService.ObterAsync(clienteId);

        if (carrinho.Itens.Count == 0)
        {
            throw new InvalidOperationException(
                "Adicione produtos ao carrinho antes de aplicar um cupom.");
        }

        var subtotal = carrinho.Total;

        var cupom = await _cupomRepository.ObterPorCodigoAsync(codigo);

        if (cupom is null)
        {
            throw new InvalidOperationException(
                "Cupom não encontrado.");
        }

        if (!cupom.Ativo)
        {
            throw new InvalidOperationException(
                "Este cupom não está ativo.");
        }

        var agora = DateTime.UtcNow;

        if (agora < cupom.DataInicio)
        {
            throw new InvalidOperationException(
                "Este cupom ainda não está disponível.");
        }

        if (agora > cupom.DataValidade)
        {
            throw new InvalidOperationException(
                "Este cupom está expirado.");
        }

        if (
            cupom.LimiteUtilizacoes.HasValue &&
            cupom.Utilizacoes >= cupom.LimiteUtilizacoes.Value
        )
        {
            throw new InvalidOperationException(
                "Este cupom atingiu o limite de utilizações.");
        }

        if (
            cupom.ValorMinimoPedido.HasValue &&
            subtotal < cupom.ValorMinimoPedido.Value
        )
        {
            throw new InvalidOperationException(
                $"O valor mínimo para utilizar este cupom é {cupom.ValorMinimoPedido.Value:C}.");
        }

        decimal desconto;

        if (cupom.TipoDesconto == "Percentual")
        {
            desconto = subtotal * cupom.ValorDesconto / 100m;
        }
        else if (cupom.TipoDesconto == "ValorFixo")
        {
            desconto = cupom.ValorDesconto;
        }
        else
        {
            throw new InvalidOperationException(
                "O tipo de desconto deste cupom é inválido.");
        }

        desconto = Math.Round(
            Math.Min(desconto, subtotal),
            2,
            MidpointRounding.AwayFromZero);

        var total = Math.Max(0, subtotal - desconto);

        return new ValidarCupomResponseDto
        {
            Codigo = cupom.Codigo,
            Subtotal = subtotal,
            Desconto = desconto,
            Total = total,
            Mensagem = "Cupom aplicado com sucesso!"
        };
    }

    private static void ValidarDados(CriarCupomRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Codigo))
        {
            throw new InvalidOperationException(
                "O código do cupom é obrigatório.");
        }

        if (dto.Codigo.Trim().Length > 50)
        {
            throw new InvalidOperationException(
                "O código do cupom deve ter no máximo 50 caracteres.");
        }

        if (
            dto.TipoDesconto != "Percentual" &&
            dto.TipoDesconto != "ValorFixo"
        )
        {
            throw new InvalidOperationException(
                "O tipo de desconto deve ser Percentual ou ValorFixo.");
        }

        if (dto.ValorDesconto <= 0)
        {
            throw new InvalidOperationException(
                "O valor do desconto deve ser maior que zero.");
        }

        if (
            dto.TipoDesconto == "Percentual" &&
            dto.ValorDesconto > 100
        )
        {
            throw new InvalidOperationException(
                "O desconto percentual não pode ultrapassar 100%.");
        }

        if (
            dto.TipoDesconto == "ValorFixo" &&
            dto.ValorDesconto > 100000
        )
        {
            throw new InvalidOperationException(
                "O desconto em reais não pode ultrapassar R$ 100.000,00.");
        }

        if (dto.ValorMinimoPedido < 0)
        {
            throw new InvalidOperationException(
                "O valor mínimo do pedido não pode ser negativo.");
        }

        if (
            dto.LimiteUtilizacoes.HasValue &&
            dto.LimiteUtilizacoes.Value <= 0
        )
        {
            throw new InvalidOperationException(
                "O limite de utilizações deve ser maior que zero.");
        }

        if (dto.DataInicio > dto.DataValidade)
        {
            throw new InvalidOperationException(
                "A data inicial não pode ser posterior à validade.");
        }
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