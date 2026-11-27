namespace VaImports.Api.Models;

public class Carrinho
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }

    public ICollection<ItemCarrinho> Itens { get; set; } =
        new List<ItemCarrinho>();
}