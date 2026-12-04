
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
    private readonly IWebHostEnvironment _environment;

    public ProdutosController(
        IProdutoService service,
        IWebHostEnvironment environment)
    {
        _service = service;
        _environment = environment;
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
            return BadRequest(new { mensagem = ex.Message });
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
    [HttpPost("upload-imagem")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImagem(
        [FromForm] IFormFile arquivo)
    {
        if (arquivo is null || arquivo.Length == 0)
        {
            return BadRequest(new
            {
                mensagem = "Selecione uma imagem."
            });
        }

        const long tamanhoMaximo = 5 * 1024 * 1024;

        if (arquivo.Length > tamanhoMaximo)
        {
            return BadRequest(new
            {
                mensagem = "A imagem deve ter no máximo 5 MB."
            });
        }

        var tiposPermitidos = new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".webp", "image/webp" }
        };

        var extensao = Path.GetExtension(arquivo.FileName);

        if (!tiposPermitidos.TryGetValue(extensao, out var tipoEsperado) ||
            !string.Equals(
                arquivo.ContentType,
                tipoEsperado,
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                mensagem = "Formato inválido. Utilize JPG, PNG ou WEBP."
            });
        }

        var pastaImagens = Path.Combine(
            _environment.WebRootPath ?? Path.Combine(
                _environment.ContentRootPath,
                "wwwroot"
            ),
            "uploads",
            "produtos"
        );

        Directory.CreateDirectory(pastaImagens);

        var nomeArquivo = $"{Guid.NewGuid()}{extensao.ToLowerInvariant()}";

        var caminhoArquivo = Path.Combine(
            pastaImagens,
            nomeArquivo
        );

        await using (var stream = new FileStream(
            caminhoArquivo,
            FileMode.CreateNew))
        {
            await arquivo.CopyToAsync(stream);
        }

        var imagemUrl =
            $"{Request.Scheme}://{Request.Host}/uploads/produtos/{nomeArquivo}";

        return Ok(new
        {
            imagemUrl
        });
    }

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
            return BadRequest(new { mensagem = ex.Message });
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
            return BadRequest(new { mensagem = ex.Message });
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
