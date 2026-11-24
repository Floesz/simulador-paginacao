using SimuladorPaginacao.Algoritmos;
using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Tests;

public class ExemplosTests
{
    private static IAlgoritmoSubstituicao[] Algoritmos() =>
        new IAlgoritmoSubstituicao[] { new Fifo(), new Lru(), new Otimo() };

    [Fact]
    public void Existem_tres_exemplos_com_nomes_diferentes()
    {
        Assert.Equal(3, Exemplos.Todos.Count);
        Assert.Equal(3, Exemplos.Todos.Select(e => e.Nome).Distinct().Count());
    }

    [Fact]
    public void Todos_os_exemplos_passam_pelo_leitor_de_entrada()
    {
        foreach (var exemplo in Exemplos.Todos)
        {
            var leitura = LeitorEntrada.Ler(string.Join(",", exemplo.Referencias), exemplo.Quadros.ToString());

            Assert.True(leitura.Valido, exemplo.Nome);
            Assert.Equal(exemplo.Referencias, leitura.Referencias);
            Assert.Equal(exemplo.Quadros, leitura.NumeroQuadros);
        }
    }

    // Amarra os números escritos nas descrições ao que o simulador realmente calcula.
    [Theory]
    [InlineData(0, 15, 12, 9)]    // Clássica, 3 quadros
    [InlineData(1, 9, 10, 7)]     // Belady, 3 quadros
    [InlineData(2, 10, 8, 6)]     // Belady, 4 quadros
    public void Faltas_de_cada_exemplo_batem_com_o_esperado(int indice, int fifo, int lru, int otimo)
    {
        var exemplo = Exemplos.Todos[indice];

        var linhas = Comparador.Comparar(Algoritmos(), exemplo.Referencias, exemplo.Quadros);

        Assert.Equal(new[] { fifo, lru, otimo }, linhas.Select(l => l.Faltas));
    }

    [Fact]
    public void Todos_os_exemplos_tem_nome_e_descricao()
    {
        foreach (var exemplo in Exemplos.Todos)
        {
            Assert.False(string.IsNullOrWhiteSpace(exemplo.Nome));
            Assert.False(string.IsNullOrWhiteSpace(exemplo.Descricao), exemplo.Nome);
        }
    }

    [Fact]
    public void Os_exemplos_de_Belady_usam_a_mesma_sequencia_com_3_e_4_quadros()
    {
        var com3 = Exemplos.Todos[1];
        var com4 = Exemplos.Todos[2];

        Assert.Equal(com3.Referencias, com4.Referencias);
        Assert.Equal(3, com3.Quadros);
        Assert.Equal(4, com4.Quadros);
    }
}
