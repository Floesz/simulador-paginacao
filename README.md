# Simulador de Memória Virtual e Paginação

Projeto A3 da disciplina de **Sistemas Operacionais** (Tema 3: simulador de memória virtual e paginação).

Aplicação desktop em **C# (.NET 8) com Windows Forms** que simula a substituição de páginas com três algoritmos: **FIFO**, **LRU** e **Ótimo**. Ela mostra, passo a passo, o estado dos quadros de memória, as faltas de página e as páginas expulsas. Há testes automatizados com **xUnit**.

> Apresentação: 02/12/2026 · Autoria individual

## Funcionalidades

- Entrada de uma sequência de referências a páginas e do número de quadros.
- Simulação com FIFO, LRU e Ótimo (Belady/OPT).
- Reprodução passo a passo: referência atual, conteúdo dos quadros, falta de página (sim/não) e página expulsa.
- Total de faltas por algoritmo, para comparação.

## Requisitos

- Windows 10 ou superior
- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (opcional) com a carga de trabalho "Desenvolvimento para desktop com .NET"

## Como executar

```bash
git clone https://github.com/Floesz/simulador-paginacao.git
cd simulador-paginacao
dotnet run --project <PastaDoProjetoWinForms>
```

## Como rodar os testes

```bash
dotnet test
```

## Arquitetura

A lógica de simulação é separada da interface. A interface apenas reproduz os passos já calculados.

```
<Solução>.sln
├── <ProjetoWinForms>/
│   ├── Algoritmos/   # FIFO, LRU, Ótimo (implementam IAlgoritmoSubstituicao)
│   ├── Modelos/      # ResultadoSimulacao, Passo
│   └── (Forms)       # interface Windows Forms
└── <ProjetoTestes>/  # testes xUnit
```

- `IAlgoritmoSubstituicao.Simular(refs, nQuadros)` devolve um `ResultadoSimulacao`.
- `ResultadoSimulacao` contém a lista de `Passo(Referencia, Quadros, Falta, Expulsa)`.

## Testes e resultados esperados

Número de faltas de página (FIFO / LRU / Ótimo):

| Sequência | Quadros | FIFO | LRU | Ótimo |
|---|---|---|---|---|
| `7,0,1,2,0,3,0,4,2,3,0,3,2,1,2,0,1,7,0,1` (clássica) | 3 | 15 | 12 | 9 |
| `1,2,3,4,1,2,5,1,2,3,4,5` (anomalia de Belady) | 3 | 9 | 10 | 7 |
| `1,2,3,4,1,2,5,1,2,3,4,5` (anomalia de Belady) | 4 | 10 | 8 | 6 |

No caso de Belady, o FIFO tem **mais** faltas com 4 quadros (10) do que com 3 (9). Esse é o comportamento esperado da anomalia.

## Status

- [ ] Modelos e interface `IAlgoritmoSubstituicao`
- [ ] FIFO, LRU e Ótimo
- [ ] Testes xUnit
- [ ] Interface Windows Forms
- [ ] Documentação final / apresentação

## Licença

Projeto acadêmico, sem licença definida. Todos os direitos reservados ao autor.
