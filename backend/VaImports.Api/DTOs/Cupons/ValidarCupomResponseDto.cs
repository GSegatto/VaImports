namespace VaImports.Api.DTOs.Cupons;

public class ValidarCupomResponseDto
{
    public string Codigo { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal Desconto { get; set; }

    public decimal Total { get; set; }

    public string Mensagem { get; set; } = string.Empty;
}