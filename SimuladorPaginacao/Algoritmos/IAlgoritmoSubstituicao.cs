using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Algoritmos;

public interface IAlgoritmoSubstituicao
{
    /// <summary>Nome exibido na interface (ex.: "FIFO").</summary>
    string Nome { get; }

    /// <summary>Simula a sequência de referências com nQuadros quadros.</summary>
    ResultadoSimulacao Simular(IReadOnlyList<int> refs, int nQuadros);
}
