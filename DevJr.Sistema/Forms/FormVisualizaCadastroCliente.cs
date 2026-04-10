using DevExpress.XtraEditors;
using DevJr.Controller;
using DevJr.DTO;
using DevJr.Entity;
using DevJr.Sistema.UserControl;
using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace DevJr.Sistema.Forms
{
    public partial class FormVisualizaCadastroCliente : XtraForm
    {
        public FormVisualizaCadastroCliente(int Id, ClienteControl controlCliente)
        {
            InitializeComponent();
            _IdClienteSelecionado = Id;
            _controlCliente = controlCliente;
        }        

        private void FormVisualizaCadastroCliente_Load(object sender, EventArgs e)
        {
            BindingSourceConfig();
            CarregarInformacoesCliente();           
            CarregaImagemCliente();
        }

        public void CarregarInformacoesCliente()
        {
            CidadeController controllerCidade = new CidadeController();
            ClienteController controllerCliente = new ClienteController();

            var listaCidades = controllerCidade.BuscaCidade();
            var dadosCadastro = controllerCliente.BuscaCadastroCliente(_IdClienteSelecionado);

            foreach (var cidade in listaCidades)
            {
                BoxCidade.Properties.Items.Add(cidade);
            }

            foreach (var dados in dadosCadastro)
            {
                ((ClienteDTO)_visualizaClienteBindingSource.Current).Nome = dados.Nome;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).CPFCNPJ = dados.CPFCNPJ;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).DataNascimento = dados.DataNascimento.Value/*.Date.ToString("dd/MM/yyyy")*/;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).CEP = dados.CEP;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).Bairro = dados.Bairro;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).Endereco = dados.Endereco;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).Numero = dados.Numero;
                ((ClienteDTO)_visualizaClienteBindingSource.Current).Complemento = dados.Complemento;

                if (dados.Cidade == null)
                    BoxCidade.EditValue = null;
                else
                    BoxCidade.SelectedItem = dados.Cidade.Nome;
            }

            if (maskedtxtCPFCNPJ.TextLength == 11)
            {
                maskedtxtCPFCNPJ.Mask = "000.000.000-00";
                BoxCPFCNPJ.SelectedItem = "CPF";
            }
            else if (maskedtxtCPFCNPJ.TextLength == 14)
            {
                maskedtxtCPFCNPJ.Mask = "00.000.000/0000-00";
                BoxCPFCNPJ.SelectedItem = "CNPJ";
            }

            if (BoxCidade.SelectedIndex != -1)
            {
                var cidadeDTO = new CidadeDTO { Nome = BoxCidade.SelectedItem.ToString() };

                txtUF.Text = controllerCidade.PreencheUF(cidadeDTO.Nome).ToString();
                _cidadeId = controllerCidade.RetornarIdCidade(cidadeDTO.Nome);
            }
        }
        private void CarregaImagemCliente()
        {
            ArquivoImagemController controller = new ArquivoImagemController();

            var conteudo = controller.BuscaImagemCliente(_IdClienteSelecionado);

            foreach (var item in conteudo)
            {
                _nomeArquivo = item.NomeArquivo;
                _conteudoImagem = item.ConteudoImagem;
                _idArquivoImagem = item.Id;
            }

            if (string.IsNullOrWhiteSpace(_nomeArquivo))
                return;

            else
            {
                ImagemCliente.Image = SVGByteArrayToImage(_conteudoImagem);
                _possuiImagem = true;
            }
        }

        public Image SVGByteArrayToImage(byte[] bytesArr)
        {
            using (var memstr = new MemoryStream(bytesArr))
                return Image.FromStream(memstr);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == XtraMessageBox.Show("Deseja sair do cadastro do cliente?", "Dúvida", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                this.Close();
        }
        private void BoxCPFCNPJ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BoxCPFCNPJ.SelectedItem.ToString() == "CPF")
                maskedtxtCPFCNPJ.Mask = "000.000.000-00";
            else if (BoxCPFCNPJ.SelectedItem.ToString() == "CNPJ")
                maskedtxtCPFCNPJ.Mask = "00.000.000/0000-00";
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            ClienteController controller = new ClienteController();
            controller.ExcluiCadastro(_IdClienteSelecionado);

            if(_possuiImagem)
            {
                ArquivoImagemController controllerImagem = new ArquivoImagemController();

                controllerImagem.ExcluirImagem(_idArquivoImagem);
            }

            this.Close();
        }

        private void FormVisualizaCadastroCliente_FormClosing(object sender, FormClosingEventArgs e)
        {
            _controlCliente.BuscaCompleta();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            DateTime data = Convert.ToDateTime(DataNascCadastro.Text).Date;

            var clienteDto = (ClienteDTO)_visualizaClienteBindingSource.Current;
            clienteDto.IdCidade = _cidadeId;

            if (string.IsNullOrWhiteSpace(clienteDto.Nome))
            {
                XtraMessageBox.Show("Nome do cliente não informado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(clienteDto.CPFCNPJ))
            {
                XtraMessageBox.Show("CPF ou CNPJ do cliente não informado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (clienteDto.DataNascimento == null)
            {
                XtraMessageBox.Show("Data de nascimento do cliente não informado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cliente cliente = new Cliente
            {
                Id = _IdClienteSelecionado,
                Nome = clienteDto.Nome,
                CPFCNPJ = clienteDto.CPFCNPJ,
                DataNascimento = clienteDto.DataNascimento,
                CEP = clienteDto.CEP,
                Endereco = clienteDto.Endereco,
                Numero = clienteDto.Numero,
                Complemento = clienteDto.Complemento,
                Bairro = clienteDto.Bairro,
                IdCidade = clienteDto.IdCidade
            };

            ClienteController controller = new ClienteController();

            controller.AtualizarCadastro(cliente);

            XtraMessageBox.Show("Dados salvos com sucesso!");
            this.Close();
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
            string cep = ((ClienteDTO)_visualizaClienteBindingSource.Current).CEP;

            if (string.IsNullOrEmpty(cep) || cep.Length != 8)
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

                    ((ClienteDTO)_visualizaClienteBindingSource.Current).Endereco = endereco.logradouro;
                    ((ClienteDTO)_visualizaClienteBindingSource.Current).Bairro = endereco.bairro;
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

            //aqui também eu sei que tem formas melhores para eu realizar o update, mas fiz de uma forma mais "rápida".

            ArquivoImagemController controller = new ArquivoImagemController();

            using (OpenFileDialog ImagemSeleciona = new OpenFileDialog())
            {
                ImagemSeleciona.Filter = "Imagens (*.jpg;*.png)|*.jpg;*.png";

                if (ImagemSeleciona.ShowDialog() == DialogResult.OK)
                {
                    byte[] conteudoImagem = File.ReadAllBytes(ImagemSeleciona.FileName);
                    string nomeImagem = Path.GetFileName(ImagemSeleciona.FileName);

                    if (conteudoImagem != null)
                    {
                        if (_possuiImagem)
                        {
                            var arquivoImagem = new ArquivoImagemDTO
                            {
                                Id = _idArquivoImagem,
                                NomeArquivo = nomeImagem,
                                ConteudoImagem = conteudoImagem,
                                ClienteId = _IdClienteSelecionado
                            };

                            controller.AlteraImagem(arquivoImagem);
                        }
                        else
                        {
                            var arquivoImagem = new ArquivoImagemDTO
                            {
                                NomeArquivo = nomeImagem,
                                ConteudoImagem = conteudoImagem,
                                ClienteId = _IdClienteSelecionado
                            };
                            controller.IncluiImagem(arquivoImagem);
                        }                        
                    }
                    else
                    {
                        XtraMessageBox.Show("não tem um arquivo aqui");
                    }
                }                    
            }
        }

        private void BindingSourceConfig()
        {
            _visualizaClienteBindingSource = new BindingSource();
            _visualizaClienteBindingSource.DataSource = new ClienteDTO();

            txtNome.DataBindings.Add("Text", _visualizaClienteBindingSource, "Nome", true, DataSourceUpdateMode.OnPropertyChanged);
            maskedtxtCPFCNPJ.DataBindings.Add("Text", _visualizaClienteBindingSource, "CPFCNPJ", true, DataSourceUpdateMode.OnPropertyChanged);
            DataNascCadastro.DataBindings.Add("EditValue", _visualizaClienteBindingSource, "DataNascimento", true, DataSourceUpdateMode.OnPropertyChanged);
            maskedtxtCep.DataBindings.Add("Text", _visualizaClienteBindingSource, "CEP", true, DataSourceUpdateMode.OnPropertyChanged);
            txtEndereco.DataBindings.Add("Text", _visualizaClienteBindingSource, "Endereco", true, DataSourceUpdateMode.OnPropertyChanged);
            txtNumero.DataBindings.Add("Text", _visualizaClienteBindingSource, "Numero", true, DataSourceUpdateMode.OnPropertyChanged);
            txtComplemento.DataBindings.Add("Text", _visualizaClienteBindingSource, "Complemento", true, DataSourceUpdateMode.OnPropertyChanged);
            txtBairro.DataBindings.Add("Text", _visualizaClienteBindingSource, "Bairro", true, DataSourceUpdateMode.OnPropertyChanged);
        }
        
        ClienteControl _controlCliente;
        int _IdClienteSelecionado;
        int _cidadeId;
        int _idArquivoImagem;        
        bool _possuiImagem = false;        
        byte[] _conteudoImagem;
        string _nomeArquivo;
        BindingSource _visualizaClienteBindingSource;
    }

}