using SimuladorPaginacao.Algoritmos;

namespace SimuladorPaginacao.Tests;

public class FifoTests
{
    private static readonly int[] Classica = { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 };

    // Contagem de faltas: sequência clássica, Belady e casos de borda.
    [Theory]
    [InlineData(new[] { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 }, 3, 15)]
    [InlineData(new[] { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 }, 3, 9)]
    [InlineData(new[] { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 }, 4, 10)]
    [InlineData(new[] { 1, 2, 1, 2 }, 1, 4)]
    [InlineData(new[] { 1, 2, 3, 1, 2, 3 }, 3, 3)]
    [InlineData(new[] { 5, 5, 5, 5 }, 2, 1)]
    public void Conta_faltas_corretamente(int[] refs, int nQuadros, int faltasEsperadas)
    {
        var resultado = new Fifo().Simular(refs, nQuadros);

        Assert.Equal(faltasEsperadas, resultado.TotalFaltas);
        Assert.Equal(refs.Length, resultado.Passos.Count);
    }

    [Fact]
    public void Hit_nao_altera_a_ordem_de_saida()
    {
        // 1,2,3 enchem a memória; o hit em 1 NÃO o torna "mais novo".
        // Ao chegar o 4, sai o 1 (o mais antigo), não o 2.
        var resultado = new Fifo().Simular(new[] { 1, 2, 3, 1, 4 }, 3);

        var ultimo = resultado.Passos[^1];
        Assert.Equal(1, ultimo.Expulsa);
        Assert.Equal(new int?[] { 4, 2, 3 }, ultimo.Quadros);
    }

    [Fact]
    public void Cada_passo_guarda_a_propria_copia_dos_quadros()
    {
        var resultado = new Fifo().Simular(new[] { 1, 2 }, 2);

        Assert.Equal(new int?[] { 1, null }, resultado.Passos[0].Quadros);
        Assert.Equal(new int?[] { 1, 2 }, resultado.Passos[1].Quadros);
        Assert.NotSame(resultado.Passos[0].Quadros, resultado.Passos[1].Quadros);
    }

    [Fact]
    public void Primeira_falta_com_memoria_vazia_nao_expulsa_ninguem()
    {
        var resultado = new Fifo().Simular(new[] { 9 }, 3);

        var passo = resultado.Passos[0];
        Assert.True(passo.Falta);
        Assert.Null(passo.Expulsa);
        Assert.Equal(new int?[] { 9, null, null }, passo.Quadros);
    }

    [Fact]
    public void Paginas_expulsas_na_sequencia_classica()
    {
        var resultado = new Fifo().Simular(Classica, 3);

        var expulsas = resultado.Passos
            .Where(p => p.Expulsa.HasValue)
            .Select(p => p.Expulsa!.Value)
            .ToList();

        // 15 faltas - 3 que só preencheram a memória = 12 expulsões.
        Assert.Equal(new[] { 7, 0, 1, 2, 3, 0, 4, 2, 3, 0, 1, 2 }, expulsas);
        Assert.Equal(new int?[] { 7, 0, 1 }, resultado.Passos[^1].Quadros);
    }

    [Fact]
    public void Sequencia_vazia_nao_gera_passos()
    {
        var resultado = new Fifo().Simular(Array.Empty<int>(), 3);

        Assert.Empty(resultado.Passos);
        Assert.Equal(0, resultado.TotalFaltas);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Numero_de_quadros_invalido_lanca_excecao(int nQuadros)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fifo().Simular(new[] { 1 }, nQuadros));
    }

    [Fact]
    public void Referencias_nulas_lancam_excecao()
    {
        Assert.Throws<ArgumentNullException>(() => new Fifo().Simular(null!, 3));
    }

    [Fact]
    public void Nome_e_FIFO()
    {
        Assert.Equal("FIFO", new Fifo().Nome);
    }
}
