namespace DevJr.Sistema.Forms
{
    partial class FormVisualizaCadastroCliente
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVisualizaCadastroCliente));
            this.btnExcluir = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancelar = new DevExpress.XtraEditors.SimpleButton();
            this.btnSalvar = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.maskedtxtCep = new System.Windows.Forms.MaskedTextBox();
            this.txtUF = new DevExpress.XtraEditors.TextEdit();
            this.txtComplemento = new DevExpress.XtraEditors.TextEdit();
            this.lblComplemento = new DevExpress.XtraEditors.LabelControl();
            this.BoxCidade = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtBairro = new DevExpress.XtraEditors.TextEdit();
            this.lblBairro = new DevExpress.XtraEditors.LabelControl();
            this.lblCidade = new DevExpress.XtraEditors.LabelControl();
            this.txtNumero = new DevExpress.XtraEditors.TextEdit();
            this.lblNumero = new DevExpress.XtraEditors.LabelControl();
            this.lblEndereco = new DevExpress.XtraEditors.LabelControl();
            this.txtEndereco = new DevExpress.XtraEditors.TextEdit();
            this.lblCEP = new DevExpress.XtraEditors.LabelControl();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.ImagemCliente = new DevExpress.XtraEditors.PictureEdit();
            this.BoxCPFCNPJ = new DevExpress.XtraEditors.ComboBoxEdit();
            this.maskedtxtCPFCNPJ = new System.Windows.Forms.MaskedTextBox();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.DataNascCadastro = new DevExpress.XtraEditors.DateEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.lblNome = new DevExpress.XtraEditors.LabelControl();
            this.txtNome = new DevExpress.XtraEditors.TextEdit();
            this.btnImagemCliente = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUF.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtComplemento.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCidade.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBairro.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumero.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEndereco.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImagemCliente.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCPFCNPJ.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataNascCadastro.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataNascCadastro.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNome.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExcluir
            // 
            this.btnExcluir.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluir.Appearance.Options.UseFont = true;
            this.btnExcluir.Location = new System.Drawing.Point(201, 429);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(10);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(74, 27);
            this.btnExcluir.TabIndex = 9;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Appearance.Options.UseFont = true;
            this.btnCancelar.Location = new System.Drawing.Point(107, 429);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(10);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(74, 27);
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.Appearance.Options.UseFont = true;
            this.btnSalvar.Location = new System.Drawing.Point(13, 429);
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(10);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(74, 27);
            this.btnSalvar.TabIndex = 7;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.maskedtxtCep);
            this.groupControl2.Controls.Add(this.txtUF);
            this.groupControl2.Controls.Add(this.txtComplemento);
            this.groupControl2.Controls.Add(this.lblComplemento);
            this.groupControl2.Controls.Add(this.BoxCidade);
            this.groupControl2.Controls.Add(this.txtBairro);
            this.groupControl2.Controls.Add(this.lblBairro);
            this.groupControl2.Controls.Add(this.lblCidade);
            this.groupControl2.Controls.Add(this.txtNumero);
            this.groupControl2.Controls.Add(this.lblNumero);
            this.groupControl2.Controls.Add(this.lblEndereco);
            this.groupControl2.Controls.Add(this.txtEndereco);
            this.groupControl2.Controls.Add(this.lblCEP);
            this.groupControl2.Location = new System.Drawing.Point(12, 173);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(627, 224);
            this.groupControl2.TabIndex = 6;
            this.groupControl2.Text = "Dados de endereço";
            // 
            // maskedtxtCep
            // 
            this.maskedtxtCep.Culture = new System.Globalization.CultureInfo("");
            this.maskedtxtCep.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedtxtCep.Location = new System.Drawing.Point(61, 35);
            this.maskedtxtCep.Mask = "00.000.000";
            this.maskedtxtCep.Name = "maskedtxtCep";
            this.maskedtxtCep.Size = new System.Drawing.Size(118, 27);
            this.maskedtxtCep.TabIndex = 17;
            this.maskedtxtCep.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.maskedtxtCep.Leave += new System.EventHandler(this.maskedtxtCep_Leave);
            // 
            // txtUF
            // 
            this.txtUF.Enabled = false;
            this.txtUF.EnterMoveNextControl = true;
            this.txtUF.Location = new System.Drawing.Point(342, 170);
            this.txtUF.Margin = new System.Windows.Forms.Padding(5);
            this.txtUF.Name = "txtUF";
            this.txtUF.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUF.Properties.Appearance.Options.UseFont = true;
            this.txtUF.Properties.MaxLength = 2;
            this.txtUF.Size = new System.Drawing.Size(50, 26);
            this.txtUF.TabIndex = 28;
            // 
            // txtComplemento
            // 
            this.txtComplemento.EnterMoveNextControl = true;
            this.txtComplemento.Location = new System.Drawing.Point(133, 126);
            this.txtComplemento.Margin = new System.Windows.Forms.Padding(5);
            this.txtComplemento.Name = "txtComplemento";
            this.txtComplemento.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComplemento.Properties.Appearance.Options.UseFont = true;
            this.txtComplemento.Properties.MaxLength = 60;
            this.txtComplemento.Size = new System.Drawing.Size(215, 26);
            this.txtComplemento.TabIndex = 21;
            // 
            // lblComplemento
            // 
            this.lblComplemento.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComplemento.Appearance.Options.UseFont = true;
            this.lblComplemento.Location = new System.Drawing.Point(12, 128);
            this.lblComplemento.Margin = new System.Windows.Forms.Padding(5);
            this.lblComplemento.Name = "lblComplemento";
            this.lblComplemento.Size = new System.Drawing.Size(99, 19);
            this.lblComplemento.TabIndex = 24;
            this.lblComplemento.Text = "Complemento";
            // 
            // BoxCidade
            // 
            this.BoxCidade.EditValue = "Selecione";
            this.BoxCidade.EnterMoveNextControl = true;
            this.BoxCidade.Location = new System.Drawing.Point(84, 170);
            this.BoxCidade.Name = "BoxCidade";
            this.BoxCidade.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxCidade.Properties.Appearance.Options.UseFont = true;
            this.BoxCidade.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxCidade.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.BoxCidade.Size = new System.Drawing.Size(231, 26);
            this.BoxCidade.TabIndex = 22;
            this.BoxCidade.SelectedIndexChanged += new System.EventHandler(this.BoxCidade_SelectedIndexChanged);
            // 
            // txtBairro
            // 
            this.txtBairro.EnterMoveNextControl = true;
            this.txtBairro.Location = new System.Drawing.Point(338, 35);
            this.txtBairro.Margin = new System.Windows.Forms.Padding(5);
            this.txtBairro.Name = "txtBairro";
            this.txtBairro.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBairro.Properties.Appearance.Options.UseFont = true;
            this.txtBairro.Properties.MaxLength = 100;
            this.txtBairro.Size = new System.Drawing.Size(229, 26);
            this.txtBairro.TabIndex = 18;
            // 
            // lblBairro
            // 
            this.lblBairro.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBairro.Appearance.Options.UseFont = true;
            this.lblBairro.Location = new System.Drawing.Point(286, 38);
            this.lblBairro.Margin = new System.Windows.Forms.Padding(5);
            this.lblBairro.Name = "lblBairro";
            this.lblBairro.Size = new System.Drawing.Size(42, 22);
            this.lblBairro.TabIndex = 22;
            this.lblBairro.Text = "Bairro";
            // 
            // lblCidade
            // 
            this.lblCidade.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCidade.Appearance.Options.UseFont = true;
            this.lblCidade.Location = new System.Drawing.Point(12, 173);
            this.lblCidade.Margin = new System.Windows.Forms.Padding(5);
            this.lblCidade.Name = "lblCidade";
            this.lblCidade.Size = new System.Drawing.Size(48, 19);
            this.lblCidade.TabIndex = 27;
            this.lblCidade.Text = "Cidade";
            // 
            // txtNumero
            // 
            this.txtNumero.EnterMoveNextControl = true;
            this.txtNumero.Location = new System.Drawing.Point(395, 83);
            this.txtNumero.Margin = new System.Windows.Forms.Padding(5);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumero.Properties.Appearance.Options.UseFont = true;
            this.txtNumero.Properties.MaxLength = 20;
            this.txtNumero.Size = new System.Drawing.Size(69, 26);
            this.txtNumero.TabIndex = 20;
            // 
            // lblNumero
            // 
            this.lblNumero.Appearance.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Appearance.Options.UseFont = true;
            this.lblNumero.Location = new System.Drawing.Point(320, 86);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(5);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(57, 22);
            this.lblNumero.TabIndex = 20;
            this.lblNumero.Text = "Número";
            // 
            // lblEndereco
            // 
            this.lblEndereco.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndereco.Appearance.Options.UseFont = true;
            this.lblEndereco.Location = new System.Drawing.Point(12, 86);
            this.lblEndereco.Margin = new System.Windows.Forms.Padding(15);
            this.lblEndereco.Name = "lblEndereco";
            this.lblEndereco.Size = new System.Drawing.Size(65, 19);
            this.lblEndereco.TabIndex = 19;
            this.lblEndereco.Text = "Endereço";
            // 
            // txtEndereco
            // 
            this.txtEndereco.EnterMoveNextControl = true;
            this.txtEndereco.Location = new System.Drawing.Point(95, 83);
            this.txtEndereco.Margin = new System.Windows.Forms.Padding(5);
            this.txtEndereco.Name = "txtEndereco";
            this.txtEndereco.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEndereco.Properties.Appearance.Options.UseFont = true;
            this.txtEndereco.Properties.MaxLength = 100;
            this.txtEndereco.Size = new System.Drawing.Size(215, 26);
            this.txtEndereco.TabIndex = 19;
            // 
            // lblCEP
            // 
            this.lblCEP.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCEP.Appearance.Options.UseFont = true;
            this.lblCEP.Location = new System.Drawing.Point(12, 38);
            this.lblCEP.Margin = new System.Windows.Forms.Padding(15);
            this.lblCEP.Name = "lblCEP";
            this.lblCEP.Size = new System.Drawing.Size(28, 19);
            this.lblCEP.TabIndex = 17;
            this.lblCEP.Text = "CEP";
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.ImagemCliente);
            this.groupControl1.Controls.Add(this.btnImagemCliente);
            this.groupControl1.Controls.Add(this.BoxCPFCNPJ);
            this.groupControl1.Controls.Add(this.maskedtxtCPFCNPJ);
            this.groupControl1.Controls.Add(this.labelControl2);
            this.groupControl1.Controls.Add(this.DataNascCadastro);
            this.groupControl1.Controls.Add(this.labelControl1);
            this.groupControl1.Controls.Add(this.lblNome);
            this.groupControl1.Controls.Add(this.txtNome);
            this.groupControl1.Location = new System.Drawing.Point(12, 12);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(627, 155);
            this.groupControl1.TabIndex = 5;
            this.groupControl1.Text = "Dados pessoais";
            // 
            // ImagemCliente
            // 
            this.ImagemCliente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ImagemCliente.EditValue = ((object)(resources.GetObject("ImagemCliente.EditValue")));
            this.ImagemCliente.Location = new System.Drawing.Point(498, 26);
            this.ImagemCliente.Name = "ImagemCliente";
            this.ImagemCliente.Properties.PictureStoreMode = DevExpress.XtraEditors.Controls.PictureStoreMode.Image;
            this.ImagemCliente.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.ImagemCliente.Size = new System.Drawing.Size(124, 124);
            this.ImagemCliente.TabIndex = 19;
            // 
            // BoxCPFCNPJ
            // 
            this.BoxCPFCNPJ.EditValue = "Selecione";
            this.BoxCPFCNPJ.EnterMoveNextControl = true;
            this.BoxCPFCNPJ.Location = new System.Drawing.Point(339, 72);
            this.BoxCPFCNPJ.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BoxCPFCNPJ.Name = "BoxCPFCNPJ";
            this.BoxCPFCNPJ.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxCPFCNPJ.Properties.Appearance.Options.UseFont = true;
            this.BoxCPFCNPJ.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxCPFCNPJ.Properties.Items.AddRange(new object[] {
            "CPF",
            "CNPJ"});
            this.BoxCPFCNPJ.Size = new System.Drawing.Size(109, 26);
            this.BoxCPFCNPJ.TabIndex = 15;
            this.BoxCPFCNPJ.SelectedIndexChanged += new System.EventHandler(this.BoxCPFCNPJ_SelectedIndexChanged);
            // 
            // maskedtxtCPFCNPJ
            // 
            this.maskedtxtCPFCNPJ.AllowDrop = true;
            this.maskedtxtCPFCNPJ.Culture = new System.Globalization.CultureInfo("");
            this.maskedtxtCPFCNPJ.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedtxtCPFCNPJ.Location = new System.Drawing.Point(106, 72);
            this.maskedtxtCPFCNPJ.Name = "maskedtxtCPFCNPJ";
            this.maskedtxtCPFCNPJ.Size = new System.Drawing.Size(228, 27);
            this.maskedtxtCPFCNPJ.TabIndex = 14;
            this.maskedtxtCPFCNPJ.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(12, 117);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(10);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(141, 19);
            this.labelControl2.TabIndex = 5;
            this.labelControl2.Text = "Data de Nascimento";
            // 
            // DataNascCadastro
            // 
            this.DataNascCadastro.EditValue = null;
            this.DataNascCadastro.EnterMoveNextControl = true;
            this.DataNascCadastro.Location = new System.Drawing.Point(183, 115);
            this.DataNascCadastro.Name = "DataNascCadastro";
            this.DataNascCadastro.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataNascCadastro.Properties.Appearance.Options.UseFont = true;
            this.DataNascCadastro.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.DataNascCadastro.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.DataNascCadastro.Properties.DisplayFormat.FormatString = "";
            this.DataNascCadastro.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.DataNascCadastro.Properties.EditFormat.FormatString = "";
            this.DataNascCadastro.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.DataNascCadastro.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateOnlyMaskManager));
            this.DataNascCadastro.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            this.DataNascCadastro.Properties.MaskSettings.Set("mask", "d");
            this.DataNascCadastro.Size = new System.Drawing.Size(153, 26);
            this.DataNascCadastro.TabIndex = 16;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 75);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(10);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(70, 19);
            this.labelControl1.TabIndex = 3;
            this.labelControl1.Text = "CPF/CNPJ";
            // 
            // lblNome
            // 
            this.lblNome.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Appearance.Options.UseFont = true;
            this.lblNome.Location = new System.Drawing.Point(12, 33);
            this.lblNome.Margin = new System.Windows.Forms.Padding(10);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(42, 19);
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.EnterMoveNextControl = true;
            this.txtNome.Location = new System.Drawing.Point(67, 30);
            this.txtNome.Name = "txtNome";
            this.txtNome.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNome.Properties.Appearance.Options.UseFont = true;
            this.txtNome.Properties.MaxLength = 80;
            this.txtNome.Size = new System.Drawing.Size(267, 26);
            this.txtNome.TabIndex = 13;
            // 
            // btnImagemCliente
            // 
            this.btnImagemCliente.Location = new System.Drawing.Point(417, 33);
            this.btnImagemCliente.Name = "btnImagemCliente";
            this.btnImagemCliente.Size = new System.Drawing.Size(75, 23);
            this.btnImagemCliente.TabIndex = 17;
            this.btnImagemCliente.Text = "Imagem";
            this.btnImagemCliente.Click += new System.EventHandler(this.btnImagemCliente_Click);
            // 
            // FormVisualizaCadastroCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(653, 468);
            this.ControlBox = false;
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.groupControl2);
            this.Controls.Add(this.groupControl1);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("FormVisualizaCadastroCliente.IconOptions.SvgImage")));
            this.Name = "FormVisualizaCadastroCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Visualização de cadastro do cliente";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormVisualizaCadastroCliente_FormClosing);
            this.Load += new System.EventHandler(this.FormVisualizaCadastroCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUF.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtComplemento.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCidade.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBairro.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumero.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEndereco.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImagemCliente.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCPFCNPJ.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataNascCadastro.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataNascCadastro.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNome.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExcluir;
        private DevExpress.XtraEditors.SimpleButton btnCancelar;
        private DevExpress.XtraEditors.SimpleButton btnSalvar;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private System.Windows.Forms.MaskedTextBox maskedtxtCep;
        private DevExpress.XtraEditors.TextEdit txtUF;
        private DevExpress.XtraEditors.TextEdit txtComplemento;
        private DevExpress.XtraEditors.LabelControl lblComplemento;
        private DevExpress.XtraEditors.ComboBoxEdit BoxCidade;
        private DevExpress.XtraEditors.TextEdit txtBairro;
        private DevExpress.XtraEditors.LabelControl lblBairro;
        private DevExpress.XtraEditors.LabelControl lblCidade;
        private DevExpress.XtraEditors.TextEdit txtNumero;
        private DevExpress.XtraEditors.LabelControl lblNumero;
        private DevExpress.XtraEditors.LabelControl lblEndereco;
        private DevExpress.XtraEditors.TextEdit txtEndereco;
        private DevExpress.XtraEditors.LabelControl lblCEP;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.ComboBoxEdit BoxCPFCNPJ;
        private System.Windows.Forms.MaskedTextBox maskedtxtCPFCNPJ;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.DateEdit DataNascCadastro;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lblNome;
        private DevExpress.XtraEditors.TextEdit txtNome;
        private DevExpress.XtraEditors.PictureEdit ImagemCliente;
        private DevExpress.XtraEditors.SimpleButton btnImagemCliente;
    }
}