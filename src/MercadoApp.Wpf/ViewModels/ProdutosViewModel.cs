using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MercadoApp.Domain.Entities;
using MercadoApp.Services;
using MercadoApp.Services.Util;

namespace MercadoApp.Wpf.ViewModels;

public sealed record LinhaProduto(Produto Produto)
{
    public string Preco => MoedaHelper.Formatar(Produto.PrecoVendaCentavos);
    public string Status => Produto.Ativo ? "Ativo" : "Inativo";
}

public partial class ProdutosViewModel : ObservableObject
{
    private readonly ProdutoService service;
    private int id;
    public string[] Unidades { get; } = ["un", "kg", "l"];
    [ObservableProperty] private List<LinhaProduto> produtos = [];
    [ObservableProperty] private LinhaProduto? selecionado;
    [ObservableProperty] private string busca = "";
    [ObservableProperty] private bool incluirInativos;
    [ObservableProperty] private string titulo = "Novo produto";
    [ObservableProperty] private string codigo = "";
    [ObservableProperty] private string nome = "";
    [ObservableProperty] private string categoria = "";
    [ObservableProperty] private string custo = "0,00";
    [ObservableProperty] private string venda = "";
    [ObservableProperty] private string unidade = "un";
    [ObservableProperty] private bool ativo = true;
    [ObservableProperty] private string mensagem = "";

    public ProdutosViewModel(ProdutoService service)
    {
        this.service = service;
        Atualizar();
    }

    partial void OnBuscaChanged(string value) => Atualizar();
    partial void OnIncluirInativosChanged(bool value) => Atualizar();

    private void Atualizar() => Produtos = service.Listar(Busca, IncluirInativos)
        .Select(p => new LinhaProduto(p)).ToList();

    partial void OnSelecionadoChanged(LinhaProduto? value)
    {
        if (value != null) Preencher(value.Produto);
    }

    private void Preencher(Produto? p)
    {
        id = p?.Id ?? 0;
        Titulo = p == null ? "Novo produto" : "Editar produto";
        Codigo = p?.CodigoBarras ?? "";
        Nome = p?.Nome ?? "";
        Categoria = p?.Categoria ?? "";
        Unidade = p?.Unidade ?? "un";
        Custo = MoedaHelper.Formatar(p?.PrecoCustoCentavos ?? 0);
        Venda = p == null ? "" : MoedaHelper.Formatar(p.PrecoVendaCentavos);
        Ativo = p?.Ativo ?? true;
        Mensagem = "";
    }

    [RelayCommand]
    private void Novo()
    {
        Selecionado = null;
        Preencher(null);
    }

    [RelayCommand]
    private void Salvar()
    {
        try
        {
            service.Salvar(new Produto
            {
                Id = id, CodigoBarras = Codigo, Nome = Nome, Categoria = Categoria,
                PrecoCustoCentavos = MoedaHelper.EmCentavos(Custo),
                PrecoVendaCentavos = MoedaHelper.EmCentavos(Venda),
                Unidade = Unidade, Ativo = Ativo
            });
            Novo();
            Atualizar();
            Mensagem = "Produto salvo.";
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            Mensagem = ex.Message;
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            Mensagem = "Falha ao gravar. Confira o código e o acesso ao banco.";
        }
    }
}
