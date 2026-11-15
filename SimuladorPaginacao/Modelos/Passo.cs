namespace SimuladorPaginacao.Modelos;

/// <summary>O que aconteceu ao processar uma referência.</summary>
/// <param name="Referencia">Página solicitada neste passo.</param>
/// <param name="Quadros">Cópia dos quadros após o passo; null = quadro vazio.</param>
/// <param name="Falta">true se a página não estava na memória (page fault).</param>
/// <param name="Expulsa">Página removida; null se não houve expulsão.</param>
public sealed record Passo(int Referencia, IReadOnlyList<int?> Quadros, bool Falta, int? Expulsa);
