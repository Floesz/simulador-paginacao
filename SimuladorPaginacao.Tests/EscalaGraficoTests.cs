using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Tests;

public class EscalaGraficoTests
{
    [Theory]
    [InlineData(5, 10, 100, 50)]
    [InlineData(15, 20, 200, 150)]
    [InlineData(12, 20, 200, 120)]
    [InlineData(9, 20, 200, 90)]
    public void Comprimento_e_proporcional_ao_valor(int valor, int maximo, int comprimentoMaximo, int esperado)
    {
        Assert.Equal(esperado, EscalaGrafico.Comprimento(valor, maximo, comprimentoMaximo));
    }

    [Fact]
    public void Valor_igual_ao_maximo_ocupa_o_comprimento_todo()
    {
        Assert.Equal(200, EscalaGrafico.Comprimento(20, 20, 200));
    }

    [Fact]
    public void Valor_zero_nao_desenha_barra()
    {
        Assert.Equal(0, EscalaGrafico.Comprimento(0, 20, 200));
    }

    [Fact]
    public void Maximo_zero_nao_divide_por_zero()
    {
        Assert.Equal(0, EscalaGrafico.Comprimento(5, 0, 200));
    }

    [Fact]
    public void Valor_acima_do_maximo_e_limitado()
    {
        Assert.Equal(200, EscalaGrafico.Comprimento(30, 20, 200));
    }

    [Fact]
    public void Valor_negativo_vira_zero()
    {
        Assert.Equal(0, EscalaGrafico.Comprimento(-3, 20, 200));
    }
}
