using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Algoritmos;

/// <summary>
/// FIFO: ao faltar quadro, sai a página que está há mais tempo na memória.
/// Um acerto (hit) não muda a ordem de saída.
/// </summary>
public sealed class Fifo : IAlgoritmoSubstituicao
{
    public string Nome => "FIFO";

    public ResultadoSimulacao Simular(IReadOnlyList<int> refs, int nQuadros)
    {
        ArgumentNullException.ThrowIfNull(refs);
        ArgumentOutOfRangeException.ThrowIfLessThan(nQuadros, 1);

        var quadros = new int?[nQuadros];   // null = quadro vazio
        var passos = new List<Passo>();
        int proximo = 0;                    // índice do quadro mais antigo (o próximo a ser substituído)

        foreach (int pagina in refs)
        {
            bool falta = !quadros.Contains(pagina);
            int? expulsa = null;

            if (falta)
            {
                expulsa = quadros[proximo];          // continua null se o quadro estava vazio
                quadros[proximo] = pagina;
                proximo = (proximo + 1) % nQuadros;  // avança em círculo
            }

            // Clone: cada passo guarda a sua própria cópia dos quadros.
            passos.Add(new Passo(pagina, (int?[])quadros.Clone(), falta, expulsa));
        }

        return new ResultadoSimulacao(passos);
    }
}
