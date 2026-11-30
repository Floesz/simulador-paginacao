using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Tests;

public class LeitorEntradaTests
{
    // ---------- Entradas válidas ----------

    [Theory]
    [InlineData("7,0,1")]
    [InlineData("7 0 1")]
    [InlineData("7, 0, 1")]
    [InlineData("7;0;1")]
    [InlineData(" 7 ,  0,1 ")]
    [InlineData("7,0,1,")]
    public void Aceita_separadores_comuns(string texto)
    {
        var resultado = LeitorEntrada.Ler(texto, "3");

        Assert.True(resultado.Valido);
        Assert.Equal(new[] { 7, 0, 1 }, resultado.Referencias);
    }

    [Fact]
    public void Entrada_valida_preenche_todos_os_campos()
    {
        var resultado = LeitorEntrada.Ler("7, 0,1;2", "3");

        Assert.True(resultado.Valido);
        Assert.Equal(new[] { 7, 0, 1, 2 }, resultado.Referencias);
        Assert.Equal(3, resultado.NumeroQuadros);
        Assert.Empty(resultado.Erros);
    }

    [Fact]
    public void Quadros_aceitam_espacos_nas_pontas()
    {
        var resultado = LeitorEntrada.Ler("1,2", " 3 ");

        Assert.True(resultado.Valido);
        Assert.Equal(3, resultado.NumeroQuadros);
    }

    [Fact]
    public void Zeros_a_esquerda_sao_aceitos()
    {
        var resultado = LeitorEntrada.Ler("007", "2");

        Assert.True(resultado.Valido);
        Assert.Equal(new[] { 7 }, resultado.Referencias);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData("4", 4)]
    [InlineData("7", 7)]
    [InlineData("10", 10)]
    public void Aceita_quadros_de_1_a_10(string texto, int esperado)
    {
        var resultado = LeitorEntrada.Ler("1,2", texto);

        Assert.True(resultado.Valido);
        Assert.Equal(esperado, resultado.NumeroQuadros);
    }

    [Fact]
    public void Aceita_os_limites_de_pagina_0_e_999()
    {
        var resultado = LeitorEntrada.Ler("0,999", "2");

        Assert.True(resultado.Valido);
        Assert.Equal(new[] { 0, 999 }, resultado.Referencias);
    }

    [Fact]
    public void Virgula_separa_paginas_e_nao_e_decimal()
    {
        // "1,5" são duas páginas (1 e 5), não o número decimal 1,5.
        var resultado = LeitorEntrada.Ler("1,5", "2");

        Assert.True(resultado.Valido);
        Assert.Equal(new[] { 1, 5 }, resultado.Referencias);
    }

    [Fact]
    public void Aceita_exatamente_100_referencias()
    {
        var texto = string.Join(",", Enumerable.Repeat(1, 100));

        var resultado = LeitorEntrada.Ler(texto, "3");

        Assert.True(resultado.Valido);
        Assert.Equal(100, resultado.Referencias.Count);
    }

    // ---------- Referências inválidas ----------

    [Fact]
    public void Rejeita_mais_de_100_referencias()
    {
        var texto = string.Join(",", Enumerable.Repeat(1, 101));

        var resultado = LeitorEntrada.Ler(texto, "3");

        Assert.False(resultado.Valido);
        Assert.Equal("Informe no máximo 100 referências (você informou 101).", Assert.Single(resultado.Erros));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(",,")]
    [InlineData(null)]
    public void Rejeita_referencias_vazias(string? texto)
    {
        var resultado = LeitorEntrada.Ler(texto, "3");

        Assert.False(resultado.Valido);
        Assert.Equal("Informe ao menos uma referência de página.", Assert.Single(resultado.Erros));
    }

    [Fact]
    public void Rejeita_referencia_nao_numerica()
    {
        var resultado = LeitorEntrada.Ler("7,a,1", "3");

        Assert.False(resultado.Valido);
        Assert.Contains("inválidas: a.", Assert.Single(resultado.Erros));
    }

    [Fact]
    public void Rejeita_referencia_negativa()
    {
        var resultado = LeitorEntrada.Ler("7,-1,2", "3");

        Assert.False(resultado.Valido);
        Assert.Contains("inválidas: -1.", Assert.Single(resultado.Erros));
    }

    [Fact]
    public void Rejeita_referencia_decimal()
    {
        var resultado = LeitorEntrada.Ler("2.5", "3");

        Assert.False(resultado.Valido);
        Assert.Contains("inválidas: 2.5.", Assert.Single(resultado.Erros));
    }

    [Fact]
    public void Rejeita_pagina_acima_de_999()
    {
        var resultado = LeitorEntrada.Ler("1000", "3");

        Assert.False(resultado.Valido);
        Assert.Contains("inválidas: 1000.", Assert.Single(resultado.Erros));
    }

    [Fact]
    public void Rejeita_numero_gigante_sem_estourar()
    {
        var resultado = LeitorEntrada.Ler("99999999999", "3");

        Assert.False(resultado.Valido);
        Assert.Contains("inválidas: 99999999999.", Assert.Single(resultado.Erros));
    }

    [Fact]
    public void Lista_todos_os_trechos_invalidos_na_mesma_mensagem()
    {
        var resultado = LeitorEntrada.Ler("a,1,-2,b", "3");

        Assert.False(resultado.Valido);
        Assert.Contains("inválidas: a, -2, b.", Assert.Single(resultado.Erros));
    }

    // ---------- Quadros inválidos ----------

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("11")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("2.5")]
    [InlineData("99999999999")]
    [InlineData(null)]
    public void Rejeita_numero_de_quadros_invalido(string? texto)
    {
        var resultado = LeitorEntrada.Ler("1,2", texto);

        Assert.False(resultado.Valido);
        Assert.Single(resultado.Erros);
        Assert.Empty(resultado.Referencias);   // com erro, nenhum dado parcial é devolvido
        Assert.Equal(0, resultado.NumeroQuadros);
    }

    // ---------- Vários erros ----------

    [Fact]
    public void Acumula_os_erros_dos_dois_campos()
    {
        var resultado = LeitorEntrada.Ler("x", "0");

        Assert.False(resultado.Valido);
        Assert.Equal(2, resultado.Erros.Count);
        Assert.Empty(resultado.Referencias);
        Assert.Equal(0, resultado.NumeroQuadros);
    }
}
