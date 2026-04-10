using DevExpress.XtraEditors;
using DevJr.Controller;
using DevJr.DTO;
using DevJr.Entity;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace DevJr.Forms
{
    public partial class FormUsuarioCertificado : DevExpress.XtraEditors.XtraForm
    {
        public FormUsuarioCertificado()
        {
            InitializeComponent();
        }

        private void FormUsuarioCertificado_Load(object sender, EventArgs e)
        {
            UsuarioController controller = new UsuarioController();

            _usuarios = controller.NomeUsuario();

            foreach (var item in _usuarios)
            {
                BoxNomeUsuario.Properties.Items.Add(item.NomeUsuario);
            }
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            //há tratativas melhores para fazer um update no usuario, mas como sei que é apenas 1 e como é um projeto teste, fiz desta forma mais "rápida"

            string senha = "";

            if (BoxNomeUsuario.SelectedItem.ToString() == "" || BoxNomeUsuario.SelectedIndex == -1)
            {
                XtraMessageBox.Show("Necessário selecionar um usuário");
                return;
            }

            foreach (var item in _usuarios)
            {
                senha = item.SenhaUsuario;
            }

            var usuarioDTO = new UsuarioDTO
            {
                NomeUsuario = BoxNomeUsuario.SelectedItem.ToString(),
                SenhaUsuario = senha,
                Certificado = _thumbprintCertificado
            };

            UsuarioController controller = new UsuarioController();

            controller.AtualizaUsuario(usuarioDTO);

            this.Close();

        }

        private void btnSelecionaCertificado_Click(object sender, EventArgs e)
        {
            try
            {
                X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                store.Open(OpenFlags.ReadOnly);

                X509Certificate2Collection certificadosSelecionados = X509Certificate2UI.SelectFromCollection(
                    store.Certificates,
                    "Selecione o certificado",
                    "Escolha um certificado digital para vincular ao usuário",
                    X509SelectionFlag.SingleSelection
                );

                if (certificadosSelecionados.Count > 0)
                {
                    var certificado = certificadosSelecionados[0];

                    if (certificado.NotAfter < DateTime.Now || certificado.NotBefore > DateTime.Now)
                    {
                        MessageBox.Show("Certificado expirado ou ainda não válido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _thumbprintCertificado = certificado.Thumbprint;
                }
                else
                {
                    XtraMessageBox.Show("Nenhum certificado selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                store.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Erro ao acessar certificado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }            
        }
        string _thumbprintCertificado;

        IQueryable<Usuario> _usuarios;
    }
}