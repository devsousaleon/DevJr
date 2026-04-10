namespace DevJr.Sistema.UserControl
{
    partial class RelatorioControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnGerarPDF = new DevExpress.XtraEditors.SimpleButton();
            this.btnVisualizar = new DevExpress.XtraEditors.SimpleButton();
            this.GridViewRelatorio = new System.Windows.Forms.DataGridView();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NomeCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CpfCnpj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Bairro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupFiltroRelatorio = new DevExpress.XtraEditors.GroupControl();
            this.btnLimpar = new DevExpress.XtraEditors.SimpleButton();
            this.BoxEstadoRelatorio = new DevExpress.XtraEditors.ComboBoxEdit();
            this.BoxCidadeRelatorio = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txtIdFinal = new DevExpress.XtraEditors.TextEdit();
            this.txtIdInicial = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewRelatorio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupFiltroRelatorio)).BeginInit();
            this.groupFiltroRelatorio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BoxEstadoRelatorio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCidadeRelatorio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIdFinal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIdInicial.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGerarPDF
            // 
            this.btnGerarPDF.Enabled = false;
            this.btnGerarPDF.Location = new System.Drawing.Point(650, 148);
            this.btnGerarPDF.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGerarPDF.Name = "btnGerarPDF";
            this.btnGerarPDF.Size = new System.Drawing.Size(81, 24);
            this.btnGerarPDF.TabIndex = 7;
            this.btnGerarPDF.Text = "Gerar PDF";
            this.btnGerarPDF.Click += new System.EventHandler(this.btnGerarPDF_Click);
            // 
            // btnVisualizar
            // 
            this.btnVisualizar.Location = new System.Drawing.Point(552, 148);
            this.btnVisualizar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnVisualizar.Name = "btnVisualizar";
            this.btnVisualizar.Size = new System.Drawing.Size(81, 24);
            this.btnVisualizar.TabIndex = 6;
            this.btnVisualizar.Text = "Visualizar";
            this.btnVisualizar.Click += new System.EventHandler(this.btnVisualizar_Click);
            // 
            // GridViewRelatorio
            // 
            this.GridViewRelatorio.AllowUserToAddRows = false;
            this.GridViewRelatorio.AllowUserToDeleteRows = false;
            this.GridViewRelatorio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GridViewRelatorio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.GridViewRelatorio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewRelatorio.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdCliente,
            this.NomeCliente,
            this.CpfCnpj,
            this.Cep,
            this.Bairro,
            this.Cidade,
            this.Estado});
            this.GridViewRelatorio.Location = new System.Drawing.Point(17, 205);
            this.GridViewRelatorio.Margin = new System.Windows.Forms.Padding(17, 16, 17, 16);
            this.GridViewRelatorio.Name = "GridViewRelatorio";
            this.GridViewRelatorio.RowHeadersWidth = 51;
            this.GridViewRelatorio.RowTemplate.Height = 24;
            this.GridViewRelatorio.Size = new System.Drawing.Size(1246, 499);
            this.GridViewRelatorio.TabIndex = 5;
            // 
            // IdCliente
            // 
            this.IdCliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IdCliente.FillWeight = 50F;
            this.IdCliente.HeaderText = "Identificador";
            this.IdCliente.MinimumWidth = 6;
            this.IdCliente.Name = "IdCliente";
            // 
            // NomeCliente
            // 
            this.NomeCliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NomeCliente.FillWeight = 140F;
            this.NomeCliente.HeaderText = "Nome do Cliente";
            this.NomeCliente.MinimumWidth = 6;
            this.NomeCliente.Name = "NomeCliente";
            // 
            // CpfCnpj
            // 
            this.CpfCnpj.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CpfCnpj.HeaderText = "CPF/CNPJ";
            this.CpfCnpj.MinimumWidth = 6;
            this.CpfCnpj.Name = "CpfCnpj";
            // 
            // Cep
            // 
            this.Cep.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Cep.HeaderText = "CEP";
            this.Cep.MinimumWidth = 6;
            this.Cep.Name = "Cep";
            // 
            // Bairro
            // 
            this.Bairro.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Bairro.HeaderText = "Bairro";
            this.Bairro.MinimumWidth = 6;
            this.Bairro.Name = "Bairro";
            // 
            // Cidade
            // 
            this.Cidade.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Cidade.HeaderText = "Cidade";
            this.Cidade.MinimumWidth = 6;
            this.Cidade.Name = "Cidade";
            // 
            // Estado
            // 
            this.Estado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Estado.HeaderText = "Estado";
            this.Estado.MinimumWidth = 6;
            this.Estado.Name = "Estado";
            // 
            // groupFiltroRelatorio
            // 
            this.groupFiltroRelatorio.Controls.Add(this.btnLimpar);
            this.groupFiltroRelatorio.Controls.Add(this.BoxEstadoRelatorio);
            this.groupFiltroRelatorio.Controls.Add(this.BoxCidadeRelatorio);
            this.groupFiltroRelatorio.Controls.Add(this.labelControl4);
            this.groupFiltroRelatorio.Controls.Add(this.labelControl3);
            this.groupFiltroRelatorio.Controls.Add(this.labelControl2);
            this.groupFiltroRelatorio.Controls.Add(this.txtIdFinal);
            this.groupFiltroRelatorio.Controls.Add(this.txtIdInicial);
            this.groupFiltroRelatorio.Controls.Add(this.labelControl1);
            this.groupFiltroRelatorio.Location = new System.Drawing.Point(17, 16);
            this.groupFiltroRelatorio.Margin = new System.Windows.Forms.Padding(17, 16, 17, 16);
            this.groupFiltroRelatorio.Name = "groupFiltroRelatorio";
            this.groupFiltroRelatorio.Size = new System.Drawing.Size(514, 156);
            this.groupFiltroRelatorio.TabIndex = 4;
            this.groupFiltroRelatorio.Text = "Filtro de pesquisa do relatório";
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(429, 25);
            this.btnLimpar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(81, 24);
            this.btnLimpar.TabIndex = 4;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // BoxEstadoRelatorio
            // 
            this.BoxEstadoRelatorio.EnterMoveNextControl = true;
            this.BoxEstadoRelatorio.Location = new System.Drawing.Point(332, 100);
            this.BoxEstadoRelatorio.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BoxEstadoRelatorio.Name = "BoxEstadoRelatorio";
            this.BoxEstadoRelatorio.Properties.AllowDropDownWhenReadOnly = DevExpress.Utils.DefaultBoolean.True;
            this.BoxEstadoRelatorio.Properties.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxEstadoRelatorio.Properties.Appearance.Options.UseFont = true;
            this.BoxEstadoRelatorio.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxEstadoRelatorio.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.DoubleClick;
            this.BoxEstadoRelatorio.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.BoxEstadoRelatorio.Size = new System.Drawing.Size(157, 28);
            this.BoxEstadoRelatorio.TabIndex = 9;
            // 
            // BoxCidadeRelatorio
            // 
            this.BoxCidadeRelatorio.EnterMoveNextControl = true;
            this.BoxCidadeRelatorio.Location = new System.Drawing.Point(82, 100);
            this.BoxCidadeRelatorio.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BoxCidadeRelatorio.Name = "BoxCidadeRelatorio";
            this.BoxCidadeRelatorio.Properties.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxCidadeRelatorio.Properties.Appearance.Options.UseFont = true;
            this.BoxCidadeRelatorio.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxCidadeRelatorio.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.BoxCidadeRelatorio.Size = new System.Drawing.Size(157, 28);
            this.BoxCidadeRelatorio.TabIndex = 8;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(256, 102);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(63, 22);
            this.labelControl4.TabIndex = 7;
            this.labelControl4.Text = "Estado ->";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(4, 102);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(65, 22);
            this.labelControl3.TabIndex = 5;
            this.labelControl3.Text = "Cidade ->";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(105, 66);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(100, 22);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "Faixa de busca";
            // 
            // txtIdFinal
            // 
            this.txtIdFinal.EnterMoveNextControl = true;
            this.txtIdFinal.Location = new System.Drawing.Point(164, 31);
            this.txtIdFinal.Margin = new System.Windows.Forms.Padding(5);
            this.txtIdFinal.Name = "txtIdFinal";
            this.txtIdFinal.Properties.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIdFinal.Properties.Appearance.Options.UseFont = true;
            this.txtIdFinal.Size = new System.Drawing.Size(75, 28);
            this.txtIdFinal.TabIndex = 2;
            // 
            // txtIdInicial
            // 
            this.txtIdInicial.EnterMoveNextControl = true;
            this.txtIdInicial.Location = new System.Drawing.Point(78, 31);
            this.txtIdInicial.Margin = new System.Windows.Forms.Padding(5);
            this.txtIdInicial.Name = "txtIdInicial";
            this.txtIdInicial.Properties.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIdInicial.Properties.Appearance.Options.UseFont = true;
            this.txtIdInicial.Size = new System.Drawing.Size(75, 28);
            this.txtIdInicial.TabIndex = 1;
            this.txtIdInicial.Leave += new System.EventHandler(this.txtIdInicial_Leave);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(13, 33);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(31, 22);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Id ->";
            // 
            // RelatorioControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnGerarPDF);
            this.Controls.Add(this.btnVisualizar);
            this.Controls.Add(this.GridViewRelatorio);
            this.Controls.Add(this.groupFiltroRelatorio);
            this.Name = "RelatorioControl";
            this.Size = new System.Drawing.Size(1280, 720);
            this.Load += new System.EventHandler(this.RelatorioControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridViewRelatorio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupFiltroRelatorio)).EndInit();
            this.groupFiltroRelatorio.ResumeLayout(false);
            this.groupFiltroRelatorio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BoxEstadoRelatorio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCidadeRelatorio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIdFinal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIdInicial.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnGerarPDF;
        private DevExpress.XtraEditors.SimpleButton btnVisualizar;
        private System.Windows.Forms.DataGridView GridViewRelatorio;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn NomeCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn CpfCnpj;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cep;
        private System.Windows.Forms.DataGridViewTextBoxColumn Bairro;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
        private DevExpress.XtraEditors.GroupControl groupFiltroRelatorio;
        private DevExpress.XtraEditors.SimpleButton btnLimpar;
        private DevExpress.XtraEditors.ComboBoxEdit BoxEstadoRelatorio;
        private DevExpress.XtraEditors.ComboBoxEdit BoxCidadeRelatorio;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit txtIdFinal;
        private DevExpress.XtraEditors.TextEdit txtIdInicial;
        private DevExpress.XtraEditors.LabelControl labelControl1;
    }
}
