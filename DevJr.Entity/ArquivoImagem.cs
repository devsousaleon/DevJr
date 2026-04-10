using System.Collections.Generic;

namespace DevJr.Entity
{
    public class ArquivoImagem
    {
        public int Id { get; set; }
        public string NomeArquivo { get; set; }
        public byte[] ConteudoImagem { get; set; }
        public int? ClienteId { get; set; }

        public Cliente Cliente { get; set; }
    }
}
