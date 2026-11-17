using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Algoritmos;

/// <summary>
/// Ótimo (OPT): ao faltar quadro, sai a página que será usada mais tarde no futuro
/// (ou que nunca mais será usada). Serve de referência: nenhum algoritmo faz menos faltas.
/// </summary>
public sealed class Otimo : IAlgoritmoSubstituicao
{
    public string Nome => "Ótimo";

    public ResultadoSimulacao Simular(IReadOnlyList<int> refs, int nQuadros)
    {
        ArgumentNullException.ThrowIfNull(refs);
        ArgumentOutOfRangeException.ThrowIfLessThan(nQuadros, 1);

        var quadros = new int?[nQuadros];   // null = quadro vazio
        var passos = new List<Passo>();

        for (int atual = 0; atual < refs.Count; atual++)
        {
            int pagina = refs[atual];
            int indice = Array.IndexOf<int?>(quadros, pagina);  // -1 se a página não está na memória
            bool falta = indice < 0;
            int? expulsa = null;

            if (falta)
            {
                indice = EscolherQuadro(quadros, refs, atual);
                expulsa = quadros[indice];                       // continua null se estava vazio
                quadros[indice] = pagina;
            }

            // Clone: cada passo guarda a sua própria cópia dos quadros.
            passos.Add(new Passo(pagina, (int?[])quadros.Clone(), falta, expulsa));
        }

        return new ResultadoSimulacao(passos);
    }

    // Primeiro quadro vazio, se houver; senão o quadro cuja página será usada mais longe.
    // Empate (várias nunca mais usadas): fica o de menor índice, por causa do '>' estrito.
    private static int EscolherQuadro(int?[] quadros, IReadOnlyList<int> refs, int atual)
    {
        int escolhido = 0;
        int maisLonge = -1;

        for (int i = 0; i < quadros.Length; i++)
        {
            if (quadros[i] is null) return i;

            int proximoUso = ProximoUso(refs, atual, quadros[i]!.Value);
            if (proximoUso > maisLonge)
            {
                maisLonge = proximoUso;
                escolhido = i;
            }
        }
        return escolhido;
    }

    // Posição da próxima referência à página depois do instante atual; int.MaxValue se nunca mais.
    private static int ProximoUso(IReadOnlyList<int> refs, int atual, int pagina)
    {
        for (int j = atual + 1; j < refs.Count; j++)
            if (refs[j] == pagina) return j;
        return int.MaxValue;
    }
}
