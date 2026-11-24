using SimuladorPaginacao.Algoritmos;

namespace SimuladorPaginacao.Tests;

public class ComparadorTests
{
    private static readonly int[] Classica = { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 };
    private static readonly int[] Belady = { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 };

    private static IAlgoritmoSubstituicao[] Todos() =>
        new IAlgoritmoSubstituicao[] { new Fifo(), new Lru(), new Otimo() };

    [Fact]
    public void Devolve_uma_linha_por_algoritmo_com_nome_e_faltas()
    {
        var linhas = Comparador.Comparar(Todos(), Classica, 3);

        Assert.Equal(new[] { "FIFO", "LRU", "Ótimo" }, linhas.Select(l => l.Algoritmo));
        Assert.Equal(new[] { 15, 12, 9 }, linhas.Select(l => l.Faltas));
    }

    [Fact]
    public void Traz_os_acertos_de_cada_algoritmo()
    {
        var linhas = Comparador.Comparar(Todos(), Classica, 3);

        Assert.Equal(new[] { 5, 8, 11 }, linhas.Select(l => l.Acertos));
    }

    [Fact]
    public void Traz_a_taxa_de_faltas_de_cada_algoritmo()
    {
        var linhas = Comparador.Comparar(Todos(), Classica, 3);

        Assert.Equal(0.75, linhas[0].TaxaDeFaltas, 10);
        Assert.Equal(0.60, linhas[1].TaxaDeFaltas, 10);
        Assert.Equal(0.45, linhas[2].TaxaDeFaltas, 10);
    }

    // Belady: com 4 quadros o FIFO piora (9 -> 10); LRU e Ótimo melhoram.
    [Theory]
    [InlineData(3, 9, 10, 7)]
    [InlineData(4, 10, 8, 6)]
    public void Reproduz_os_resultados_da_sequencia_de_Belady(int quadros, int fifo, int lru, int otimo)
    {
        var linhas = Comparador.Comparar(Todos(), Belady, quadros);

        Assert.Equal(new[] { fifo, lru, otimo }, linhas.Select(l => l.Faltas));
    }

    [Fact]
    public void Mantem_a_ordem_dos_algoritmos_recebidos()
    {
        var linhas = Comparador.Comparar(new IAlgoritmoSubstituicao[] { new Lru(), new Fifo() }, Classica, 3);

        Assert.Equal(new[] { "LRU", "FIFO" }, linhas.Select(l => l.Algoritmo));
    }

    [Fact]
    public void Referencias_nulas_lancam_excecao()
    {
        Assert.Throws<ArgumentNullException>(() => Comparador.Comparar(Todos(), null!, 3));
    }

    [Fact]
    public void Algoritmos_nulos_lancam_excecao()
    {
        Assert.Throws<ArgumentNullException>(() => Comparador.Comparar(null!, Classica, 3));
    }

    [Fact]
    public void Sem_algoritmos_devolve_lista_vazia()
    {
        var linhas = Comparador.Comparar(Array.Empty<IAlgoritmoSubstituicao>(), Classica, 3);

        Assert.Empty(linhas);
    }
}
