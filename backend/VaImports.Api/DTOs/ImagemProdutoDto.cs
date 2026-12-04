using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs;

public class ImagemProdutoDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Informe a URL da imagem.")]
    [StringLength(2048)]
    public string ImagemUrl { get; set; } = string.Empty;

    public int Ordem { get; set; }
}
