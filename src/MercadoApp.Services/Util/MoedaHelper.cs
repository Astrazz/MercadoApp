using System.Globalization;
using System.Text.RegularExpressions;

namespace MercadoApp.Services.Util;

public static class MoedaHelper
{
    private static readonly CultureInfo Brasil = CultureInfo.GetCultureInfo("pt-BR");

    public static string Formatar(long centavos) => "R$ " + (centavos / 100m).ToString("N2", Brasil);

    public static long EmCentavos(string texto)
    {
        var valor = texto.Trim();
        if (valor.StartsWith("R$", StringComparison.Ordinal))
            valor = valor[2..].Trim();

        if (!Regex.IsMatch(valor, @"^-?(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?$")
            || !decimal.TryParse(valor, NumberStyles.Number, Brasil, out var numero)
            || numero > long.MaxValue / 100m || numero < long.MinValue / 100m)
            throw new FormatException("Informe o preço no formato 19,90.");

        return (long)(numero * 100m);
    }
}

