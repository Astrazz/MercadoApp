using MercadoApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MercadoApp.Data.Repositories;

public sealed class ProdutoRepository(IDbContextFactory<AppDbContext> factory)
{
    public List<Produto> Listar(string busca, bool incluirInativos)
    {
        using var db = factory.CreateDbContext();
        var consulta = db.Produtos.AsNoTracking().Include(p => p.Estoque)
            .Where(p => incluirInativos || p.Ativo);
        if (busca.Length > 0)
            consulta = consulta.Where(p => p.CodigoBarras.Contains(busca)
                || p.Nome.ToUpper().Contains(busca.ToUpper()));
        return consulta.OrderBy(p => p.Nome).ToList();
    }

    public void Salvar(Produto produto)
    {
        using var db = factory.CreateDbContext();
        if (db.Produtos.Any(p => p.CodigoBarras == produto.CodigoBarras && p.Id != produto.Id))
            throw new ArgumentException("Código já cadastrado. Confira também os produtos inativos.");

        if (produto.Id == 0)
            db.Produtos.Add(produto);
        else
        {
            var atual = db.Produtos.Find(produto.Id) ?? throw new ArgumentException("Produto não encontrado.");
            db.Entry(atual).CurrentValues.SetValues(produto);
        }
        db.SaveChanges();
    }
}

