using DevJr.DTO;
using DevJr.Entity;
using DevJr.Repository;
using System.Linq;

namespace DevJr.Controller
{
    public class ArquivoImagemController
    {
        private readonly ArquivoImagemRepository _repository;

        public ArquivoImagemController(ArquivoImagemRepository repository = null)
        {
            _repository = repository ?? new ArquivoImagemRepository();
        }

        public void IncluiImagem(ArquivoImagemDTO arquivoImagemDTO)
        {
            var arquivoImagem = new ArquivoImagem
            {
                NomeArquivo = arquivoImagemDTO.NomeArquivo,
                ConteudoImagem = arquivoImagemDTO.ConteudoImagem,
                ClienteId = arquivoImagemDTO.ClienteId
            };

            _repository.Incluir(arquivoImagem);
        }

        public IQueryable<ArquivoImagem> BuscaImagemCliente(int IdCliente)
        {
            return _repository.BuscaConteudoImagem(IdCliente);
        }

        public void AlteraImagem(ArquivoImagemDTO arquivoImagemDTO)
        {
            var arquivoImagem = new ArquivoImagem
            {
                Id = arquivoImagemDTO.Id,
                NomeArquivo = arquivoImagemDTO.NomeArquivo,
                ConteudoImagem = arquivoImagemDTO.ConteudoImagem,
                ClienteId =arquivoImagemDTO.ClienteId
            };

            _repository.Alterar(arquivoImagem);
        }

        public void ExcluirImagem(int id)
        {
            _repository.Excluir(id);
        }
    }
}
