using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs;

public class CategoriaRequestDto
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(
        100,
        ErrorMessage = "O nome da categoria deve ter no máximo 100 caracteres."
    )]
    public string Nome { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;
}