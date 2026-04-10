namespace DevJr.DTO
{
    public class ArquivoImagemDTO
    {
        public int Id { get; set; }
        public string NomeArquivo { get; set; }
        public byte[] ConteudoImagem { get; set; }
        public int ClienteId { get; set; }
    }
}
