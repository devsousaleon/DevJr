using System;

namespace DevJr.DTO
{
    public class ClienteFiltroPesquisaDTO
    {
        public int IdCliente { get; set; }
        public int IdFinalCliente { get; set; }
        public string NomeCliente { get; set; }
        public string CPFCNPJ { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string CEP { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
    }
}
