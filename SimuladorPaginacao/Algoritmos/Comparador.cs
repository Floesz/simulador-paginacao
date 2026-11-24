using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Algoritmos;

/// <summary>Roda vários algoritmos com a mesma entrada para compará-los. Não conhece a tela.</summary>
public static class Comparador
{
    /// <summary>Uma linha por algoritmo, na ordem recebida.</summary>
    public static IReadOnlyList<LinhaComparacao> Comparar(
        IEnumerable<IAlgoritmoSubstituicao> algoritmos, IReadOnlyList<int> refs, int nQuadros)
    {
        ArgumentNullException.ThrowIfNull(algoritmos);
        ArgumentNullException.ThrowIfNull(refs);

        return algoritmos.Select(algoritmo =>
        {
            var resultado = algoritmo.Simular(refs, nQuadros);
            return new LinhaComparacao(
                algoritmo.Nome, resultado.TotalFaltas, resultado.TotalAcertos, resultado.TaxaDeFaltas);
        }).ToList();
    }
}
