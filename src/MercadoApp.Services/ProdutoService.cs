using MercadoApp.Data.Repositories;
using MercadoApp.Domain.Entities;

namespace MercadoApp.Services;

public sealed class ProdutoService(ProdutoRepository repository)
{
    public List<Produto> Listar(string busca = "", bool incluirInativos = false) =>
        repository.Listar(busca.Trim(), incluirInativos);

    public void Salvar(Produto produto)
    {
        produto.CodigoBarras = produto.CodigoBarras.Trim();
        produto.Nome = produto.Nome.Trim();
        produto.Categoria = produto.Categoria.Trim();
        if (produto.CodigoBarras.Length == 0 || produto.Nome.Length == 0)
            throw new ArgumentException("Preencha o código de barras e o nome.");
        if (produto.Unidade is not ("un" or "kg" or "l"))
            throw new ArgumentException("Selecione a unidade.");
        if (produto.PrecoCustoCentavos < 0 || produto.PrecoVendaCentavos <= 0)
            throw new ArgumentException("O custo deve ser zero ou positivo e a venda maior que zero.");
        if (produto.Id == 0)
            produto.Estoque = new Estoque();
        repository.Salvar(produto);
    }
}

