using DevJr.Entity;
using DevJr.Infrastruture;
using DevJr.Repository.Interface;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Dynamic;

namespace DevJr.Repository
{
    public class CidadeRepository : IPadraoRepository<Cidade>
    {
        private IRepository<Cidade> _repository;

        public CidadeRepository(DevJrContext context = null)
        {
            _repository = new Repository<Cidade>(context ?? new DevJrContext());
        }

        public List<string> BuscaCidade()
        {
            return _repository.GetAll()
                .Select(c => c.Nome).ToList();
        }

        public List<string> BuscaEstado()
        {
            return _repository.GetAll()
                .Select(c => c.Estado.Nome).Distinct().ToList();
        }

        public string PreencheUF(string NomeCidade)
        {
            var estados = _repository
                          .SearchFor(c => c.Nome == NomeCidade)
                          .Include(e => e.Estado)
                          .FirstOrDefault();

            return estados.Estado.UF;
        }

        public int RetornarIdCidade(string NomeCidade)
        {
            var cidade = _repository
                          .SearchFor(c => c.Nome == NomeCidade)
                          .FirstOrDefault();

            return cidade.Id;
        }

        #region Métodos_Não_Utilizados

        public string Incluir(Cidade entity)
        {
            var mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Insert(entity);
            }

            return mensagem;
        }

        public string Alterar(Cidade entity)
        {
            var mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Update(entity);
            }

            return mensagem;
        }

        public string Excluir(Cidade entity)
        {
            var mensagem = ValidarExclusao();

            if (mensagem == "")
            {
                _repository.Delete(entity);
            }
            return "";
        }

        public Cidade Selecionar(int Id)
        {
            return _repository.GetById(Id);
        }

        public IQueryable<Cidade> SelecionarTodos()
        {
            return _repository.GetAll();
        }

        public IQueryable<Cidade> Filtrar(string condition)
        {
            return _repository.Filter(condition);
        }

        public string ValidarDados(Cidade entity)
        {
            if (entity.IdEstado == 0)
                return "Não foi mencionado UF para a cidade!";

            return "";
        }
        public string ValidarExclusao()
        {
            return "";
        }

        #endregion
    }
}
