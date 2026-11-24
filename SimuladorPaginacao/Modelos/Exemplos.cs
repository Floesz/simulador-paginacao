namespace SimuladorPaginacao.Modelos;

/// <summary>Os exemplos prontos da apresentação. São só dados: não conhecem a tela nem os algoritmos.</summary>
public static class Exemplos
{
    private static readonly int[] Classica = { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 };
    private static readonly int[] Belady = { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 };

    public static IReadOnlyList<Exemplo> Todos { get; } = new[]
    {
        new Exemplo("Clássica", Classica, 3,
            "sequência clássica de livro-texto com 3 quadros: FIFO 15 faltas, LRU 12 e Ótimo 9. O Ótimo é o piso."),
        new Exemplo("Belady (3 quadros)", Belady, 3,
            "sequência de Belady com 3 quadros: FIFO 9 faltas, LRU 10 e Ótimo 7. Guarde o número do FIFO: 9."),
        new Exemplo("Belady (4 quadros)", Belady, 4,
            "mesma sequência com 4 quadros: o FIFO piora, de 9 para 10 faltas (anomalia de Belady), " +
            "enquanto o LRU melhora de 10 para 8 e o Ótimo de 7 para 6."),
    };
}
