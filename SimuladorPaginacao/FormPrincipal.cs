using System.Globalization;
using SimuladorPaginacao.Algoritmos;
using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao;

public partial class FormPrincipal : Form
{
    private readonly IAlgoritmoSubstituicao[] algoritmos = { new Fifo(), new Lru(), new Otimo() };

    // Guardado para a tabela passo a passo (passo 8) usar sem simular de novo.
    private ResultadoSimulacao? resultadoAtual;

    public FormPrincipal()
    {
        InitializeComponent();

        // Limites vêm do leitor, para a regra existir em um lugar só.
        nudQuadros.Minimum = LeitorEntrada.MinQuadros;
        nudQuadros.Maximum = LeitorEntrada.MaxQuadros;

        // A lista mostra o Nome de cada algoritmo ("FIFO", "LRU", "Ótimo").
        cboAlgoritmo.DisplayMember = nameof(IAlgoritmoSubstituicao.Nome);
        cboAlgoritmo.Items.AddRange(algoritmos);
        cboAlgoritmo.SelectedIndex = 0;
    }

    private void btnSimular_Click(object? sender, EventArgs e)
    {
        var entrada = LeitorEntrada.Ler(
            txtReferencias.Text,
            nudQuadros.Value.ToString(CultureInfo.InvariantCulture));

        if (!entrada.Valido)
        {
            resultadoAtual = null;
            lblResumo.Text = "";
            lblErros.Text = string.Join(Environment.NewLine, entrada.Erros);
            return;
        }

        var algoritmo = (IAlgoritmoSubstituicao)cboAlgoritmo.SelectedItem!;
        resultadoAtual = algoritmo.Simular(entrada.Referencias, entrada.NumeroQuadros);

        lblErros.Text = "";
        lblResumo.Text = $"{algoritmo.Nome}: {resultadoAtual.TotalFaltas} faltas e " +
                         $"{resultadoAtual.TotalAcertos} acertos em {entrada.Referencias.Count} referências.";
    }
}
