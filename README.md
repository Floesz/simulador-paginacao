# Simulador de Memória Virtual e Paginação

Simulador de **substituição de páginas** em C# (.NET 8) com Windows Forms. Projeto A3 da disciplina de **Sistemas Operacionais** (Tema 3: memória virtual e paginação), apresentação em 02/12/2026.

Você informa uma sequência de referências a páginas e o número de quadros. O programa simula **FIFO**, **LRU** e **Ótimo** e mostra, passo a passo, o estado dos quadros, as faltas de página e as páginas expulsas, além de uma comparação entre os três algoritmos.

## Começando em 1 minuto

```bash
git clone https://github.com/Floesz/simulador-paginacao.git
cd simulador-paginacao
dotnet run --project SimuladorPaginacao
```

Requisitos: Windows 10 ou superior e o [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0).

Na janela, clique num dos **Exemplos prontos** (por exemplo "Belady (4 quadros)") e use **Próximo** ou **Play**.

## Como usar a tela

| Controle | O que faz |
|---|---|
| Referências | páginas separadas por vírgula, ponto e vírgula ou espaço (inteiros de 0 a 999, até 100) |
| Quadros | de 1 a 10 |
| Algoritmo | FIFO, LRU ou Ótimo (vale para o resumo e o passo a passo) |
| Simular | valida a entrada, simula e prepara o passo a passo e a comparação |
| Exemplos prontos | preenchem a entrada e já simulam |
| Anterior, Próximo, Play, Reset | percorrem os passos; o Play avança um passo a cada 0,7 s e vira "Pausar" |

**Aba "Passo a passo":** uma coluna por referência e as linhas Referência, Quadro 1..N, Resultado e Expulsa. Vermelho indica falta e verde indica acerto. Os contadores mostram faltas, acertos e taxa de faltas até o passo atual.

**Aba "Comparação":** roda os três algoritmos com a mesma entrada. A tabela destaca em negrito o menor número de faltas, e o gráfico de barras mostra as faltas de cada um (eixo de 0 até o total de referências).

## Atendimento ao edital (Projeto A3, Tema 3)

| Requisito obrigatório | Onde está |
|---|---|
| Código próprio, em linguagem adequada | C# (.NET 8), em `SimuladorPaginacao/` |
| Interface para o usuário interagir | Windows Forms (`FormPrincipal`) |
| Algoritmo ou mecanismo central | FIFO, LRU e Ótimo, em `Algoritmos/` |
| Entrada e resultados verificáveis | referências e quadros digitados (ou exemplos prontos); resultados conferidos pelos testes |
| Resultados compreensíveis | tabela passo a passo colorida, tabela de comparação e gráfico de barras |
| Executável durante a apresentação | `dotnet run`, ou o executável autocontido (veja "Publicar o executável autocontido") |
| Exemplos de testes | 153 testes xUnit e três exemplos prontos na própria tela |
| Explicação técnica | seções "Decisões de projeto" e "Arquitetura" deste README |

| Funcionalidade sugerida para o Tema 3 | Onde está |
|---|---|
| Cadastro da sequência de referências | campo "Referências" |
| Quantidade de quadros | campo "Quadros" (de 1 a 10) |
| Estado da memória a cada acesso | aba "Passo a passo" |
| Identificação de page faults | células vermelhas, linha "Resultado" e contadores |
| FIFO e LRU; Ótimo como referência | `Fifo`, `Lru` e `Otimo` |
| Comparação de page faults entre os algoritmos | aba "Comparação" (tabela e gráfico) |

## Conceitos rápidos

- **Página** é o bloco do espaço virtual do processo, e **quadro** é o bloco da memória física, do mesmo tamanho.
- **Falta de página** (*page fault*): a página pedida não está em nenhum quadro, e o SO precisa buscá-la no disco. Se não há quadro livre, um algoritmo escolhe a página a expulsar.
- **FIFO:** expulsa a página que está há mais tempo na memória.
- **LRU:** expulsa a página que está há mais tempo sem ser usada.
- **Ótimo:** expulsa a página que será usada mais tarde no futuro. Não é realizável na prática, mas serve de piso: nenhum algoritmo faz menos faltas.
- **Anomalia de Belady:** em alguns algoritmos, como o FIFO, aumentar o número de quadros pode aumentar as faltas.

