using MercadoApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MercadoApp.Data.Repositories;

public sealed class EstoqueRepository(IDbContextFactory<AppDbContext> factory)
{
    public Estoque? Consultar(int produtoId)
    {
        using var db = factory.CreateDbContext();
        return db.Estoque.AsNoTracking().SingleOrDefault(e => e.ProdutoId == produtoId);
    }

    public List<MovimentoEstoque> Historico(int produtoId)
    {
        using var db = factory.CreateDbContext();
        return db.MovimentosEstoque.AsNoTracking().Where(m => m.ProdutoId == produtoId)
            .OrderByDescending(m => m.DataHora).ToList();
    }
}

