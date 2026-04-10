using System;

namespace DevJr.Sistema.Forms
{
    partial class FormInclusaoCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInclusaoCliente));
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.DataNasc = new DevExpress.XtraEditors.DateEdit();
            this.lblDataNascimento = new DevExpress.XtraEditors.LabelControl();
            this.BoxCPFCNPJ = new DevExpress.XtraEditors.ComboBoxEdit();
            this.maskedtxtCPFCNPJ = new System.Windows.Forms.MaskedTextBox();
            this.lblCPFCNPJ = new DevExpress.XtraEditors.LabelControl();
            this.lblNomeCliente = new DevExpress.XtraEditors.LabelControl();
            this.txtNomeCliente = new DevExpress.XtraEditors.TextEdit();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.maskedtxtCep = new System.Windows.Forms.MaskedTextBox();
            this.lblCEP = new DevExpress.XtraEditors.LabelControl();
            this.txtUF = new DevExpress.XtraEditors.TextEdit();
            this.BoxCidade = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblCidade = new DevExpress.XtraEditors.LabelControl();
            this.txtComplemento = new DevExpress.XtraEditors.TextEdit();
            this.txtBairro = new DevExpress.XtraEditors.TextEdit();
            this.txtNumero = new DevExpress.XtraEditors.TextEdit();
            this.lblBairro = new DevExpress.XtraEditors.LabelControl();
            this.lblComplemento = new DevExpress.XtraEditors.LabelControl();
            this.lblNumero = new DevExpress.XtraEditors.LabelControl();
            this.lblEndereco = new DevExpress.XtraEditors.LabelControl();
            this.txtEndereco = new DevExpress.XtraEditors.TextEdit();
            this.btnIncluir = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancelar = new DevExpress.XtraEditors.SimpleButton();
            this.btnImagemCliente = new DevExpress.XtraEditors.SimpleButton();
            this.checkImagem = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataNasc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataNasc.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCPFCNPJ.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNomeCliente.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUF.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCidade.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtComplemento.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBairro.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumero.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEndereco.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkImagem.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.checkImagem);
            this.groupControl1.Controls.Add(this.btnImagemCliente);
            this.groupControl1.Controls.Add(this.DataNasc);
            this.groupControl1.Controls.Add(this.lblDataNascimento);
            this.groupControl1.Controls.Add(this.BoxCPFCNPJ);
            this.groupControl1.Controls.Add(this.maskedtxtCPFCNPJ);
            this.groupControl1.Controls.Add(this.lblCPFCNPJ);
            this.groupControl1.Controls.Add(this.lblNomeCliente);
            this.groupControl1.Controls.Add(this.txtNomeCliente);
            this.groupControl1.Location = new System.Drawing.Point(12, 12);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(774, 223);
            this.groupControl1.TabIndex = 1;
            this.groupControl1.Text = "Informações do cliente";
            // 
            // DataNasc
            // 
            this.DataNasc.EditValue = null;
            this.DataNasc.EnterMoveNextControl = true;
            this.DataNasc.Location = new System.Drawing.Point(182, 145);
            this.DataNasc.Name = "DataNasc";
            this.DataNasc.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataNasc.Properties.Appearance.Options.UseFont = true;
            this.DataNasc.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.DataNasc.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.DataNasc.Size = new System.Drawing.Size(165, 26);
            this.DataNasc.TabIndex = 6;
            // 
            // lblDataNascimento
            // 
            this.lblDataNascimento.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataNascimento.Appearance.Options.UseFont = true;
            this.lblDataNascimento.Location = new System.Drawing.Point(16, 148);
            this.lblDataNascimento.Margin = new System.Windows.Forms.Padding(15);
            this.lblDataNascimento.Name = "lblDataNascimento";
            this.lblDataNascimento.Size = new System.Drawing.Size(119, 19);
            this.lblDataNascimento.TabIndex = 6;
            this.lblDataNascimento.Text = "Data Nascimento";
            // 
            // BoxCPFCNPJ
            // 
            this.BoxCPFCNPJ.EditValue = "Selecione";
            this.BoxCPFCNPJ.EnterMoveNextControl = true;
            this.BoxCPFCNPJ.Location = new System.Drawing.Point(332, 93);
            this.BoxCPFCNPJ.Name = "BoxCPFCNPJ";
            this.BoxCPFCNPJ.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxCPFCNPJ.Properties.Appearance.Options.UseFont = true;
            this.BoxCPFCNPJ.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxCPFCNPJ.Properties.Items.AddRange(new object[] {
            "CPF",
            "CNPJ"});
            this.BoxCPFCNPJ.Size = new System.Drawing.Size(127, 26);
            this.BoxCPFCNPJ.TabIndex = 4;
            this.BoxCPFCNPJ.SelectedIndexChanged += new System.EventHandler(this.BoxCPFCNPJ_SelectedIndexChanged);
            // 
            // maskedtxtCPFCNPJ
            // 
            this.maskedtxtCPFCNPJ.Culture = new System.Globalization.CultureInfo("");
            this.maskedtxtCPFCNPJ.Enabled = false;
            this.maskedtxtCPFCNPJ.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedtxtCPFCNPJ.Location = new System.Drawing.Point(111, 93);
            this.maskedtxtCPFCNPJ.Name = "maskedtxtCPFCNPJ";
            this.maskedtxtCPFCNPJ.Size = new System.Drawing.Size(215, 27);
            this.maskedtxtCPFCNPJ.TabIndex = 5;
            this.maskedtxtCPFCNPJ.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // lblCPFCNPJ
            // 
            this.lblCPFCNPJ.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPFCNPJ.Appearance.Options.UseFont = true;
            this.lblCPFCNPJ.Location = new System.Drawing.Point(12, 96);
            this.lblCPFCNPJ.Margin = new System.Windows.Forms.Padding(15);
            this.lblCPFCNPJ.Name = "lblCPFCNPJ";
            this.lblCPFCNPJ.Size = new System.Drawing.Size(70, 19);
            this.lblCPFCNPJ.TabIndex = 3;
            this.lblCPFCNPJ.Text = "CPF/CNPJ";
            // 
            // lblNomeCliente
            // 
            this.lblNomeCliente.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeCliente.Appearance.Options.UseFont = true;
            this.lblNomeCliente.Location = new System.Drawing.Point(33, 39);
            this.lblNomeCliente.Margin = new System.Windows.Forms.Padding(15);
            this.lblNomeCliente.Name = "lblNomeCliente";
            this.lblNomeCliente.Size = new System.Drawing.Size(42, 19);
            this.lblNomeCliente.TabIndex = 1;
            this.lblNomeCliente.Text = "Nome";
            // 
            // txtNomeCliente
            // 
            this.txtNomeCliente.EnterMoveNextControl = true;
            this.txtNomeCliente.Location = new System.Drawing.Point(104, 35);
            this.txtNomeCliente.Margin = new System.Windows.Forms.Padding(15);
            this.txtNomeCliente.Name = "txtNomeCliente";
            this.txtNomeCliente.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomeCliente.Properties.Appearance.Options.UseFont = true;
            this.txtNomeCliente.Properties.MaxLength = 80;
            this.txtNomeCliente.Size = new System.Drawing.Size(215, 26);
            this.txtNomeCliente.TabIndex = 3;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.maskedtxtCep);
            this.groupControl2.Controls.Add(this.lblCEP);
            this.groupControl2.Controls.Add(this.txtUF);
            this.groupControl2.Controls.Add(this.BoxCidade);
            this.groupControl2.Controls.Add(this.lblCidade);
            this.groupControl2.Controls.Add(this.txtComplemento);
            this.groupControl2.Controls.Add(this.txtBairro);
            this.groupControl2.Controls.Add(this.txtNumero);
            this.groupControl2.Controls.Add(this.lblBairro);
            this.groupControl2.Controls.Add(this.lblComplemento);
            this.groupControl2.Controls.Add(this.lblNumero);
            this.groupControl2.Controls.Add(this.lblEndereco);
            this.groupControl2.Controls.Add(this.txtEndereco);
            this.groupControl2.Location = new System.Drawing.Point(12, 241);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(774, 166);
            this.groupControl2.TabIndex = 9;
            this.groupControl2.Text = "Informações de endereço";
            // 
            // maskedtxtCep
            // 
            this.maskedtxtCep.Culture = new System.Globalization.CultureInfo("");
            this.maskedtxtCep.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedtxtCep.Location = new System.Drawing.Point(66, 35);
            this.maskedtxtCep.Mask = "00.000.000";
            this.maskedtxtCep.Name = "maskedtxtCep";
            this.maskedtxtCep.Size = new System.Drawing.Size(118, 27);
            this.maskedtxtCep.TabIndex = 7;
            this.maskedtxtCep.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.maskedtxtCep.Leave += new System.EventHandler(this.maskedtxtCep_Leave);
            // 
            // lblCEP
            // 
            this.lblCEP.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCEP.Appearance.Options.UseFont = true;
            this.lblCEP.Location = new System.Drawing.Point(17, 35);
            this.lblCEP.Margin = new System.Windows.Forms.Padding(15);
            this.lblCEP.Name = "lblCEP";
            this.lblCEP.Size = new System.Drawing.Size(28, 19);
            this.lblCEP.TabIndex = 15;
            this.lblCEP.Text = "CEP";
            // 
            // txtUF
            // 
            this.txtUF.Enabled = false;
            this.txtUF.EnterMoveNextControl = true;
            this.txtUF.Location = new System.Drawing.Point(691, 87);
            this.txtUF.Margin = new System.Windows.Forms.Padding(5);
            this.txtUF.Name = "txtUF";
            this.txtUF.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUF.Properties.Appearance.Options.UseFont = true;
            this.txtUF.Properties.MaxLength = 2;
            this.txtUF.Size = new System.Drawing.Size(50, 26);
            this.txtUF.TabIndex = 13;
            // 
            // BoxCidade
            // 
            this.BoxCidade.EditValue = "Selecione";
            this.BoxCidade.EnterMoveNextControl = true;
            this.BoxCidade.Location = new System.Drawing.Point(433, 87);
            this.BoxCidade.Name = "BoxCidade";
            this.BoxCidade.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxCidade.Properties.Appearance.Options.UseFont = true;
            this.BoxCidade.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxCidade.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.BoxCidade.Size = new System.Drawing.Size(231, 26);
            this.BoxCidade.TabIndex = 11;
            this.BoxCidade.SelectedIndexChanged += new System.EventHandler(this.BoxCidade_SelectedIndexChanged);
            // 
            // lblCidade
            // 
            this.lblCidade.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCidade.Appearance.Options.UseFont = true;
            this.lblCidade.Location = new System.Drawing.Point(361, 90);
            this.lblCidade.Margin = new System.Windows.Forms.Padding(5);
            this.lblCidade.Name = "lblCidade";
            this.lblCidade.Size = new System.Drawing.Size(48, 19);
            this.lblCidade.TabIndex = 12;
            this.lblCidade.Text = "Cidade";
            // 
            // txtComplemento
            // 
            this.txtComplemento.EnterMoveNextControl = true;
            this.txtComplemento.Location = new System.Drawing.Point(146, 116);
            this.txtComplemento.Margin = new System.Windows.Forms.Padding(5);
            this.txtComplemento.Name = "txtComplemento";
            this.txtComplemento.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComplemento.Properties.Appearance.Options.UseFont = true;
            this.txtComplemento.Properties.MaxLength = 60;
            this.txtComplemento.Size = new System.Drawing.Size(215, 26);
            this.txtComplemento.TabIndex = 12;
            // 
            // txtBairro
            // 
            this.txtBairro.EnterMoveNextControl = true;
            this.txtBairro.Location = new System.Drawing.Point(462, 35);
            this.txtBairro.Margin = new System.Windows.Forms.Padding(5);
            this.txtBairro.Name = "txtBairro";
            this.txtBairro.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBairro.Properties.Appearance.Options.UseFont = true;
            this.txtBairro.Properties.MaxLength = 100;
            this.txtBairro.Size = new System.Drawing.Size(279, 26);
            this.txtBairro.TabIndex = 9;
            // 
            // txtNumero
            // 
            this.txtNumero.EnterMoveNextControl = true;
            this.txtNumero.Location = new System.Drawing.Point(306, 36);
            this.txtNumero.Margin = new System.Windows.Forms.Padding(5);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumero.Properties.Appearance.Options.UseFont = true;
            this.txtNumero.Properties.MaxLength = 20;
            this.txtNumero.Size = new System.Drawing.Size(80, 26);
            this.txtNumero.TabIndex = 8;
            // 
            // lblBairro
            // 
            this.lblBairro.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBairro.Appearance.Options.UseFont = true;
            this.lblBairro.Location = new System.Drawing.Point(397, 39);
            this.lblBairro.Margin = new System.Windows.Forms.Padding(5);
            this.lblBairro.Name = "lblBairro";
            this.lblBairro.Size = new System.Drawing.Size(42, 19);
            this.lblBairro.TabIndex = 8;
            this.lblBairro.Text = "Bairro";
            // 
            // lblComplemento
            // 
            this.lblComplemento.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComplemento.Appearance.Options.UseFont = true;
            this.lblComplemento.Location = new System.Drawing.Point(7, 119);
            this.lblComplemento.Margin = new System.Windows.Forms.Padding(5);
            this.lblComplemento.Name = "lblComplemento";
            this.lblComplemento.Size = new System.Drawing.Size(99, 19);
            this.lblComplemento.TabIndex = 6;
            this.lblComplemento.Text = "Complemento";
            // 
            // lblNumero
            // 
            this.lblNumero.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Appearance.Options.UseFont = true;
            this.lblNumero.Location = new System.Drawing.Point(220, 37);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(5);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(57, 19);
            this.lblNumero.TabIndex = 3;
            this.lblNumero.Text = "Número";
            // 
            // lblEndereco
            // 
            this.lblEndereco.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndereco.Appearance.Options.UseFont = true;
            this.lblEndereco.Location = new System.Drawing.Point(12, 77);
            this.lblEndereco.Margin = new System.Windows.Forms.Padding(15);
            this.lblEndereco.Name = "lblEndereco";
            this.lblEndereco.Size = new System.Drawing.Size(65, 19);
            this.lblEndereco.TabIndex = 1;
            this.lblEndereco.Text = "Endereço";
            // 
            // txtEndereco
            // 
            this.txtEndereco.EnterMoveNextControl = true;
            this.txtEndereco.Location = new System.Drawing.Point(104, 74);
            this.txtEndereco.Margin = new System.Windows.Forms.Padding(5);
            this.txtEndereco.Name = "txtEndereco";
            this.txtEndereco.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEndereco.Properties.Appearance.Options.UseFont = true;
            this.txtEndereco.Properties.MaxLength = 100;
            this.txtEndereco.Size = new System.Drawing.Size(233, 26);
            this.txtEndereco.TabIndex = 10;
            // 
            // btnIncluir
            // 
            this.btnIncluir.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncluir.Appearance.Options.UseFont = true;
            this.btnIncluir.Location = new System.Drawing.Point(688, 413);
            this.btnIncluir.Name = "btnIncluir";
            this.btnIncluir.Size = new System.Drawing.Size(98, 43);
            this.btnIncluir.TabIndex = 12;
            this.btnIncluir.Text = "Incluir";
            this.btnIncluir.Click += new System.EventHandler(this.btnIncluir_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Appearance.Options.UseFont = true;
            this.btnCancelar.Location = new System.Drawing.Point(12, 413);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(106, 43);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnImagemCliente
            // 
            this.btnImagemCliente.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImagemCliente.Appearance.Options.UseFont = true;
            this.btnImagemCliente.Enabled = false;
            this.btnImagemCliente.Location = new System.Drawing.Point(563, 35);
            this.btnImagemCliente.Name = "btnImagemCliente";
            this.btnImagemCliente.Size = new System.Drawing.Size(206, 26);
            this.btnImagemCliente.TabIndex = 18;
            this.btnImagemCliente.Text = "Adicionar Imagem Cliente";
            this.btnImagemCliente.Click += new System.EventHandler(this.btnImagemCliente_Click);
            // 
            // checkImagem
            // 
            this.checkImagem.Location = new System.Drawing.Point(462, 36);
            this.checkImagem.Name = "checkImagem";
            this.checkImagem.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkImagem.Properties.Appearance.Options.UseFont = true;
            this.checkImagem.Properties.Caption = "Imagem?";
            this.checkImagem.Size = new System.Drawing.Size(95, 23);
            this.checkImagem.TabIndex = 19;
            this.checkImagem.CheckedChanged += new System.EventHandler(this.checkImagem_CheckedChanged);
            // 
            // FormInclusaoCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(798, 468);
            this.ControlBox = false;
            this.Controls.Add(this.btnIncluir);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.groupControl2);
            this.Controls.Add(this.groupControl1);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("FormInclusaoCliente.IconOptions.SvgImage")));
            this.Name = "FormInclusaoCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Assistente de inclusão de cliente";
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataNasc.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataNasc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCPFCNPJ.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNomeCliente.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUF.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxCidade.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtComplemento.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBairro.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumero.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEndereco.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkImagem.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        private void SuspendLayout()
        {
            throw new NotImplementedException();
        }

        private void ResumeLayout(bool v)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.DateEdit DataNasc;
        private DevExpress.XtraEditors.LabelControl lblDataNascimento;
        private DevExpress.XtraEditors.ComboBoxEdit BoxCPFCNPJ;
        private System.Windows.Forms.MaskedTextBox maskedtxtCPFCNPJ;
        private DevExpress.XtraEditors.LabelControl lblCPFCNPJ;
        private DevExpress.XtraEditors.LabelControl lblNomeCliente;
        private DevExpress.XtraEditors.TextEdit txtNomeCliente;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private System.Windows.Forms.MaskedTextBox maskedtxtCep;
        private DevExpress.XtraEditors.LabelControl lblCEP;
        private DevExpress.XtraEditors.TextEdit txtUF;
        private DevExpress.XtraEditors.ComboBoxEdit BoxCidade;
        private DevExpress.XtraEditors.LabelControl lblCidade;
        private DevExpress.XtraEditors.TextEdit txtComplemento;
        private DevExpress.XtraEditors.TextEdit txtBairro;
        private DevExpress.XtraEditors.TextEdit txtNumero;
        private DevExpress.XtraEditors.LabelControl lblBairro;
        private DevExpress.XtraEditors.LabelControl lblComplemento;
        private DevExpress.XtraEditors.LabelControl lblNumero;
        private DevExpress.XtraEditors.LabelControl lblEndereco;
        private DevExpress.XtraEditors.TextEdit txtEndereco;
        private DevExpress.XtraEditors.SimpleButton btnIncluir;
        private DevExpress.XtraEditors.SimpleButton btnCancelar;
        private DevExpress.XtraEditors.SimpleButton btnImagemCliente;
        private DevExpress.XtraEditors.CheckEdit checkImagem;
    }
}