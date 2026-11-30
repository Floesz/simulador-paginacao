using System.Globalization;

namespace SimuladorPaginacao.Modelos;

/// <summary>Converte os textos digitados em dados validados. Não conhece a tela.</summary>
public static class LeitorEntrada
{
    public const int MinQuadros = 1;
    public const int MaxQuadros = 10;
    public const int MaxPagina = 999;
    public const int MaxReferencias = 100;

    private static readonly char[] Separadores = { ',', ';', ' ', '\t', '\r', '\n' };

    public static ResultadoLeitura Ler(string? textoReferencias, string? textoQuadros)
    {
        var erros = new List<string>();
        var referencias = LerReferencias(textoReferencias, erros);
        int quadros = LerQuadros(textoQuadros, erros);

        bool valido = erros.Count == 0;
        return new ResultadoLeitura(
            valido ? referencias : Array.Empty<int>(),
            valido ? quadros : 0,
            erros);
    }

    private static List<int> LerReferencias(string? texto, List<string> erros)
    {
        var referencias = new List<int>();
        var invalidos = new List<string>();
        var partes = (texto ?? "").Split(Separadores, StringSplitOptions.RemoveEmptyEntries);

        foreach (var parte in partes)
        {
            // NumberStyles.None: só dígitos (sem sinal, sem ponto, sem espaço).
            if (int.TryParse(parte, NumberStyles.None, CultureInfo.InvariantCulture, out int pagina)
                && pagina <= MaxPagina)
                referencias.Add(pagina);
            else
                invalidos.Add(parte);
        }

        if (partes.Length == 0)
            erros.Add("Informe ao menos uma referência de página.");
        else if (invalidos.Count > 0)
            erros.Add($"Referências inválidas: {string.Join(", ", invalidos)}. Use inteiros de 0 a {MaxPagina}.");
        else if (referencias.Count > MaxReferencias)
            erros.Add($"Informe no máximo {MaxReferencias} referências (você informou {referencias.Count}).");

        return referencias;
    }

    private static int LerQuadros(string? texto, List<string> erros)
    {
        string limpo = (texto ?? "").Trim();

        if (limpo.Length == 0)
        {
            erros.Add("Informe o número de quadros.");
            return 0;
        }

        if (!int.TryParse(limpo, NumberStyles.None, CultureInfo.InvariantCulture, out int quadros)
            || quadros < MinQuadros || quadros > MaxQuadros)
        {
            erros.Add($"Número de quadros inválido: '{limpo}'. Use um inteiro de {MinQuadros} a {MaxQuadros}.");
            return 0;
        }

        return quadros;
    }
}
