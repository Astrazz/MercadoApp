using MercadoApp.Data;
using MercadoApp.Data.Repositories;
using MercadoApp.Domain.Entities;
using MercadoApp.Services;
using MercadoApp.Services.Util;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MercadoApp.Tests;

public class CadastroTests
{
    private sealed class Factory(SqliteConnection connection) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() =>
            new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);
    }

    [Theory]
    [InlineData("19,90", 1990)]
    [InlineData("R$ 1.234,56", 123456)]
    [InlineData("0,5", 50)]
    [InlineData("0", 0)]
    public void ConverteSemPerderCentavos(string texto, long esperado)
    {
        Assert.Equal(esperado, MoedaHelper.EmCentavos(texto));
        Assert.Equal(esperado, MoedaHelper.EmCentavos(MoedaHelper.Formatar(esperado)));
    }

    [Theory]
    [InlineData("19.90")]
    [InlineData("1,999")]
    [InlineData("")]
    [InlineData("1.2.3")]
    public void RejeitaFormatoInvalido(string texto) =>
        Assert.Throws<FormatException>(() => MoedaHelper.EmCentavos(texto));

    [Fact]
    public void CadastroPreservaCodigoSaldoEHistoricoAoInativar()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var factory = new Factory(connection);
        using (var db = factory.CreateDbContext()) db.Database.Migrate();
        var service = new ProdutoService(new ProdutoRepository(factory));
        var estoque = new EstoqueRepository(factory);
        var produto = new Produto { CodigoBarras = "0012", Nome = "Banana", Unidade = "kg", PrecoVendaCentavos = 499 };
        service.Salvar(produto);
        Assert.Equal(0, estoque.Consultar(produto.Id)!.QuantidadeMilesimos);
        using (var db = factory.CreateDbContext())
        {
            db.Estoque.Single().QuantidadeMilesimos = 750;
            db.SaveChanges();
        }
        produto.Ativo = false;
        service.Salvar(produto);
        Assert.Empty(service.Listar());
        Assert.Equal("0012", Assert.Single(service.Listar("ban", true)).CodigoBarras);
        Assert.Equal(750, estoque.Consultar(produto.Id)!.QuantidadeMilesimos);
        Assert.Throws<ArgumentException>(() => service.Salvar(new Produto
            { CodigoBarras = "0012", Nome = "Outro", PrecoVendaCentavos = 1 }));
    }
}

