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

    /// <summary>Faltas divididas pelo total de referências (0 se não há passos).</summary>
    public double TaxaDeFaltas => Passos.Count == 0 ? 0 : (double)TotalFaltas / Passos.Count;

    /// <summary>Faltas nos primeiros 'quantidade' passos (contadores durante a reprodução).</summary>
    public int FaltasAte(int quantidade)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantidade);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantidade, Passos.Count);
        return Passos.Take(quantidade).Count(p => p.Falta);
    }
}
