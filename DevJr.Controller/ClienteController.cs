using DevJr.DTO;
using DevJr.Entity;
using DevJr.Repository;
using System.Collections.Generic;
using System.Linq;

namespace DevJr.Controller
{
    public class ClienteController
    {
        private readonly ClienteRepository _repository;

        public ClienteController(ClienteRepository repository = null)
        {
            _repository = repository ?? new ClienteRepository();
        }

        public void InclusaoCliente(ClienteDTO clienteDTO)
        {
            var clienteEntity = new Cliente
            {
                Nome = clienteDTO.Nome,
                CPFCNPJ = clienteDTO.CPFCNPJ,
                DataNascimento = clienteDTO.DataNascimento,
                CEP = clienteDTO.CEP,
                Endereco = clienteDTO.Endereco,
                Numero = clienteDTO.Numero,
                Complemento = clienteDTO.Complemento,
                Bairro = clienteDTO.Bairro,
                IdCidade = clienteDTO.IdCidade
            };

            _repository.Incluir(clienteEntity);
        }

        public List<Cliente> BuscaCompleta()
        {
            return _repository.SelecionarTodos().ToList();
        }

        public List<Cliente> BuscaPorFiltro(ClienteFiltroPesquisaDTO clienteFiltroDTO)
        {
            var query = _repository.SelecionarTodos();

            if (clienteFiltroDTO.IdCliente > 0)
                query = query.Where(c => c.Id == clienteFiltroDTO.IdCliente);

            if (clienteFiltroDTO.NomeCliente != "")
                query = query.Where(c => c.Nome.Contains(clienteFiltroDTO.NomeCliente));

            if (clienteFiltroDTO.CPFCNPJ != "")
                query = query.Where(c => c.CPFCNPJ == clienteFiltroDTO.CPFCNPJ);

            if (clienteFiltroDTO.DataNascimento != null)
                query = query.Where(c => c.DataNascimento == clienteFiltroDTO.DataNascimento);

            if (clienteFiltroDTO.Cidade != "")
                query = query.Where(c => c.Cidade.Nome == clienteFiltroDTO.Cidade);

            if (clienteFiltroDTO.CEP != "")
                query = query.Where(c => c.CEP == clienteFiltroDTO.CEP);

            if (clienteFiltroDTO.Estado != "")
                query = query.Where(c => c.Cidade.Estado.Nome == clienteFiltroDTO.Estado);

            return query.ToList();
        }

        public List<Cliente> BuscaPorFiltroRelatorio(ClienteFiltroPesquisaDTO filtroPesquisaDTO)
        {
            var query = _repository.SelecionarTodos();

            if (filtroPesquisaDTO.IdCliente > 0)
                query = query.Where(c => c.Id >= filtroPesquisaDTO.IdCliente && c.Id <= filtroPesquisaDTO.IdFinalCliente);

            if (filtroPesquisaDTO.Cidade != "")
                query = query.Where(c => c.Cidade.Nome == filtroPesquisaDTO.Cidade);

            if (filtroPesquisaDTO.Estado != "")
                query = query.Where(c => c.Cidade.Estado.Nome == filtroPesquisaDTO.Estado);

            return query.ToList();
        }

        public List<Cliente> BuscaCadastroCliente(int Id)
        {
            return _repository.BuscaDadosCadastroCliente(Id).ToList();
        }

        public void ExcluiCadastro(int id)
        {
            _repository.Excluir(id);
        }

        public void AtualizarCadastro(Cliente cliente)
        {
            _repository.Alterar(cliente);
        }

        public int RetornarIdCliente()
        {
            return _repository.RetornarIdCliente();
        }
    }
}
