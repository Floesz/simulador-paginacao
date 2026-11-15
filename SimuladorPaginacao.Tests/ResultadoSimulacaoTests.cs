using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Tests;

public class ResultadoSimulacaoTests
{
    [Fact]
    public void Conta_faltas_e_acertos()
    {
        // falta, acerto, falta
        var passos = new List<Passo>
        {
            new(1, new int?[] { 1, null }, true, null),
            new(1, new int?[] { 1, null }, false, null),
            new(2, new int?[] { 1, 2 }, true, null),
        };

        var resultado = new ResultadoSimulacao(passos);

        Assert.Equal(2, resultado.TotalFaltas);
        Assert.Equal(1, resultado.TotalAcertos);
    }

    [Fact]
    public void Sem_passos_zera_contadores()
    {
        var resultado = new ResultadoSimulacao(new List<Passo>());

        Assert.Equal(0, resultado.TotalFaltas);
        Assert.Equal(0, resultado.TotalAcertos);
    }

    [Fact]
    public void Passos_nulos_lancam_excecao()
    {
        Assert.Throws<ArgumentNullException>(() => new ResultadoSimulacao(null!));
    }
}
