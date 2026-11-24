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

    // falta, acerto, falta
    private static List<Passo> TresPassos() => new()
    {
        new(1, new int?[] { 1, null }, true, null),
        new(1, new int?[] { 1, null }, false, null),
        new(2, new int?[] { 1, 2 }, true, null),
    };

    [Fact]
    public void Taxa_de_faltas_e_faltas_dividido_por_passos()
    {
        var resultado = new ResultadoSimulacao(TresPassos());

        Assert.Equal(2.0 / 3, resultado.TaxaDeFaltas, 10);
    }

    [Fact]
    public void Taxa_de_faltas_sem_passos_e_zero()
    {
        var resultado = new ResultadoSimulacao(new List<Passo>());

        Assert.Equal(0.0, resultado.TaxaDeFaltas);
    }

    [Fact]
    public void FaltasAte_zero_e_zero()
    {
        var resultado = new ResultadoSimulacao(TresPassos());

        Assert.Equal(0, resultado.FaltasAte(0));
    }

    [Fact]
    public void FaltasAte_conta_so_os_primeiros_passos()
    {
        var resultado = new ResultadoSimulacao(TresPassos());

        Assert.Equal(1, resultado.FaltasAte(1));
        Assert.Equal(1, resultado.FaltasAte(2));
        Assert.Equal(2, resultado.FaltasAte(3));
    }

    [Fact]
    public void FaltasAte_o_total_igual_ao_total_de_faltas()
    {
        var resultado = new ResultadoSimulacao(TresPassos());

        Assert.Equal(resultado.TotalFaltas, resultado.FaltasAte(resultado.Passos.Count));
    }

    [Fact]
    public void FaltasAte_negativo_lanca_excecao()
    {
        var resultado = new ResultadoSimulacao(TresPassos());

        Assert.Throws<ArgumentOutOfRangeException>(() => resultado.FaltasAte(-1));
    }

    [Fact]
    public void FaltasAte_acima_do_total_lanca_excecao()
    {
        var resultado = new ResultadoSimulacao(TresPassos());

        Assert.Throws<ArgumentOutOfRangeException>(() => resultado.FaltasAte(4));
    }
}
