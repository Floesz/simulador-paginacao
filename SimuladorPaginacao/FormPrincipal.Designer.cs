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
        lblReferencias = new Label();
        txtReferencias = new TextBox();
        lblQuadros = new Label();
        nudQuadros = new NumericUpDown();
        lblAlgoritmo = new Label();
        cboAlgoritmo = new ComboBox();
        btnSimular = new Button();
        lblErros = new Label();
        lblResumo = new Label();
        ((System.ComponentModel.ISupportInitialize)nudQuadros).BeginInit();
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
        txtReferencias.Size = new Size(728, 23);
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
        lblErros.Location = new Point(16, 156);
        lblErros.Name = "lblErros";
        lblErros.Size = new Size(728, 48);
        lblErros.TabIndex = 7;
        //
        // lblResumo
        //
        lblResumo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblResumo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblResumo.Location = new Point(16, 212);
        lblResumo.Name = "lblResumo";
        lblResumo.Size = new Size(728, 28);
        lblResumo.TabIndex = 8;
        //
        // FormPrincipal
        //
        AcceptButton = btnSimular;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 256);
        Controls.Add(lblResumo);
        Controls.Add(lblErros);
        Controls.Add(btnSimular);
        Controls.Add(cboAlgoritmo);
        Controls.Add(lblAlgoritmo);
        Controls.Add(nudQuadros);
        Controls.Add(lblQuadros);
        Controls.Add(txtReferencias);
        Controls.Add(lblReferencias);
        MinimumSize = new Size(560, 295);
        Name = "FormPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Simulador de Memória Virtual e Paginação";
        ((System.ComponentModel.ISupportInitialize)nudQuadros).EndInit();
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
}
