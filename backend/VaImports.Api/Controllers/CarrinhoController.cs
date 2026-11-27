using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaImports.Api.DTOs.Carrinho;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarrinhoController : ControllerBase
{
    private readonly ICarrinhoService _carrinhoService;
    private readonly IClienteService _clienteService;

    public CarrinhoController(
        ICarrinhoService carrinhoService,
        IClienteService clienteService)
    {
        _carrinhoService = carrinhoService;
        _clienteService = clienteService;
    }

    // GET: api/Carrinho
    [HttpGet]
    public async Task<IActionResult> Obter()
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var carrinho = await _carrinhoService.ObterAsync(
            clienteId.Value);

        return Ok(carrinho);
    }

    // POST: api/Carrinho/itens
    [HttpPost("itens")]
    public async Task<IActionResult> AdicionarItem(
        [FromBody] AdicionarItemCarrinhoRequestDto dto)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var carrinho = await _carrinhoService.AdicionarItemAsync(
            clienteId.Value,
            dto);

        if (carrinho == null)
        {
            return BadRequest(new
            {
                mensagem =
                    "Não foi possível adicionar o produto ao carrinho. " +
                    "Verifique se o produto existe, está ativo e possui estoque."
            });
        }

        return Ok(carrinho);
    }

    // DELETE: api/Carrinho/itens/{itemId}
    [HttpDelete("itens/{itemId:int}")]
    public async Task<IActionResult> RemoverItem(int itemId)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var removido = await _carrinhoService.RemoverItemAsync(
            clienteId.Value,
            itemId);

        if (!removido)
        {
            return NotFound(new
            {
                mensagem = "Item não encontrado no carrinho."
            });
        }

        return NoContent();
    }

    private async Task<int?> ObterClienteIdAsync()
    {
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(usuarioId))
        {
            return null;
        }

        var cliente =
            await _clienteService.ObterPorUsuarioIdAsync(usuarioId);

        return cliente?.Id;
    }
}