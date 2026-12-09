
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VaImports.Api.Models;

namespace VaImports.Api.Data;

public class AppDbContext : IdentityDbContext<Usuario>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected AppDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Endereco> Enderecos { get; set; }
    public DbSet<Carrinho> Carrinhos { get; set; }
    public DbSet<ItemCarrinho> ItensCarrinho { get; set; }

    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }
    public DbSet<Pagamento> Pagamentos { get; set; }
    public DbSet<Cupom> Cupons { get; set; }
    public DbSet<VarianteProduto> VariantesProdutos { get; set; }
    public DbSet<ImagemProduto> ImagensProdutos { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(r => r.UsuarioId)
                .HasMaxLength(450)
                .IsRequired();

            entity.Property(r => r.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(r => r.SubstituidoPorTokenHash)
                .HasMaxLength(64);

            entity.HasIndex(r => r.TokenHash)
                .IsUnique();

            entity.HasIndex(r => r.UsuarioId);

            entity.HasIndex(r => r.FamiliaId);

            entity.HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Pedido>()
            .Property(p => p.Status)
            .HasConversion<string>();

        modelBuilder.Entity<VarianteProduto>()
            .Property(v => v.Preco)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VarianteProduto>()
            .HasIndex(v => new { v.ProdutoId, v.Nome })
            .IsUnique();

        modelBuilder.Entity<Produto>()
            .HasMany(p => p.Variantes)
            .WithOne(v => v.Produto)
            .HasForeignKey(v => v.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Galeria de imagens do produto.
        modelBuilder.Entity<ImagemProduto>()
            .Property(i => i.ImagemUrl)
            .HasMaxLength(2048)
            .IsRequired();

        modelBuilder.Entity<ImagemProduto>()
            .HasIndex(i => new { i.ProdutoId, i.Ordem });

        modelBuilder.Entity<Produto>()
            .HasMany(p => p.Imagens)
            .WithOne(i => i.Produto)
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Produto>()
            .Property(p => p.Preco)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Produto>()
            .Property(p => p.Peso)
            .HasPrecision(10, 3);

        modelBuilder.Entity<Produto>()
            .Property(p => p.Altura)
            .HasPrecision(10, 3);

        modelBuilder.Entity<Produto>()
            .Property(p => p.Largura)
            .HasPrecision(10, 3);

        modelBuilder.Entity<Produto>()
            .Property(p => p.Comprimento)
            .HasPrecision(10, 3);

        modelBuilder.Entity<Produto>()
            .HasOne(p => p.Categoria)
            .WithMany(c => c.Produtos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Usuario)
            .WithOne()
            .HasForeignKey<Cliente>(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Endereco>()
            .HasOne(e => e.Cliente)
            .WithMany(c => c.Enderecos)
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Carrinho>()
            .HasOne(c => c.Cliente)
            .WithOne()
            .HasForeignKey<Carrinho>(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemCarrinho>()
            .HasOne(i => i.Carrinho)
            .WithMany(c => c.Itens)
            .HasForeignKey(i => i.CarrinhoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemCarrinho>()
            .HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemCarrinho>()
            .HasOne(i => i.VarianteProduto)
            .WithMany()
            .HasForeignKey(i => i.VarianteProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemCarrinho>()
            .Property(i => i.PrecoUnitario)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemPedido>()
            .HasOne(i => i.Pedido)
            .WithMany(p => p.Itens)
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemPedido>()
            .HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemPedido>()
            .HasOne(i => i.VarianteProduto)
            .WithMany()
            .HasForeignKey(i => i.VarianteProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pagamento>()
            .HasOne(p => p.Pedido)
            .WithOne()
            .HasForeignKey<Pagamento>(p => p.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pagamento>()
            .Property(p => p.Valor)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Pedido>()
            .Property(p => p.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Pedido>()
            .Property(p => p.Frete)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Pedido>()
            .Property(p => p.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ItemPedido>()
            .Property(i => i.PrecoUnitario)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ItemPedido>()
            .Property(i => i.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Cupom>()
            .HasIndex(c => c.Codigo)
            .IsUnique();

        modelBuilder.Entity<Cupom>()
            .Property(c => c.Codigo)
            .HasMaxLength(50)
            .IsRequired();

        modelBuilder.Entity<Cupom>()
            .Property(c => c.ValorDesconto)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Cupom>()
            .Property(c => c.ValorMinimoPedido)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Cupom)
            .WithMany()
            .HasForeignKey(p => p.CupomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pedido>()
            .Property(p => p.Desconto)
            .HasPrecision(18, 2);
    }
}
