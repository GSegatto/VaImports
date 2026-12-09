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
    [Authorize(Policy = "NaoDemonstracao")]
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

    // PUT: api/Carrinho/itens/{itemId}
    [Authorize(Policy = "NaoDemonstracao")]
    [HttpPut("itens/{itemId:int}")]
    public async Task<IActionResult> AtualizarQuantidade(
        int itemId,
        [FromBody] AtualizarQuantidadeCarrinhoRequestDto dto)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        if (dto.Quantidade <= 0)
        {
            return BadRequest(new
            {
                mensagem = "A quantidade deve ser maior que zero."
            });
        }

        var carrinho =
            await _carrinhoService.AtualizarQuantidadeAsync(
                clienteId.Value,
                itemId,
                dto.Quantidade);

        if (carrinho == null)
        {
            return BadRequest(new
            {
                mensagem =
                    "Não foi possível atualizar a quantidade. " +
                    "Verifique se o item existe e se há estoque suficiente."
            });
        }

        return Ok(carrinho);
    }

    // DELETE: api/Carrinho/itens/{itemId}
    [Authorize(Policy = "NaoDemonstracao")]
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