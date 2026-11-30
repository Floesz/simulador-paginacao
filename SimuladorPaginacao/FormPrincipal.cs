using System.Globalization;
using SimuladorPaginacao.Algoritmos;
using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao;

public partial class FormPrincipal : Form
{
    private static readonly Color CorFalta = Color.FromArgb(255, 205, 205);   // vermelho claro
    private static readonly Color CorAcerto = Color.FromArgb(200, 240, 200);  // verde claro
    private const int LarguraColuna = 60;

    private readonly IAlgoritmoSubstituicao[] algoritmos = { new Fifo(), new Lru(), new Otimo() };

    // O resultado completo da simulação e quantos passos já foram revelados na tela.
    private ResultadoSimulacao? resultadoAtual;
    private ReprodutorPassos? reprodutor;

    private readonly Font fonteNegrito;   // destaca, na comparação, o algoritmo com menos faltas

    public FormPrincipal()
    {
        InitializeComponent();

        // Limites vêm do leitor, para a regra existir em um lugar só.
        nudQuadros.Minimum = LeitorEntrada.MinQuadros;
        nudQuadros.Maximum = LeitorEntrada.MaxQuadros;
        lblQuadros.Text = $"Quadros ({LeitorEntrada.MinQuadros} a {LeitorEntrada.MaxQuadros}):";

        // A lista mostra o Nome de cada algoritmo ("FIFO", "LRU", "Ótimo").
        cboAlgoritmo.DisplayMember = nameof(IAlgoritmoSubstituicao.Nome);
        cboAlgoritmo.Items.AddRange(algoritmos);
        cboAlgoritmo.SelectedIndex = 0;

        // A legenda usa as mesmas cores da tabela.
        lblLegendaFalta.BackColor = CorFalta;
        lblLegendaAcerto.BackColor = CorAcerto;

        fonteNegrito = new Font(dgvComparacao.Font, FontStyle.Bold);
        FormClosed += (_, _) => fonteNegrito.Dispose();
        ConfigurarComparacao();
        CriarBotoesDeExemplo();

        Atualizar();
    }

    // ---------- Simular ----------

    private void btnSimular_Click(object? sender, EventArgs e)
    {
        PararPlay();

        var entrada = LeitorEntrada.Ler(
            txtReferencias.Text,
            nudQuadros.Value.ToString(CultureInfo.InvariantCulture));

        if (!entrada.Valido)
        {
            resultadoAtual = null;
            reprodutor = null;
            // Erro e resumo ocupam o mesmo lugar na tela: só um aparece por vez.
            lblResumo.Text = "";
            lblResumo.Visible = false;
            lblErros.Text = string.Join(Environment.NewLine, entrada.Erros);
            lblErros.Visible = true;
            LimparComparacao();
            MontarTabela();
            Atualizar();
            return;
        }

        var algoritmo = (IAlgoritmoSubstituicao)cboAlgoritmo.SelectedItem!;
        resultadoAtual = algoritmo.Simular(entrada.Referencias, entrada.NumeroQuadros);
        reprodutor = new ReprodutorPassos(resultadoAtual.Passos.Count);

        // Erro e resumo ocupam o mesmo lugar na tela: só um aparece por vez.
        lblErros.Text = "";
        lblErros.Visible = false;
        lblResumo.Text = $"{algoritmo.Nome}: {resultadoAtual.TotalFaltas} faltas e " +
                         $"{resultadoAtual.TotalAcertos} acertos em {entrada.Referencias.Count} referências.";
        lblResumo.Visible = true;

        // A comparação roda os três algoritmos com a mesma entrada, qualquer que seja o escolhido.
        PreencherComparacao(
            Comparador.Comparar(algoritmos, entrada.Referencias, entrada.NumeroQuadros),
            entrada.Referencias.Count);

        MontarTabela();
        Atualizar();
    }

    // ---------- Controles de reprodução ----------

    private void btnProximo_Click(object? sender, EventArgs e)
    {
        PararPlay();
        reprodutor?.Avancar();
        Atualizar();
    }

    private void btnAnterior_Click(object? sender, EventArgs e)
    {
        PararPlay();
        reprodutor?.Voltar();
        Atualizar();
    }

    private void btnReset_Click(object? sender, EventArgs e)
    {
        PararPlay();
        reprodutor?.Reiniciar();
        Atualizar();
    }

