
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaImports.Api.DTOs;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    // CONSULTAS PÚBLICAS

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<ProdutoResponseDto>>> Listar(
        [FromQuery] string? nome,
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precoMinimo,
        [FromQuery] decimal? precoMaximo)
    {
        try
        {
            var produtos = await _service.FiltrarAsync(
                nome,
                categoriaId,
                precoMinimo,
                precoMaximo
            );

            return Ok(produtos);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponseDto>> ObterPorId(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);

        if (produto is null)
        {
            return NotFound(new
            {
                mensagem = "Produto não encontrado."
            });
        }

        return Ok(produto);
    }

    // OPERAÇÕES EXCLUSIVAS DO ADMINISTRADOR

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<ProdutoResponseDto>> Criar(
        ProdutoRequestDto dto)
    {
        try
        {
            var produto = await _service.CriarAsync(dto);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = produto.Id },
                produto
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProdutoResponseDto>> Atualizar(
        int id,
        ProdutoRequestDto dto)
    {
        try
        {
            var produto = await _service.AtualizarAsync(id, dto);

            if (produto is null)
            {
                return NotFound(new
                {
                    mensagem = "Produto não encontrado."
                });
            }

            return Ok(produto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        var removido = await _service.RemoverAsync(id);

        if (!removido)
        {
            return NotFound(new
            {
                mensagem = "Produto não encontrado."
            });
        }

        return NoContent();
    }
}
