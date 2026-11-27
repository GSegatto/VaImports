using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs.Pagamentos;

public class CriarPagamentoRequestDto
{
    [Required(ErrorMessage = "O método de pagamento é obrigatório.")]
    public string Metodo { get; set; } = string.Empty;
}