    private void btnPlay_Click(object? sender, EventArgs e)
    {
        if (reprodutor is null) return;

        if (timerPlay.Enabled)          // já estava rodando: o botão virou "Pausar"
        {
            PararPlay();
            return;
        }

        if (reprodutor.Terminou) reprodutor.Reiniciar();   // no fim, recomeça do zero
        timerPlay.Start();
        btnPlay.Text = "Pausar";
        Atualizar();
    }

    private void timerPlay_Tick(object? sender, EventArgs e)
    {
        if (reprodutor is null || !reprodutor.Avancar())
        {
            PararPlay();
            return;
        }

        if (!reprodutor.PodeAvancar) PararPlay();   // chegou ao último passo
        Atualizar();
    }

    private void PararPlay()
    {
        timerPlay.Stop();
        btnPlay.Text = "Play";
    }

    // Liga e desliga os botões e redesenha a tabela conforme o estado atual.
    private void Atualizar()
    {
        var r = reprodutor;

        lblPasso.Text = r is null ? "" : $"Passo {r.Visiveis} de {r.Total}";
        lblContadores.Text = TextoDosContadores();
        btnAnterior.Enabled = r is not null && r.PodeVoltar;
        btnProximo.Enabled = r is not null && r.PodeAvancar;
        btnPlay.Enabled = r is not null;
        btnReset.Enabled = r is not null && r.PodeVoltar;

        AtualizarTabela();
    }

    // ---------- Tabela passo a passo ----------

