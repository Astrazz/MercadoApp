# Alan’s Market

Aplicativo local para Windows com .NET 10, WPF, MVVM, EF Core e SQLite.

## Executar no PowerShell

```powershell
cd C:\dev\MercadoApp
dotnet restore
dotnet build
dotnet test
dotnet run --project src/MercadoApp.Wpf
```

O primeiro início aplica as migrações em `%LOCALAPPDATA%\MercadoApp\mercado.db`. Cada usuário do Windows tem um banco próprio. A fábrica de design usa design.db separadamente. Para novas migrações, execute `dotnet tool restore` e `dotnet ef migrations add Nome --project src/MercadoApp.Data`.

## Cadastro

Informe código, nome, unidade, custo e preço de venda (ex. 19,90). Cada produto começa com saldo zero. Selecione uma linha para editar. Desmarque Produto ativo e salve para inativar. Use Incluir inativos para reativar. Um código inativo continua reservado.

Valores monetários são inteiros em centavos, quantidades em milésimos e horários em UTC. Os testes usam SQLite em memória.

## Próximas fases

Implementar entradas, ajustes com justificativa e estoque mínimo. Depois, PDV com baixa transacional, dinheiro e troco, PIX simulado, relatórios e distribuição. A integração Ton depende de confirmação do fabricante.
