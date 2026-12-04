using VaImports.Api.DTOs;
using VaImports.Api.Models;
using VaImports.Api.Repositories;

namespace VaImports.Api.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClienteResponseDto>> ListarAsync()
    {
        var clientes = await _repository.ListarAsync();

        return clientes
            .Select(MapearParaResponse)
            .ToList();
    }

    public async Task<ClienteResponseDto?> ObterPorIdAsync(int id)
    {
        var cliente = await _repository.ObterPorIdAsync(id);

        if (cliente is null)
        {
            return null;
        }

        return MapearParaResponse(cliente);
    }

    public async Task<ClienteResponseDto?> ObterPorUsuarioIdAsync(
        string usuarioId)
    {
        var cliente =
            await _repository.ObterPorUsuarioIdAsync(usuarioId);

        if (cliente is null)
        {
            return null;
        }

        return MapearParaResponse(cliente);
    }

    public async Task<ClienteResponseDto> CriarAsync(
        ClienteRequestDto dto)
    {
        var emailExiste = await _repository.ExisteEmailAsync(dto.Email);

        if (emailExiste)
        {
            throw new ArgumentException(
                "Ja existe um cliente cadastrado com esse e-mail.");
        }

        var cliente = new Cliente
        {
            Nome = dto.Nome.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Telefone = dto.Telefone.Trim(),
            DataCriacao = DateTime.UtcNow
        };

        var clienteCriado = await _repository.AdicionarAsync(cliente);

        return MapearParaResponse(clienteCriado);
    }

    public async Task<ClienteResponseDto?> AtualizarAsync(
        int id,
        ClienteRequestDto dto)
    {
        var cliente = await _repository.ObterPorIdAsync(id);

        if (cliente is null)
        {
            return null;
        }

        var emailExiste = await _repository.ExisteEmailAsync(
            dto.Email,
            id
        );

        if (emailExiste)
        {
            throw new ArgumentException(
                "Ja existe outro cliente cadastrado com esse e-mail.");
        }

        cliente.Nome = dto.Nome.Trim();
        cliente.Email = dto.Email.Trim().ToLower();
        cliente.Telefone = dto.Telefone.Trim();
        cliente.DataModificacao = DateTime.UtcNow;

        await _repository.AtualizarAsync(cliente);

        return MapearParaResponse(cliente);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var cliente = await _repository.ObterPorIdAsync(id);

        if (cliente is null)
        {
            return false;
        }

        await _repository.RemoverAsync(cliente);

        return true;
    }

    private static ClienteResponseDto MapearParaResponse(
        Cliente cliente)
    {
        return new ClienteResponseDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            DataCriacao = cliente.DataCriacao,
            DataModificacao = cliente.DataModificacao,

            Enderecos = cliente.Enderecos
                .Select(e => new EnderecoResponseDto
                {
                    Id = e.Id,
                    Cep = e.Cep,
                    Estado = e.Estado,
                    Cidade = e.Cidade,
                    Bairro = e.Bairro,
                    Rua = e.Rua,
                    Numero = e.Numero,
                    Complemento = e.Complemento,
                    Principal = e.Principal,
                    DataCriacao = e.DataCriacao,
                    DataModificacao = e.DataModificacao,
                    ClienteId = e.ClienteId
                })
                .ToList()
        };
    }
}