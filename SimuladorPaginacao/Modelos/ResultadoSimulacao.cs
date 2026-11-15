namespace SimuladorPaginacao.Modelos;

/// <summary>Resultado completo de uma simulação: todos os passos, em ordem.</summary>
public sealed class ResultadoSimulacao
{
    public ResultadoSimulacao(IReadOnlyList<Passo> passos)
    {
        ArgumentNullException.ThrowIfNull(passos);
        Passos = passos;
    }

    public IReadOnlyList<Passo> Passos { get; }

    // Calculados a partir dos passos, para não existir dado duplicado.
    public int TotalFaltas => Passos.Count(p => p.Falta);
    public int TotalAcertos => Passos.Count - TotalFaltas;
}
