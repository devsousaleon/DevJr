using DevExpress.XtraEditors;
using DevJr.Controller;
using DevJr.DTO;
using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace DevJr.Sistema.Forms
{
    public partial class FormInclusaoCliente : DevExpress.XtraEditors.XtraForm
    {
        public FormInclusaoCliente()
        {
            InitializeComponent();
            CarregarCidades();
        }

        private void BoxCPFCNPJ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BoxCPFCNPJ.SelectedItem.ToString() == "CPF")
            {
                maskedtxtCPFCNPJ.Enabled = true;
                maskedtxtCPFCNPJ.Mask = "000.000.000-00";
            }
            else if (BoxCPFCNPJ.SelectedItem.ToString() == "CNPJ")
            {
                maskedtxtCPFCNPJ.Enabled = true;
                maskedtxtCPFCNPJ.Mask = "00.000.000/0000-00";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == XtraMessageBox.Show("Deseja cancelar a inclusão do cliente?", "Dúvida", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                this.Close();
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            int IdCliente = 0;

            var clienteDto = new ClienteDTO
            {
                Nome = txtNomeCliente.Text,
                CPFCNPJ = maskedtxtCPFCNPJ.Text,
                DataNascimento = DataNasc.EditValue as DateTime?,
                CEP = string.IsNullOrWhiteSpace(maskedtxtCep.Text) ? null : maskedtxtCep.Text,
                Endereco = string.IsNullOrWhiteSpace(txtEndereco.Text) ? null : txtEndereco.Text,
                Numero = string.IsNullOrWhiteSpace(txtNumero.Text) ? null : txtNumero.Text,
                Complemento = string.IsNullOrWhiteSpace(txtComplemento.Text) ? null : txtComplemento.Text,
                Bairro = string.IsNullOrWhiteSpace(txtBairro.Text) ? null : txtBairro.Text,
                IdCidade = _cidadeId
            };

            if (string.IsNullOrWhiteSpace(clienteDto.Nome))
            {
                XtraMessageBox.Show("Nome do cliente não mencionado!");
                return;
            }
                
            if (clienteDto.DataNascimento == null)
            {
                XtraMessageBox.Show("Data de nascimento não mencionada!");
                return;
            }
               
            if (string.IsNullOrWhiteSpace(clienteDto.CPFCNPJ))
            {
                XtraMessageBox.Show("CPF/CNPJ não mencionado!");
                return;
            }

            if (BoxCidade.SelectedIndex == -1)
            {
                XtraMessageBox.Show("Cidade não informada!");
                return;
            }

            ClienteController controllerCliente = new ClienteController();
            
            controllerCliente.InclusaoCliente(clienteDto);

            IdCliente = controllerCliente.RetornarIdCliente();

            if (btnImagemCliente.Enabled && _conteudoImagem != null)
            {
                ArquivoImagemController controllerImagem = new ArquivoImagemController();

                var arquivoImagem = new ArquivoImagemDTO
                {
                    NomeArquivo = _nomeImagem,
                    ConteudoImagem = _conteudoImagem,
                    ClienteId = IdCliente
                };
                controllerImagem.IncluiImagem(arquivoImagem);
            }

            this.Close();
        }

        private void CarregarCidades()
        {
            CidadeController controller = new CidadeController();

            var listaCidades = controller.BuscaCidade();

            foreach (var cidade in listaCidades)
            {
                BoxCidade.Properties.Items.Add(cidade);
            }            
        }

        private void BoxCidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cidadeDTO = new CidadeDTO { Nome = BoxCidade.SelectedItem.ToString() };
            CidadeController controller = new CidadeController();

            txtUF.Text = controller.PreencheUF(cidadeDTO.Nome).ToString();
            _cidadeId = controller.RetornarIdCidade(cidadeDTO.Nome);
        }

        public class Endereco
        {
            public string cep { get; set; }
            public string logradouro { get; set; }
            public string complemento { get; set; }
            public string bairro { get; set; }
            public string localidade { get; set; }
            public string uf { get; set; }
            public bool erro { get; set; }
        }

        private async void maskedtxtCep_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maskedtxtCep.Text) || maskedtxtCep.Text.Length != 8)
            {
                MessageBox.Show("Digite um CEP válido com 8 números.");
                return;
            }
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = $"https://viacep.com.br/ws/{maskedtxtCep.Text}/json/";
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    string json = await response.Content.ReadAsStringAsync();
                    Endereco endereco = JsonSerializer.Deserialize<Endereco>(json);

                    if (endereco.erro)
                    {
                        MessageBox.Show("CEP não encontrado.");
                        return;
                    }

                    txtEndereco.Text = endereco.logradouro;
                    txtBairro.Text = endereco.bairro;
                    BoxCidade.SelectedItem = endereco.localidade;

                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ocorreu um erro inesperado \n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImagemCliente_Click(object sender, EventArgs e)
        {
            ArquivoImagemController controller = new ArquivoImagemController();

            using (OpenFileDialog ImagemSeleciona = new OpenFileDialog())
            {
                ImagemSeleciona.Filter = "Imagens (*.jpg;*.png)|*.jpg;*.png";

                if (ImagemSeleciona.ShowDialog() == DialogResult.OK)
                {
                    _conteudoImagem = File.ReadAllBytes(ImagemSeleciona.FileName);
                    _nomeImagem = Path.GetFileName(ImagemSeleciona.FileName);

                    if (_conteudoImagem != null)
                        return;
                    else
                    {
                        XtraMessageBox.Show("Não houve arquivo selecionado!");
                        return;
                    }
                }
            }
        }

        private void checkImagem_CheckedChanged(object sender, EventArgs e)
        {
            if (checkImagem.Checked)
                btnImagemCliente.Enabled = true;
            else btnImagemCliente.Enabled = false;
        }

        int? _cidadeId = null;
        byte[] _conteudoImagem;
        string _nomeImagem;
    }
}