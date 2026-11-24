namespace SimuladorPaginacao.Modelos;

/// <summary>Controla quantos passos já foram revelados na reprodução. Não conhece a tela.</summary>
public sealed class ReprodutorPassos
{
    public ReprodutorPassos(int totalPassos)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalPassos);
        Total = totalPassos;
    }

    public int Total { get; }
    public int Visiveis { get; private set; }   // 0 = nenhum passo revelado ainda

    public bool PodeAvancar => Visiveis < Total;
    public bool PodeVoltar => Visiveis > 0;
    public bool Terminou => Total > 0 && Visiveis == Total;

    /// <returns>true se avançou; false se já estava no fim.</returns>
    public bool Avancar()
    {
        if (!PodeAvancar) return false;
        Visiveis++;
        return true;
    }

    /// <returns>true se voltou; false se já estava no início.</returns>
    public bool Voltar()
    {
        if (!PodeVoltar) return false;
        Visiveis--;
        return true;
    }

    public void Reiniciar() => Visiveis = 0;
}
