
namespace VaImports.Api.Models;

public class Endereco
{
    public int Id { get; set; }

    public string Cep { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public string Cidade { get; set; } = string.Empty;

    public string Bairro { get; set; } = string.Empty;

    public string Rua { get; set; } = string.Empty;

    public string Numero { get; set; } = string.Empty;

    public string? Complemento { get; set; }

    public bool Principal { get; set; } = false;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }

    // Relacionamento com Cliente
    public int ClienteId { get; set; }

    public Cliente Cliente { get; set; } = null!;
}
