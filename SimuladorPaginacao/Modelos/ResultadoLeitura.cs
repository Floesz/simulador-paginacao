namespace SimuladorPaginacao.Modelos;

/// <summary>Resultado de ler e validar o que o usuário digitou.</summary>
/// <remarks>Se houver erros, Referencias vem vazia e NumeroQuadros vale 0.</remarks>
public sealed record ResultadoLeitura(
    IReadOnlyList<int> Referencias,
    int NumeroQuadros,
    IReadOnlyList<string> Erros)
{
    public bool Valido => Erros.Count == 0;
}
