namespace SimuladorPaginacao.Modelos;

/// <summary>Uma linha da comparação: o resultado de um algoritmo para a mesma entrada.</summary>
public sealed record LinhaComparacao(string Algoritmo, int Faltas, int Acertos, double TaxaDeFaltas);
