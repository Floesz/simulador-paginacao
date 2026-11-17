using SimuladorPaginacao.Algoritmos;

namespace SimuladorPaginacao.Tests;

public class OtimoTests
{
    private static readonly int[] Classica = { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 };

    // Contagem de faltas: sequência clássica, Belady e casos de borda.
    [Theory]
    [InlineData(new[] { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 }, 3, 9)]
    [InlineData(new[] { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 }, 3, 7)]
    [InlineData(new[] { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 }, 4, 6)]
    [InlineData(new[] { 1, 2, 1, 2 }, 1, 4)]
    [InlineData(new[] { 1, 2, 3, 1, 2, 3 }, 3, 3)]
    [InlineData(new[] { 5, 5, 5, 5 }, 2, 1)]
    public void Conta_faltas_corretamente(int[] refs, int nQuadros, int faltasEsperadas)
    {
        var resultado = new Otimo().Simular(refs, nQuadros);

        Assert.Equal(faltasEsperadas, resultado.TotalFaltas);
        Assert.Equal(refs.Length, resultado.Passos.Count);
    }

    [Fact]
    public void Expulsa_a_pagina_usada_mais_longe_no_futuro()
    {
        // Quando chega o 4, os próximos usos são: 1 -> posição 4, 2 -> 5, 3 -> 6.
        // A 3 é a mais distante, então ela sai.
        var resultado = new Otimo().Simular(new[] { 1, 2, 3, 4, 1, 2, 3 }, 3);

        var passo = resultado.Passos[3];
        Assert.Equal(3, passo.Expulsa);
        Assert.Equal(new int?[] { 1, 2, 4 }, passo.Quadros);
    }

    [Fact]
    public void Desempate_com_paginas_que_nunca_mais_voltam_sai_o_menor_indice()
    {
        // Ao chegar o 4: 1 e 3 nunca mais voltam (empate); a 2 volta.
        // Sai a 1, que está no quadro de menor índice.
        var resultado = new Otimo().Simular(new[] { 1, 2, 3, 4, 2 }, 3);

        var passo = resultado.Passos[3];
        Assert.Equal(1, passo.Expulsa);
        Assert.Equal(new int?[] { 4, 2, 3 }, passo.Quadros);
    }

    [Fact]
    public void Desempate_nao_escolhe_o_primeiro_quadro_se_ele_volta_a_ser_usado()
    {
        // Ao chegar o 4: 2 e 3 nunca mais voltam (empate); a 1 volta.
        // Sai a 2 (quadro 1), e não a 1 (quadro 0).
        var resultado = new Otimo().Simular(new[] { 1, 2, 3, 4, 1 }, 3);

        var passo = resultado.Passos[3];
        Assert.Equal(2, passo.Expulsa);
        Assert.Equal(new int?[] { 1, 4, 3 }, passo.Quadros);
    }

    [Fact]
    public void Cada_passo_guarda_a_propria_copia_dos_quadros()
    {
        var resultado = new Otimo().Simular(new[] { 1, 2 }, 2);

        Assert.Equal(new int?[] { 1, null }, resultado.Passos[0].Quadros);
        Assert.Equal(new int?[] { 1, 2 }, resultado.Passos[1].Quadros);
        Assert.NotSame(resultado.Passos[0].Quadros, resultado.Passos[1].Quadros);
    }

    [Fact]
    public void Primeira_falta_com_memoria_vazia_nao_expulsa_ninguem()
    {
        var resultado = new Otimo().Simular(new[] { 9 }, 3);

        var passo = resultado.Passos[0];
        Assert.True(passo.Falta);
        Assert.Null(passo.Expulsa);
        Assert.Equal(new int?[] { 9, null, null }, passo.Quadros);
    }

    [Fact]
    public void Paginas_expulsas_na_sequencia_classica()
    {
        var resultado = new Otimo().Simular(Classica, 3);

        var expulsas = resultado.Passos
            .Where(p => p.Expulsa.HasValue)
            .Select(p => p.Expulsa!.Value)
            .ToList();

        // 9 faltas - 3 que só preencheram a memória = 6 expulsões.
        Assert.Equal(new[] { 7, 1, 0, 4, 3, 2 }, expulsas);
        Assert.Equal(new int?[] { 7, 0, 1 }, resultado.Passos[^1].Quadros);
    }

    [Fact]
    public void Sequencia_vazia_nao_gera_passos()
    {
        var resultado = new Otimo().Simular(Array.Empty<int>(), 3);

        Assert.Empty(resultado.Passos);
        Assert.Equal(0, resultado.TotalFaltas);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Numero_de_quadros_invalido_lanca_excecao(int nQuadros)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Otimo().Simular(new[] { 1 }, nQuadros));
    }

    [Fact]
    public void Referencias_nulas_lancam_excecao()
    {
        Assert.Throws<ArgumentNullException>(() => new Otimo().Simular(null!, 3));
    }

    [Fact]
    public void Nome_e_Otimo()
    {
        Assert.Equal("Ótimo", new Otimo().Nome);
    }
}
