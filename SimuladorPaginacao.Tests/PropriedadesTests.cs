using SimuladorPaginacao.Algoritmos;

namespace SimuladorPaginacao.Tests;

public class PropriedadesTests
{
    private static readonly int[] Belady = { 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5 };
    private static readonly int[] Classica = { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1 };

    // Os nomes (texto) deixam o xUnit listar um teste por algoritmo.
    public static IEnumerable<object[]> Nomes => new[]
    {
        new object[] { "FIFO" }, new object[] { "LRU" }, new object[] { "Ótimo" },
    };

    public static IEnumerable<object[]> NomesDeAlgoritmosDePilha => new[]
    {
        new object[] { "LRU" }, new object[] { "Ótimo" },
    };

    private static IAlgoritmoSubstituicao Criar(string nome) => nome switch
    {
        "FIFO" => new Fifo(),
        "LRU" => new Lru(),
        "Ótimo" => new Otimo(),
        _ => throw new ArgumentException($"Algoritmo desconhecido: {nome}"),
    };

    // Sequências fixas + 200 aleatórias com semente fixa (resultado sempre igual).
    private static List<int[]> Sequencias()
    {
        var lista = new List<int[]>
        {
            Belady, Classica, new[] { 1, 2, 1, 2 }, new[] { 5, 5, 5, 5 }, Array.Empty<int>(),
        };

        var aleatorio = new Random(2026);
        for (int i = 0; i < 200; i++)
        {
            int tamanho = aleatorio.Next(1, 41);
            lista.Add(Enumerable.Range(0, tamanho).Select(_ => aleatorio.Next(0, 15)).ToArray());
        }
        return lista;
    }

    private static int Faltas(IAlgoritmoSubstituicao algoritmo, int[] refs, int quadros)
        => algoritmo.Simular(refs, quadros).TotalFaltas;

    private static string Descrever(int[] refs, int quadros)
        => $"refs=[{string.Join(",", refs)}], quadros={quadros}";

    // ---------- Anomalia de Belady ----------

    [Fact]
    public void Fifo_sofre_a_anomalia_de_Belady()
    {
        Assert.Equal(9, Faltas(new Fifo(), Belady, 3));
        Assert.Equal(10, Faltas(new Fifo(), Belady, 4));  // mais quadros, mais faltas
    }

    [Fact]
    public void Lru_nao_piora_com_mais_quadros_na_sequencia_de_Belady()
    {
        Assert.True(Faltas(new Lru(), Belady, 4) <= Faltas(new Lru(), Belady, 3));
    }

    [Fact]
    public void Otimo_nao_piora_com_mais_quadros_na_sequencia_de_Belady()
    {
        Assert.True(Faltas(new Otimo(), Belady, 4) <= Faltas(new Otimo(), Belady, 3));
    }

    // ---------- Comparações entre algoritmos ----------

    [Fact]
    public void Otimo_nunca_tem_mais_faltas_que_FIFO_e_LRU()
    {
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
            {
                int otimo = Faltas(new Otimo(), refs, q);
                int fifo = Faltas(new Fifo(), refs, q);
                int lru = Faltas(new Lru(), refs, q);
                Assert.True(otimo <= fifo && otimo <= lru,
                    $"{Descrever(refs, q)}: ótimo={otimo}, fifo={fifo}, lru={lru}");
            }
    }

    [Fact]
    public void Com_um_quadro_os_tres_algoritmos_fazem_o_mesmo_numero_de_faltas()
    {
        foreach (var refs in Sequencias())
        {
            int fifo = Faltas(new Fifo(), refs, 1);
            int lru = Faltas(new Lru(), refs, 1);
            int otimo = Faltas(new Otimo(), refs, 1);
            Assert.True(fifo == lru && lru == otimo, $"{Descrever(refs, 1)}: {fifo}/{lru}/{otimo}");
        }
    }

    [Theory]
    [MemberData(nameof(NomesDeAlgoritmosDePilha))]
    public void Algoritmos_de_pilha_nao_pioram_com_mais_quadros(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
        {
            int anterior = int.MaxValue;
            for (int q = 1; q <= 10; q++)
            {
                int faltas = Faltas(algoritmo, refs, q);
                Assert.True(faltas <= anterior, $"{Descrever(refs, q)}: {faltas} faltas > {anterior} com um quadro a menos");
                anterior = faltas;
            }
        }
    }

    // ---------- Invariantes dos passos (valem para os três) ----------

    [Theory]
    [MemberData(nameof(Nomes))]
    public void Faltas_mais_acertos_igual_ao_numero_de_referencias(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
            {
                var resultado = algoritmo.Simular(refs, q);
                string onde = Descrever(refs, q);

                Assert.True(resultado.Passos.Count == refs.Length, onde);  // um passo por referência
                Assert.True(resultado.TotalFaltas + resultado.TotalAcertos == refs.Length, onde);
                for (int i = 0; i < refs.Length; i++)
                    Assert.True(resultado.Passos[i].Referencia == refs[i], onde);  // na mesma ordem
            }
    }

    [Theory]
    [MemberData(nameof(Nomes))]
    public void Quadros_nunca_tem_paginas_repetidas(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
                foreach (var passo in algoritmo.Simular(refs, q).Passos)
                {
                    var presentes = passo.Quadros.Where(p => p.HasValue).Select(p => p!.Value).ToList();
                    string onde = Descrever(refs, q);

                    Assert.True(passo.Quadros.Count == q, onde);
                    Assert.True(presentes.Count == presentes.Distinct().Count(), onde);
                }
    }

    [Theory]
    [MemberData(nameof(Nomes))]
    public void Pagina_referenciada_esta_nos_quadros_apos_o_passo(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
                foreach (var passo in algoritmo.Simular(refs, q).Passos)
                    Assert.True(passo.Quadros.Contains(passo.Referencia), Descrever(refs, q));
    }

    [Theory]
    [MemberData(nameof(Nomes))]
    public void Pagina_expulsa_e_consistente_com_o_estado_anterior(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
            {
                IReadOnlyList<int?> antes = new int?[q];  // memória começa vazia
                string onde = Descrever(refs, q);

                foreach (var passo in algoritmo.Simular(refs, q).Passos)
                {
                    bool estavaNaMemoria = antes.Contains(passo.Referencia);
                    bool memoriaCheia = antes.All(p => p.HasValue);

                    Assert.True(passo.Falta == !estavaNaMemoria, onde);   // falta <=> página ausente
                    if (passo.Falta && memoriaCheia)
                        Assert.True(passo.Expulsa.HasValue && antes.Contains(passo.Expulsa), onde);
                    else
                        Assert.True(passo.Expulsa is null, onde);          // sem expulsão se acerto ou se havia quadro vazio

                    antes = passo.Quadros;
                }
            }
    }

    // ---------- Limites de faltas ----------

    [Theory]
    [MemberData(nameof(Nomes))]
    public void Faltas_nunca_sao_menores_que_o_numero_de_paginas_distintas(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
                Assert.True(Faltas(algoritmo, refs, q) >= refs.Distinct().Count(), Descrever(refs, q));
    }

    [Theory]
    [MemberData(nameof(Nomes))]
    public void Com_quadros_suficientes_so_ha_faltas_de_carga(string nome)
    {
        var algoritmo = Criar(nome);
        foreach (var refs in Sequencias())
            for (int q = 1; q <= 10; q++)
            {
                int distintas = refs.Distinct().Count();
                if (q >= distintas)
                    Assert.True(Faltas(algoritmo, refs, q) == distintas, Descrever(refs, q));
            }
    }
}
