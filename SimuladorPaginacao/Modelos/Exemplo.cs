namespace SimuladorPaginacao.Modelos;

/// <summary>Uma entrada pronta para demonstração, com um texto sobre o que ela mostra.</summary>
public sealed record Exemplo(string Nome, IReadOnlyList<int> Referencias, int Quadros, string Descricao);
