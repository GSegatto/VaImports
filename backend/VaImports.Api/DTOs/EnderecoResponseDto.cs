
namespace VaImports.Api.DTOs;

public class EnderecoResponseDto
{
    public int Id { get; set; }

    public string Cep { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public string Cidade { get; set; } = string.Empty;

    public string Bairro { get; set; } = string.Empty;

    public string Rua { get; set; } = string.Empty;

    public string Numero { get; set; } = string.Empty;

    public string? Complemento { get; set; }

    public bool Principal { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime? DataModificacao { get; set; }

    public int ClienteId { get; set; }
}
