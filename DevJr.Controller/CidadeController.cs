using DevJr.Repository;
using System.Collections.Generic;

namespace DevJr.Controller
{
    public class CidadeController
    {
        private readonly CidadeRepository _repository;

        public CidadeController(CidadeRepository repository = null)
        {
            _repository = repository ?? new CidadeRepository();
        }

        public List<string> BuscaCidade()
        {
            return _repository.BuscaCidade();
        }
        public List<string> BuscaEstado()
        {
            return _repository.BuscaEstado();
        }

        public string PreencheUF(string nomeCidade)
        {
            return _repository.PreencheUF(nomeCidade);
        }
        public int RetornarIdCidade(string nomeCidade)
        {
            return _repository.RetornarIdCidade(nomeCidade);
        }
    }
}
