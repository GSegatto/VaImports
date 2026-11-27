
using VaImports.Api.DTOs;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class EnderecoService : IEnderecoService
{
    private readonly IEnderecoRepository _repository;
    private readonly IClienteRepository _clienteRepository;

    public EnderecoService(
        IEnderecoRepository repository,
        IClienteRepository clienteRepository)
    {
        _repository = repository;
        _clienteRepository = clienteRepository;
    }

    public async Task<List<EnderecoResponseDto>> ListarPorClienteAsync(
        int clienteId)
    {
        await ValidarClienteAsync(clienteId);

        var enderecos = await _repository.ListarPorClienteAsync(clienteId);

        return enderecos
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<EnderecoResponseDto?> ObterPorIdAsync(
        int clienteId,
        int enderecoId)
    {
        await ValidarClienteAsync(clienteId);

        var endereco = await _repository.ObterPorIdAsync(enderecoId);

        if (endereco is null || endereco.ClienteId != clienteId)
        {
            return null;
        }

        return MapearParaResponse(endereco);
    }

    public async Task<EnderecoResponseDto> CriarAsync(
        int clienteId,
        EnderecoRequestDto dto)
    {
        await ValidarClienteAsync(clienteId);

        if (dto.Principal)
        {
            await _repository.RemoverPrincipalPorClienteAsync(clienteId);
        }

        var endereco = new Endereco
        {
            Cep = dto.Cep.Trim(),
            Estado = dto.Estado.Trim().ToUpper(),
            Cidade = dto.Cidade.Trim(),
            Bairro = dto.Bairro.Trim(),
            Rua = dto.Rua.Trim(),
            Numero = dto.Numero.Trim(),
            Complemento = dto.Complemento?.Trim(),
            Principal = dto.Principal,
            DataCriacao = DateTime.UtcNow,
            ClienteId = clienteId
        };

        var enderecoCriado = await _repository.AdicionarAsync(endereco);

        return MapearParaResponse(enderecoCriado);
    }

    public async Task<EnderecoResponseDto?> AtualizarAsync(
        int clienteId,
        int enderecoId,
        EnderecoRequestDto dto)
    {
        await ValidarClienteAsync(clienteId);

        var endereco = await _repository.ObterPorIdAsync(enderecoId);

        if (endereco is null || endereco.ClienteId != clienteId)
        {
            return null;
        }

        if (dto.Principal)
        {
            await _repository.RemoverPrincipalPorClienteAsync(clienteId);
        }

        endereco.Cep = dto.Cep.Trim();
        endereco.Estado = dto.Estado.Trim().ToUpper();
        endereco.Cidade = dto.Cidade.Trim();
        endereco.Bairro = dto.Bairro.Trim();
        endereco.Rua = dto.Rua.Trim();
        endereco.Numero = dto.Numero.Trim();
        endereco.Complemento = dto.Complemento?.Trim();
        endereco.Principal = dto.Principal;
        endereco.DataModificacao = DateTime.UtcNow;

        await _repository.AtualizarAsync(endereco);

        return MapearParaResponse(endereco);
    }

    public async Task<bool> RemoverAsync(int clienteId, int enderecoId)
    {
        await ValidarClienteAsync(clienteId);

        var endereco = await _repository.ObterPorIdAsync(enderecoId);

        if (endereco is null || endereco.ClienteId != clienteId)
        {
            return false;
        }

        await _repository.RemoverAsync(endereco);

        return true;
    }

    private async Task ValidarClienteAsync(int clienteId)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(clienteId);

        if (cliente is null)
        {
            throw new ArgumentException(
                "O cliente informado não existe.");
        }
    }

    private static EnderecoResponseDto MapearParaResponse(
        Endereco endereco)
    {
        return new EnderecoResponseDto
        {
            Id = endereco.Id,
            Cep = endereco.Cep,
            Estado = endereco.Estado,
            Cidade = endereco.Cidade,
            Bairro = endereco.Bairro,
            Rua = endereco.Rua,
            Numero = endereco.Numero,
            Complemento = endereco.Complemento,
            Principal = endereco.Principal,
            DataCriacao = endereco.DataCriacao,
            DataModificacao = endereco.DataModificacao,
            ClienteId = endereco.ClienteId
        };
    }
}
