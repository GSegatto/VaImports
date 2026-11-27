using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs.Pedidos;

public class CriarPedidoRequestDto
{
    [Required(ErrorMessage = "O endereço é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "O endereço informado é inválido.")]
    public int EnderecoId { get; set; }

    [StringLength(50, ErrorMessage = "O código do cupom deve ter no máximo 50 caracteres.")]
    public string? CodigoCupom { get; set; }
}