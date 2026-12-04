namespace VaImports.Api.Models;

public class ImagemProduto
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }

    public Produto Produto { get; set; } = null!;

    public string ImagemUrl { get; set; } = string.Empty;

    public int Ordem { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
