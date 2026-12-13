using MercadoApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MercadoApp.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Estoque> Estoque => Set<Estoque>();
    public DbSet<MovimentoEstoque> MovimentosEstoque => Set<MovimentoEstoque>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<VendaItem> VendaItens => Set<VendaItem>();
    public DbSet<PagamentoPix> PagamentosPix => Set<PagamentoPix>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var produto = model.Entity<Produto>();
        produto.HasIndex(p => p.CodigoBarras).IsUnique();
        produto.HasOne(p => p.Estoque).WithOne().HasForeignKey<Estoque>(e => e.ProdutoId);
        produto.ToTable(t => t.HasCheckConstraint("CK_Produto_Preco",
            "PrecoCustoCentavos >= 0 AND PrecoVendaCentavos > 0"));

        var movimento = model.Entity<MovimentoEstoque>();
        movimento.HasOne<Produto>().WithMany().HasForeignKey(m => m.ProdutoId).OnDelete(DeleteBehavior.Restrict);
        movimento.Property(m => m.Tipo).HasConversion<string>();
        movimento.HasIndex(m => new { m.ProdutoId, m.DataHora });

        var venda = model.Entity<Venda>();
        venda.HasMany(v => v.Itens).WithOne().HasForeignKey(i => i.VendaId);
        venda.Property(v => v.FormaPagamento).HasConversion<string>();
        venda.Property(v => v.Status).HasConversion<string>();
        venda.HasIndex(v => v.DataHora);
        model.Entity<VendaItem>().HasOne<Produto>().WithMany().HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        var pix = model.Entity<PagamentoPix>();
        pix.HasOne<Venda>().WithMany().HasForeignKey(p => p.VendaId);
        pix.HasIndex(p => p.IdTransacao).IsUnique();
        pix.Property(p => p.Status).HasConversion<string>();
    }
}

