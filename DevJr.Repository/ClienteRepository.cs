using DevJr.Entity;
using DevJr.Infrastruture;
using DevJr.Repository.Interface;
using System.Data.Entity;
using System.Linq;
using System.Linq.Dynamic;

namespace DevJr.Repository
{
    public class ClienteRepository : IPadraoRepository<Cliente>
    {
        private IRepository<Cliente> _repository;

        public ClienteRepository(DevJrContext context = null)
        {
            _repository = new Repository<Cliente>(context ?? new DevJrContext());
        }

        public IQueryable<Cliente> BuscaDadosCadastroCliente(int IdCliente)
        {
            return _repository.GetAll()
                              .Where(c => c.Id == IdCliente)
                              .Include(c => c.Cidade)
                              .Include(c => c.Cidade.Estado);
        }

        public int RetornarIdCliente()
        {
            return _repository
                          .OrderyByDesc(c => c.Id)
                          .Select(c => c.Id)
                          .FirstOrDefault();
        }

        public string Incluir(Cliente entity)
        {
            var mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Insert(entity);
            }

            return mensagem;
        }

        public string Alterar(Cliente entity)
        {
            var mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Update(entity);
            }

            return mensagem;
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

        public Cliente Selecionar(int Id)
        {
           return _repository.GetById(Id);
        }

        public IQueryable<Cliente> SelecionarTodos()
        {
            return _repository.GetAll()
                              .Include(c => c.Cidade)
                              .Include(c => c.Cidade.Estado);
        }

        public IQueryable<Cliente> Filtrar(string condition)
        {
            return _repository.Filter(condition);
        }

        public string ValidarDados(Cliente entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Nome))
                return "Nome do cliente não mencionado!";

            if (entity.DataNascimento == null)
                return  "Data de nascimento não mencionada!";

            if (string.IsNullOrWhiteSpace(entity.CPFCNPJ))
                return  "CPF/CNPJ não mencionado!";

            return "";
        }
        public string ValidarExclusao()
        {
            return "";
        }

        public string Excluir(Cliente entity)
        {
            return "";
        }
    }
}
