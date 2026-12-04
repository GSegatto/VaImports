namespace VaImports.Api.Models;

public class RefreshToken
{
    public int Id { get; set; }

    public string UsuarioId { get; set; } = string.Empty;

    public string TokenHash { get; set; } = string.Empty;

    public Guid FamiliaId { get; set; }

    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;

    public DateTime ExpiraEmUtc { get; set; }

    public DateTime? RevogadoEmUtc { get; set; }

    public string? SubstituidoPorTokenHash { get; set; }

    public Usuario Usuario { get; set; } = null!;
}