using System.IO;
using System.Windows;
using MercadoApp.Data;
using MercadoApp.Data.Repositories;
using MercadoApp.Services;
using MercadoApp.Wpf.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MercadoApp.Wpf;

public partial class App : Application
{
    private ServiceProvider? services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            var pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MercadoApp");
            Directory.CreateDirectory(pasta);
            var arquivo = Path.Combine(pasta, "mercado.db");
            services = new ServiceCollection()
                .AddDbContextFactory<AppDbContext>(o => o.UseSqlite($"Data Source={arquivo}"))
                .AddSingleton<ProdutoRepository>()
                .AddSingleton<ProdutoService>()
                .AddTransient<ProdutosViewModel>()
                .BuildServiceProvider();
            using (var db = services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext())
                db.Database.Migrate();
            MainWindow = new MainWindow { DataContext = services.GetRequiredService<ProdutosViewModel>() };
            MainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Falha ao abrir o mercado.\n{ex.GetBaseException().Message}", "Alan’s Market");
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        services?.Dispose();
        base.OnExit(e);
    }
}
