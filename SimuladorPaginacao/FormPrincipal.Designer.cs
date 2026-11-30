namespace SimuladorPaginacao;

partial class FormPrincipal
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle estiloCelulas = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloCabecalho = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloCelulasComparacao = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloCabecalhoComparacao = new DataGridViewCellStyle();
        lblReferencias = new Label();
        txtReferencias = new TextBox();
        lblQuadros = new Label();
        nudQuadros = new NumericUpDown();
        lblAlgoritmo = new Label();
        cboAlgoritmo = new ComboBox();
        btnSimular = new Button();
        lblErros = new Label();
        lblResumo = new Label();
        lblExemplosTitulo = new Label();
        pnlExemplos = new FlowLayoutPanel();
        lblExemplo = new Label();
        tabControl = new TabControl();
        tabPassos = new TabPage();
        btnAnterior = new Button();
        btnProximo = new Button();
        btnPlay = new Button();
        btnReset = new Button();
        lblPasso = new Label();
        lblLegendaFalta = new Label();
        lblLegendaAcerto = new Label();
        lblContadores = new Label();
        dgvPassos = new DataGridView();
        tabComparacao = new TabPage();
        dgvComparacao = new DataGridView();
        lblNotaComparacao = new Label();
        graficoBarras = new GraficoBarras();
        timerPlay = new System.Windows.Forms.Timer(components);
        ((System.ComponentModel.ISupportInitialize)nudQuadros).BeginInit();
        tabControl.SuspendLayout();
        tabPassos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPassos).BeginInit();
        tabComparacao.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvComparacao).BeginInit();
        SuspendLayout();
        //
        // lblReferencias
        //
        lblReferencias.AutoSize = true;
        lblReferencias.Location = new Point(16, 16);
        lblReferencias.Name = "lblReferencias";
        lblReferencias.TabIndex = 0;
        lblReferencias.Text = "Referências (páginas):";
        //
        // txtReferencias
        //
        txtReferencias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtReferencias.Location = new Point(16, 40);
        txtReferencias.Name = "txtReferencias";
        txtReferencias.PlaceholderText = "ex.: 7,0,1,2,0,3,0,4,2,3,0,3,2,1,2,0,1,7,0,1";
        txtReferencias.Size = new Size(868, 23);
        txtReferencias.TabIndex = 1;
        txtReferencias.TextChanged += EntradaAlterada;
        //
        // lblQuadros
        //
        lblQuadros.AutoSize = true;
        lblQuadros.Location = new Point(16, 84);
        lblQuadros.Name = "lblQuadros";
        lblQuadros.TabIndex = 2;
        lblQuadros.Text = "Quadros (1 a 10):";
        //
        // nudQuadros
        //
        nudQuadros.Location = new Point(16, 108);
        nudQuadros.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        nudQuadros.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudQuadros.Name = "nudQuadros";
        nudQuadros.Size = new Size(100, 23);
        nudQuadros.TabIndex = 3;
        nudQuadros.Value = new decimal(new int[] { 3, 0, 0, 0 });
        nudQuadros.ValueChanged += EntradaAlterada;
        //
        // lblAlgoritmo
        //
        lblAlgoritmo.AutoSize = true;
        lblAlgoritmo.Location = new Point(140, 84);
        lblAlgoritmo.Name = "lblAlgoritmo";
        lblAlgoritmo.TabIndex = 4;
        lblAlgoritmo.Text = "Algoritmo:";
        //
        // cboAlgoritmo
        //
        cboAlgoritmo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAlgoritmo.FormattingEnabled = true;
        cboAlgoritmo.Location = new Point(140, 108);
        cboAlgoritmo.Name = "cboAlgoritmo";
        cboAlgoritmo.Size = new Size(170, 23);
        cboAlgoritmo.TabIndex = 5;
        //
        // btnSimular
        //
        btnSimular.Location = new Point(330, 105);
        btnSimular.Name = "btnSimular";
        btnSimular.Size = new Size(120, 30);
        btnSimular.TabIndex = 6;
        btnSimular.Text = "Simular";
        btnSimular.UseVisualStyleBackColor = true;
        btnSimular.Click += btnSimular_Click;
        //
        // lblErros
        //
        lblErros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblErros.ForeColor = Color.Firebrick;
        lblErros.Location = new Point(16, 148);
        lblErros.Name = "lblErros";
        lblErros.Size = new Size(868, 36);
        lblErros.TabIndex = 7;
        //
        // lblResumo
        //
        lblResumo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblResumo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblResumo.Location = new Point(16, 148);
        lblResumo.Name = "lblResumo";
        lblResumo.Size = new Size(868, 28);
        lblResumo.TabIndex = 8;
        //
        // lblExemplosTitulo
        //
        lblExemplosTitulo.AutoSize = true;
        lblExemplosTitulo.Location = new Point(470, 84);
        lblExemplosTitulo.Name = "lblExemplosTitulo";
        lblExemplosTitulo.TabIndex = 7;
        lblExemplosTitulo.Text = "Exemplos prontos:";
        //
        // pnlExemplos
        //
        pnlExemplos.Location = new Point(470, 105);
        pnlExemplos.Name = "pnlExemplos";
        pnlExemplos.Size = new Size(414, 32);
        pnlExemplos.TabIndex = 7;
        pnlExemplos.WrapContents = false;
        //
        // tabControl
        //
        tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabControl.Controls.Add(tabPassos);
        tabControl.Controls.Add(tabComparacao);
        tabControl.Location = new Point(16, 186);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(868, 458);
        tabControl.TabIndex = 9;
        //
        // tabPassos
        //
        tabPassos.Controls.Add(dgvPassos);
        tabPassos.Controls.Add(lblContadores);
        tabPassos.Controls.Add(lblLegendaAcerto);
        tabPassos.Controls.Add(lblLegendaFalta);
        tabPassos.Controls.Add(lblPasso);
        tabPassos.Controls.Add(btnReset);
        tabPassos.Controls.Add(btnPlay);
        tabPassos.Controls.Add(btnProximo);
        tabPassos.Controls.Add(btnAnterior);
        tabPassos.Location = new Point(4, 24);
        tabPassos.Name = "tabPassos";
        tabPassos.Padding = new Padding(3);
        tabPassos.Size = new Size(860, 430);
        tabPassos.TabIndex = 0;
        tabPassos.Text = "Passo a passo";
        tabPassos.UseVisualStyleBackColor = true;
        //
        // btnAnterior
        //
        btnAnterior.Enabled = false;
        btnAnterior.Location = new Point(8, 10);
        btnAnterior.Name = "btnAnterior";
        btnAnterior.Size = new Size(100, 30);
        btnAnterior.TabIndex = 0;
        btnAnterior.Text = "Anterior";
        btnAnterior.UseVisualStyleBackColor = true;
        btnAnterior.Click += btnAnterior_Click;
        //
        // btnProximo
        //
        btnProximo.Enabled = false;
        btnProximo.Location = new Point(116, 10);
        btnProximo.Name = "btnProximo";
        btnProximo.Size = new Size(100, 30);
        btnProximo.TabIndex = 1;
        btnProximo.Text = "Próximo";
        btnProximo.UseVisualStyleBackColor = true;
        btnProximo.Click += btnProximo_Click;
        //
        // btnPlay
        //
        btnPlay.Enabled = false;
        btnPlay.Location = new Point(224, 10);
        btnPlay.Name = "btnPlay";
        btnPlay.Size = new Size(100, 30);
        btnPlay.TabIndex = 2;
        btnPlay.Text = "Play";
        btnPlay.UseVisualStyleBackColor = true;
        btnPlay.Click += btnPlay_Click;
        //
        // btnReset
        //
        btnReset.Enabled = false;
        btnReset.Location = new Point(332, 10);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(100, 30);
        btnReset.TabIndex = 3;
        btnReset.Text = "Reset";
        btnReset.UseVisualStyleBackColor = true;
        btnReset.Click += btnReset_Click;
        //
        // lblPasso
        //
        lblPasso.AutoSize = true;
        lblPasso.Location = new Point(452, 17);
        lblPasso.Name = "lblPasso";
        lblPasso.TabIndex = 4;
        //
        // lblLegendaFalta
        //
        lblLegendaFalta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLegendaFalta.BackColor = Color.FromArgb(255, 205, 205);
        lblLegendaFalta.Location = new Point(684, 13);
        lblLegendaFalta.Name = "lblLegendaFalta";
        lblLegendaFalta.Size = new Size(80, 24);
        lblLegendaFalta.TabIndex = 5;
        lblLegendaFalta.Text = "Falta";
        lblLegendaFalta.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblLegendaAcerto
        //
        lblLegendaAcerto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLegendaAcerto.BackColor = Color.FromArgb(200, 240, 200);
        lblLegendaAcerto.Location = new Point(772, 13);
        lblLegendaAcerto.Name = "lblLegendaAcerto";
        lblLegendaAcerto.Size = new Size(80, 24);
        lblLegendaAcerto.TabIndex = 6;
        lblLegendaAcerto.Text = "Acerto";
        lblLegendaAcerto.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblContadores
        //
        lblContadores.AutoSize = true;
        lblContadores.Location = new Point(8, 50);
        lblContadores.Name = "lblContadores";
        lblContadores.TabIndex = 7;
        //
        // dgvPassos
        //
        dgvPassos.AllowUserToAddRows = false;
        dgvPassos.AllowUserToDeleteRows = false;
        dgvPassos.AllowUserToResizeColumns = false;
        dgvPassos.AllowUserToResizeRows = false;
        dgvPassos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPassos.BackgroundColor = Color.White;
        estiloCabecalho.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvPassos.ColumnHeadersDefaultCellStyle = estiloCabecalho;
        dgvPassos.ColumnHeadersHeight = 24;
        dgvPassos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        estiloCelulas.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvPassos.DefaultCellStyle = estiloCelulas;
        dgvPassos.Location = new Point(8, 78);
        dgvPassos.MultiSelect = false;
        dgvPassos.Name = "dgvPassos";
        dgvPassos.ReadOnly = true;
        dgvPassos.RowHeadersWidth = 130;
        dgvPassos.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        dgvPassos.RowTemplate.Height = 22;
        dgvPassos.Size = new Size(844, 344);
        dgvPassos.TabIndex = 8;
        dgvPassos.TabStop = false;
        dgvPassos.SelectionChanged += dgvPassos_SelectionChanged;
        //
        // tabComparacao
        //
        tabComparacao.Controls.Add(lblExemplo);
        tabComparacao.Controls.Add(graficoBarras);
        tabComparacao.Controls.Add(lblNotaComparacao);
        tabComparacao.Controls.Add(dgvComparacao);
        tabComparacao.Location = new Point(4, 24);
        tabComparacao.Name = "tabComparacao";
        tabComparacao.Padding = new Padding(3);
        tabComparacao.Size = new Size(860, 430);
        tabComparacao.TabIndex = 1;
        tabComparacao.Text = "Comparação";
        tabComparacao.UseVisualStyleBackColor = true;
        //
        // dgvComparacao
        //
        dgvComparacao.AllowUserToAddRows = false;
        dgvComparacao.AllowUserToDeleteRows = false;
        dgvComparacao.AllowUserToResizeColumns = false;
        dgvComparacao.AllowUserToResizeRows = false;
        dgvComparacao.BackgroundColor = Color.White;
        estiloCabecalhoComparacao.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvComparacao.ColumnHeadersDefaultCellStyle = estiloCabecalhoComparacao;
        dgvComparacao.ColumnHeadersHeight = 28;
        dgvComparacao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        estiloCelulasComparacao.Alignment = DataGridViewContentAlignment.MiddleCenter;
        estiloCelulasComparacao.SelectionBackColor = Color.White;
        estiloCelulasComparacao.SelectionForeColor = Color.Black;
        dgvComparacao.DefaultCellStyle = estiloCelulasComparacao;
        dgvComparacao.Location = new Point(8, 12);
        dgvComparacao.MultiSelect = false;
        dgvComparacao.Name = "dgvComparacao";
        dgvComparacao.ReadOnly = true;
        dgvComparacao.RowHeadersVisible = false;
        dgvComparacao.RowTemplate.Height = 28;
        dgvComparacao.Size = new Size(420, 120);
        dgvComparacao.TabIndex = 0;
        dgvComparacao.TabStop = false;
        //
        // lblNotaComparacao
        //
        lblNotaComparacao.AutoSize = true;
        lblNotaComparacao.Location = new Point(8, 140);
        lblNotaComparacao.Name = "lblNotaComparacao";
        lblNotaComparacao.TabIndex = 1;
        lblNotaComparacao.Text = "Em negrito: menor número de faltas.";
        //
        // lblExemplo
        //
        lblExemplo.Location = new Point(8, 172);
        lblExemplo.Name = "lblExemplo";
        lblExemplo.Size = new Size(430, 90);
        lblExemplo.TabIndex = 3;
        //
        // graficoBarras
        //
        graficoBarras.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        graficoBarras.Location = new Point(448, 12);
        graficoBarras.Name = "graficoBarras";
        graficoBarras.Size = new Size(404, 232);
        graficoBarras.TabIndex = 2;
        //
        // timerPlay
        //
        timerPlay.Interval = 700;
        timerPlay.Tick += timerPlay_Tick;
        //
        // FormPrincipal
        //
        AcceptButton = btnSimular;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 660);
        Controls.Add(tabControl);
        Controls.Add(pnlExemplos);
        Controls.Add(lblExemplosTitulo);
        Controls.Add(lblResumo);
        Controls.Add(lblErros);
        Controls.Add(btnSimular);
        Controls.Add(cboAlgoritmo);
        Controls.Add(lblAlgoritmo);
        Controls.Add(nudQuadros);
        Controls.Add(lblQuadros);
        Controls.Add(txtReferencias);
        Controls.Add(lblReferencias);
        MinimumSize = new Size(780, 560);
        Name = "FormPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Simulador de Memória Virtual e Paginação";
        ((System.ComponentModel.ISupportInitialize)nudQuadros).EndInit();
        tabControl.ResumeLayout(false);
        tabPassos.ResumeLayout(false);
        tabPassos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPassos).EndInit();
        tabComparacao.ResumeLayout(false);
        tabComparacao.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvComparacao).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblReferencias;
    private TextBox txtReferencias;
    private Label lblQuadros;
    private NumericUpDown nudQuadros;
    private Label lblAlgoritmo;
    private ComboBox cboAlgoritmo;
    private Button btnSimular;
    private Label lblErros;
    private Label lblResumo;
    private Label lblExemplosTitulo;
    private FlowLayoutPanel pnlExemplos;
    private Label lblExemplo;
    private TabControl tabControl;
    private TabPage tabPassos;
    private Button btnAnterior;
    private Button btnProximo;
    private Button btnPlay;
    private Button btnReset;
    private Label lblPasso;
    private Label lblLegendaFalta;
    private Label lblLegendaAcerto;
    private Label lblContadores;
    private DataGridView dgvPassos;
    private TabPage tabComparacao;
    private DataGridView dgvComparacao;
    private Label lblNotaComparacao;
    private GraficoBarras graficoBarras;
    private System.Windows.Forms.Timer timerPlay;
}
