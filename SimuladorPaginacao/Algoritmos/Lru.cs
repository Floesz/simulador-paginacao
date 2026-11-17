using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Algoritmos;

/// <summary>
/// LRU: ao faltar quadro, sai a página que está há mais tempo sem ser usada.
/// Um acerto (hit) atualiza o instante de último uso da página.
/// </summary>
public sealed class Lru : IAlgoritmoSubstituicao
{
    public string Nome => "LRU";

    public ResultadoSimulacao Simular(IReadOnlyList<int> refs, int nQuadros)
    {
        ArgumentNullException.ThrowIfNull(refs);
        ArgumentOutOfRangeException.ThrowIfLessThan(nQuadros, 1);

        var quadros = new int?[nQuadros];   // null = quadro vazio
        var ultimoUso = new int[nQuadros];  // instante da última referência a cada quadro
        var passos = new List<Passo>();
        int instante = 0;

        foreach (int pagina in refs)
        {
            instante++;
            int indice = Array.IndexOf<int?>(quadros, pagina);  // -1 se a página não está na memória
            bool falta = indice < 0;
            int? expulsa = null;

            if (falta)
            {
                indice = EscolherQuadro(quadros, ultimoUso);
                expulsa = quadros[indice];                       // continua null se estava vazio
                quadros[indice] = pagina;
            }

            ultimoUso[indice] = instante;  // acabou de ser usada, seja acerto ou carga

            // Clone: cada passo guarda a sua própria cópia dos quadros.
            passos.Add(new Passo(pagina, (int?[])quadros.Clone(), falta, expulsa));
        }

        return new ResultadoSimulacao(passos);
    }

    // Primeiro quadro vazio, se houver; senão o menos recentemente usado.
    private static int EscolherQuadro(int?[] quadros, int[] ultimoUso)
    {
        int escolhido = 0;
        for (int i = 0; i < quadros.Length; i++)
        {
            if (quadros[i] is null) return i;
            if (ultimoUso[i] < ultimoUso[escolhido]) escolhido = i;
        }
        return escolhido;
    }
}
