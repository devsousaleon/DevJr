namespace DevJr.Forms
{
    partial class FormUsuarioCertificado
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUsuarioCertificado));
            this.btnGravar = new DevExpress.XtraEditors.SimpleButton();
            this.BoxNomeUsuario = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnSelecionaCertificado = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.BoxNomeUsuario.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGravar
            // 
            this.btnGravar.Location = new System.Drawing.Point(12, 233);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(75, 23);
            this.btnGravar.TabIndex = 0;
            this.btnGravar.Text = "Gravar";
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
            // 
            // BoxNomeUsuario
            // 
            this.BoxNomeUsuario.Location = new System.Drawing.Point(12, 51);
            this.BoxNomeUsuario.Name = "BoxNomeUsuario";
            this.BoxNomeUsuario.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxNomeUsuario.Properties.Appearance.Options.UseFont = true;
            this.BoxNomeUsuario.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BoxNomeUsuario.Size = new System.Drawing.Size(138, 26);
            this.BoxNomeUsuario.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(156, 54);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(54, 19);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "Usuário";
            // 
            // btnSelecionaCertificado
            // 
            this.btnSelecionaCertificado.Location = new System.Drawing.Point(12, 100);
            this.btnSelecionaCertificado.Name = "btnSelecionaCertificado";
            this.btnSelecionaCertificado.Size = new System.Drawing.Size(138, 23);
            this.btnSelecionaCertificado.TabIndex = 3;
            this.btnSelecionaCertificado.Text = "Selecione o Certificado";
            this.btnSelecionaCertificado.Click += new System.EventHandler(this.btnSelecionaCertificado_Click);
            // 
            // FormUsuarioCertificado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(298, 268);
            this.Controls.Add(this.btnSelecionaCertificado);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.BoxNomeUsuario);
            this.Controls.Add(this.btnGravar);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("FormUsuarioCertificado.IconOptions.SvgImage")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormUsuarioCertificado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Certificado do Usuário";
            this.Load += new System.EventHandler(this.FormUsuarioCertificado_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BoxNomeUsuario.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnGravar;
        private DevExpress.XtraEditors.ComboBoxEdit BoxNomeUsuario;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SimpleButton btnSelecionaCertificado;
    }
}