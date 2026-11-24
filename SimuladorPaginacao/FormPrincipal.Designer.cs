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
        lblReferencias = new Label();
        txtReferencias = new TextBox();
        lblQuadros = new Label();
        nudQuadros = new NumericUpDown();
        lblAlgoritmo = new Label();
        cboAlgoritmo = new ComboBox();
        btnSimular = new Button();
        lblErros = new Label();
        lblResumo = new Label();
        btnAnterior = new Button();
        btnProximo = new Button();
        btnPlay = new Button();
        btnReset = new Button();
        lblPasso = new Label();
        lblLegendaFalta = new Label();
        lblLegendaAcerto = new Label();
        dgvPassos = new DataGridView();
        timerPlay = new System.Windows.Forms.Timer(components);
        ((System.ComponentModel.ISupportInitialize)nudQuadros).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPassos).BeginInit();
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
        //
        // lblQuadros
        //
        lblQuadros.AutoSize = true;
        lblQuadros.Location = new Point(16, 84);
        lblQuadros.Name = "lblQuadros";
        lblQuadros.TabIndex = 2;
        lblQuadros.Text = "Quadros (1 a 7):";
        //
        // nudQuadros
        //
        nudQuadros.Location = new Point(16, 108);
        nudQuadros.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
        nudQuadros.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudQuadros.Name = "nudQuadros";
        nudQuadros.Size = new Size(100, 23);
        nudQuadros.TabIndex = 3;
        nudQuadros.Value = new decimal(new int[] { 3, 0, 0, 0 });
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
        lblResumo.Location = new Point(16, 188);
        lblResumo.Name = "lblResumo";
        lblResumo.Size = new Size(868, 28);
        lblResumo.TabIndex = 8;
        //
        // btnAnterior
        //
        btnAnterior.Enabled = false;
        btnAnterior.Location = new Point(16, 224);
        btnAnterior.Name = "btnAnterior";
        btnAnterior.Size = new Size(100, 30);
        btnAnterior.TabIndex = 9;
        btnAnterior.Text = "Anterior";
        btnAnterior.UseVisualStyleBackColor = true;
        btnAnterior.Click += btnAnterior_Click;
        //
        // btnProximo
        //
        btnProximo.Enabled = false;
        btnProximo.Location = new Point(124, 224);
        btnProximo.Name = "btnProximo";
        btnProximo.Size = new Size(100, 30);
        btnProximo.TabIndex = 10;
        btnProximo.Text = "Próximo";
        btnProximo.UseVisualStyleBackColor = true;
        btnProximo.Click += btnProximo_Click;
        //
        // btnPlay
        //
        btnPlay.Enabled = false;
        btnPlay.Location = new Point(232, 224);
        btnPlay.Name = "btnPlay";
        btnPlay.Size = new Size(100, 30);
        btnPlay.TabIndex = 11;
        btnPlay.Text = "Play";
        btnPlay.UseVisualStyleBackColor = true;
        btnPlay.Click += btnPlay_Click;
        //
        // btnReset
        //
        btnReset.Enabled = false;
        btnReset.Location = new Point(340, 224);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(100, 30);
        btnReset.TabIndex = 12;
        btnReset.Text = "Reset";
        btnReset.UseVisualStyleBackColor = true;
        btnReset.Click += btnReset_Click;
        //
        // lblPasso
        //
        lblPasso.AutoSize = true;
        lblPasso.Location = new Point(460, 231);
        lblPasso.Name = "lblPasso";
        lblPasso.TabIndex = 13;
        //
        // lblLegendaFalta
        //
        lblLegendaFalta.BackColor = Color.FromArgb(255, 205, 205);
        lblLegendaFalta.Location = new Point(716, 228);
        lblLegendaFalta.Name = "lblLegendaFalta";
        lblLegendaFalta.Size = new Size(80, 24);
        lblLegendaFalta.TabIndex = 14;
        lblLegendaFalta.Text = "Falta";
        lblLegendaFalta.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblLegendaAcerto
        //
        lblLegendaAcerto.BackColor = Color.FromArgb(200, 240, 200);
        lblLegendaAcerto.Location = new Point(804, 228);
        lblLegendaAcerto.Name = "lblLegendaAcerto";
        lblLegendaAcerto.Size = new Size(80, 24);
        lblLegendaAcerto.TabIndex = 15;
        lblLegendaAcerto.Text = "Acerto";
        lblLegendaAcerto.TextAlign = ContentAlignment.MiddleCenter;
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
        dgvPassos.ColumnHeadersHeight = 26;
        dgvPassos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        estiloCelulas.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvPassos.DefaultCellStyle = estiloCelulas;
        dgvPassos.Location = new Point(16, 268);
        dgvPassos.MultiSelect = false;
        dgvPassos.Name = "dgvPassos";
        dgvPassos.ReadOnly = true;
        dgvPassos.RowHeadersWidth = 130;
        dgvPassos.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        dgvPassos.RowTemplate.Height = 26;
        dgvPassos.Size = new Size(868, 316);
        dgvPassos.TabIndex = 16;
        dgvPassos.TabStop = false;
        dgvPassos.SelectionChanged += dgvPassos_SelectionChanged;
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
        ClientSize = new Size(900, 600);
        Controls.Add(dgvPassos);
        Controls.Add(lblLegendaAcerto);
        Controls.Add(lblLegendaFalta);
        Controls.Add(lblPasso);
        Controls.Add(btnReset);
        Controls.Add(btnPlay);
        Controls.Add(btnProximo);
        Controls.Add(btnAnterior);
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
        ((System.ComponentModel.ISupportInitialize)dgvPassos).EndInit();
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
    private Button btnAnterior;
    private Button btnProximo;
    private Button btnPlay;
    private Button btnReset;
    private Label lblPasso;
    private Label lblLegendaFalta;
    private Label lblLegendaAcerto;
    private DataGridView dgvPassos;
    private System.Windows.Forms.Timer timerPlay;
}
