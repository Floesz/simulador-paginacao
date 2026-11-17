using SimuladorPaginacao.Algoritmos;

namespace SimuladorPaginacao.Tests;

public class LruTests
{
    private static readonly int[] Classica = { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 };

    // Contagem de faltas: sequência clássica, Belady e casos de borda.
    [Theory]
    [InlineData(new[] { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 }, 3, 12)]
    [InlineData(new[] { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 }, 3, 10)]
    [InlineData(new[] { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 }, 4, 8)]
    [InlineData(new[] { 1, 2, 1, 2 }, 1, 4)]
    [InlineData(new[] { 1, 2, 3, 1, 2, 3 }, 3, 3)]
    [InlineData(new[] { 5, 5, 5, 5 }, 2, 1)]
    public void Conta_faltas_corretamente(int[] refs, int nQuadros, int faltasEsperadas)
    {
        var resultado = new Lru().Simular(refs, nQuadros);

        Assert.Equal(faltasEsperadas, resultado.TotalFaltas);
        Assert.Equal(refs.Length, resultado.Passos.Count);
    }

    [Fact]
    public void Hit_atualiza_o_ultimo_uso()
    {
        // 1,2,3 enchem a memória; o hit em 1 o torna o mais recente.
        // Ao chegar o 4, sai o 2 (o menos recentemente usado), não o 1.
        var resultado = new Lru().Simular(new[] { 1, 2, 3, 1, 4 }, 3);

        var ultimo = resultado.Passos[^1];
        Assert.Equal(2, ultimo.Expulsa);
        Assert.Equal(new int?[] { 1, 4, 3 }, ultimo.Quadros);
    }

    [Fact]
    public void Cada_passo_guarda_a_propria_copia_dos_quadros()
    {
        var resultado = new Lru().Simular(new[] { 1, 2 }, 2);

        Assert.Equal(new int?[] { 1, null }, resultado.Passos[0].Quadros);
        Assert.Equal(new int?[] { 1, 2 }, resultado.Passos[1].Quadros);
        Assert.NotSame(resultado.Passos[0].Quadros, resultado.Passos[1].Quadros);
    }

    [Fact]
    public void Primeira_falta_com_memoria_vazia_nao_expulsa_ninguem()
    {
        var resultado = new Lru().Simular(new[] { 9 }, 3);

        var passo = resultado.Passos[0];
        Assert.True(passo.Falta);
        Assert.Null(passo.Expulsa);
        Assert.Equal(new int?[] { 9, null, null }, passo.Quadros);
    }

    [Fact]
    public void Paginas_expulsas_na_sequencia_classica()
    {
        var resultado = new Lru().Simular(Classica, 3);

        var expulsas = resultado.Passos
            .Where(p => p.Expulsa.HasValue)
            .Select(p => p.Expulsa!.Value)
            .ToList();

        // 12 faltas - 3 que só preencheram a memória = 9 expulsões.
        Assert.Equal(new[] { 7, 1, 2, 3, 0, 4, 0, 3, 2 }, expulsas);
        Assert.Equal(new int?[] { 1, 0, 7 }, resultado.Passos[^1].Quadros);
    }

    [Fact]
    public void Sequencia_vazia_nao_gera_passos()
    {
        var resultado = new Lru().Simular(Array.Empty<int>(), 3);

        Assert.Empty(resultado.Passos);
        Assert.Equal(0, resultado.TotalFaltas);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Numero_de_quadros_invalido_lanca_excecao(int nQuadros)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Lru().Simular(new[] { 1 }, nQuadros));
    }

    [Fact]
    public void Referencias_nulas_lancam_excecao()
    {
        Assert.Throws<ArgumentNullException>(() => new Lru().Simular(null!, 3));
    }

    [Fact]
    public void Nome_e_LRU()
    {
        Assert.Equal("LRU", new Lru().Nome);
    }
}
