
using Microsoft.AspNetCore.Identity;

namespace VaImports.Api.Models;

public class Usuario : IdentityUser
{
    public string Nome { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }
}
