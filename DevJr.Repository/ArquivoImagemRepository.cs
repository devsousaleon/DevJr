using DevJr.Entity;
using DevJr.Infrastruture;
using DevJr.Repository.Interface;
using System;
using System.Data.Entity;
using System.Linq;
using System.Linq.Dynamic;
using System.Windows.Forms;
namespace DevJr.Repository
{
    public class ArquivoImagemRepository : IPadraoRepository<ArquivoImagem>
    {
        private IRepository<ArquivoImagem> _repository;

        public ArquivoImagemRepository(DevJrContext context = null)
        {
            _repository = new Repository<ArquivoImagem>(context ?? new DevJrContext());
        }

        public string Incluir(ArquivoImagem entity)
        {
            string mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Insert(entity);
            }

            return mensagem;
        }

        public IQueryable<ArquivoImagem> BuscaConteudoImagem(int IdCliente)
        {
            return _repository.GetAll()
                .Where(c => c.ClienteId == IdCliente);
        }

        public string Alterar(ArquivoImagem entity)
        {
            return _repository.Update(entity);
        }

        public string Excluir(ArquivoImagem entity)
        {
            throw new NotImplementedException();
        }

        public string Excluir(int id)
        {
            var mensagem = ValidarExclusao();

            if (mensagem == "")
            {
                _repository.Delete(id);
            }

            return "";

        }

        public IQueryable<ArquivoImagem> Filtrar(string conditiion)
        {
            throw new NotImplementedException();
        }

        public ArquivoImagem Selecionar(int Id)
        {
            return _repository.GetById(Id);
        }

        public IQueryable<ArquivoImagem> SelecionarTodos()
        {
            throw new NotImplementedException();
        }

        public string ValidarDados(ArquivoImagem entity)
        {
            if (entity.NomeArquivo == "")
                return "Necessário nome do arquivo de imagem";

            if (entity.ConteudoImagem == null)
                return "Não há conteúdo no arquivo!";

            return "";
        }

        public string ValidarExclusao()
        {
            return "";
        }
    }
}
