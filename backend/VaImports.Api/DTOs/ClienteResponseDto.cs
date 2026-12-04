namespace VaImports.Api.DTOs;

public class ClienteResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataModificacao { get; set; }

    public List<EnderecoResponseDto> Enderecos { get; set; } = new();
}