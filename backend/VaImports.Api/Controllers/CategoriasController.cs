
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaImports.Api.DTOs;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    // CONSULTAS PÚBLICAS

    [HttpGet]
    public async Task<ActionResult<List<CategoriaResponseDto>>> Listar()
    {
        var categorias = await _service.ListarAsync();

        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaResponseDto>> ObterPorId(int id)
    {
        var categoria = await _service.ObterPorIdAsync(id);

        if (categoria is null)
        {
            return NotFound(new
            {
                mensagem = "Categoria não encontrada."
            });
        }

        return Ok(categoria);
    }

    // OPERAÇÕES EXCLUSIVAS DO ADMINISTRADOR

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<CategoriaResponseDto>> Criar(
        CategoriaRequestDto dto)
    {
        try
        {
            var categoria = await _service.CriarAsync(dto);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = categoria.Id },
                categoria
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
    public async Task<ActionResult<CategoriaResponseDto>> Atualizar(
        int id,
        CategoriaRequestDto dto)
    {
        try
        {
            var categoria = await _service.AtualizarAsync(id, dto);

            if (categoria is null)
            {
                return NotFound(new
                {
                    mensagem = "Categoria não encontrada."
                });
            }

            return Ok(categoria);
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
        var removida = await _service.RemoverAsync(id);

        if (!removida)
        {
            return NotFound(new
            {
                mensagem = "Categoria não encontrada."
            });
        }

        return NoContent();
    }
}
