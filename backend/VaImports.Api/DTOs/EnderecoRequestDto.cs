
using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs;

public class EnderecoRequestDto
{
    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [StringLength(9, ErrorMessage = "O CEP deve ter no máximo 9 caracteres.")]
    public string Cep { get; set; } = string.Empty;

    [Required(ErrorMessage = "O estado é obrigatório.")]
    [StringLength(2, ErrorMessage = "Informe a sigla do estado.")]
    public string Estado { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100, ErrorMessage = "A cidade deve ter no máximo 100 caracteres.")]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(100, ErrorMessage = "O bairro deve ter no máximo 100 caracteres.")]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "A rua é obrigatória.")]
    [StringLength(150, ErrorMessage = "A rua deve ter no máximo 150 caracteres.")]
    public string Rua { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número é obrigatório.")]
    [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
    public string Numero { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "O complemento deve ter no máximo 100 caracteres.")]
    public string? Complemento { get; set; }

    public bool Principal { get; set; } = false;
}
