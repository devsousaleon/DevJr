using DevExpress.XtraEditors;
using DevJr.Controller;
using DevJr.DTO;
using DevJr.Sistema.Forms;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using Windows.Security.Credentials.UI;

namespace DevJr.Sistema
{
    public partial class FormLogin : DevExpress.XtraEditors.XtraForm
    {
        public FormLogin()
        {
            InitializeComponent();
            BindingSourceConfig();
        }

        private void btnAcessar_Click(object sender, EventArgs e)
        {
            var usuarioDTO = (UsuarioDTO)_usuarioBindingSource.Current;

            if (string.IsNullOrWhiteSpace(usuarioDTO.SenhaUsuario))
            {
                XtraMessageBox.Show("Senha de usuário em branco!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }               

            var controller = new UsuarioController();
            bool Acesso = controller.ValidarSenha(usuarioDTO);

            if (Acesso)
            {
                FormSistema sistema = new FormSistema();

                this.Hide();
                sistema.Show();
            }
            else
                XtraMessageBox.Show("Usuário ou senha incorretos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtNome_Leave(object sender, EventArgs e)
        {
            var usuarioDTO = (UsuarioDTO)_usuarioBindingSource.Current;

            if (string.IsNullOrWhiteSpace(usuarioDTO.NomeUsuario))
            {                
                XtraMessageBox.Show("Nome de usuário em branco!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNome.Focus();
            }

            var controller = new UsuarioController();

            if (controller.ValidarUsuarioPossuiCertificado(usuarioDTO))
                btnAcessaComCertificado.Enabled = true;
            else
                btnAcessaComCertificado.Enabled = false;


            if (controller.ValidarNomeUsuario(usuarioDTO))
                return;
            else
                XtraMessageBox.Show("Não foi encontrado este usuário!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);    
        }

        private void btnAcessaComCertificado_Click(object sender, EventArgs e)
        {
            try
            {
                X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                store.Open(OpenFlags.ReadOnly);

                X509Certificate2Collection certificadosSelecionados = X509Certificate2UI.SelectFromCollection(
                    store.Certificates,
                    "Selecione o certificado",
                    "Escolha um certificado digital para login",
                    X509SelectionFlag.SingleSelection
                );

                if (certificadosSelecionados.Count > 0)
                {
                    var certificado = certificadosSelecionados[0];

                    UsuarioController controller = new UsuarioController();

                    var thumbprintEsperado = controller.BuscaThumbPrintCertificado(txtNome.Text).Replace(" ", "").ToUpper();

                    if (certificado.NotAfter < DateTime.Now || certificado.NotBefore > DateTime.Now)
                    {
                        XtraMessageBox.Show("Certificado expirado ou ainda não válido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!string.IsNullOrEmpty(thumbprintEsperado) && certificado.Thumbprint != thumbprintEsperado)
                    {
                        XtraMessageBox.Show("Certificado não autorizado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    FormSistema sistema = new FormSistema();

                    this.Hide();
                    sistema.Show();
                }
                else
                    XtraMessageBox.Show("Nenhum certificado selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                store.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Erro ao acessar certificado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private async void btnAcessaComWinHello_Click(object sender, EventArgs e)
        {
            // Esse código foi o que aprendi, esse eu achei na internet pesquisando no google, "how to use windows hello in c# .netframework 4.8 winforms" ou "how to do a biometric login in c# .net framework 4.8", em alguns fóruns e pela indicação do google ia.
            // Esse eu consegui entender a sua funcionalidade e aplicação
            // Ele não aplica apenas a biometria, mas tudo o que estiver configurado no Windows Hello

            var status = await UserConsentVerifier.CheckAvailabilityAsync();

            if (status == UserConsentVerifierAvailability.NotConfiguredForUser)
            {
                XtraMessageBox.Show("Você precisa configurar o Windows Hello primeiro.");
                return;
            }

            var disponivel = await VerificacaoWinHello.WindowsHelloDisponivelAsync();

            if (!disponivel)
            {
                XtraMessageBox.Show("Windows Hello não está disponível neste dispositivo.");
                return;
            }

            var autenticado = await VerificacaoWinHello.AutenticarComWindowsHelloAsync();

            if (autenticado)
            {
                FormSistema sistema = new FormSistema();
                this.Hide();
                sistema.Show();
            }
            else
            {
                XtraMessageBox.Show("Falha no acesso utilizando o Windows Hello!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            #region Essa parte é a que pedi pro chatgpt me ajudar. Fui mencionando a ele como gostaria de realizar a tarefa e ele montou isso.

            //try
            //{
            //    if (!WinBioHelper.ExisteLeitor())
            //    {
            //        MessageBox.Show("Nenhum leitor biométrico disponível ou configurado.");
            //        return;
            //    }

            //    var resultado = await Task.Run(() => WinBioHelper.Identificar());

            //    if (resultado.Sucesso)
            //    {
            //        MessageBox.Show("Autenticado via biometria.");
            //        FormSistema sistema = new FormSistema();

            //        this.Hide();
            //        sistema.Show();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Biometria falhou: " + resultado.MensagemErro);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Erro inesperado: " + ex.Message);
            //}
            #endregion
        }

        private void BindingSourceConfig()
        {
            _usuarioBindingSource = new BindingSource();
            _usuarioBindingSource.DataSource = new UsuarioDTO();

            txtNome.DataBindings.Add("Text", _usuarioBindingSource, "NomeUsuario", true, DataSourceUpdateMode.OnPropertyChanged);
            txtSenha.DataBindings.Add("Text", _usuarioBindingSource, "SenhaUsuario", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        BindingSource _usuarioBindingSource;
    }
}
