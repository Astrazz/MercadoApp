using MercadoApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MercadoApp.Data.Repositories;

public sealed class VendaRepository(IDbContextFactory<AppDbContext> factory)
{
    public Venda? Consultar(long id)
    {
        using var db = factory.CreateDbContext();
        return db.Vendas.AsNoTracking().Include(v => v.Itens).SingleOrDefault(v => v.Id == id);
    }
}

