namespace DevJr.Sistema.UserControl
{
    partial class ClienteControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClienteControl));
            this.GridViewClientes = new System.Windows.Forms.DataGridView();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NomeCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CidadeCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelMenuInfoCliente = new DevExpress.XtraEditors.PanelControl();
            this.DataNascimentoPesquisa = new DevExpress.XtraEditors.DateTimeOffsetEdit();
            this.btnLimpar = new DevExpress.XtraEditors.SimpleButton();
            this.txtPesquisaFiltroCliente = new DevExpress.XtraEditors.TextEdit();
            this.lblFiltroEnderecoCliente = new DevExpress.XtraEditors.LabelControl();
            this.BoxPesquisaEndereco = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblFiltroPesquisaCliente = new DevExpress.XtraEditors.LabelControl();
            this.BoxPesquisaCliente = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnRealizaPesquisa = new DevExpress.XtraEditors.SimpleButton();
            this.txtPesquisaFiltroEndereco = new DevExpress.XtraEditors.TextEdit();
            this.btnIncluirCliente = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMenuInfoCliente)).BeginInit();
            this.panelMenuInfoCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataNascimentoPesquisa.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPesquisaFiltroCliente.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxPesquisaEndereco.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxPesquisaCliente.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPesquisaFiltroEndereco.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // GridViewClientes
            // 
            this.GridViewClientes.AllowUserToAddRows = false;
            this.GridViewClientes.AllowUserToDeleteRows = false;
            this.GridViewClientes.AllowUserToOrderColumns = true;
            this.GridViewClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GridViewClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.GridViewClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewClientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdCliente,
            this.NomeCliente,
            this.CidadeCliente});
            this.GridViewClientes.Location = new System.Drawing.Point(17, 118);
            this.GridViewClientes.Margin = new System.Windows.Forms.Padding(3, 3, 3, 20);
            this.GridViewClientes.Name = "GridViewClientes";
            this.GridViewClientes.RowHeadersWidth = 51;
            this.GridViewClientes.Size = new System.Drawing.Size(1246, 584);
            this.GridViewClientes.TabIndex = 1;
            this.GridViewClientes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridViewClientes_CellDoubleClick);
            // 
            // IdCliente
            // 
            this.IdCliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IdCliente.FillWeight = 20F;
            this.IdCliente.HeaderText = "Identificador";
            this.IdCliente.MinimumWidth = 6;
            this.IdCliente.Name = "IdCliente";
            this.IdCliente.ReadOnly = true;
            this.IdCliente.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // NomeCliente
            // 
            this.NomeCliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NomeCliente.HeaderText = "Nome";
            this.NomeCliente.MinimumWidth = 6;
            this.NomeCliente.Name = "NomeCliente";
            this.NomeCliente.ReadOnly = true;
            this.NomeCliente.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // CidadeCliente
            // 
            this.CidadeCliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CidadeCliente.HeaderText = "Cidade";
            this.CidadeCliente.MinimumWidth = 6;
            this.CidadeCliente.Name = "CidadeCliente";
            this.CidadeCliente.ReadOnly = true;
            this.CidadeCliente.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // panelMenuInfoCliente
            // 
            this.panelMenuInfoCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMenuInfoCliente.Controls.Add(this.DataNascimentoPesquisa);
            this.panelMenuInfoCliente.Controls.Add(this.btnLimpar);
            this.panelMenuInfoCliente.Controls.Add(this.txtPesquisaFiltroCliente);
            this.panelMenuInfoCliente.Controls.Add(this.lblFiltroEnderecoCliente);
            this.panelMenuInfoCliente.Controls.Add(this.BoxPesquisaEndereco);
            this.panelMenuInfoCliente.Controls.Add(this.lblFiltroPesquisaCliente);
            this.panelMenuInfoCliente.Controls.Add(this.BoxPesquisaCliente);
            this.panelMenuInfoCliente.Controls.Add(this.btnRealizaPesquisa);
            this.panelMenuInfoCliente.Controls.Add(this.txtPesquisaFiltroEndereco);
            this.panelMenuInfoCliente.Controls.Add(this.btnIncluirCliente);
            this.panelMenuInfoCliente.Location = new System.Drawing.Point(17, 18);
            this.panelMenuInfoCliente.Margin = new System.Windows.Forms.Padding(17, 16, 17, 16);
            this.panelMenuInfoCliente.Name = "panelMenuInfoCliente";
            this.panelMenuInfoCliente.Size = new System.Drawing.Size(1246, 81);
            this.panelMenuInfoCliente.TabIndex = 1;
            // 
            // DataNascimentoPesquisa
            // 
            this.DataNascimentoPesquisa.EditValue = null;
            this.DataNascimentoPesquisa.Enabled = false;
            this.DataNascimentoPesquisa.EnterMoveNextControl = true;
            this.DataNascimentoPesquisa.Location = new System.Drawing.Point(1057, 7);
            this.DataNascimentoPesquisa.Name = "DataNascimentoPesquisa";
            this.DataNascimentoPesquisa.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataNascimentoPesquisa.Properties.Appearance.Options.UseFont = true;
            this.DataNascimentoPesquisa.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.DataNascimentoPesquisa.Properties.MaskSettings.Set("mask", "d");
            this.DataNascimentoPesquisa.Size = new System.Drawing.Size(184, 26);
            this.DataNascimentoPesquisa.TabIndex = 4;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpar.Appearance.Options.UseFont = true;
            this.btnLimpar.Location = new System.Drawing.Point(182, 40);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(77, 30);
            this.btnLimpar.TabIndex = 6;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // txtPesquisaFiltroCliente
            // 
            this.txtPesquisaFiltroCliente.EnterMoveNextControl = true;
            this.txtPesquisaFiltroCliente.Location = new System.Drawing.Point(387, 7);
            this.txtPesquisaFiltroCliente.Name = "txtPesquisaFiltroCliente";
            this.txtPesquisaFiltroCliente.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesquisaFiltroCliente.Properties.Appearance.Options.UseFont = true;
            this.txtPesquisaFiltroCliente.Size = new System.Drawing.Size(245, 26);
            this.txtPesquisaFiltroCliente.TabIndex = 0;
            // 
            // lblFiltroEnderecoCliente
            // 
            this.lblFiltroEnderecoCliente.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFiltroEnderecoCliente.Appearance.Options.UseFont = true;
            this.lblFiltroEnderecoCliente.Location = new System.Drawing.Point(854, 46);
            this.lblFiltroEnderecoCliente.Name = "lblFiltroEnderecoCliente";
            this.lblFiltroEnderecoCliente.Size = new System.Drawing.Size(159, 19);
            this.lblFiltroEnderecoCliente.TabIndex = 9;
            this.lblFiltroEnderecoCliente.Text = "Filtro Endereço Cliente";
            // 
            // BoxPesquisaEndereco
            // 
            this.BoxPesquisaEndereco.EnterMoveNextControl = true;
            this.BoxPesquisaEndereco.Location = new System.Drawing.Point(638, 43);
            this.BoxPesquisaEndereco.Name = "BoxPesquisaEndereco";
            this.BoxPesquisaEndereco.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxPesquisaEndereco.Properties.Appearance.Options.UseFont = true;
            this.BoxPesquisaEndereco.Properties.BeepOnError = true;
            this.BoxPesquisaEndereco.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxPesquisaEndereco.Properties.Items.AddRange(new object[] {
            "CEP",
            "Cidade",
            "Estado"});
            this.BoxPesquisaEndereco.Size = new System.Drawing.Size(203, 26);
            this.BoxPesquisaEndereco.TabIndex = 3;
            // 
            // lblFiltroPesquisaCliente
            // 
            this.lblFiltroPesquisaCliente.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFiltroPesquisaCliente.Appearance.Options.UseFont = true;
            this.lblFiltroPesquisaCliente.Location = new System.Drawing.Point(854, 10);
            this.lblFiltroPesquisaCliente.Name = "lblFiltroPesquisaCliente";
            this.lblFiltroPesquisaCliente.Size = new System.Drawing.Size(155, 19);
            this.lblFiltroPesquisaCliente.TabIndex = 8;
            this.lblFiltroPesquisaCliente.Text = "Filtro Pesquisa Cliente";
            // 
            // BoxPesquisaCliente
            // 
            this.BoxPesquisaCliente.EnterMoveNextControl = true;
            this.BoxPesquisaCliente.Location = new System.Drawing.Point(638, 7);
            this.BoxPesquisaCliente.Name = "BoxPesquisaCliente";
            this.BoxPesquisaCliente.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxPesquisaCliente.Properties.Appearance.Options.UseFont = true;
            this.BoxPesquisaCliente.Properties.BeepOnError = true;
            this.BoxPesquisaCliente.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxPesquisaCliente.Properties.Items.AddRange(new object[] {
            "Identificador",
            "Nome",
            "CPF\\CNPJ",
            "DataNascimento"});
            this.BoxPesquisaCliente.Size = new System.Drawing.Size(203, 26);
            this.BoxPesquisaCliente.TabIndex = 2;
            this.BoxPesquisaCliente.SelectedIndexChanged += new System.EventHandler(this.BoxPesquisaCliente_SelectedIndexChanged);
            // 
            // btnRealizaPesquisa
            // 
            this.btnRealizaPesquisa.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRealizaPesquisa.Appearance.Options.UseFont = true;
            this.btnRealizaPesquisa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRealizaPesquisa.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnRealizaPesquisa.ImageOptions.SvgImage")));
            this.btnRealizaPesquisa.Location = new System.Drawing.Point(265, 19);
            this.btnRealizaPesquisa.Name = "btnRealizaPesquisa";
            this.btnRealizaPesquisa.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnRealizaPesquisa.Size = new System.Drawing.Size(116, 39);
            this.btnRealizaPesquisa.TabIndex = 5;
            this.btnRealizaPesquisa.Text = "Filtrar";
            this.btnRealizaPesquisa.Click += new System.EventHandler(this.btnRealizaPesquisa_Click);
            // 
            // txtPesquisaFiltroEndereco
            // 
            this.txtPesquisaFiltroEndereco.EnterMoveNextControl = true;
            this.txtPesquisaFiltroEndereco.Location = new System.Drawing.Point(387, 43);
            this.txtPesquisaFiltroEndereco.Name = "txtPesquisaFiltroEndereco";
            this.txtPesquisaFiltroEndereco.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesquisaFiltroEndereco.Properties.Appearance.Options.UseFont = true;
            this.txtPesquisaFiltroEndereco.Size = new System.Drawing.Size(245, 26);
            this.txtPesquisaFiltroEndereco.TabIndex = 1;
            // 
            // btnIncluirCliente
            // 
            this.btnIncluirCliente.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncluirCliente.Appearance.Options.UseFont = true;
            this.btnIncluirCliente.Location = new System.Drawing.Point(5, 19);
            this.btnIncluirCliente.Name = "btnIncluirCliente";
            this.btnIncluirCliente.Size = new System.Drawing.Size(140, 30);
            this.btnIncluirCliente.TabIndex = 7;
            this.btnIncluirCliente.Text = "Incluir Cliente";
            this.btnIncluirCliente.Click += new System.EventHandler(this.btnIncluirCliente_Click);
            // 
            // ClienteControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.GridViewClientes);
            this.Controls.Add(this.panelMenuInfoCliente);
            this.Name = "ClienteControl";
            this.Size = new System.Drawing.Size(1280, 720);
            ((System.ComponentModel.ISupportInitialize)(this.GridViewClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMenuInfoCliente)).EndInit();
            this.panelMenuInfoCliente.ResumeLayout(false);
            this.panelMenuInfoCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataNascimentoPesquisa.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPesquisaFiltroCliente.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxPesquisaEndereco.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxPesquisaCliente.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPesquisaFiltroEndereco.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView GridViewClientes;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn NomeCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn CidadeCliente;
        private DevExpress.XtraEditors.PanelControl panelMenuInfoCliente;
        private DevExpress.XtraEditors.SimpleButton btnLimpar;
        private DevExpress.XtraEditors.TextEdit txtPesquisaFiltroCliente;
        private DevExpress.XtraEditors.LabelControl lblFiltroEnderecoCliente;
        private DevExpress.XtraEditors.ComboBoxEdit BoxPesquisaEndereco;
        private DevExpress.XtraEditors.LabelControl lblFiltroPesquisaCliente;
        private DevExpress.XtraEditors.ComboBoxEdit BoxPesquisaCliente;
        private DevExpress.XtraEditors.SimpleButton btnRealizaPesquisa;
        private DevExpress.XtraEditors.TextEdit txtPesquisaFiltroEndereco;
        private DevExpress.XtraEditors.SimpleButton btnIncluirCliente;
        private DevExpress.XtraEditors.DateTimeOffsetEdit DataNascimentoPesquisa;
    }
}
