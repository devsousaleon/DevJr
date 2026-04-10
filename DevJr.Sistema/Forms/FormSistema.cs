using DevExpress.XtraEditors;
using DevJr.Forms;
using DevJr.Sistema.UserControl;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DevJr.Sistema.Forms
{
    public partial class FormSistema : DevExpress.XtraEditors.XtraForm
    {
        public FormSistema()
        {
            InitializeComponent();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;

            else if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
        }

        private void SairSistema_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == XtraMessageBox.Show("Deseja finalizar a aplicação?", "Dúvida", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                Application.Exit();
            else
                return;
        }
        void VisualizaPanelTela(XtraUserControl control)
        {
            panelTela.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelTela.Controls.Add(control);
        }

        private void MenuCliente_Click(object sender, EventArgs e)
        {
            ClienteControl cliente = panelTela.Controls.OfType<ClienteControl>().FirstOrDefault();

            if (cliente == null)
            {
                cliente = new ClienteControl();
                VisualizaPanelTela(cliente);
            }
            else
                return;
        }       

        private void MenuRelatorio_Click(object sender, EventArgs e)
        {
            RelatorioControl relatorio = panelTela.Controls.OfType<RelatorioControl>().FirstOrDefault();

            if (relatorio == null)
            {
                relatorio = new RelatorioControl();
                VisualizaPanelTela(relatorio);
            }
            else
                return;
        }

        private void UsuarioCertificadoMenu_Click(object sender, EventArgs e)
        {
            FormUsuarioCertificado usuario = new FormUsuarioCertificado();

            usuario.ShowDialog();
        }

        private void btnVoltaTelaLogin_Click(object sender, EventArgs e)
        {           
            FormLogin fl = new FormLogin();
            this.Hide();
            fl.Show();
        }
    }
}