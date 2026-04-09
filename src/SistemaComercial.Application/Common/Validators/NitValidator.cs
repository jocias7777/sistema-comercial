using System.Text.RegularExpressions;

namespace SistemaComercial.Application.Common.Validators;

public static class NitValidator
{
    public static bool IsValid(string? nit)
    {
        if (string.IsNullOrWhiteSpace(nit)) return false;
        if (nit.ToUpper() == "CF") return true;

        var match = Regex.Match(nit, @"^(\d+)-([0-9K])$", RegexOptions.IgnoreCase);
        if (!match.Success) return false;

        var numero = match.Groups[1].Value;
        var verificador = match.Groups[2].Value.ToUpper();

        int suma = 0, factor = 2;
        for (int i = numero.Length - 1; i >= 0; i--)
        {
            suma += int.Parse(numero[i].ToString()) * factor;
            factor = factor == 7 ? 2 : factor + 1;
        }

        int resto = suma % 11;
        string dvCalculado = resto == 0 ? "0" : resto == 1 ? "K" : (11 - resto).ToString();

        return dvCalculado == verificador;
    }

    public static string Normalizar(string? nit)
    {
        if (string.IsNullOrWhiteSpace(nit)) return string.Empty;
        if (nit.ToUpper() == "CF") return "CF";
        return nit.ToUpper().Trim();
    }
}
