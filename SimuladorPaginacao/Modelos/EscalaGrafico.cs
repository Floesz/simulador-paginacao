namespace SimuladorPaginacao.Modelos;

/// <summary>Contas do gráfico de barras, separadas do desenho para poderem ser testadas.</summary>
public static class EscalaGrafico
{
    /// <summary>Comprimento da barra em pixels: proporcional ao valor, de 0 até o máximo.</summary>
    public static int Comprimento(int valor, int maximo, int comprimentoMaximo)
    {
        if (maximo <= 0 || valor <= 0) return 0;                 // sem escala ou sem barra
        if (valor >= maximo) return comprimentoMaximo;           // nunca passa do espaço disponível
        return (int)Math.Round(valor * (double)comprimentoMaximo / maximo);
    }
}