## Resultados esperados

Faltas de página (FIFO / LRU / Ótimo):

| Sequência | Quadros | FIFO | LRU | Ótimo |
|---|---|---|---|---|
| `7,0,1,2,0,3,0,4,2,3,0,3,2,1,2,0,1,7,0,1` (clássica) | 3 | 15 | 12 | 9 |
| `1,2,3,4,1,2,5,1,2,3,4,5` (Belady) | 3 | 9 | 10 | 7 |
| `1,2,3,4,1,2,5,1,2,3,4,5` (Belady) | 4 | 10 | 8 | 6 |

Na sequência de Belady, o FIFO piora de 9 para 10 faltas ao ganhar um quadro, enquanto LRU e Ótimo melhoram. Os testes automatizados conferem todos esses números.

## Decisões de projeto

- Falta com a memória vazia **conta** como falta de página.
- **FIFO:** um acerto não altera a ordem de saída.
- **LRU:** um acerto atualiza o instante de último uso.
- **Ótimo:** página que nunca mais será usada vale "infinito"; em empate, sai a do quadro de menor índice.
- Limites da **entrada** (não dos algoritmos): 1 a 10 quadros, páginas de 0 a 999, até 100 referências.
- Os algoritmos **não conhecem a interface**: devolvem uma lista de passos, e a tela só os reproduz.
- A aplicação não usa bibliotecas de terceiros (só os pacotes de teste).

## Arquitetura

```
SimuladorPaginacao.sln
├── SimuladorPaginacao/                      # aplicativo Windows Forms (net8.0-windows)
│   ├── Algoritmos/
│   │   ├── IAlgoritmoSubstituicao.cs        # contrato: Nome + Simular(refs, nQuadros)
│   │   ├── Fifo.cs, Lru.cs, Otimo.cs
│   │   └── Comparador.cs                    # roda os três com a mesma entrada
│   ├── Modelos/
│   │   ├── Passo.cs, ResultadoSimulacao.cs  # saída da simulação
│   │   ├── LeitorEntrada.cs, ResultadoLeitura.cs   # leitura e validação da entrada
│   │   ├── ReprodutorPassos.cs              # navegação do passo a passo
│   │   ├── LinhaComparacao.cs, EscalaGrafico.cs
│   │   └── Exemplo.cs, Exemplos.cs          # exemplos prontos
│   ├── FormPrincipal.cs (+ .Designer.cs)    # a tela
│   ├── GraficoBarras.cs                     # gráfico desenhado com GDI+
│   └── Program.cs
└── SimuladorPaginacao.Tests/                # testes xUnit
```

Cada algoritmo implementa `IAlgoritmoSubstituicao.Simular(refs, nQuadros)` e devolve um `ResultadoSimulacao`, com a lista de `Passo(Referencia, Quadros, Falta, Expulsa)`.

## Testes

```bash
dotnet test
```

153 testes xUnit:

| Área | Testes |
|---|---|
| FIFO, LRU, Ótimo (exemplos, bordas, desempate) | 15 + 15 + 17 |
| Propriedades da teoria, em 205 sequências com semente fixa e de 1 a 10 quadros (Ótimo nunca pior, Belady, invariantes dos passos) | 25 |
| Leitura e validação da entrada | 36 |
| Resultado, comparação, escala do gráfico, reprodução, exemplos | 10 + 9 + 9 + 10 + 7 |

## Publicar o executável autocontido

Gera um único `.exe` (~68 MB) que roda em Windows 64 bits **sem o .NET instalado**:

```bash
dotnet publish SimuladorPaginacao -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:DebugSymbols=false -o publish
```

A primeira publicação precisa de internet para baixar os pacotes de runtime (se o NuGet não tiver fonte configurada, acrescente `-p:RestoreSources=https://api.nuget.org/v3/index.json`). O `.exe` não é assinado, então o Windows pode mostrar o aviso do SmartScreen ("Mais informações" e "Executar assim mesmo"). A primeira abertura leva alguns segundos.

## Limitações

- Simula só a **política de substituição**: não há tradução de endereços, TLB, disco, tempo de acesso nem *dirty bit*, e é um processo só.
- Testado no Windows 10; o executável não foi assinado.

## Licença

Projeto acadêmico, sem licença definida. Todos os direitos reservados ao autor.
