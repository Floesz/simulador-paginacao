using System.Drawing.Drawing2D;
using System.Drawing.Text;
using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao;

/// <summary>
/// Gráfico de barras horizontais desenhado com GDI+. Só lê os dados que recebe:
/// não conhece os algoritmos nem a tela principal.
/// </summary>
public sealed class GraficoBarras : Control
{
    // Uma cor só: o nome de cada barra já diz qual é o algoritmo.
    private static readonly Color CorBarra = Color.FromArgb(42, 120, 214);
    private static readonly Color CorTexto = Color.FromArgb(11, 11, 11);
    private static readonly Color CorTextoSecundario = Color.FromArgb(82, 81, 78);
    private static readonly Color CorGrade = Color.FromArgb(225, 224, 217);
    private static readonly Color CorBase = Color.FromArgb(195, 194, 183);

    private const int EspessuraBarra = 24;    // limite de espessura do padrão de gráficos
    private const int EspacoEntreBarras = 14;
    private const int RaioDaPonta = 4;        // só a ponta é arredondada; o lado da base é reto
    private const int TopoDaArea = 52;        // espaço do título (pode ocupar duas linhas)
    private const int MargemDireita = 48;     // espaço para o valor depois de uma barra cheia

    private IReadOnlyList<LinhaComparacao> linhas = Array.Empty<LinhaComparacao>();
    private int maximo;

    public GraficoBarras()
    {
        DoubleBuffered = true;   // evita piscar ao redesenhar
        ResizeRedraw = true;
        BackColor = Color.White;
        AccessibleRole = AccessibleRole.Chart;
        AccessibleName = "Gráfico de barras: faltas de página por algoritmo";
    }

    /// <param name="maximo">Valor que ocupa a largura toda (aqui, o total de referências).</param>
    public void Definir(IReadOnlyList<LinhaComparacao> novasLinhas, int maximo)
    {
        linhas = novasLinhas;
        this.maximo = maximo;
        AccessibleDescription = string.Join("; ", novasLinhas.Select(l => $"{l.Algoritmo}: {l.Faltas} faltas"));
        Invalidate();
    }

    public void Limpar() => Definir(Array.Empty<LinhaComparacao>(), 0);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using var fonteTitulo = new Font(Font, FontStyle.Bold);
        using var pincelTexto = new SolidBrush(CorTexto);
        using var pincelSecundario = new SolidBrush(CorTextoSecundario);

        g.DrawString("Faltas de página por algoritmo (menos é melhor)", fonteTitulo, pincelTexto,
                     new RectangleF(8, 8, Width - 16, 40));

        if (linhas.Count == 0)
        {
            g.DrawString("Simule para ver a comparação.", Font, pincelSecundario, 8, TopoDaArea);
            return;
        }

        // Nomes à esquerda (largura medida pelo maior nome), barras no meio, valor na ponta.
        int larguraNomes = (int)Math.Ceiling(linhas.Max(l => g.MeasureString(l.Algoritmo, Font).Width)) + 12;
        var area = new Rectangle(
            8 + larguraNomes, TopoDaArea,
            Math.Max(40, Width - 8 - larguraNomes - MargemDireita),
            linhas.Count * (EspessuraBarra + EspacoEntreBarras));

        DesenharGrade(g, area, pincelSecundario);
        DesenharBarras(g, area, pincelTexto);

        using var penaBase = new Pen(CorBase, 1);
        g.DrawLine(penaBase, area.Left, area.Top, area.Left, area.Bottom);   // linha de base (valor 0)

        g.DrawString($"Escala: de 0 até {maximo} (total de referências)", Font, pincelSecundario,
                     8, area.Bottom + 28);
    }

    // Cinco linhas verticais (0, 25%, 50%, 75%, 100% do máximo) com os números embaixo.
    private void DesenharGrade(Graphics g, Rectangle area, Brush pincelNumeros)
    {
        using var penaGrade = new Pen(CorGrade, 1);
        using var centro = new StringFormat { Alignment = StringAlignment.Center };

        for (int i = 0; i <= 4; i++)
        {
            int x = area.Left + area.Width * i / 4;
            g.DrawLine(penaGrade, x, area.Top, x, area.Bottom);
            g.DrawString((maximo * i / 4.0).ToString("0.#"), Font, pincelNumeros, x, area.Bottom + 4, centro);
        }
    }

    private void DesenharBarras(Graphics g, Rectangle area, Brush pincelTexto)
    {
        using var pincelBarra = new SolidBrush(CorBarra);
        using var aDireita = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        using var aEsquerda = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };

        for (int i = 0; i < linhas.Count; i++)
        {
            var linha = linhas[i];
            int y = area.Top + i * (EspessuraBarra + EspacoEntreBarras) + EspacoEntreBarras / 2;
            int comprimento = EscalaGrafico.Comprimento(linha.Faltas, maximo, area.Width);

            // Nome do algoritmo, à esquerda da base.
            g.DrawString(linha.Algoritmo, Font, pincelTexto,
                         new RectangleF(0, y, area.Left - 8, EspessuraBarra), aDireita);

            if (comprimento > 0)
            {
                using var caminho = BarraComPontaArredondada(new Rectangle(area.Left, y, comprimento, EspessuraBarra));
                g.FillPath(pincelBarra, caminho);
            }

            // Valor na ponta da barra, em tinta escura (o texto nunca usa a cor da barra).
            g.DrawString(linha.Faltas.ToString(), Font, pincelTexto,
                         new RectangleF(area.Left + comprimento + 6, y, 40, EspessuraBarra), aEsquerda);
        }
    }

    // Lado esquerdo (base) reto; só a ponta direita tem cantos arredondados.
    private static GraphicsPath BarraComPontaArredondada(Rectangle r)
    {
        var caminho = new GraphicsPath();
        int d = RaioDaPonta * 2;

        if (r.Width <= d)   // barra curta demais para arredondar
        {
            caminho.AddRectangle(r);
            return caminho;
        }

        caminho.AddLine(r.Left, r.Top, r.Right - RaioDaPonta, r.Top);
        caminho.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        caminho.AddLine(r.Right, r.Top + RaioDaPonta, r.Right, r.Bottom - RaioDaPonta);
        caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        caminho.AddLine(r.Right - RaioDaPonta, r.Bottom, r.Left, r.Bottom);
        caminho.CloseFigure();
        return caminho;
    }
}
