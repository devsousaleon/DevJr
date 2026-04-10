namespace DevJr.Sistema
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            this.txtSenha = new DevExpress.XtraEditors.TextEdit();
            this.backstageViewControl1 = new DevExpress.XtraBars.Ribbon.BackstageViewControl();
            this.lblSenha = new DevExpress.XtraEditors.LabelControl();
            this.lblNome = new DevExpress.XtraEditors.LabelControl();
            this.txtNome = new DevExpress.XtraEditors.TextEdit();
            this.btnAcessar = new DevExpress.XtraEditors.SimpleButton();
            this.btnAcessaComCertificado = new DevExpress.XtraEditors.SimpleButton();
            this.btnAcessaComWinHello = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtSenha.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backstageViewControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNome.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSenha
            // 
            this.txtSenha.EnterMoveNextControl = true;
            this.txtSenha.Location = new System.Drawing.Point(198, 284);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSenha.Properties.Appearance.Options.UseFont = true;
            this.txtSenha.Properties.PasswordChar = '*';
            this.txtSenha.Size = new System.Drawing.Size(231, 26);
            this.txtSenha.TabIndex = 1;
            // 
            // backstageViewControl1
            // 
            this.backstageViewControl1.Location = new System.Drawing.Point(12, 12);
            this.backstageViewControl1.Name = "backstageViewControl1";
            this.backstageViewControl1.Size = new System.Drawing.Size(474, 444);
            this.backstageViewControl1.TabIndex = 5;
            this.backstageViewControl1.Text = "backstageViewControl1";
            // 
            // lblSenha
            // 
            this.lblSenha.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSenha.Appearance.Options.UseFont = true;
            this.lblSenha.Location = new System.Drawing.Point(169, 259);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(43, 19);
            this.lblSenha.TabIndex = 3;
            this.lblSenha.Text = "Senha";
            // 
            // lblNome
            // 
            this.lblNome.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Appearance.Options.UseFont = true;
            this.lblNome.Location = new System.Drawing.Point(169, 178);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(42, 19);
            this.lblNome.TabIndex = 4;
            this.lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.EnterMoveNextControl = true;
            this.txtNome.Location = new System.Drawing.Point(198, 203);
            this.txtNome.Name = "txtNome";
            this.txtNome.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNome.Properties.Appearance.Options.UseFont = true;
            this.txtNome.Size = new System.Drawing.Size(231, 26);
            this.txtNome.TabIndex = 0;
            this.txtNome.Leave += new System.EventHandler(this.txtNome_Leave);
            // 
            // btnAcessar
            // 
            this.btnAcessar.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcessar.Appearance.Options.UseFont = true;
            this.btnAcessar.Location = new System.Drawing.Point(265, 316);
            this.btnAcessar.Name = "btnAcessar";
            this.btnAcessar.Size = new System.Drawing.Size(86, 30);
            this.btnAcessar.TabIndex = 2;
            this.btnAcessar.Text = "Acessar";
            this.btnAcessar.Click += new System.EventHandler(this.btnAcessar_Click);
            // 
            // btnAcessaComCertificado
            // 
            this.btnAcessaComCertificado.Enabled = false;
            this.btnAcessaComCertificado.Location = new System.Drawing.Point(153, 433);
            this.btnAcessaComCertificado.Name = "btnAcessaComCertificado";
            this.btnAcessaComCertificado.Size = new System.Drawing.Size(137, 23);
            this.btnAcessaComCertificado.TabIndex = 6;
            this.btnAcessaComCertificado.Text = "Acessar com certificado";
            this.btnAcessaComCertificado.Click += new System.EventHandler(this.btnAcessaComCertificado_Click);
            // 
            // btnAcessaComWinHello
            // 
            this.btnAcessaComWinHello.Location = new System.Drawing.Point(340, 433);
            this.btnAcessaComWinHello.Name = "btnAcessaComWinHello";
            this.btnAcessaComWinHello.Size = new System.Drawing.Size(146, 23);
            this.btnAcessaComWinHello.TabIndex = 7;
            this.btnAcessaComWinHello.Text = "Acessar com Windows Hello";
            this.btnAcessaComWinHello.Click += new System.EventHandler(this.btnAcessaComWinHello_Click);
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(498, 468);
            this.Controls.Add(this.btnAcessaComWinHello);
            this.Controls.Add(this.btnAcessaComCertificado);
            this.Controls.Add(this.btnAcessar);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblSenha);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.backstageViewControl1);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("FormLogin.IconOptions.Image")));
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Acesso";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormLogin_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.txtSenha.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backstageViewControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNome.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.TextEdit txtSenha;
        private DevExpress.XtraBars.Ribbon.BackstageViewControl backstageViewControl1;
        private DevExpress.XtraEditors.LabelControl lblSenha;
        private DevExpress.XtraEditors.LabelControl lblNome;
        private DevExpress.XtraEditors.TextEdit txtNome;
        private DevExpress.XtraEditors.SimpleButton btnAcessar;
        private DevExpress.XtraEditors.SimpleButton btnAcessaComCertificado;
        private DevExpress.XtraEditors.SimpleButton btnAcessaComWinHello;
    }
}

