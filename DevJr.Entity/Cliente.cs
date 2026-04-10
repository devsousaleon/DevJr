using System;
using System.Collections.Generic;
using System.Linq;

namespace DevJr.Entity
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPFCNPJ { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string CEP { get; set; }
        public string Endereco { get; set; } = null;
        public string Numero { get; set; } = null;
        public string Complemento { get; set; } = null;
        public string Bairro { get; set; } = null;
        public int? IdCidade { get; set; }
        public Cidade Cidade { get; set; }
        public ICollection<ArquivoImagem> ArquivoImagem { get; set; }

        public Cliente()
        {
            ArquivoImagem = new HashSet<ArquivoImagem>();
        }
    }
}
