namespace VaImports.Api.Models;

public class Cliente
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }

    // Usuário responsável pela autenticação do cliente.
    public string? UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    // Relacionamento: um Cliente possui vários Enderecos.
    public ICollection<Endereco> Enderecos { get; set; } =
        new List<Endereco>();
}