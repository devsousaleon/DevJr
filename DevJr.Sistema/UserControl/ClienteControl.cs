using DevJr.Controller;
using DevJr.DTO;
using DevJr.Sistema.Forms;
using System;
using System.Windows.Forms;

namespace DevJr.Sistema.UserControl
{
    public partial class ClienteControl : DevExpress.XtraEditors.XtraUserControl
    {
        public ClienteControl()
        {
            InitializeComponent();
        }

        private void btnIncluirCliente_Click(object sender, EventArgs e)
        {
            FormInclusaoCliente IncluirCliente = new FormInclusaoCliente();
            IncluirCliente.ShowDialog();
        }

        public void BuscaCompleta()
        {
            if (string.IsNullOrWhiteSpace(txtPesquisaFiltroCliente.Text) && string.IsNullOrWhiteSpace(txtPesquisaFiltroEndereco.Text))
            {
                ClienteController controller = new ClienteController();

                var buscaCompleta = controller.BuscaCompleta();

                GridViewClientes.Rows.Clear();

                foreach (var linha in buscaCompleta)
                {
                    var nomeCidade = linha.Cidade != null ? linha.Cidade.Nome : "";
                    GridViewClientes.Rows.Add(
                         linha.Id,
                         linha.Nome,
                         nomeCidade
                         );
                }
                return;
            }
        }

        private void btnRealizaPesquisa_Click(object sender, EventArgs e)
        {
            ClienteController controller = new ClienteController();

            if (string.IsNullOrWhiteSpace(txtPesquisaFiltroCliente.Text) && string.IsNullOrWhiteSpace(txtPesquisaFiltroEndereco.Text))
            {
                var buscaCompleta = controller.BuscaCompleta();

                GridViewClientes.Rows.Clear();

                foreach (var linha in buscaCompleta)
                {
                    var nomeCidade = linha.Cidade != null ? linha.Cidade.Nome : "";
                    GridViewClientes.Rows.Add(
                         linha.Id,
                         linha.Nome,
                         nomeCidade
                         );
                }
                return;
            }

            string NomeCliente = "", CPFCNPJ = "", CEP = "", Cidade = "", Estado = "";
            int IdCliente = 0;
            DateTime? dataNasc = null;

            if (BoxPesquisaCliente.SelectedIndex != -1)
            {
                if (BoxPesquisaCliente.SelectedItem.ToString() == "Identificador")
                    IdCliente = Convert.ToInt32(txtPesquisaFiltroCliente.Text);

                if (BoxPesquisaCliente.SelectedItem.ToString() == "Nome")
                    NomeCliente = txtPesquisaFiltroCliente.Text;

                if (BoxPesquisaCliente.SelectedItem.ToString() == @"CPF\CNPJ")
                    CPFCNPJ = txtPesquisaFiltroCliente.Text;

                if (BoxPesquisaCliente.SelectedItem.ToString() == "DataNascimento")
                    dataNasc = Convert.ToDateTime(DataNascimentoPesquisa.Text).Date;
            }

            if (BoxPesquisaEndereco.SelectedIndex != -1)
            {
                if (BoxPesquisaEndereco.SelectedItem.ToString() == "Cidade")
                    Cidade = txtPesquisaFiltroEndereco.Text;

                if (BoxPesquisaEndereco.SelectedItem.ToString() == "CEP")
                    CEP = txtPesquisaFiltroEndereco.Text;

                if (BoxPesquisaEndereco.SelectedItem.ToString() == "Estado")
                    Estado = txtPesquisaFiltroEndereco.Text;

            }

            var filtroclienteDTO = new ClienteFiltroPesquisaDTO
            {                
                IdCliente = IdCliente,
                NomeCliente = NomeCliente,
                CPFCNPJ = CPFCNPJ,
                DataNascimento = dataNasc,
                CEP = CEP,
                Cidade = Cidade,
                Estado = Estado
            };

            var busca = controller.BuscaPorFiltro(filtroclienteDTO);

            GridViewClientes.Rows.Clear();

            foreach (var linha in busca)
            {
                var nomeCidade = linha.Cidade != null ? linha.Cidade.Nome : "";
                GridViewClientes.Rows.Add(
                     linha.Id,
                     linha.Nome,
                     nomeCidade
                     );
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtPesquisaFiltroEndereco.Text = "";
            txtPesquisaFiltroCliente.Text = "";
            BoxPesquisaCliente.SelectedIndex = -1;
            BoxPesquisaEndereco.SelectedIndex = -1;
            DataNascimentoPesquisa.EditValue = null;
            GridViewClientes.Rows.Clear();
        }
        private void BoxPesquisaCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BoxPesquisaCliente.SelectedItem != null && BoxPesquisaCliente.SelectedItem.ToString() == "DataNascimento")
            {
                DataNascimentoPesquisa.Enabled = true;
                txtPesquisaFiltroCliente.Enabled = false;
            }
            else
            {
                DataNascimentoPesquisa.Enabled = false;
                txtPesquisaFiltroCliente.Enabled = true;
            }
        }

        private void GridViewClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                IdSelecionado = Convert.ToInt32(GridViewClientes.CurrentRow.Cells["IdCliente"].Value);
                FormVisualizaCadastroCliente cadastroClienteForm = new FormVisualizaCadastroCliente(IdSelecionado, this);

                cadastroClienteForm.ShowDialog();
            }
        }

        public int IdSelecionado { get; private set; }
    }
}
