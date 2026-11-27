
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

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Endereco> Enderecos { get; set; }
    public DbSet<Carrinho> Carrinhos { get; set; }
    public DbSet<ItemCarrinho> ItensCarrinho { get; set; }

    // Novas tabelas de pedidos.
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }
    public DbSet<Pagamento> Pagamentos { get; set; }
    public DbSet<Cupom> Cupons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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

        // Um Cliente possui um Carrinho.
        modelBuilder.Entity<Carrinho>()
            .HasOne(c => c.Cliente)
            .WithOne()
            .HasForeignKey<Carrinho>(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um Carrinho possui vários ItensCarrinho.
        modelBuilder.Entity<ItemCarrinho>()
            .HasOne(i => i.Carrinho)
            .WithMany(c => c.Itens)
            .HasForeignKey(i => i.CarrinhoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um ItemCarrinho pertence a um Produto.
        modelBuilder.Entity<ItemCarrinho>()
            .HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemCarrinho>()
            .Property(i => i.PrecoUnitario)
            .HasPrecision(18, 2);

        // Um Cliente pode possuir vários Pedidos.
        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Um Pedido possui vários ItensPedido.
        modelBuilder.Entity<ItemPedido>()
            .HasOne(i => i.Pedido)
            .WithMany(p => p.Itens)
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um ItemPedido pertence a um Produto.
        modelBuilder.Entity<ItemPedido>()
            .HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pagamento>()
            .HasOne(p => p.Pedido)
            .WithOne()
            .HasForeignKey<Pagamento>(p => p.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pagamento>()
            .Property(p => p.Valor)
            .HasPrecision(18, 2);

        // Precisão dos valores monetários.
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
