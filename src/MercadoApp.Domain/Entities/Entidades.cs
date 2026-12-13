using MercadoApp.Domain.Enums;

namespace MercadoApp.Domain.Entities;

public class Produto
{
    public int Id { get; set; }
    public required string CodigoBarras { get; set; }
    public required string Nome { get; set; }
    public string Categoria { get; set; } = "";
    public long PrecoCustoCentavos { get; set; }
    public long PrecoVendaCentavos { get; set; }
    public string Unidade { get; set; } = "un";
    public bool Ativo { get; set; } = true;
    public Estoque Estoque { get; set; } = new();
}

public class Estoque
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public int QuantidadeMilesimos { get; set; }
    public int EstoqueMinimoMilesimos { get; set; }
    public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;
}

public class MovimentoEstoque
{
    public long Id { get; set; }
    public int ProdutoId { get; set; }
    public TipoMovimento Tipo { get; set; }
    public int QuantidadeMilesimos { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
    public string Observacao { get; set; } = "";
}

public class Venda
{
    public long Id { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
    public long TotalCentavos { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public StatusVenda Status { get; set; }
    public List<VendaItem> Itens { get; } = [];
}

public class VendaItem
{
    public long Id { get; set; }
    public long VendaId { get; set; }
    public int ProdutoId { get; set; }
    public int QuantidadeMilesimos { get; set; }
    public long PrecoUnitarioCentavos { get; set; }
}

public class PagamentoPix
{
    public long Id { get; set; }
    public long VendaId { get; set; }
    public required string Provedor { get; set; }
    public required string IdTransacao { get; set; }
    public StatusPagamento Status { get; set; }
    public long ValorCentavos { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
}

