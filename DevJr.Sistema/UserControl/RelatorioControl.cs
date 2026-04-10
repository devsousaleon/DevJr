using DevJr.Controller;
using DevJr.DTO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Windows.Forms;

namespace DevJr.Sistema.UserControl
{
    public partial class RelatorioControl : DevExpress.XtraEditors.XtraUserControl
    {
        public RelatorioControl()
        {
            InitializeComponent();
        }

        private void RelatorioControl_Load(object sender, EventArgs e)
        {
            CarregaEstadoCidade();
        }

        private void CarregaEstadoCidade()
        {
            CidadeController controllerCidade = new CidadeController();

            var listaCidades = controllerCidade.BuscaCidade();
            var listaEstados = controllerCidade.BuscaEstado();

            foreach (var cidade in listaCidades)
            {
                BoxCidadeRelatorio.Properties.Items.Add(cidade);
            }
            foreach (var estado in listaEstados)
            {
                BoxEstadoRelatorio.Properties.Items.Add(estado);
            }
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            btnGerarPDF.Enabled = true;

            ClienteController controller = new ClienteController();

            if (BoxCidadeRelatorio.SelectedIndex == -1 && BoxEstadoRelatorio.SelectedIndex == -1 && string.IsNullOrWhiteSpace(txtIdInicial.Text) && string.IsNullOrWhiteSpace(txtIdFinal.Text))
            {
                var busca = controller.BuscaCompleta();
                GridViewRelatorio.Rows.Clear();

                foreach (var linha in busca)
                {
                    GridViewRelatorio.Rows.Add(
                                linha.Id,
                                linha.Nome,
                                linha.CPFCNPJ,
                                linha.CEP,
                                linha.Bairro,
                                linha.Cidade.Nome,
                                linha.Cidade.Estado.Nome
                                );
                }
            }

            if(!string.IsNullOrWhiteSpace(txtIdInicial.Text) || BoxCidadeRelatorio.SelectedItem != null || BoxEstadoRelatorio.SelectedItem != null)
            {
                GridViewRelatorio.Rows.Clear();

                string IdInicial = string.IsNullOrWhiteSpace(txtIdInicial.Text) ? null : txtIdInicial.Text;
                string IdFinal = string.IsNullOrWhiteSpace(txtIdFinal.Text) ? null : txtIdFinal.Text;

                var filtroRelatorioDTO = new ClienteFiltroPesquisaDTO 
                { 
                    IdCliente = Convert.ToInt32(IdInicial),
                    IdFinalCliente = Convert.ToInt32(IdFinal),
                    Cidade = BoxCidadeRelatorio.SelectedIndex == -1 ? "" : BoxCidadeRelatorio.SelectedItem.ToString(),
                    Estado = BoxEstadoRelatorio.SelectedIndex == -1 ? "" : BoxEstadoRelatorio.SelectedItem.ToString()
                };

                var buscaFiltro = controller.BuscaPorFiltroRelatorio(filtroRelatorioDTO);

                foreach (var linha in buscaFiltro)
                {
                    GridViewRelatorio.Rows.Add(
                                linha.Id,
                                linha.Nome,
                                linha.CPFCNPJ,
                                linha.CEP,
                                linha.Bairro,
                                linha.Cidade.Nome,
                                linha.Cidade.Estado.Nome
                                );
                }

            }
        }

        private void btnGerarPDF_Click(object sender, EventArgs e)
        {
            GerarPDFRelatorio(GridViewRelatorio);
        }

        public void GerarPDFRelatorio(DataGridView dgv)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PDF file |*.pdf";
                dlg.Title = "Escolha onde salvar o relatório";
                dlg.FileName = "Relatorio_Clientes.pdf";

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;


                Document doc = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20);
                PdfWriter.GetInstance(doc, new FileStream(dlg.FileName, FileMode.Create));
                doc.Open();


                BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                iTextSharp.text.Font fTitulo = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fData = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fTabela = new iTextSharp.text.Font(bf, 10);


                Paragraph titulo = new Paragraph("Relatório de clientes cadastrados", fTitulo) { Alignment = Element.ALIGN_CENTER };
                Paragraph data = new Paragraph("Gerado em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fData) { Alignment = Element.ALIGN_CENTER };
                doc.Add(titulo);
                doc.Add(data);
                doc.Add(new Paragraph("\n"));


                PdfPTable tabela = new PdfPTable(dgv.ColumnCount) { WidthPercentage = 100f };
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    PdfPCell header = new PdfPCell(new Phrase(col.HeaderText, fTabela))
                    {
                        BackgroundColor = new BaseColor(220, 220, 220),
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    tabela.AddCell(header);
                }

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        tabela.AddCell(new Phrase(cell.Value?.ToString() ?? "", fTabela));
                    }
                }
                doc.Add(tabela);

                doc.Close();
                MessageBox.Show("PDF completo gerado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtIdInicial_Leave(object sender, EventArgs e)
        {
            txtIdFinal.Text = txtIdInicial.Text;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtIdInicial.Text = "";
            txtIdFinal.Text = "";
            BoxCidadeRelatorio.SelectedIndex = -1;
            BoxEstadoRelatorio.SelectedIndex = -1;
            GridViewRelatorio.Rows.Clear();
        }
    }
}
