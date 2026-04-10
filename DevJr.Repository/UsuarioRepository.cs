using DevJr.Entity;
using DevJr.Infrastruture;
using DevJr.Repository.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;

namespace DevJr.Repository
{
    public class UsuarioRepository : IPadraoRepository<Usuario>
    {
        private IRepository<Usuario> _repository;

        public UsuarioRepository(DevJrContext context = null)
        {
            _repository = new Repository<Usuario>(context ?? new DevJrContext());
        }

        public string AutenticarAcesso(string NomeUsuario)
        {
            return _repository
                    .SearchFor(c => c.NomeUsuario == NomeUsuario)
                    .Select(c => c.SenhaUsuario)
                    .FirstOrDefault();
        }
        public int ValidarNomeUsuario(string NomeUsuario)
        {
            return _repository
                    .SearchFor(c => c.NomeUsuario == NomeUsuario).Count();                    
        }
        public int UsuarioPossuiCertificado(string NomeUsuario)
        {
            return _repository
                    .SearchFor(c => c.NomeUsuario == NomeUsuario)
                    .Select(c => c.Certificado)
                    .Count();
        }

        public string BuscaThumbprintCertificado(string NomeUsuario)
        {
            return _repository.SearchFor(c => c.NomeUsuario == NomeUsuario)
                .Select(c => c.Certificado).FirstOrDefault();
        }

        public IQueryable<Usuario> NomesUsuarios()
        {
            return _repository.GetAll();
        }

        public string AtualizaCertificado(Usuario entity)
        {
            return _repository.Update(entity);
        }

        #region Métodos_Não_Utilizados

        public string Incluir(Usuario entity)
        {
            var mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Insert(entity);
            }

            return mensagem;
        }

        public string Alterar(Usuario entity)
        {
            var mensagem = ValidarDados(entity);

            if (mensagem == "")
            {
                _repository.Update(entity);
            }

            return mensagem;
        }

        public string Excluir(Usuario entity)
        {
            var mensagem = ValidarExclusao();

            if (mensagem == "")
            {
                _repository.Delete(entity);
            }
            return "";
        }

        public Usuario Selecionar(int Id)
        {
            return _repository.GetById(Id);
        }

        public IQueryable<Usuario> SelecionarTodos()
        {
            return _repository.GetAll();
        }

        public IQueryable<Usuario> Filtrar(string condition)
        {
            return _repository.Filter(condition);
        }

        public string ValidarDados(Usuario entity)
        {
            if (string.IsNullOrWhiteSpace(entity.NomeUsuario))
                return "Nome de Usuário não informado.";

            if (string.IsNullOrWhiteSpace(entity.SenhaUsuario))
                return "Senha de Usuário não informada.";

            return "";

        }
        public string ValidarExclusao()
        {
            return "";
        }

        #endregion
    }
}