    // Cria as colunas (uma por referência) e as linhas, ainda vazias.
    private void MontarTabela()
    {
        dgvPassos.Columns.Clear();
        if (resultadoAtual is null) return;

        int nQuadros = resultadoAtual.Passos[0].Quadros.Count;

        for (int i = 0; i < resultadoAtual.Passos.Count; i++)
        {
            dgvPassos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = (i + 1).ToString(),   // instante do passo
                Width = LarguraColuna,
                SortMode = DataGridViewColumnSortMode.NotSortable,
            });
        }

        // Linhas: Referência, Quadro 1..N, Resultado, Expulsa.
        dgvPassos.Rows.Add(nQuadros + 3);
        dgvPassos.Rows[0].HeaderCell.Value = "Referência";
        for (int q = 0; q < nQuadros; q++)
            dgvPassos.Rows[q + 1].HeaderCell.Value = $"Quadro {q + 1}";
        dgvPassos.Rows[nQuadros + 1].HeaderCell.Value = "Resultado";
        dgvPassos.Rows[nQuadros + 2].HeaderCell.Value = "Expulsa";
    }

    // Preenche só as colunas dos passos já revelados; as outras ficam em branco.
    private void AtualizarTabela()
    {
        if (resultadoAtual is null || reprodutor is null) return;

        int nQuadros = resultadoAtual.Passos[0].Quadros.Count;

        for (int c = 0; c < resultadoAtual.Passos.Count; c++)
        {
            var passo = resultadoAtual.Passos[c];
            bool visivel = c < reprodutor.Visiveis;
            int destaque = PosicaoDaPagina(passo);    // quadro onde a página referenciada está
            Color cor = passo.Falta ? CorFalta : CorAcerto;

            Celula(0, c, visivel ? passo.Referencia.ToString() : "", Color.White);

            for (int q = 0; q < nQuadros; q++)
            {
                string texto = visivel ? passo.Quadros[q]?.ToString() ?? "" : "";
                Celula(q + 1, c, texto, visivel && q == destaque ? cor : Color.White);
            }

            Celula(nQuadros + 1, c, visivel ? (passo.Falta ? "FALTA" : "acerto") : "",
                   visivel ? cor : Color.White);
            Celula(nQuadros + 2, c, visivel ? passo.Expulsa?.ToString() ?? "-" : "", Color.White);
        }

        // Rola até a última coluna revelada.
        int cabem = Math.Max(1, (dgvPassos.ClientSize.Width - dgvPassos.RowHeadersWidth) / LarguraColuna);
        dgvPassos.FirstDisplayedScrollingColumnIndex = Math.Max(0, reprodutor.Visiveis - cabem);
        dgvPassos.CurrentCell = null;   // tira a seta de "linha atual"
        dgvPassos.ClearSelection();
    }

    private void Celula(int linha, int coluna, string texto, Color fundo)
    {
        var celula = dgvPassos[coluna, linha];
        celula.Value = texto;
        celula.Style.BackColor = fundo;
    }

    // Depois de qualquer passo, a página referenciada sempre está nos quadros.
    private static int PosicaoDaPagina(Passo passo)
    {
        for (int i = 0; i < passo.Quadros.Count; i++)
            if (passo.Quadros[i] == passo.Referencia) return i;
        return -1;
    }

    // Tabela só para leitura: não deixa a seleção azul cobrir as cores.
    private void dgvPassos_SelectionChanged(object? sender, EventArgs e)
    {
        dgvPassos.ClearSelection();
    }

    // ---------- Exemplos prontos ----------

    // Um botão por exemplo da lista: acrescentar um exemplo em Exemplos.cs cria o botão sozinho.
    private void CriarBotoesDeExemplo()
    {
        for (int i = 0; i < Exemplos.Todos.Count; i++)
        {
            var exemplo = Exemplos.Todos[i];
            var botao = new Button
            {
                Name = $"btnExemplo{i}",
                Text = exemplo.Nome,
                // O botão se ajusta ao texto: tamanhos fixos em pixels não acompanham a escala
                // do formulário (controles criados no código ficam menores que os do designer).
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(8, 4, 8, 4),
                Margin = new Padding(0, 0, 6, 0),
                UseVisualStyleBackColor = true,
            };
            botao.Click += (_, _) => CarregarExemplo(exemplo);
            pnlExemplos.Controls.Add(botao);
        }
    }

    // Preenche a entrada com o exemplo e já simula. O algoritmo escolhido na lista não muda.
    private void CarregarExemplo(Exemplo exemplo)
    {
        txtReferencias.Text = string.Join(",", exemplo.Referencias);
        nudQuadros.Value = exemplo.Quadros;

        // Depois de preencher, porque mudar a entrada apaga o texto do exemplo (EntradaAlterada).
        lblExemplo.Text = $"{exemplo.Nome}: {exemplo.Descricao}";

        btnSimular_Click(btnSimular, EventArgs.Empty);
    }

    // Se a pessoa editar a entrada, o texto do exemplo deixa de valer e some.
    private void EntradaAlterada(object? sender, EventArgs e)
    {
        lblExemplo.Text = "";
    }

    // ---------- Contadores ----------

    // Faltas e acertos só dos passos já revelados (o resumo do topo mostra o total final).
    private string TextoDosContadores()
    {
        if (resultadoAtual is null || reprodutor is null) return "";

        int faltas = resultadoAtual.FaltasAte(reprodutor.Visiveis);
        int acertos = reprodutor.Visiveis - faltas;
        string taxa = reprodutor.Visiveis == 0 ? "—" : $"{100.0 * faltas / reprodutor.Visiveis:0}%";

        return $"Faltas: {faltas}   Acertos: {acertos}   Taxa de faltas: {taxa}";
    }

    // ---------- Comparação ----------

    private void ConfigurarComparacao()
    {
        dgvComparacao.Columns.Add("colAlgoritmo", "Algoritmo");
        dgvComparacao.Columns.Add("colFaltas", "Faltas");
        dgvComparacao.Columns.Add("colAcertos", "Acertos");
        dgvComparacao.Columns.Add("colTaxa", "Taxa de faltas");

        int[] larguras = { 110, 80, 80, 130 };
        for (int i = 0; i < larguras.Length; i++)
        {
            dgvComparacao.Columns[i].Width = larguras[i];
            dgvComparacao.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }

    private void PreencherComparacao(IReadOnlyList<LinhaComparacao> linhas, int totalReferencias)
    {
        dgvComparacao.Rows.Clear();
        int menorNumeroDeFaltas = linhas.Min(l => l.Faltas);

        foreach (var linha in linhas)
        {
            int indice = dgvComparacao.Rows.Add(
                linha.Algoritmo, linha.Faltas, linha.Acertos, $"{linha.TaxaDeFaltas * 100:0}%");

            if (linha.Faltas == menorNumeroDeFaltas)
                dgvComparacao.Rows[indice].DefaultCellStyle.Font = fonteNegrito;
        }

        dgvComparacao.ClearSelection();
        graficoBarras.Definir(linhas, totalReferencias);   // o eixo vai de 0 até o total de referências
    }

    private void LimparComparacao()
    {
        dgvComparacao.Rows.Clear();
        graficoBarras.Limpar();
    }
}
